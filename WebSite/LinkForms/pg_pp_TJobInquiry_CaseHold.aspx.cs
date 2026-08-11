using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Collections;

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_TJobInquiry_CaseHold : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    if (objLogin_Information == null || Session["Login_Information"] == null || objLogin_Information.LoginUserID == 0)
                    {
                        ajxmngr.Alert("Kindly Login to Labguru");
                        return;
                    }
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_CaseHold, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobInquiry_CaseHold_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Request.QueryString["ImpressionNumber"] != null)
                    {
                        lblImpressionNo.Text= Convert.ToString(Request["ImpressionNumber"]);
                        ViewState["ModuleSoftwareSubComponentID"] = Request["ModuleSoftwareSubComponentID"];
                        ViewState["hdfJobEntryID"] = Request["ModuleID"];
                        ViewState["hdfJobEntryIDReferenceID"] = Request["ModuleReferenceID"];
                        ViewState["ImpressionNumber"] = Request["ImpressionNumber"];
                    }
                    else
                    {
                        ViewState["ModuleSoftwareSubComponentID"] = 0;
                        ViewState["hdfJobEntryID"] = 0;
                        ViewState["hdfJobEntryIDReferenceID"] = 0;
                        ViewState["ImpressionNumber"] = 0;
                    }
                    
                    SetGrid();

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCaseHoldInformation, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                   // objWS_ProductionPlanning = null;
                }
            }
        }                    
       
        protected void grdCaseHoldInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCaseHoldInformation.DataSource = (ViewState["PP_TCaseHold_DataSet"] as DataSet);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                  
                    int varerror = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {

                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            varerror = new BL_Common.Form_Common_Method().Save_JobInquiry_CaseHold(
                               Convert.ToInt32(ViewState["hdfJobEntryID"]), Convert.ToInt32(ViewState["hdfJobEntryIDReferenceID"]), 
                               objLogin_Information.LoginUserID,txtRemark.Text.Trim());

                            if (varerror == 0)
                            {

                                SetGrid();
                                ajxmngr.Alert("Record Saved Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                            }
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                       // objWS_ProductionPlanning = null;
                    }
                }
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
           
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private void SetGrid()
        {
           
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
           
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Search_JobInquiry_CaseHold(
                Convert.ToInt32(ViewState["hdfJobEntryID"]), Convert.ToInt32(ViewState["hdfJobEntryIDReferenceID"]));

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {

                //ViewState["PP_TCaseHold_DataSet"] = SQL_MyDataSet_Detail_Information.Tables[1];
                ViewState["PP_TCaseHold_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdCaseHoldInformation.DataSource = (ViewState["PP_TCaseHold_DataSet"] as DataSet).Tables[1];
                grdCaseHoldInformation.DataBind();
                lblCreatedBy.Text = (ViewState["PP_TCaseHold_DataSet"] as DataSet).Tables[0].Rows[0]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["PP_TCaseHold_DataSet"] as DataSet).Tables[0].Rows[0]["CreationDate"].ToString();
                txtRemark.Text = "";
                if(Convert.ToBoolean((ViewState["PP_TCaseHold_DataSet"] as DataSet).Tables[0].Rows[0]["IsLastAction"]))
                {
                    ThumpsUp.Style.Add("display", "inline");
                    ThumpsDown.Style.Add("display", "none");
                }
                else
                {
                    ThumpsDown.Style.Add("display", "inline");
                    ThumpsUp.Style.Add("display", "none");
                }
               
               
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCaseHoldInformation);
                ViewState["PP_TCaseHold_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdCaseHoldInformation.DataSource = SQL_MyDataSet_Detail_Information;
                grdCaseHoldInformation.DataBind();

            }

            
            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
        }

     
   
    }
}
