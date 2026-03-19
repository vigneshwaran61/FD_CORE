using FD_CORE_BROKER_CODE_REQUEST_BO;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace FD_CORE_BROKER_CODE_REQUEST.Models
{
    public class DMSApiCal
    {
        private readonly IConfiguration _Configuration;
        public DMSApiCal(IConfiguration configuration)
        {
            _Configuration = configuration;
        }


        //public DMSRespBO Post(DMS_FD_KYC_Document_Req_BO reqBO)
        //{
        //    DMSRespBO respBO = new DMSRespBO();
        //    HttpClient client = new HttpClient();
        //    string Enviorment = _Configuration["Enviorment"].ToString();
        //    string requestUri = Convert.ToString(_Configuration["AppSettings:DMSUrl"]);

        //    //using (HttpResponseMessage response =await HttpRequestFactory.Post(requestUri, reqBO).Result)
        //    //{
        //    //if (response.IsSuccessStatusCode)
        //    //{
        //    //    respBO = await response.Content.ReadAsAsync<DMSRespBO>();
        //    //    return respBO;
        //    //}

        //    //return respBO;

        //    //using (var client = new HttpClient())
        //    //{
        //    //    var json = JsonConvert.SerializeObject(reqBO);
        //    //    var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

        //    //    return await client.PostAsync(requestUri, httpContent);
        //    //}


        //    //}

        //    //    HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(requestUri);

        //    //    httpWReq.Method = "POST";

        //    //    httpWReq.ContentType = "application/json";

        //    //    string Postdata = JsonConvert.SerializeObject(reqBO);

        //    //    using (Stream webStream = httpWReq.GetRequestStream())
        //    //    using (StreamWriter requestWriter = new StreamWriter(webStream, System.Text.Encoding.ASCII))
        //    //    {
        //    //        string json = Postdata; // serializer.Serialize(objReq1);
        //    //        requestWriter.Write(json);
        //    //        requestWriter.Flush();
        //    //    }


        //    //    WebResponse webResponse = httpWReq.GetResponse();
        //    //    using (Stream webStream = webResponse.GetResponseStream())
        //    //    {
        //    //        if (webStream != null)
        //    //        {
        //    //            using (StreamReader responseReader = new StreamReader(webStream))
        //    //            {
        //    //                respBO = JsonConvert.DeserializeObject<DMSRespBO>(responseReader.ReadToEnd());

        //    //            }
        //    //        }

        //    //    }

        //    //    return respBO;

        //    using (var clientDMS = new HttpClient())
        //    {
        //        var json = JsonConvert.SerializeObject(reqBO);
        //        var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

        //        var response =  client.PostAsync(requestUri, httpContent);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var responseContent =  response.con.ReadAsStringAsync();
        //            respBO = JsonConvert.DeserializeObject<DMSRespBO>(responseContent);
        //        }
        //        else
        //        {
        //            // Log or handle error
        //            throw new Exception($"Server returned error: {response.StatusCode} - {response.ReasonPhrase}");
        //        }
        //    }
        //    return respBO;
        //}

        public DMSRespBO POST(DMS_FD_KYC_Document_Req_BO reqBO)
        {
            DMSRespBO respBO = new DMSRespBO();
            string environment = _Configuration["Enviorment"];
            string requestUri = _Configuration["AppSettings:DMSUrl"];

            using (var client = new HttpClient())
            {
                try
                {
                    var json = JsonConvert.SerializeObject(reqBO);
                    var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = client.PostAsync(requestUri, httpContent).GetAwaiter().GetResult();

                    if (response.IsSuccessStatusCode)
                    {
                        string responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        respBO = JsonConvert.DeserializeObject<DMSRespBO>(responseContent);
                    }
                    else
                    {
                        throw new Exception($"Server returned error: {(int)response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error occurred while uploading to DMS: " + ex.Message, ex);
                }
            }

            return respBO;
        }


    }
}
