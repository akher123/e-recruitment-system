using Infinity.Ers.Configuration.Models;
using Infinity.Ers.Configuration.ServiceModel;
using System.Collections.Generic;

namespace Infinity.Ers.Configuration
{
    public interface IModuleService
    {
        List<ModuleModel> GetModules(int pageSize, int pageNumber, string searchText, out int total);

        ModuleModel GetModule(int moduleId);

        ModuleModel Save(int moduleId, ModuleModel module);

        int Delete(int moduleId);
        List<SelectModel> GetModules();
        List<ModuleModel> GetModuleFeatures();
        byte[] downloadModuleReport();
    }
}
