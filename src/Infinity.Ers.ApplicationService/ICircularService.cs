using Infinity.Ers.ApplicationService.SeviceModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public interface ICircularService
    {
        List<CircularModel> Getcirculars(int circularType, int pageSize, int pageNumber, string qs, out int total);
        Task<CircularModel> GetCircular(long circularId);
        Task<CircularModel> SaveCircular(long circularId, CircularModel model);
        Task<bool> DeleteCircular(long circularId);
        Task<List<SelectModel>> GetCircularSelectModels();
        byte[] GetCircularReport(long circularId);
        object GetCadreCirculars();
        object GetNonCadreCirculars();
        object GetNonCadreApplicationForm(long circularDetailId);
        object GetNonCadreCircularDetail(long circularId);
        Task<List<ApplicationDetailModel>> GetCadrePostListAsync(int cadreTypeId, int circularId);
        List<ExaminationCenterModel> GetCircularExamCenters(long circularId, long crdetailId);
        string GetNewCircularRefId(int cadre);
        List<CircularModel> GetCircularList();
        object GetEligiblePosts(int circularId);
        Task<List<SelectModel>> GetCircularSelectModelByTypes(int circularTypeId);
        Task<List<SelectModel>> GetCircularByCircularType(int circularType);
    }
}
