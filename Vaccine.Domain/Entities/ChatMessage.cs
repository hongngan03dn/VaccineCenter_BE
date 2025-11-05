using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccine.Domain.Entities
{
    public class ChatMessage
    {
        public Guid IdChatMessage { get; set; }

        public Guid? IdChatSession { get; set; }

        public string? MsgContent { get; set; }

        public bool? IsFromUser { get; set; }

        public int? Status { get; set; }

        public string? Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public virtual ChatSession? IdChatSessionNavigation { get; set; }
    }
}
