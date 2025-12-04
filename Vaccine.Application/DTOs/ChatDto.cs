using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Application.DTOs
{
    public class ChatSessionDto
    {
        public Guid IdChatSession { get; set; }
        public string Title { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
    public class ChatMessageDto
    {
        public Guid IdChatMessage { get; set; }
        public string MsgContent { get; set; }
        public bool IsFromUser { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class AskRequestDto
    {
        public Guid? IdChatSession { get; set; }
        public string Question { get; set; }
    }

    public class AskResponseDto
    {
        public Guid IdChatSession { get; set; }
        public string Answer { get; set; }
    }
}
