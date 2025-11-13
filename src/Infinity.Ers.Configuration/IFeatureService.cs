using Infinity.Ers.Configuration.Models;
using System.Collections.Generic;

namespace Infinity.Ers.Configuration
{
    public interface IFeatureService
    {
        List<Infinity.Ers.Configuration.ServiceModel.FeatureModel> GetFeatures(int pageSize, int pageNumber, string catagory, string searchText, out int total);

        Infinity.Ers.Configuration.ServiceModel.FeatureModel GetFeature(int featureId);

        Infinity.Ers.Configuration.ServiceModel.FeatureModel Save(int featureId, Infinity.Ers.Configuration.ServiceModel.FeatureModel feature);

        int Delete(int featureId);
        byte[] downloadFeatureReport();
    }
}
