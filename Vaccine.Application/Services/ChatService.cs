using System.Text;
using System.Text.Json;
using Vaccine.Application.DTOs;
using Vaccine.Application.Interfaces;
using Vaccine.Domain.Constants;
using Vaccine.Domain.Entities;
using Vaccine.Domain.Interfaces;
using System.Net.Http;
using Microsoft.Extensions.Configuration;

namespace Vaccine.Application.Services
{
    public class ChatService : IChatService
    {
        private readonly IRepository<ChatSession> _sessionRepository;
        private readonly IRepository<ChatMessage> _messageRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ChatService(IRepository<ChatSession> sessionRepository,
                           ICurrentUserService currentUserService,
                           IRepository<ChatMessage> messageRepository,
                           IHttpClientFactory httpClientFactory,
                           IConfiguration configuration)
        {
            _sessionRepository = sessionRepository;
            _currentUserService = currentUserService;
            _messageRepository = messageRepository;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        private Guid GetUserId()
        {
            var userIdStr = _currentUserService.IdUser;
            if (string.IsNullOrEmpty(userIdStr))
            {
                throw new Exception("User was not found");
            }
            return Guid.Parse(userIdStr);
        }

        public async Task<List<ChatSessionDto>> GetUserChatSessionsAsync()
        {
            Guid userId = GetUserId();
            var sessions = await _sessionRepository.GetAllAsync();

            return sessions.Where(x => x.IdUser == userId && x.Status == (int)CommonStatus.Active)
                           .OrderByDescending(x => x.UpdatedDate ?? x.CreatedDate)
                           .Select(x => new ChatSessionDto
                           {
                               IdChatSession = x.IdChatSession,
                               Title = x.Tittle,
                               CreatedDate = x.CreatedDate ?? DateTime.MinValue,
                               UpdatedDate = x.UpdatedDate ?? DateTime.MinValue
                           }).ToList();
        }

        public async Task<List<ChatMessageDto>> GetChatHistoryAsync(Guid sessionId)
        {
            Guid userId = GetUserId();
            var session = await _sessionRepository.GetByIdAsync(sessionId);
            if (session == null || session.Status == (int)CommonStatus.Inactive)
            {
                throw new Exception("Chat session not found");
            }

            if (session.IdUser != userId)
            {
                throw new Exception("You are not authorized to view this chat session");
            }
            var msgs = await _messageRepository.GetAllAsync();

            return msgs.Where(x => x.IdChatSession == sessionId && x.Status == (int)CommonStatus.Active)
                        .OrderBy(x => x.CreatedDate)
                        .Select(x => new ChatMessageDto
                        {
                            IdChatMessage = x.IdChatMessage,
                            MsgContent = x.MsgContent,
                            IsFromUser = x.IsFromUser ?? false,
                            CreatedDate = x.CreatedDate ?? DateTime.MinValue,
                        }).ToList();
        }

        public async Task<AskResponseDto> AskQuestionAsync(AskRequestDto request)
        {
            Guid userId = GetUserId();
            Guid sessionId;
            if (request.IdChatSession == null || request.IdChatSession == Guid.Empty)
            {
                sessionId = Guid.NewGuid();
                await _sessionRepository.AddAsync(new ChatSession
                {
                    IdChatSession = sessionId,
                    IdUser = userId,
                    Tittle = request.Question.Length > 40 ? request.Question.Substring(0, 40) + "..." : request.Question,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow,
                    Status = (int)CommonStatus.Active,
                    CreatedBy = userId.ToString(),
                    Description = "Auto-created by System",
                });
            }
            else
            {
                sessionId = request.IdChatSession.Value;
                var session = await _sessionRepository.GetByIdAsync(sessionId);

                if (session == null || session.Status == (int)CommonStatus.Inactive)
                    throw new Exception("Chat session not found");

                if (session.IdUser != userId)
                    throw new Exception("You are not authorized to add message to this session");

                session.UpdatedDate = DateTime.UtcNow;
                session.UpdatedBy = userId.ToString();
                _sessionRepository.Update(session);
            }
            var currentUserMsgId = Guid.NewGuid();
            await _messageRepository.AddAsync(new ChatMessage
            {
                IdChatMessage = currentUserMsgId,
                IdChatSession = sessionId,
                MsgContent = request.Question,
                IsFromUser = true,
                CreatedDate = DateTime.UtcNow,
                Status = (int)CommonStatus.Active,
                CreatedBy = userId.ToString()
            });
            await _messageRepository.SaveChangesAsync();
            string aiResponse = "";
            try
            {
                var allMessages = await _messageRepository.GetAllAsync();
                var historyForAi = allMessages
                    .Where(x => x.IdChatSession == sessionId
                             && x.Status == (int)CommonStatus.Active
                             && x.IdChatMessage != currentUserMsgId) 
                    .OrderBy(x => x.CreatedDate)
                    .Select(x => new
                    {
                        role = (x.IsFromUser ?? false) ? "user" : "assistant",
                        content = x.MsgContent
                    })
                    .ToList();

                // Cấu hình HTTP Client
                var client = _httpClientFactory.CreateClient();
                string baseUrl = _configuration["AISettings:BaseUrl"] ?? "http://localhost:8000";
                string pythonApiUrl = $"{baseUrl}/ask";
                var payload = new
                {
                    question = request.Question,
                    session_id = sessionId.ToString(),
                    conversation_history = historyForAi
                };

                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json");
                var response = await client.PostAsync(pythonApiUrl, jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    using (JsonDocument doc = JsonDocument.Parse(responseString))
                    {
                        if (doc.RootElement.TryGetProperty("answer", out JsonElement answerElement))
                        {
                            aiResponse = answerElement.GetString();
                        }
                        else
                        {
                            aiResponse = responseString;
                        }
                    }
                }
                else
                {
                    aiResponse = $"Lỗi hệ thống AI (Status: {response.StatusCode})";
                }
            }
            catch (Exception ex)
            {
                aiResponse = "Không kết nối được với hệ thống AI. Chi tiết: " + ex.Message;
            }
            await _messageRepository.AddAsync(new ChatMessage
            {
                IdChatMessage = Guid.NewGuid(),
                IdChatSession = sessionId,
                MsgContent = aiResponse,
                IsFromUser = false,
                CreatedDate = DateTime.UtcNow,
                Status = (int)CommonStatus.Active,
                CreatedBy = "AI"
            });

            await _messageRepository.SaveChangesAsync();

            return new AskResponseDto
            {
                IdChatSession = sessionId,
                Answer = aiResponse
            };
        }

        public async Task<bool> DeleteChatSessionAsync(Guid sessionId)
        {
            Guid userId = GetUserId();
            var session = await _sessionRepository.GetByIdAsync(sessionId);
            if (session == null)
                throw new Exception("Chat session not found");
            if (session.IdUser != userId)
                throw new Exception("You are not authorized to delete this chat session");
            session.Status = (int)CommonStatus.Inactive;
            _sessionRepository.Update(session);
            var messages = await _messageRepository.GetAllAsync();
            var targetMessages = messages.Where(x => x.IdChatSession == sessionId).ToList();

            foreach (var msg in targetMessages)
            {
                msg.Status = (int)CommonStatus.Inactive;
                _messageRepository.Update(msg);
            }

            await _messageRepository.SaveChangesAsync();
            await _sessionRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteMessageAsync(Guid messageId)
        {
            Guid userId = GetUserId();
            var message = await _messageRepository.GetByIdAsync(messageId);
            if (message == null || message.Status == (int)CommonStatus.Inactive)
            {
                throw new Exception("Message not found");
            }
            var session = await _sessionRepository.GetByIdAsync(message.IdChatSession);
            if (session == null || session.Status == (int)CommonStatus.Inactive)
            {
                throw new Exception("Chat session not found");
            }
            if (session.IdUser != userId)
            {
                throw new Exception("You are not authorized to delete this message");
            }
            message.Status = (int)CommonStatus.Inactive;
            _messageRepository.Update(message);
            await _messageRepository.SaveChangesAsync();
            return true;
        }
    }
}