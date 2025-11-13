using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Infinity.Ers.Payment
{
    public class SureCashProvider : IPaymentGateway
    {
        public async Task<PaymentResult> MakePaymentResult(string trxID, string phoneNumber)
        {
            string baseUrl = "https://api.surecashbd.com/api/payment/status/ITIL/";
            using (var client = new HttpClient())
            {
                
                var url = baseUrl + trxID + "/" + phoneNumber;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("basic", "aXRpbDppdGlsQFN1cmVDYXNo");
                HttpResponseMessage response = await client.GetAsync(url);
                PaymentResult sureKashResponseModel = new PaymentResult();
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    sureKashResponseModel = JsonConvert.DeserializeObject<PaymentResult>(data);
                }
                return sureKashResponseModel;
            }
        }
    }
}
