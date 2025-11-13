using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class PscCircularTypeModel
    {
        public int CircularTypeId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Descripton { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public bool IsActive { get; set; }

    }
}
