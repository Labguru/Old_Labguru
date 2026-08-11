using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Data;
using System.Data.SqlClient;

namespace BL_Common
{
    class CommonDTOs
    {

    }

    public class EMailDTO
    {
        public string SenderID { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Body_HTML { get; set; }
        public string BodyFileName { get; set; }
        public bool HasAttechments { get; set; }
        public string FolderPath { get; set; }
        public string CreatedBy { get; set; }
        public string FromID { get; set; }
        public string FromName { get; set; }
        public string ToID { get; set; }
        public string ToName { get; set; }
        public string CCID { get; set; }
        public string CCName { get; set; }
        public DateTime SentOn { get; set; }

    }
    public class EMailAttechment
    {
        public string FileName { get; set; }

    }








}
