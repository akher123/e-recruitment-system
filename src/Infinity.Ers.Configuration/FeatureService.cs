using Infinity.Ers.Configuration.Data;
using Infinity.Ers.Configuration.Models;
using Infinity.Ers.ExceptionHelper;
//using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Infinity.Ers.Configuration
{
    public class FeatureService : IFeatureService
    {
        private readonly IFeatureRepository _featureRepository;

        public FeatureService(IFeatureRepository featureRepository)
        {
            this._featureRepository = featureRepository;
        }

        public List<Infinity.Ers.Configuration.ServiceModel.FeatureModel> GetFeatures(int pageSize, int pageNumber,  string searchText, string catagory, out int total)
        {

            IQueryable<Feature> featureQuery = _featureRepository.FilterWithInclude(x => x.FeatureName.Contains(searchText) || String.IsNullOrEmpty(searchText), "Module");
            total = featureQuery.Count();
            featureQuery = featureQuery.OrderBy(x => x.Module.Name).Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return ObjectConverter<Models.Feature, Infinity.Ers.Configuration.ServiceModel.FeatureModel>.ConvertList(featureQuery.ToList()).ToList();
        }

        public Infinity.Ers.Configuration.ServiceModel.FeatureModel GetFeature(int featureId)
        {
            if (featureId == 0)
            {
                return new Infinity.Ers.Configuration.ServiceModel.FeatureModel();
            }

            Models.Feature feature = _featureRepository.FindOne(x => x.FeatureId == featureId);

            if (feature == null)
            {
                throw new InfinityNotFoundException("Feature not found !");
            }
            return ObjectConverter<Models.Feature, Infinity.Ers.Configuration.ServiceModel.FeatureModel>.Convert(feature);
        }

        public Infinity.Ers.Configuration.ServiceModel.FeatureModel Save(int featureId, Infinity.Ers.Configuration.ServiceModel.FeatureModel model)
        {
            Models.Feature feature = new Models.Feature();

            if (featureId > 0)
            {
                feature = _featureRepository.FindOne(x => x.FeatureId == featureId);

                if (feature == null)
                {
                    throw new InfinityNotFoundException("Feature not found !");
                }
                feature.ModuleId = model.ModuleId;
                feature.FeatureName = model.FeatureName;
                feature.ActionNgHref = model.ActionNgHref;
                feature.EditedDate = DateTime.Now;
            }
            else
            {
                feature = ObjectConverter<Infinity.Ers.Configuration.ServiceModel.FeatureModel, Models.Feature>.Convert(model);
                feature.CreatedDate = DateTime.Now;
            }
            feature.IsActive = true;
            _featureRepository.Save(feature);
            model.FeatureId = feature.FeatureId;

            return model;
        }

        public int Delete(int featureId)
        {
            if (featureId <= 0)
            {
                throw new InfinityArgumentMissingException("Invalid Feature!");
            }

            Models.Feature feature = _featureRepository.FindOne(p => p.FeatureId == featureId);

            if (feature == null)
            {
                throw new InfinityNotFoundException("features/Hrm/Feature/Features.html");
            }

            _featureRepository.Delete(feature);
            return 1;
        }

        public byte[] downloadFeatureReport()
        {
            return null;
        }
    }
}