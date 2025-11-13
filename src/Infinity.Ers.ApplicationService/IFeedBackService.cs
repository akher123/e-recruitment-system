using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infinity.Ers.ApplicationService.SeviceModels;

namespace Infinity.Ers.ApplicationService
{
    public interface IFeedBackService
    {
        List<FeedBackModel> GetUserFeedBacks();
        //List<FeedBackModel> SaveUserFeedBack(FeedBackModel model);
        List<FeedBackModel> SaveFeedBack(FeedBackModel model);
        List<FeedBackModel> GetFeedBacks();
    }
}
