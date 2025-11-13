using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class ApplicationStoreModel
    {
        public long ApplicationId { get; set; }
        public System.Guid ApplicantId { get; set; }
        public long CircularId { get; set; }
        public int CadreTypeId { get; set; }
        public int ExamCenterId { get; set; }
        public string RegistrationNo { get; set; }
        public Nullable<int> PaymentProviderId { get; set; }
        public Nullable<double> PaidAmount { get; set; }
        public string TrxID { get; set; }
        public string TrxMobileNo { get; set; }
        public System.DateTime AppliedDate { get; set; }
        public Nullable<System.DateTime> PaidDate { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string ClientIP { get; set; }
        public double Fees { get; set; }
        public bool IsPaid { get; set; }
        public bool IsEnglishVersion { get; set; }
        public int CircularDetailId { get; set; }
        public string AdminCardKey { get; set; }
        public  ApplicantModel Applicant { get; set; }
        public ICollection<ApplicationDetailModel> ApplicationDetails { get; set; }
    }
}
