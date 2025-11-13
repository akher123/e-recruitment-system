using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService.SeviceModels
{
    public class BoardResultModel
    {
        public long BoardResultId { get; set; }
        public string ExamCategoryId { get; set; }
        public string ExaminationId { get; set; }
        public string BoardId { get; set; }
        public string SubjectId { get; set; }
        public string Roll { get; set; }
        public string RegNo { get; set; }
        public string ResultId { get; set; }
        public double Gpa { get; set; }
        public string PassingYear { get; set; }
        public System.DateTime ResultPublishDate { get; set; }
        public string ResultText { get; set; }
        public System.DateTime DateOfBirth { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string Name { get; set; }


        public int ExamCategoryId1 { get; set; }
        public int ExaminationId1 { get; set; }
        public int BoardId1 { get; set; }
        public int SubjectId1 { get; set; }
        public int ResultId1 { get; set; }
        public string ResultTexT { get; set; }
  
    }
}
