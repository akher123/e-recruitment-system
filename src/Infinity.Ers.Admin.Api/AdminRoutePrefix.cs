using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Admin.Api
{
    /// <summary>
    /// AdminRoutePrefix is a static class that contains all route information for admin
    /// </summary>
    public static class AdminRoutePrefix
    {
        private const string AdminRoutePrefixBase = ApiRoutePrefix.RoutePrefixBase + "admin/";
        /// <summary>
        /// Circulars is a route for navigating circular
        /// </summary>
        public const string Circulars = AdminRoutePrefixBase + "circulars";
        /// <summary>
        /// Circulars is a route for navigating non-cadre circulars
        /// </summary>
        public const string NonCirculars = AdminRoutePrefixBase + "non-cadre-circulars";
        /// <summary>
        /// CircularDetails is a route for navigating CircularDetail
        /// </summary>
        public const string CircularDetails = AdminRoutePrefixBase + "circular-details";
        /// <summary>
        /// Circulars is a route for navigating PostGroup
        /// </summary>
        public const string PostGroups = AdminRoutePrefixBase + "post-groups";
        /// <summary>
        /// PostSubGroups is a route for navigating PostSubGroup
        /// </summary>
        public const string PostSubGroups = AdminRoutePrefixBase + "post-sub-groups";
        /// <summary>
        /// Posts is a route for navigating Post
        /// </summary>
        public const string Posts = AdminRoutePrefixBase + "posts";
        /// <summary>
        /// Circulars is a route for navigating ExamType
        /// </summary>
        public const string ExamTypes = AdminRoutePrefixBase + "exam-types";
        /// <summary>
        /// ExaminationCenters is a route for navigating ExaminationCenter
        /// </summary>
        public const string ExaminationCenters = AdminRoutePrefixBase + "examination-centers";
        /// <summary>
        /// Departments is a route for navigating Department
        /// </summary>
        public const string Departments = AdminRoutePrefixBase + "departments";
        /// <summary>
        /// Boards is a route for navigating Board
        /// </summary>
        public const string Boards = AdminRoutePrefixBase + "boards";
        /// <summary>
        /// Divissions is a route for navigating Divissions
        /// </summary>
        public const string Divissions = AdminRoutePrefixBase + "divissions";

        /// <summary>
        /// Districts is a route for navigating District
        /// </summary>
        public const string Districts = AdminRoutePrefixBase + "districts";

        /// <summary>
        /// Upazilla is a route for navigating Upazilla
        /// </summary>
        public const string Upazilla = AdminRoutePrefixBase + "upazillas";

        /// <summary>
        /// EmploymentTypes is a route for navigating EmploymentType
        /// </summary>
        public const string EmploymentTypes = AdminRoutePrefixBase + "employment-types";

        /// <summary>
        /// EthnicGroups is a route for navigating EthnicGroup
        /// </summary>
        public const string EthnicGroups = AdminRoutePrefixBase + "ethnic-groups";


        /// <summary>
        /// ExamCategories is a route for navigating ExamCategory
        /// </summary>
        public const string ExamCategories = AdminRoutePrefixBase + "exam-categories";

        /// <summary>
        /// Examinations is a route for navigating Examination
        /// </summary>
        public const string Examinations = AdminRoutePrefixBase + "examinations";

        /// <summary>
        /// ExaminationPhase is a route for navigating ExaminationPhase
        /// </summary>
        public const string ExaminationPhase = AdminRoutePrefixBase + "examination-phase";

        /// <summary>
        /// FreedomFighters is a route for navigating FreedomFighter
        /// </summary>
        public const string FreedomFighters = AdminRoutePrefixBase + "freedom-fighters";

        /// <summary>
        /// Genders is a route for navigating Gender
        /// </summary>
        public const string Genders = AdminRoutePrefixBase + "genders";

        /// <summary>
        /// Grades is a route for navigating Grade
        /// </summary>
        public const string Grades = AdminRoutePrefixBase + "grades";

        /// <summary>
        /// Groups is a route for navigating Group
        /// </summary>
        public const string Groups = AdminRoutePrefixBase + "groups";

        /// <summary>
        /// ResultTypes is a route for navigating ResultType
        /// </summary>
        public const string ResultTypes = AdminRoutePrefixBase + "result-types";

        /// <summary>
        /// Results is a route for navigating Result
        /// </summary>
        public const string Results = AdminRoutePrefixBase + "results";

        /// <summary>
        /// Subjects is a route for navigating Subject
        /// </summary>
        public const string Subjects = AdminRoutePrefixBase + "subjects";

        /// <summary>
        /// Handicappeds is a route for navigating Handicapped
        /// </summary>
        public const string Handicappeds = AdminRoutePrefixBase + "handicappeds";

        /// <summary>
        /// PostSubjects is a route for navigating PostSubject
        /// </summary>
        public const string PostSubjects = AdminRoutePrefixBase + "post-subjects";

        /// <summary>
        /// BloodGroups is a route for navigating BloodGroups
        /// </summary>
        public const string BloodGroups = AdminRoutePrefixBase + "blood-groups";

        /// <summary>
        /// Religions is a route for navigating Religion
        /// </summary>
        public const string Religions = AdminRoutePrefixBase + "religions";

        /// <summary>
        /// Countrys is a route for navigating Country
        /// </summary>
        public const string Countrys = AdminRoutePrefixBase + "countrys";

        /// <summary>
        /// MaritalTypes is a route for navigating MaritalType
        /// </summary>
        public const string MaritalTypes = AdminRoutePrefixBase + "marital-types";

        /// <summary>
        /// Organizations is a route for navigating Organization
        /// </summary>
        public const string Organizations = AdminRoutePrefixBase + "organizations";

        /// <summary>
        /// ExamSubjects is a route for navigating ExamSubject
        /// </summary>
        public const string ExamSubjects = AdminRoutePrefixBase + "exam-subjects";


        /// <summary>
        /// CadreTypes is a route for navigating CadreType
        /// </summary>
        public const string CadreTypes = AdminRoutePrefixBase + "cadre-types";

        /// <summary>
        /// Reports is a route for navigating Report
        /// </summary>
        public const string Reports = AdminRoutePrefixBase + "reports";

        /// <summary>
        /// DashBoards is a route for navigating Admin DashBoard
        /// </summary>
        public const string DashBoards = AdminRoutePrefixBase + "dashboards";

        /// <summary>
        /// DbfExtractions is a route for navigating DbfExtraction
        /// </summary>
        public const string DbfExtractions = AdminRoutePrefixBase + "dbf-extractions";

        /// <summary>
        /// Designations is a route for navigating Designation
        /// </summary>
        public const string Designations = AdminRoutePrefixBase + "designations";
        /// <summary>
        /// UploadFile is a route for navigating UploadFile
        /// </summary>
        public const string UploadFile = AdminRoutePrefixBase + "upload-files";
        /// <summary>
        /// Employees is a route for navigating Employee
        /// </summary>
        public const string Employees = AdminRoutePrefixBase + "employees";

        /// <summary>
        /// ApprovalDetails is a route for navigating ApprovalDetail process
        /// </summary>
        public const string ApprovalDetails = AdminRoutePrefixBase + "approval-details";

        /// <summary>
        /// ExamInstitutes is a route for navigating ExamInstitutes
        /// </summary>
        public const string ExamInstitutes = AdminRoutePrefixBase + "exam-institutes";

        /// <summary>
        /// Ministries is a route for navigating Ministry
        /// </summary>
        public const string Ministries = AdminRoutePrefixBase + "ministries";
        /// <summary>
        /// ApplicantResults is a route for navigating ApplicantResult
        /// </summary>
        public const string ApplicantResults = AdminRoutePrefixBase + "applicant-results";
        /// <summary>
        /// FaqQuestions is a route for navigating FaqQuestion
        /// </summary>
        public const string FaqQuestions = AdminRoutePrefixBase + "faq-questions";

        /// <summary>
        /// FaqAnswers is a route for navigating FaqAnswer
        /// </summary>
        public const string FaqAnswers = AdminRoutePrefixBase + "faq-answers";

        /// <summary>
        /// NoticeGroups is a route for navigating NoticeGroup
        /// </summary>
        public const string NoticeGroups = AdminRoutePrefixBase + "notice-groups";


        /// <summary>
        /// NoticeSubGroups is a route for navigating NoticeSubGroup
        /// </summary>
        public const string NoticeSubGroups = AdminRoutePrefixBase + "notice-sub-groups";

        /// <summary>
        /// NoticeDetails is a route for navigating NoticeDetail
        /// </summary>
        public const string NoticeDetails = AdminRoutePrefixBase + "notice-details";

        /// <summary>
        /// BoardResult is a route for navigating BoardResult
        /// </summary>
        public const string BoardResult = AdminRoutePrefixBase + "board-results";

        /// <summary>
        /// FeedBacks is a route for navigating FeedBacks
        /// </summary>
        public const string FeedBacks = AdminRoutePrefixBase + "user-feed-backs";

        /// <summary>
        /// BasicSeatPlans is a route for navigating BasicSeatPlan
        /// </summary>
        public const string BasicSeatPlans = AdminRoutePrefixBase + "basic-seat-plans";


        /// <summary>
        /// SeatPlanDetails is a route for navigating SeatPlanDetail
        /// </summary>
        public const string SeatPlanDetails = AdminRoutePrefixBase + "seat-plan-details";

        /// <summary>
        /// ServiceFees is a route for navigating ServiceFee
        /// </summary>
        public const string ServiceFees = AdminRoutePrefixBase + "service-fees";
    }
}
