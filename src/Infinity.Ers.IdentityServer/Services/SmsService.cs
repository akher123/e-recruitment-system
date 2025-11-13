using Microsoft.AspNet.Identity;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Infinity.Ers.IdentityServer.Services
{
    public class SmsService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            string smsBaisUrl = "https://api.mobireach.com.bd/SendTextMultiMessage?Username=infinittech&Password=Infinity%40123&From=MobiReach";
            using (HttpClient client = new HttpClient())
            {
            
                var url = smsBaisUrl + "&To=" + message.Destination + "&Message=" + message.Body;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = client.GetAsync(url).Result;
                return Task.FromResult(response.StatusCode);
            }

        }
    }
}