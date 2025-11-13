using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
   public class PostSubjectModel
    {
        public int PostSubjectId { get; set; }
        [Required(ErrorMessage ="Please select a Post")]
        public int PostId { get; set; }
        [Required(ErrorMessage = "Subject is required")]
        public int SubjectId { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual SubjectModel Subject { get; set; }
        public virtual PostModel Post { get; set; }
    }
}
