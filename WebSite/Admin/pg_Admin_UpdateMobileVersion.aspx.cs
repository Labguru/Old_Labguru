using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Telerik.Web.UI;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_UpdateMobileVersion : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Admin objWS_Admin;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_CustomerArea_Information = new DataSet();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MUser_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    GetVersion();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Admin = null;

                }
            }
        }

        private void GetVersion()
        {
            string varPath = System.Configuration.ConfigurationManager.AppSettings["OSVersionFolderPath"].ToString();
            string varFileName = System.Configuration.ConfigurationManager.AppSettings["OSVersionFileName"].ToString();

            string varCompletePath = varPath + "\\" + varFileName;

            var existingFile = new FileInfo(varCompletePath);
            if (existingFile.Exists)
            {

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(varCompletePath);
                XmlNodeList nodeList = xmlDoc.DocumentElement.SelectNodes("/OSVersion/OS");
               
                foreach (XmlNode node in nodeList)
                {
                    if (Convert.ToString(node.SelectSingleNode("Name").InnerText).ToUpper() == ("Android").ToUpper())
                    {
                        txtAndroidOS.Text = node.SelectSingleNode("Version").InnerText;
                    }
                    if (Convert.ToString(node.SelectSingleNode("Name").InnerText).ToUpper() == ("iOS").ToUpper())
                    {
                        txtIPhoneOS.Text = node.SelectSingleNode("Version").InnerText;
                    }
                }
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                
                string varPath = System.Configuration.ConfigurationManager.AppSettings["OSVersionFolderPath"].ToString();
                string varFileName = System.Configuration.ConfigurationManager.AppSettings["OSVersionFileName"].ToString();
                if (!Directory.Exists(varPath))
                {
                    Directory.CreateDirectory(varPath);
                }

                string varCompletePath = varPath +"\\"+ varFileName;

                var existingFile = new FileInfo(varCompletePath);
                if (existingFile.Exists)
                    existingFile.Delete();

                XmlTextWriter writer = new XmlTextWriter(varCompletePath, System.Text.Encoding.UTF8);
                writer.WriteStartDocument(true);
                writer.Formatting = Formatting.Indented;
                writer.Indentation = 2;
                writer.WriteStartElement("OSVersion");
                createNode("Android", txtAndroidOS.Text, writer);
                createNode("iOS", txtIPhoneOS.Text, writer);

                writer.WriteEndElement();
                writer.WriteEndDocument();
                writer.Close();

                txtAndroidOS.Text = "";
                txtIPhoneOS.Text = "";
                lblMessage.Text = "Successfully Created XML File.";


              

            }
            catch(Exception ex)
            {
                lblMessage.Text = "Error..." + ex.Message;
            }
        }

        private void createNode(string varOSName, string varOSVersion, XmlTextWriter writer)
        {
            writer.WriteStartElement("OS");
            writer.WriteStartElement("Name");
            writer.WriteString(varOSName);
            writer.WriteEndElement();
            writer.WriteStartElement("Version");
            writer.WriteString(varOSVersion);
            writer.WriteEndElement();
            writer.WriteEndElement();


        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
           
        }
    }
}