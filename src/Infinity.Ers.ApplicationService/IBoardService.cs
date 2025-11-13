using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IBoardService
    {
        List<BoardModel> GetBoards(int pageSize, int pageNumber,string queryText, out int total);
        Task<BoardModel> SaveBoard(int boardId, BoardModel model);
        Task<BoardModel> GetBoard(int boardId);
        Task<bool> DeleteBoard(int boardId);
        Task<List<SelectModel>> BoardsSelectModel(int examcategoryId);
    }
}
