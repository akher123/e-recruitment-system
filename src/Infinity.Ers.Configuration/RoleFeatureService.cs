
using Infinity.Ers.Configuration.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Infinity.Ers.Configuration.ServiceModel;

namespace Infinity.Ers.Configuration
{
    public class RoleFeatureService : IRoleFeatureService
    {
        private readonly IRoleFeatureRepository roleFeatureRepository;
        private readonly IFeatureRepository featureRepository;

        public RoleFeatureService(IRoleFeatureRepository roleFeatureRepository, IFeatureRepository featureRepository)
        {
            this.roleFeatureRepository = roleFeatureRepository;
            this.featureRepository = featureRepository;
        }

        public List<RoleFeatureModel> GetRoleFeatures(string roleId)
        {
            if (string.IsNullOrEmpty(roleId))
            {
                throw new ExceptionHelper.InfinityArgumentMissingException("Invalid Role !");
            }
            List<Infinity.Ers.Configuration.Models.Feature> features = featureRepository.FilterWithInclude(x=>x.IsActive,"Module").ToList();
            List<int> roleFeatures = roleFeatureRepository.Where(x=>x.RoleId==roleId).Select(x=>x.FeatureKey).ToList();
            List<RoleFeatureModel> roleFeatureList= features.Select(x => new RoleFeatureModel { FeatureKey = x.FeatureId, FeatureName = x.FeatureName,ModuleName=x.Module.Name, IsAssigned = roleFeatures.Any(y => x.FeatureId == y) }).ToList();
            return roleFeatureList;
        }

        public bool SaveRoleFeatures(string roleId, Infinity.Ers.Configuration.ServiceModel.RoleFeatureModel[] roleFeatures)
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                throw new ExceptionHelper.InfinityArgumentMissingException("Invalid Role !");
            }

            List<Infinity.Ers.Configuration.Models.RoleFeature> roleFeatureList = roleFeatures.Where(x => x.IsAssigned).Select(y => new Infinity.Ers.Configuration.Models.RoleFeature() { RoleId = roleId, FeatureKey = y.FeatureKey }).ToList();
            if (DeleteRoleFeatures(roleId))
            {
                roleFeatureRepository.AddRange(roleFeatureList);
                roleFeatureRepository.SaveChanges();
            }
            return false;
        }

        private bool DeleteRoleFeatures(string roleId)
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                throw new ExceptionHelper.InfinityArgumentMissingException("Invalid Role !");
            }

            List<Infinity.Ers.Configuration.Models.RoleFeature> roleFeatureList = roleFeatureRepository.Where(x => x.RoleId == roleId).ToList();
            if (roleFeatureList.Any())
            {

                return roleFeatureRepository.RemoveRange(roleFeatureList)>0;
            }

            return true;
        }
    }
}
