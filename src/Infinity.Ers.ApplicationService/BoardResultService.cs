using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{

    public class BoardResultService : IBoardResultService
    {
        public IErsBaseRepository<BoardResult> boardResultRepository;
        public IErsBaseRepository<Board> boardRepository;
        public IErsBaseRepository<Subject> subjectRepository;
        public IErsBaseRepository<ExamCategory> examCateRepository;
        public IErsBaseRepository<Examination> examminationRepository;
        public IErsBaseRepository<Result> resultRepository;
        public BoardResultService(IErsBaseRepository<Result> resultRepository, IErsBaseRepository<BoardResult> boardResultRepository, IErsBaseRepository<Board> boardRepository, IErsBaseRepository<Subject> subjectRepository,
            IErsBaseRepository<ExamCategory> examCateRepository,
            IErsBaseRepository<Examination> examminationRepository)
        {
            this.boardResultRepository = boardResultRepository;
            this.boardRepository = boardRepository;
            this.subjectRepository = subjectRepository;
            this.examCateRepository = examCateRepository;
            this.examminationRepository = examminationRepository;
            this.resultRepository = resultRepository;
        }

        public async Task<BoardResultModel> GetBoardResult(int boardResultId)
        {
            if (boardResultId <= 0)
            {
                return new BoardResultModel()
                {
                    DateOfBirth = DateTime.Now,
                    ResultPublishDate = DateTime.Now
                };
            }
            BoardResult boardResult = await boardResultRepository.FindOneAsync(x => x.BoardResultId == boardResultId);
            if (boardResult == null)
            {
                throw new InfinityNotFoundException("Board Result not Found!");
            }
            BoardResultModel model = ObjectConverter<BoardResult, BoardResultModel>.Convert(boardResult);
            return model;
        }

        public List<BoardResultModel> GetBoardResults()
        {
            List<BoardResult> boardResults = boardResultRepository.FilterWithInclude(x => x.BoardResultId > 0).ToList();
            List<BoardResultModel> models = ObjectConverter<BoardResult, BoardResultModel>.ConvertList(boardResults).ToList();
            return models;
        }



        public async Task<BoardResultModel> SaveBoardResult(int boardResultId, BoardResultModel model)
        {

           
            bool isExist = await boardResultRepository.ExistsAsync(x =>( x.BoardId == model.BoardId && x.SubjectId == model.SubjectId && x.ExaminationId==model.ExaminationId  && x.PassingYear==model.PassingYear && (x.Roll==model.Roll || x.RegNo==model.RegNo)) && x.BoardResultId != model.BoardResultId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Board data already exist !");
            }
            BoardResult boardResult = ObjectConverter<BoardResultModel, BoardResult>.Convert(model);
            if (boardResultId > 0)
            {
                boardResult = await boardResultRepository.FindOneAsync(x => x.BoardResultId == boardResultId);
                if (boardResult == null)
                {
                    throw new InfinityNotFoundException("Board data not found!");
                }
            }

            boardResult.ExamCategoryId = "1";
            boardResult.ExaminationId = model.ExaminationId;
            boardResult.BoardId = model.BoardId;
            boardResult.SubjectId = model.SubjectId;
            boardResult.Roll = model.Roll;
            boardResult.RegNo = model.RegNo;
            boardResult.ResultId = model.ResultId;
            boardResult.Gpa = model.Gpa;
            boardResult.PassingYear = model.PassingYear;
            boardResult.ResultPublishDate = model.ResultPublishDate;
            boardResult.ResultText = model.ResultText;
            boardResult.DateOfBirth = model.DateOfBirth;
            boardResult.Name = model.Name;
            boardResult.FatherName = model.FatherName;
            boardResult.MotherName = model.MotherName;
            await boardResultRepository.SaveAsync(boardResult);
            model.BoardResultId = boardResult.BoardResultId;
            return model;
        }

        public BoardResultModel GetSSCBoardResult(string educationBoard, string examinationId, string passingYear, string registrationNumber, string rollNumber)
        {
            BoardResult boardResult = boardResultRepository.FindOne(x => x.ExamCategoryId == "1" && x.ExaminationId == examinationId && x.BoardId == educationBoard && x.PassingYear == passingYear && x.RegNo == registrationNumber && x.Roll == rollNumber);
            BoardResultModel model = ObjectConverter<BoardResult, BoardResultModel>.Convert(boardResult);
            if (boardResult != null && model != null)
            {
                ExamCategory examCategory = examCateRepository.FindOne(x => x.IsActive && x.ExamCategoryCode == boardResult.ExamCategoryId);
                if (examCategory != null)
                {
                    model.ExamCategoryId1 = examCategory.ExamCategoryId;
                }
                Subject subject = subjectRepository.FindOne(x => x.IsActive && x.SubjectCode == boardResult.SubjectId);
                if (subject != null)
                {
                    model.SubjectId1 = subject.SubjectId;
                }
                Board board = boardRepository.FindOne(x => x.IsActive && x.BoardCode == boardResult.BoardId);
                if (board != null)
                {
                    model.BoardId1 = board.BoardId;
                }
                Examination examination = examminationRepository.FindOne(x => x.IsActive && x.IsActive && x.ExaminationCode == boardResult.ExamCategoryId);
                if (board != null)
                {
                    model.ExaminationId1 = examination.ExaminationId;
                }
                Result result = resultRepository.FindOne(x => x.IsActive && x.IsActive && x.ResultCode == boardResult.ResultId);
                if (result != null)
                {
                    model.ResultId1 = result.ResultId;
                    model.ResultText = boardResult.Gpa.ToString();
                }
                if (result != null && (result.ResultCode != "5"))
                {
                    model.ResultText = result.Name;
                    model.Gpa = (result.MinGPA + result.MaxGPA) / 2;
                }

            }

            return model;

        }

        public BoardResultModel CheckApplicantSSCInformation(EducationBoardResult model)
        {
            DateTime dateOfBirth = Convert.ToDateTime(model.DateOfBirth).Date;
            var result = boardResultRepository.FindOne(x => x.ExamCategoryId == "1" && x.ExaminationId == model.EducationType && x.BoardId == model.EducationBoard && x.PassingYear == model.PassingYear && x.RegNo == model.RegistrationNumber && x.Roll == model.RollNumber);
            BoardResultModel boardResult = ObjectConverter<BoardResult, BoardResultModel>.Convert(result);
            if(boardResult != null)
            {
                if (boardResult.DateOfBirth.Date == dateOfBirth)
                {
                    return boardResult;
                }
            }
            
            return null;
        }

        public async Task<bool> DeleteBoardResult(int boardResultId)
        {
            if (boardResultId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            BoardResult boardResult = await boardResultRepository.FindOneAsync(x => x.BoardResultId == boardResultId);
            if (boardResult == null)
            {
                throw new InfinityNotFoundException("Board Result not found!");
            }
            else
            {
                return await boardResultRepository.DeleteAsync(boardResult);
            }
        }
    }
}
