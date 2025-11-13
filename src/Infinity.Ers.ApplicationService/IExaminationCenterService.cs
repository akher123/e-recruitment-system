using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IExaminationCenterService
    {
        List<ExaminationCenterModel> GetExaminationCenters(int pageSize, int pageNumber,string searchText, out int total);
        Task<ExaminationCenterModel> GetExaminationCenter(int examinationCenterId);
        Task<ExaminationCenterModel> SaveExaminationCenter(int examinationCenterId, ExaminationCenterModel model);
        Task<bool> DeleteExaminationCenter(int examinationCenterId);
        Task<List<SelectModel>> GetExaminationCentersSelectModel();
    }
}
