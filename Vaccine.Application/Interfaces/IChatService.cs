using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vaccine.Application.DTOs;

namespace Vaccine.Application.Interfaces
{
    public interface IChatService
    {
        Task<List<ChatSessionDto>> GetUserChatSessionsAsync();
        Task<List<ChatMessageDto>> GetChatHistoryAsync(Guid sessionId);
        Task<AskResponseDto> AskQuestionAsync(AskRequestDto request);
        Task<bool> DeleteChatSessionAsync(Guid sessionId);
        Task<bool> DeleteMessageAsync(Guid messageId);
    }
}
