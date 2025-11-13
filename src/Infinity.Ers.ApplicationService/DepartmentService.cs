using Infinity.Ers.ApplicationService.SeviceModels;
using Infinity.Ers.Data;
using Infinity.Ers.ExceptionHelper;
using LazyCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infinity.Ers.ApplicationService
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ErsBaseRepository<Department> departmentRepository;
        private readonly IAppCache appCache;
        private readonly IActionLogService actionLogService;
        public DepartmentService(IActionLogService actionLogService,ErsBaseRepository<Department> departmentRepository)
        {
            this.departmentRepository = departmentRepository;
            this.actionLogService = actionLogService;
            appCache = new CachingService();
        }

        public List<DepartmentModel> GetDepartments(int pageSize, int pageNumber,string searchText, out int total)
        {
            IQueryable<Department> departments = departmentRepository
                .FilterWithInclude(x => x.IsActive
                && ((x.Name.Contains(searchText)
                || String.IsNullOrEmpty(searchText))
                || (x.DepartmentCode.Contains(searchText)
                || String.IsNullOrEmpty(searchText))));
            total = departments.Count();
            departments = departments.OrderBy(x => x.DepartmentCode).Skip((pageNumber - 1) * pageSize).Take(pageSize);
            List<DepartmentModel> models = ObjectConverter<Department, DepartmentModel>.ConvertList(departments.ToList()).ToList();
            return models;
        }

        public async Task<DepartmentModel> GetDepartment(int id)
        {
            if (id <= 0)
            {
                return new DepartmentModel();
            }
            Department department = await departmentRepository.FindOneAsync(x => x.DepartmentId == id);
            if (department == null)
            {
                throw new InfinityNotFoundException("Department not found");
            }
            DepartmentModel model = ObjectConverter<Department, DepartmentModel>.Convert(department);
            return model;
        }

        public async Task<DepartmentModel> SaveDepartment(int id, DepartmentModel model)
        {
            bool isExist = await departmentRepository.ExistsAsync(x => (x.DepartmentCode == model.DepartmentCode || x.Name == model.Name) && x.DepartmentId != model.DepartmentId);
            if (isExist)
            {
                throw new InfinityInvalidDataException("Department data already exist !");
            }

            if (model == null)
            {
                throw new InfinityArgumentMissingException("Department data missing");
            }
            Department department = ObjectConverter<DepartmentModel, Department>.Convert(model);
            if (id > 0)
            {
                department = await departmentRepository.FindOneAsync(x => x.DepartmentId == id);
                if (department == null)
                {
                    throw new InfinityNotFoundException("Department not found !");
                }
                department.ModifiedDate = DateTime.Now;
                department.ModifiedBy = model.ModifiedBy;
            }
            else
            {
                department.CreatedDate = DateTime.Now;
                department.ModifiedDate = DateTime.Now;
                department.CreatedBy = model.CreatedBy;
                department.IsActive = true;
            }
            department.DepartmentCode = model.DepartmentCode.Trim();
            department.Name = model.Name;
            department.Description = model.Description;
            appCache.Remove(DataCashe.Department_Get_Department_Select_Model);
            await departmentRepository.SaveAsync(department);
            actionLogService.SaveActionLog(department);
            return model;
        }
        public async Task<bool> DeleteDepartment(int id)
        {
            if (id < 0)
            {
                throw new InfinityArgumentMissingException("Invalid Request");
            }
            Department department = await departmentRepository.FindOneAsync(x => x.DepartmentId == id);
            if (department == null)
            {
                throw new InfinityNotFoundException("Department not found");
            }
            else
            {
                appCache.Remove(DataCashe.Department_Get_Department_Select_Model);
                return await departmentRepository.DeleteAsync(department);
            }
        }
        public async Task<List<SelectModel>> GetDepartmentSelectModels()
        {
            IQueryable<Department> queryable = departmentRepository.Where(x => x.IsActive);
            List<Department> departments = await queryable.ToListAsync();
            List<SelectModel> departmentSelectModels = departments.Select(x => new SelectModel()
            {
                Text = String.Format("{0}" + " [{1}]", x.Name, x.DepartmentCode),
                Value = x.DepartmentId
            }).ToList();
            return departmentSelectModels;
        }
    }
}
