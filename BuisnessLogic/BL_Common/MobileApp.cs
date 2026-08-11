using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BL_Common
{
    public class MobileApp
    {
        public String SendNotification_Message(Message_DTP Message_DTP)
        {
            var result = "-1";
            var webAddr = "https://fcm.googleapis.com/fcm/send";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "key =" + Message_DTP.ServerKey);
            httpWebRequest.Method = "POST";
            using (var streamWriter = new System.IO.StreamWriter(httpWebRequest.GetRequestStream()))
            {
                //string strNJson = @"{
                //    ""to"": ""csZutWCCDsQ:APA91bHAneH009jcV40MrEF_Me76Q4bGBtQMJtid_W_ct1ewHydQm-xMG18i03w6qygZdAlECivJt4lNm55x53jReuhpMkEpSNbYHw5PaoUmK2cFqF1-p9oOMtw5YFCEVQbeWuC_H1Db"",                   
                //    ""data"": { 
                //         ""onlyData"": false,
                //         ""page"": ""ChatPage"" ,
                //         ""params"": ""Tickno."" ,
                //         ""title"": ""Illusion Dental"",
                //         ""text"": ""New Query!"",
                //    } 
                //    ,
                //      ""notification"": {
                //                    ""title"": ""Illusion Dental"",
                //                    ""text"": ""New Query!"",
                //                    ""sound"":""default"" ,
                //                     ""badge"":567

                //      } 
                //}";
                string strNJson = @"{"
                      + "\"to\": \"" + Message_DTP.To + "\","
                     + "\"data\": {"
                          + "\"onlyData\": false,"
                          + "\"page\":    \"" + Message_DTP.Page + "\","
                          + "\"params\":  \"" + Message_DTP.Params + "\","
                          + "\"title\":   \"" + Message_DTP.Title + "\","
                          + "\"text\":    \"" + Message_DTP.Text + "\",},"
                         + "\"notification\": {"
                         + "\"title\":    \"" + Message_DTP.Title + "\","
                         + "\"text\":     \"" + Message_DTP.Text + "\","
                         + "\"sound\":    \"" + Message_DTP.Sound + "\"}}";
                streamWriter.Write(strNJson);
                streamWriter.Flush();
            }

            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new System.IO.StreamReader(httpResponse.GetResponseStream()))
            {
                result = streamReader.ReadToEnd();
            }
            return result;
        }
        public String SendNotification_badge(Message_DTP Message_DTP)
        {
            var result = "-1";
            var webAddr = "https://fcm.googleapis.com/fcm/send";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "key =" + Message_DTP.ServerKey);
            httpWebRequest.Method = "POST";
            // ""badge"": ""17"",
            using (var streamWriter = new System.IO.StreamWriter(httpWebRequest.GetRequestStream()))
            {
                string strNJson = @"{"
                      + "\"to\": \"" + Message_DTP.To + "\","
                     + "\"data\": {"
                          + "\"onlyData\": true,"
                           + "\"badge\":     " + Message_DTP.Badge + ","
                          + "\"page\":      \"" + Message_DTP.Page + "\","
                          + "\"params\":    \"" + Message_DTP.Params + "\","
                           + "\"title\":     \"" + Message_DTP.Title + "\","
                          + "\"text\":      \"" + Message_DTP.Text + "\"}}";

                //string strNJson1 = @"{
                //    ""to"": ""csZutWCCDsQ:APA91bHAneH009jcV40MrEF_Me76Q4bGBtQMJtid_W_ct1ewHydQm-xMG18i03w6qygZdAlECivJt4lNm55x53jReuhpMkEpSNbYHw5PaoUmK2cFqF1-p9oOMtw5YFCEVQbeWuC_H1Db"",                   
                //    ""data"": { 
                //         ""onlyData"": true ,
                //        ""badge"" : 4,
                //         ""page"": ""ChatPage"" ,
                //         ""params"": ""Tickno."" ,
                //         ""title"": ""Illusion Dental"",
                //         ""text"": ""New Query!""}}";

                streamWriter.Write(strNJson);
                streamWriter.Flush();
            }

            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new System.IO.StreamReader(httpResponse.GetResponseStream()))
            {
                result = streamReader.ReadToEnd();
            }
            return result;
        }

        public String SendNotification_Message_IOS(Message_DTP Message_DTP)
        {
            var result = "-1";
            var webAddr = "https://fcm.googleapis.com/fcm/send";
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "key =" + Message_DTP.ServerKey);
            httpWebRequest.Method = "POST";
            using (var streamWriter = new System.IO.StreamWriter(httpWebRequest.GetRequestStream()))
            {
                //string strNJson = @"{
                //    ""to"": ""csZutWCCDsQ:APA91bHAneH009jcV40MrEF_Me76Q4bGBtQMJtid_W_ct1ewHydQm-xMG18i03w6qygZdAlECivJt4lNm55x53jReuhpMkEpSNbYHw5PaoUmK2cFqF1-p9oOMtw5YFCEVQbeWuC_H1Db"",                   
                //    ""data"": { 
                //         ""onlyData"": false,
                //         ""page"": ""ChatPage"" ,
                //         ""params"": ""Tickno."" ,
                //         ""title"": ""Illusion Dental"",
                //         ""text"": ""New Query!"",
                //    } 
                //    ,
                //      ""notification"": {
                //                    ""title"": ""Illusion Dental"",
                //                    ""text"": ""New Query!"",
                //                    ""sound"":""default"" ,
                //                     ""badge"":567

                //      } 
                //}";
                string strNJson = @"{"
                      + "\"to\": \"" + Message_DTP.To + "\","
                     + "\"data\": {"
                          + "\"onlyData\": false,"
                          + "\"page\":    \"" + Message_DTP.Page + "\","
                          + "\"params\":  \"" + Message_DTP.Params + "\","
                           + "\"badge\":     " + Message_DTP.Badge + ","
                          + "\"title\":   \"" + Message_DTP.Title + "\","
                          + "\"text\":    \"" + Message_DTP.Text + "\",},"
                         + "\"notification\": {"
                         + "\"title\":    \"" + Message_DTP.Title + "\","
                         + "\"text\":     \"" + Message_DTP.Text + "\","
                          + "\"badge\":     " + Message_DTP.Badge + ","
                         + "\"sound\":    \"" + Message_DTP.Sound + "\"}}";
                streamWriter.Write(strNJson);
                streamWriter.Flush();
            }

            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new System.IO.StreamReader(httpResponse.GetResponseStream()))
            {
                result = streamReader.ReadToEnd();
            }
            return result;
        }
    }
    public class Message_DTP
    {
        public string ServerKey { get; set; }
        public string To { get; set; }
        public string Page { get; set; }
        public string Params { get; set; }
        public string Params1 { get; set; }
        public string Text { get; set; }
        public int Badge { get; set; }
        public string Title { get; set; }
        public bool OnlyData { get; set; }
        public string Sound { get; set; }
        public string DeviceOS { get; set; }
        public string URL { get; set; }
        public string RESTAPIKey { get; set; }
        public string OneSignalAppID { get; set; }
        public string DeviceID { get; set; }
        public string Message { get; set; }
        public string Language { get; set; }
    }
    [Serializable]
    public class PP_MCustomer_BranchDTO
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int CustomerBranchID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int CustomerAreaID { get; set; }
        public string ContactPerson { get; set; }
        public string TechnicalSupportNo { get; set; }
        public int Communication_BranchCount { get; set; }
        public int CaseSearch_BranchCount { get; set; }
    }
}
