using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;

namespace Infinity.Ers.ApplicationService
{
    public interface IBoardResultService
    {
        List<BoardResultModel> GetBoardResults();
        Task<BoardResultModel> GetBoardResult(int boardResultId);
        Task<BoardResultModel> SaveBoardResult(int v, BoardResultModel model);
        BoardResultModel GetSSCBoardResult(string educationBoard, string educationType, string passingYear, string registrationNumber, string rollNumber);
        BoardResultModel CheckApplicantSSCInformation(EducationBoardResult model);
        Task<bool> DeleteBoardResult(int boardResultId);
    }
}
