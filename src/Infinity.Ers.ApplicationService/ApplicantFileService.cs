using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Configuration;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{

    public class ApplicantFileService: IApplicantFileService
    {

        private readonly ErsBaseRepository<AppicantFile> appcatnFileRepository;
        private readonly ErsBaseRepository<Applicant> applicantRepository;
        public ApplicantFileService(ErsBaseRepository<AppicantFile> appcatnFileRepository, ErsBaseRepository<Applicant> applicantRepository)
        {
            this.appcatnFileRepository = appcatnFileRepository;
            this.applicantRepository = applicantRepository;
        }
        public async Task<ApplicantFileModel> SaveAppicantFile(ApplicantFileModel model)
        {
            if (!IsApplicantExist())
            {
                throw new InfinityNotFoundException("Please add your Personal information first");
            }
            if (model == null)
            {
                throw new InfinityArgumentMissingException("AppicantFile data missing!");
            }
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            AppicantFile appicantFile = ObjectConverter<ApplicantFileModel, AppicantFile>.Convert(model);
                appicantFile = await appcatnFileRepository.FindOneAsync(x => x.ApplicantId == userId&&x.FileType== model.FileType) ??new AppicantFile();
                appicantFile.FileData = model.FileData;
                appicantFile.FileName = model.FileName;
                appicantFile.FileExtension = model.FileExtension;
                appicantFile.FileType = model.FileType;
                appicantFile.ContentType = model.ContentType;
              if (appicantFile.ApplicantFileId == 0) { 
                appicantFile.ApplicantId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
                appicantFile.CreatedDate = DateTime.Now;
                appicantFile.IsActive = true;
            }
            else
            {
                appicantFile.ModifiedDate = DateTime.Now;
            }

            await appcatnFileRepository.SaveAsync(appicantFile);
            model.ApplicantFileId = appicantFile.ApplicantFileId;
            return model;
        }

        public async Task<ApplicantFileModel> GetApplicantFile(int fileType)
        {
           
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();
            AppicantFile appicantFile = await appcatnFileRepository.FindOneAsync(x => x.FileType == fileType&&x.ApplicantId==userId);
            if (appicantFile == null)
            {
                return new ApplicantFileModel() { CreatedDate = DateTime.Now };
            }
            ApplicantFileModel model = ObjectConverter<AppicantFile, ApplicantFileModel>.Convert(appicantFile);
            return model;
        }
        private bool IsApplicantExist()
        {
            if (string.IsNullOrEmpty(ConfigurationResolver.Get().LoggedInUser.UserId) && !ConfigurationResolver.Get().LoggedInUser.UserRoles.Any(x => x == Roles.User))
            {
                throw new InfinityNotFoundException("Invalid Login Applicant User");
            }
            else
            {
                Guid userId = ConfigurationResolver.Get().LoggedInUser.UserId.ToGuid();

                return applicantRepository.Exists(x => x.ApplicantId == userId);
            }
        }
    }
}
