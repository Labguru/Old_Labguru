using System;
using System.Web.UI;
using System.Data;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.LinkForms
{
    public partial class pg_PP_MEmployee_Leave : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;


        
        

        #endregion

      
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    ViewState["EmployeeID"] = 0;
                    //ViewState["ConfigurationID"] = 0;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    //bool IsLeaveApplicable = false;
                     if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfCurEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtCurEmployeeCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtCurEmployee.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        //IsLeaveApplicable =Convert.ToBoolean(Server.UrlDecode(Request.QueryString["varIsLeaveApplicable"]));
                        //if(!IsLeaveApplicable)
                        //{
                        //    ajxmngr.Alert("Please Checked IsLeaveApplicable For Employee.");
                        //    btnSave.Enabled = false;
                        //}
                        //else
                        //{
                        //    btnSave.Enabled = true;
                        //}
                        //Set_Grid_Value_From_DataSet(true, true);
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonthandYear, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["EmployeeID"]) );//rupesh

                    }
                    else
                    {
                       // Set_Grid_Value_From_DataSet(true, true);
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonthandYear);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
             
                objWS_HR = new WS_MetaCube.WS_HR();

                //string varUOMGroupCode;
                int varError_Number = 0;

                try
                {
                  
                    int varEmployeeID = Convert.ToInt32(ViewState["EmployeeID"].ToString() == "" ? "0" : ViewState["EmployeeID"]);
                    string varEmployeeCode = txtCurEmployeeCode.Text;
                    bool varIsManualInsert = true;
                     string varMonthandYear = Convert.ToString(cmbMonthandYear.SelectedItem.Text).Trim();
                    if (varMonthandYear == null || varMonthandYear == "")
                    {
                        ajxmngr.Alert("Please Select Month And Year");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonthandYear);
                        return;
                    }
                    if (txtRemark.Text == null  || txtRemark.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Remark");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                        return;
                    }
                
                    var splitString = varMonthandYear.Split('-');
                    string varMonth = splitString[0].Trim();
                    int varYear = Convert.ToInt32(splitString[1]);
                   
                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.HR_Insert_EmployeeLeave(varYear, varMonth, varIsManualInsert, varEmployeeCode,txtRemark.Text);

                if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                       // Set_Grid_Value_From_DataSet(false, false);
                    }
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                    }
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_HR = null;
                }
            
        }
 
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeRejoin);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                { 
                                   
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}
