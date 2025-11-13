using Infinity.Ers.Configuration.Models;
using System.Collections.Generic;
using System.Linq;


namespace Infinity.Ers.Configuration.Data
{
    public static class ReportConfiguration
    {
        private static List<Report> _reports;
        private static List<ReportPropery> _reportPropertyList;
        static ReportConfiguration()
        {
            _reports = SetReportList();
            _reportPropertyList = SetReportPropertyList();
        }
        private static List<Report> SetReportList()
        {
            return new List<Report>()
            {
               new Report(){ReportId=1, ReportTitle="SubjectList", ReportName="Subject List"},
               new Report(){ReportId=2, ReportTitle="PostList",  ReportName="Post List"},
               new Report(){ReportId=3, ReportTitle="UpazilaList",  ReportName="Upazila List"},
               new Report(){ReportId=4, ReportTitle="PostSubjectList", ReportName="Post Subject List"},
               new Report(){ReportId=5, ReportTitle="BoardList", ReportName="Board List"},
               new Report(){ReportId=6, ReportTitle="UniversityList",   ReportName="University List"},
               new Report(){ReportId=7, ReportTitle="DistrictList",  ReportName="District List"},
               new Report(){ReportId=8, ReportTitle="DivissionList",  ReportName="Divission List"},
               new Report(){ReportId=9, ReportTitle="ExamCategoryList",   ReportName="Examination Category List"},
               new Report(){ReportId=10,ReportTitle="ExaminationCenterList" ,  ReportName="Examination Center List"},
               new Report(){ReportId=11,ReportTitle="FreedomFighterList",ReportName="Freedom Fighter List"},
               new Report(){ReportId=12,ReportTitle="GenderList",ReportName="Gender List"},
               new Report(){ReportId=13,ReportTitle="GradeList", ReportName="Grade List"},
               new Report(){ReportId=14,ReportTitle="ResultList",ReportName="Result List"},
               new Report(){ReportId=15,ReportTitle="OrganizationList", ReportName="Organization List"},
               new Report(){ReportId=16,ReportTitle="EducationalInstitutionList",ReportName="Educational Institution List"},
               new Report(){ReportId=17,ReportTitle="ExaminationSubjectList", ReportName="Examination Subject List"},
               new Report(){ReportId=18,ReportTitle="EmploymentTypeList",ReportName="Employment Type List"},
               new Report(){ReportId=20,ReportTitle="BloodGroupList",  ReportName="Blood Group List"},
               new Report(){ReportId=21,ReportTitle="EthnicGroupList" ,ReportName="Ethnic Group List" },
               new Report(){ReportId=22,ReportTitle="ExaminationList", ReportName="Examination List"},
               new Report(){ReportId=23,ReportTitle="ExaminationTypeList", ReportName="Examination Type List"},
               new Report(){ReportId=24,ReportTitle="HandicappedList", ReportName="Handicapped List"},
               new Report(){ReportId=25,ReportTitle="MinistryList", ReportName="Ministry List"},
               new Report(){ReportId=26,ReportTitle="ReligionList", ReportName="Religion List"},
               new Report(){ReportId=27,ReportTitle="EducationBoardData",ReportName="Education Board Data"}
            };
        }
        public static List<Report> GetReportList()
        {
            return _reports;
        }

        public static List<ReportPropery> SetReportPropertyList()
        {
            return new List<ReportPropery>()
            {
               new ReportPropery(){ReportId=1,RiportName="SubjectList.rdlc",DataSet="SubjectDataSet",ProcedureName="spSubjectList"},
               new ReportPropery(){ReportId=2,RiportName="PostList.rdlc",DataSet="PostDataSet",ProcedureName="spPostList"},
               new ReportPropery(){ReportId=3,RiportName="UpazillaList.rdlc",DataSet="UpazillaDataSet",ProcedureName="spUpazilaList"},
               new ReportPropery(){ReportId=4,RiportName="PostSubjectList.rdlc",DataSet="PostSubjectDataSet",ProcedureName="spPostSubjectList"},
               new ReportPropery(){ReportId=5,RiportName="BoardList.rdlc",DataSet="BoardDataSet",ProcedureName="spBoardList"},
               new ReportPropery(){ReportId=6,RiportName="UniversityList.rdlc",DataSet="UniversityDataSet",ProcedureName="spUniversityList"},
               new ReportPropery(){ReportId=7,RiportName="DistrictList.rdlc",DataSet="DistrictDataSet",ProcedureName="spDistrictList"},
               new ReportPropery(){ReportId=8,RiportName="DivissionList.rdlc",DataSet="DivissionDataSet",ProcedureName="spDivissionList"},
               new ReportPropery(){ReportId=9,RiportName="ExamCategoryList.rdlc",DataSet="ExamCategoryDataSet",ProcedureName="spExamCategoryList"},
               new ReportPropery(){ReportId=10,RiportName="ExaminationCenterList.rdlc",DataSet="ExaminationCenterDataSet",ProcedureName="spExaminationCenterList"},
               new ReportPropery(){ReportId=11,RiportName="FreedomFighterList.rdlc",DataSet="FreedomFighterDataSet",ProcedureName="spFreedomFighterList"},
               new ReportPropery(){ReportId=12,RiportName="GenderList.rdlc",DataSet="GenderDataSet",ProcedureName="spGenderList"},
               new ReportPropery(){ReportId=13,RiportName="GradeList.rdlc",DataSet="GraderDataSet",ProcedureName="spGradeList"},
               new ReportPropery(){ReportId=14,RiportName="ResultList.rdlc",DataSet="ResultDataSet",ProcedureName="spGetResultList"},
               new ReportPropery(){ReportId=15,RiportName="OrganizationList.rdlc",DataSet="OrganizationDataSet",ProcedureName="spOrganizationList"},
               new ReportPropery(){ ReportId=16,RiportName="EducationInstitute.rdlc",DataSet="EducationInstituteDataSet",ProcedureName="spGetEducationInstitute"},
               new ReportPropery(){ ReportId=17,RiportName="ExamSubject.rdlc",DataSet="ExamSubjectDataSet",ProcedureName="spGetExaminationSubject"},
               new ReportPropery(){ ReportId=18,RiportName="EmploymentType.rdlc",DataSet="EmploymentTypeDataSet",ProcedureName="spGetEmploymentType"},
               new ReportPropery(){ ReportId=20,RiportName="BloodGroup.rdlc",DataSet="BloodGroupDataSet",ProcedureName="spGetBloodGroup"},
               new ReportPropery(){ ReportId=21,RiportName="EthnicGroup.rdlc",DataSet="EthnicGroupDataSet",ProcedureName="spGetEthnicGroup"},
               new ReportPropery(){ ReportId=22,RiportName="Examination.rdlc",DataSet="ExaminationDataSet",ProcedureName="spGetExamination"},
               new ReportPropery(){ ReportId=23,RiportName="ExamType.rdlc",DataSet="ExamTypeDataSet",ProcedureName="spGetExamType"},
               new ReportPropery(){ ReportId=24,RiportName="Handicapped.rdlc",DataSet="HandicappedDataSet",ProcedureName="spGetHandicapped"},
               new ReportPropery(){ ReportId=25,RiportName="Ministry.rdlc",DataSet="MinistryDataSet",ProcedureName="spGetMinistry"},
               new ReportPropery(){ ReportId=26,RiportName="Religion.rdlc",DataSet="ReligionDataSet",ProcedureName="spGetReligion"},
                new ReportPropery(){ ReportId=27,RiportName="BoardData.rdlc",DataSet="BoardDataDataSet",ProcedureName="spGetEducationBoardData"}
 };
        }

        public static ReportPropery GetReportPropertyByReportId(int reportId)
        {
            return _reportPropertyList.FirstOrDefault(x => x.ReportId == reportId);
        }
        public static Report GetReport(int reportId)
        {
            return _reports.FirstOrDefault(x => x.ReportId == reportId);
        }
    }
}
