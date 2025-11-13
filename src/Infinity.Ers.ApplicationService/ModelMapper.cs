using AutoMapper;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.Data.DataModel;
using Infinity.Ers.Payment;

namespace Infinity.Ers.ApplicationService
{
    public partial class ModelMapper
    {
        public static void SetUp()
        {
            Mapper.Initialize(cfg =>
            {
                //*****************Data to API*********************
                cfg.CreateMap<BasicSeatPlan, BasicSeatPlanModel>();
                cfg.CreateMap<NoticeGroup, NoticeGroupModel>();
                cfg.CreateMap<NoticeSubGroup, NoticeSubGroupModel>()
                 .ForMember(d => d.NoticeGroup, opt => opt.MapFrom(s => s.NoticeGroup));
                cfg.CreateMap<NoticeDetail, NoticeDetailModel>()
                 .ForMember(d => d.NoticeSubGroup, opt => opt.MapFrom(s => s.NoticeSubGroup))
                 .ForMember(d => d.NoticeGroup, opt => opt.MapFrom(s => s.NoticeGroup));

                cfg.CreateMap<TempResult, TempResultModel>();
                cfg.CreateMap<Ministry, MinistryModel>();
                cfg.CreateMap<Infinity.Ers.Data.Payment, PaymentResult>();
                cfg.CreateMap<Divission, DivissionModel>();
                cfg.CreateMap<District, DistrictModel>().ForMember(d => d.Divission, opt => opt.MapFrom(s => s.Divission));
                cfg.CreateMap<Upazilla, UpazillaModel>().ForMember(d => d.District, opt => opt.MapFrom(s => s.District));
                cfg.CreateMap<EmploymentType, EmploymentTypeModel>();
                cfg.CreateMap<EthnicGroup, EthnicGroupModel>();
                cfg.CreateMap<ExamCategory, ExamCategoryModel>();
                cfg.CreateMap<Examination, ExaminationModel>()
                .ForMember(d => d.ExamCategory, opt => opt.MapFrom(s => s.ExamCategory));
                cfg.CreateMap<Subject, SubjectModel>();
                cfg.CreateMap<Result, ResultModel>();
                cfg.CreateMap<Designation, DesignationModel>();
                cfg.CreateMap<FreedomFighter, FreedomFighterModel>();
                cfg.CreateMap<Gender, GenderModel>();
                cfg.CreateMap<Grade, GradeModel>();
                cfg.CreateMap<HandicappedModel, Handicapped>();
                cfg.CreateMap<ExamType, ExamTypeModel>();
                cfg.CreateMap<PostGroup, PostGroupModel>();
                cfg.CreateMap<PostSubGroup, PostSubGroupModel>()
               .ForMember(d => d.PostGroup, opt => opt.MapFrom(s => s.PostGroup));
                cfg.CreateMap<Post, PostModel>()
               .ForMember(d => d.PostSubGroup, opt => opt.MapFrom(s => s.PostSubGroup));
                cfg.CreateMap<Department, DepartmentModel>();
                cfg.CreateMap<Circular, CircularModel>()
                .ForMember(d => d.CircularType, opt => opt.MapFrom(s => s.CircularType))
                .ForMember(d => d.Ministry, opt => opt.MapFrom(s => s.Ministry));
                cfg.CreateMap<CircularDetail, CircularDetailModel>()
               .ForMember(d => d.Circular, opt => opt.MapFrom(s => s.Circular));
                cfg.CreateMap<ExaminationCenter, ExaminationCenterModel>();
                cfg.CreateMap<Board, BoardModel>();
                cfg.CreateMap<BloodGroup, BloodGroupModel>();
                cfg.CreateMap<Religion, ReligionModel>();
                cfg.CreateMap<MaritalType, MaritalTypeModel>();
                cfg.CreateMap<Country, CountryModel>();
                cfg.CreateMap<Address, AddressModel>();
                cfg.CreateMap<Applicant, ApplicantModel>()
                .ForMember(d => d.BloodGroup, opt => opt.MapFrom(s => s.BloodGroup))
                .ForMember(d => d.Country, opt => opt.MapFrom(s => s.Country))
                .ForMember(d => d.EthnicGroup, opt => opt.MapFrom(s => s.EthnicGroup))
                .ForMember(d => d.FreedomFighter, opt => opt.MapFrom(s => s.FreedomFighter))
                 .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender))
                     .ForMember(d => d.Handicapped, opt => opt.MapFrom(s => s.Handicapped))
                            .ForMember(d => d.MaritalType, opt => opt.MapFrom(s => s.MaritalType))
                              .ForMember(d => d.Religion, opt => opt.MapFrom(s => s.Religion))
                .ForMember(d => d.Address, opt => opt.MapFrom(s => s.Address))
                .ForMember(d => d.Address1, opt => opt.MapFrom(s => s.Address1));
                cfg.CreateMap<Employment, EmploymentModel>();
                cfg.CreateMap<Organization, OrganizationModel>();
                cfg.CreateMap<Membership, MembershipModel>();
                cfg.CreateMap<Training, TrainingModel>();
                cfg.CreateMap<ExamSubject, ExamSubjectModel>();
                cfg.CreateMap<AppicantFile, ApplicantFileModel>();
                cfg.CreateMap<CadreType, CadreTypeModel>();
                cfg.CreateMap<ApplicationStore, ApplicationStoreModel>();
                cfg.CreateMap<CadrePost, ApplicationDetailModel>();
                cfg.CreateMap<ApplicationDetail, ApplicationDetailModel>();
                cfg.CreateMap<PaymentProvider, PaymentProviderModel>();
                cfg.CreateMap<CircularExamCenter, CircularExamCenterModel>();


                cfg.CreateMap<Employee, EmployeeModel>()
                .ForMember(d => d.Department, opt => opt.MapFrom(s => s.Department))
                .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender))
                 .ForMember(d => d.Religion, opt => opt.MapFrom(s => s.Religion))
                .ForMember(d => d.Designation, opt => opt.MapFrom(s => s.Designation));

                cfg.CreateMap<ExamInstitute, ExamInstituteModel>()
              .ForMember(d => d.Divission, opt => opt.MapFrom(s => s.Divission))
              .ForMember(d => d.District, opt => opt.MapFrom(s => s.District))
               .ForMember(d => d.Upazilla, opt => opt.MapFrom(s => s.Upazilla));
                cfg.CreateMap<SeatPlanDetail, SeatPlanDetailModel>();

                cfg.CreateMap<ApplicantResult, ApplicantResultModel>().
                ForMember(d => d.Circular, opt => opt.MapFrom(s => s.Circular)).
                ForMember(d => d.CircularDetail, opt => opt.MapFrom(s => s.CircularDetail));

                cfg.CreateMap<FaqQuestion, FaqQuestionModel>();
                cfg.CreateMap<FaqAnswer, FaqAnswerModel>();
                cfg.CreateMap<FeedBack, FeedBackModel>();
                cfg.CreateMap<BoardResult, BoardResultModel>();
                cfg.CreateMap<ServiceFee, ServiceFeeModel>();
                cfg.CreateMap<RegistrationFee, RegistrationFeeModel>();
                //****************API to Data*********************
                cfg.CreateMap<BasicSeatPlanModel, BasicSeatPlan>();

                cfg.CreateMap<NoticeSubGroupModel, NoticeSubGroup>()
                 .ForMember(d => d.NoticeGroup, opt => opt.MapFrom(s => s.NoticeGroup));
                cfg.CreateMap<NoticeDetailModel, NoticeDetail>()
                 .ForMember(d => d.NoticeSubGroup, opt => opt.MapFrom(s => s.NoticeSubGroup))
                 .ForMember(d => d.NoticeGroup, opt => opt.MapFrom(s => s.NoticeGroup));

                cfg.CreateMap<Ministry, MinistryModel>();
                cfg.CreateMap<PaymentResult, Infinity.Ers.Data.Payment>();
                cfg.CreateMap<DivissionModel, Divission>();
                cfg.CreateMap<DistrictModel, District>().ForMember(d => d.Divission, opt => opt.MapFrom(s => s.Divission));
                cfg.CreateMap<UpazillaModel, Upazilla>().ForMember(d => d.District, opt => opt.MapFrom(s => s.District));
                cfg.CreateMap<EmploymentTypeModel, EmploymentType>();
                cfg.CreateMap<ExamCategoryModel, ExamCategory>();
                cfg.CreateMap<ExaminationModel, Examination>();
                cfg.CreateMap<SubjectModel, Subject>();
                cfg.CreateMap<ResultModel, Result>();

                cfg.CreateMap<FreedomFighterModel, FreedomFighter>();
                cfg.CreateMap<GenderModel, Gender>();
                cfg.CreateMap<GradeModel, Grade>();
                cfg.CreateMap<HandicappedModel, Handicapped>();
                cfg.CreateMap<EthnicGroupModel, EthnicGroup>();
                cfg.CreateMap<ExamTypeModel, ExamType>();
                cfg.CreateMap<PostGroupModel, PostGroup>();
                cfg.CreateMap<PostSubGroupModel, PostSubGroup>()
                .ForMember(d => d.PostGroup, opt => opt.MapFrom(s => s.PostGroup));
                cfg.CreateMap<PostModel, Post>()
                .ForMember(d => d.PostSubGroup, opt => opt.MapFrom(s => s.PostSubGroup));
                cfg.CreateMap<DesignationModel, Designation>();
                cfg.CreateMap<DepartmentModel, Department>();
                cfg.CreateMap<CircularModel, Circular>()
                .ForMember(d => d.CircularType, opt => opt.MapFrom(s => s.CircularType))
                .ForMember(d => d.Ministry, opt => opt.MapFrom(s => s.Ministry));
                cfg.CreateMap<CircularDetailModel, CircularDetail>()
               .ForMember(d => d.Circular, opt => opt.MapFrom(s => s.Circular));
                cfg.CreateMap<ExaminationCenterModel, ExaminationCenter>();
                cfg.CreateMap<CircularExamCenterModel, CircularExamCenter>();
                cfg.CreateMap<BoardModel, Board>();
                cfg.CreateMap<BloodGroupModel, BloodGroup>();
                cfg.CreateMap<ReligionModel, Religion>();
                cfg.CreateMap<MaritalTypeModel, MaritalType>();
                cfg.CreateMap<AddressModel, Address>();
                cfg.CreateMap<ApplicantModel, Applicant>()
                 .ForMember(d => d.BloodGroup, opt => opt.MapFrom(s => s.BloodGroup))
                .ForMember(d => d.Country, opt => opt.MapFrom(s => s.Country))
                .ForMember(d => d.EthnicGroup, opt => opt.MapFrom(s => s.EthnicGroup))
                .ForMember(d => d.FreedomFighter, opt => opt.MapFrom(s => s.FreedomFighter))
                 .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender))
                 .ForMember(d => d.Handicapped, opt => opt.MapFrom(s => s.Handicapped))
                            .ForMember(d => d.MaritalType, opt => opt.MapFrom(s => s.MaritalType))
                              .ForMember(d => d.Religion, opt => opt.MapFrom(s => s.Religion))
                .ForMember(d => d.Address, opt => opt.MapFrom(s => s.Address))
                .ForMember(d => d.Address1, opt => opt.MapFrom(s => s.Address1));
                cfg.CreateMap<EmploymentModel, Employment>();
                cfg.CreateMap<CountryModel, Country>();
                cfg.CreateMap<OrganizationModel, Organization>();
                cfg.CreateMap<MembershipModel, Membership>();
                cfg.CreateMap<TrainingModel, Training>();
                cfg.CreateMap<ExamSubjectModel, ExamSubject>();
                cfg.CreateMap<ApplicantFileModel, AppicantFile>();
                cfg.CreateMap<CadreTypeModel, CadreType>();
                cfg.CreateMap<ApplicationStoreModel, ApplicationStore>();
                cfg.CreateMap<ApplicationDetailModel, ApplicationDetail>();
                cfg.CreateMap<PaymentProviderModel, PaymentProvider>();

                cfg.CreateMap<EmployeeModel, Employee>()

              .ForMember(d => d.Department, opt => opt.MapFrom(s => s.Department))
              .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender))
               .ForMember(d => d.Religion, opt => opt.MapFrom(s => s.Religion))
              .ForMember(d => d.Designation, opt => opt.MapFrom(s => s.Designation));

                cfg.CreateMap<ExamInstituteModel, ExamInstitute>()
               .ForMember(d => d.Divission, opt => opt.MapFrom(s => s.Divission))
               .ForMember(d => d.District, opt => opt.MapFrom(s => s.District))
                .ForMember(d => d.Upazilla, opt => opt.MapFrom(s => s.Upazilla));

                cfg.CreateMap<SeatPlanDetailModel, SeatPlanDetail>();


                cfg.CreateMap<ApplicantResultModel, ApplicantResult>().
                ForMember(d => d.Circular, opt => opt.MapFrom(s => s.Circular)).
                ForMember(d => d.CircularDetail, opt => opt.MapFrom(s => s.CircularDetail));

                cfg.CreateMap<FaqQuestionModel, FaqQuestion>();
                cfg.CreateMap<FaqAnswerModel, FaqAnswer>();
                cfg.CreateMap<FeedBackModel, FeedBack>();
                cfg.CreateMap<BoardResultModel, BoardResult>();
                cfg.CreateMap<ServiceFeeModel, ServiceFee>();
                cfg.CreateMap<RegistrationFeeModel, RegistrationFee>();
            });
        }
    }
}
