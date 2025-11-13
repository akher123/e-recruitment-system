using Infinity.Ers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.ExceptionHelper;
using LazyCache;

namespace Infinity.Ers.ApplicationService
{
    public class BoardService : IBoardService
    {
        private readonly ErsBaseRepository<Board> _boardRepository;
        private readonly ErsBaseRepository<ExamCategory> _examCategoryRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService _actionLogService;
        public BoardService(IActionLogService actionLogService,ErsBaseRepository<Board> boardRepository, ErsBaseRepository<ExamCategory> examCategoryRepository)
        {
            _actionLogService = actionLogService;
            _boardRepository = boardRepository;
            _examCategoryRepository = examCategoryRepository;
            appCache = new CachingService();
        }

        public List<BoardModel> GetBoards(int ps, int pn, string qs, out int total)
        {
            IQueryable<Board> boards = _boardRepository.FilterWithInclude(x => x.IsActive && ((x.Name.Contains(qs) || String.IsNullOrEmpty(qs)) || (x.BoardCode.Contains(qs) || String.IsNullOrEmpty(qs)))).AsQueryable();
            total = boards.Count();
            boards = boards.OrderBy(x => x.BoardType).Skip((pn - 1) * ps).Take(ps);
            List<BoardModel> models = ObjectConverter<Board, BoardModel>.ConvertList(boards.ToList()).ToList();
            return models;
        }
        public async Task<BoardModel> GetBoard(int boardId)
        {
            if (boardId <= 0)
            {
                return new BoardModel();
            }
            Board Board = await _boardRepository.FindOneAsync(x => x.BoardId == boardId);
            if (Board == null)
            {
                throw new InfinityNotFoundException("Board not Found!");
            }
            BoardModel model = ObjectConverter<Board, BoardModel>.Convert(Board);
            return model;
        }
        public async Task<BoardModel> SaveBoard(int boardId, BoardModel model)
        {
            Board oldData = await _boardRepository.FindOneAsync(x => x.BoardId == boardId);
            if (oldData != null)
            {
                if ((oldData.BoardCode == model.BoardCode || oldData.Name == model.Name) && oldData.BoardId != model.BoardId)
                {
                    throw new InfinityInvalidDataException("Upazila data already exist !");
                }
            }

            Board board = ObjectConverter<BoardModel, Board>.Convert(model);
            if (boardId > 0)
            {
                board = await _boardRepository.FindOneAsync(x => x.BoardId == boardId);
                if (board == null)
                {
                    throw new InfinityNotFoundException("Board not found!");
                }
                board.ModifiedBy = model.ModifiedBy;
                board.ModifiedDate = DateTime.Now;
            }
            else
            {
                board.CreatedBy = model.CreatedBy;
                board.CreatedDate = DateTime.Now;
            }
            board.BoardType = model.BoardType;
            board.BoardCode = model.BoardCode;
            board.Name = model.Name;
            board.Description = model.Description;
            board.IsActive = true;
            appCache.Remove(DataCashe.Board_Get_Board_Select_Model);
            await _boardRepository.SaveAsync(board);
            model.BoardId = board.BoardId;
            _actionLogService.SaveActionLog(board);
            return model;

        }

        public async Task<bool> DeleteBoard(int boardId)
        {
            if (boardId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Board board = await _boardRepository.FindOneAsync(x => x.BoardId == boardId);
            if (board == null)
            {
                throw new InfinityNotFoundException("Board not found");
            }
            else
            {
                appCache.Remove(DataCashe.Board_Get_Board_Select_Model);
                return await _boardRepository.DeleteAsync(board);
            }
        }

        public async Task<List<SelectModel>> BoardsSelectModel(int examcategoryId)
        {
            if (examcategoryId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }

            ExamCategory examCategory = await _examCategoryRepository.FindOneAsync(x => x.ExamCategoryId == examcategoryId);

            if (examCategory == null)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }


            IQueryable<Board> queryable = _boardRepository.Where(x => x.IsActive && x.BoardType == examCategory.BoardType).OrderBy(x => x.Name);
            List<Board> boards = await queryable.ToListAsync();
            List<SelectModel> boardModels = boards.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.BoardCode),
                Value = x.BoardId
            }).ToList();
            return boardModels;

        }
    }
}
