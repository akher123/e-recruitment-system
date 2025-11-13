using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface ICircularExamCenterService
    {
        bool Save(int circularId, long circularDetailId,List<CircularExamCenterModel> excList);
        Task<List<SelectModel>> GetExaminationCentersSelectModelByCircularDetailId(int circularDetailId);
        Task<List<SelectModel>> GetExaminationCentersSelectModelByCircularId(int circularId);
    }
}
