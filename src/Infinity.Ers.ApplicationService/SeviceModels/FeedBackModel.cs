using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class FeedBackModel
    {
        public long FeedbackId { get; set; }
        public string MsgFromId { get; set; }
        public string MsgFromName { get; set; }
        public string ContactNumber { get; set; }
        public string MsgToId { get; set; }
        public string MsgToName { get; set; }
        [Required(ErrorMessage ="Feedback message is requried.")]
        [StringLength(350, ErrorMessage = "Feedback message contains maximum 350 characters.")]
        public string Message { get; set; }
        public System.DateTime Date { get; set; }
    }
}
