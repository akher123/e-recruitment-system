using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class PostGroupModel
    {
        public int PostGroupId { get; set; }
        [Required(ErrorMessage = "Post group code is required.")]
        [StringLength(6, ErrorMessage = "Minimum 1 character and maximum 6 characters.", MinimumLength = 1)]
        public string PgCode { get; set; }
        [Required(ErrorMessage = "Post group name is required.")]
        [StringLength(250, ErrorMessage = "Minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string PgName { get; set; }
        [Required(ErrorMessage = "Post group name bangla is required.")]
        [StringLength(250, ErrorMessage = "Minimum 4 characters and maximum 250 characters.", MinimumLength = 4)]
        public string PgNameBangla { get; set; }
        [Required(ErrorMessage = "Cadre type is required.")]
        public int CadreTypeId { get; set; }
  //      [Required(ErrorMessage = "Some description is required.")]
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual CadreTypeModel CadreType { get; set; }

    }
}
