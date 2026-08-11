using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Net.Mail;


namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MSentRequest : System.Web.UI.Page
    {
        //*** Replace PP_MAlloy With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_MAlloy = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_TCustomerFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvRequest.ErrorMessage = (ViewState["PP_TCustomerFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCustomerFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCustomerFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfFeedbackID.Value = "";
                txtRequest.Content = "";
                ViewState["MailTo"] = "";
                ViewState["CCTo"] = "";
                ViewState["BCCTo"] = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerRequestType, txtCode, txtCode.ID, imgbtnTopicCode.ID, "", 0, "");
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerFeedback, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TCustomerFeedback_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerFeedback, hlnkHelp);
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                //txtCode.Focus();
            }
        }

        protected void btnSent_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LaxmiDentalEmailID == "" || objLogin_Information.Password == "")
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSent);
                    return;
                }
                if (SendMail(objLogin_Information.LaxmiDentalEmailID, objLogin_Information.Password, ViewState["MailTo"].ToString(), ViewState["BCCTo"].ToString(), ViewState["CCTo"].ToString(), txtDescription.Text.ToString(), txtRequest.Content) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString() + BL_Common.Form_Common_Method.Get_Feedback_Request_Number(Session));
                    Clear_Page_Control();
                    Set_Operation_Button();

                }
            }
            catch (Exception ex)
            {
                lblMessage.Text=ex.Message + "\n" + ex.InnerException + "\n" + ex.StackTrace; 
                ajxmngr.Alert((ViewState["PP_TCustomerFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString() + ex.Message);
            }
            finally
            {

            }
        }
        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerRequestType, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();
            hdfFeedbackID.Value = My_DataRow["ID"].ToString();
            if (hdfFeedbackID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            else
            {
                GetRelatedDetail();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRequest);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerFeedback);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerRequestType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfFeedbackID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        }
                                        if (hdfFeedbackID.Value == "")
                                        {

                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                        }
                                        else
                                        {
                                            GetRelatedDetail();
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRequest);
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void GetRelatedDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerRequestType, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow,
            (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerRequestType,
            objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID,
            Convert.ToInt32(hdfFeedbackID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfFeedbackID.Value),
            "", "", false);

            ViewState["MailTo"] = My_DataRow["MailTo"].ToString();
            ViewState["CCTo"] = My_DataRow["CCTo"].ToString();
            ViewState["BCCTo"] = My_DataRow["BCCTo"].ToString();

        }

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SendMail
            (
                string FromEmailID, string Password, string ToEmailID, string bcc, string cc, string Subject,
                string Body
            )
        {
            // System.Web.Mail.SmtpMail.SmtpServer is obsolete in 2.0
            // System.Net.Mail.SmtpClient is the alternate class for this in 2.0
            SmtpClient smtpClient = new SmtpClient();
            MailMessage message = new MailMessage();

            //try
            //{
                // Instantiate a new instance of MailMessage
                MailMessage mMailMessage = new MailMessage();
                // Set the sender address of the mail message
                mMailMessage.From = new MailAddress(FromEmailID);
                // Set the recepient address of the mail message
                mMailMessage.To.Add(new MailAddress(ToEmailID));
                mMailMessage.IsBodyHtml = true;
                // Check if the bcc value is null or an empty string
                string[] arrCCToList;
                string[] arrBCCToList;
                arrCCToList = cc.Split(',');
                arrBCCToList = bcc.Split(',');
                if (cc != "")
                {
                    for (int i = 0; i < arrCCToList.Length; i++)
                    {
                        mMailMessage.CC.Add(new MailAddress(arrCCToList[i].ToString()));
                    }
                }
                if (bcc != "")
                {
                    for (int i = 0; i < arrBCCToList.Length; i++)
                    {
                        mMailMessage.Bcc.Add(arrBCCToList[i].ToString());
                        mMailMessage.Bcc.Add(new MailAddress(arrBCCToList[i].ToString()));
                    }
                }

                ////if ((bcc != null) && (bcc != string.Empty))
                ////{
                ////    // Set the Bcc address of the mail message
                ////    mMailMessage.Bcc.Add(new MailAddress(bcc));
                ////}      // Check if the cc value is null or an empty value
                ////if ((cc != null) && (cc != string.Empty))
                ////{
                ////    // Set the CC address of the mail message
                ////    mMailMessage.CC.Add(new MailAddress(cc));
                ////}       // Set the subject of the mail message
                mMailMessage.Subject = Subject;
                mMailMessage.Body = Body;

                mMailMessage.Priority = MailPriority.Normal;

                // Instantiate a new instance of SmtpClient
                SmtpClient mSmtpClient = new SmtpClient();
                mSmtpClient.Credentials = new System.Net.NetworkCredential(FromEmailID, Password);
                if (System.Configuration.ConfigurationManager.AppSettings["Port"] != null)
                {
                    mSmtpClient.Port = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["Port"]);
                }
                if (System.Configuration.ConfigurationManager.AppSettings["Host"] != null)
                {
                    mSmtpClient.Host = System.Configuration.ConfigurationManager.AppSettings["Host"];
                }
                mSmtpClient.EnableSsl = true;

                mSmtpClient.Timeout = 0;
                // Send the mail message
                mSmtpClient.Send(mMailMessage);

                //MailAddress fromAddress = new MailAddress(FromEmailID);
                //// You can specify the host name or ipaddress of your server
                //// Default in IIS will be localhost //gmail
                //smtpClient.Host = "localhost:2563";
                ////Default port will be 25
                //smtpClient.Port = 25;
                ////From address will be given as a MailAddress Object
                //message.From = fromAddress;

                //// To address collection of MailAddress
                //message.To.Add(ViewState["MailTo"].ToString());
                //message.Subject = txtDescription.Text.Trim();

                //// CC and BCC optional
                //// MailAddressCollection class is used to send the email to various users
                //// You can specify Address as new MailAddress("admin1@yoursite.com")
                //string varCCToList;
                //string varBCCToList;
                //varCCToList = ViewState["CCTo"].ToString();
                //varBCCToList = ViewState["BCCTo"].ToString();
                //string[] arrCCToList;
                //string[] arrBCCToList;
                //arrCCToList = varCCToList.Split(',');
                //arrBCCToList = varBCCToList.Split(',');
                //if (varCCToList != "")
                //{
                //    for (int i = 0; i < arrCCToList.Length; i++)
                //    {
                //        message.CC.Add(arrCCToList[i].ToString());
                //    }
                //}
                //if (varBCCToList != "")
                //{
                //    for (int i = 0; i < arrBCCToList.Length; i++)
                //    {
                //        message.Bcc.Add(arrBCCToList[i].ToString());
                //    }
                //}

                //// You can specify Address directly as string

                ////Body can be Html or text format
                ////Specify true if it  is html message
                //message.IsBodyHtml = true;

                //// Message body content
                //message.Body = txtRequest.Text;

                //// Send SMTP mail
                //smtpClient.Send(message);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                ////lblStatus.Text = "Email successfully sent.";
           // }
            //catch (Exception ex)
            //{
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    throw ex;
               
            //}
        }

    }
}
