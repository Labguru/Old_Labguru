using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;
namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TJobDelivery_Impression : System.Web.UI.Page
    {
        #region Varibles_Declaration

            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            const byte pconstDataSet_Table_TJobDelivery_Impression = 0;

            const string pconst_grdImpressions_JobEntryID = "JobEntryID";
            const string pconst_grdImpressions_ReferenceID = "ReferenceID";
            const string pconst_grdImpressions_Select = "Select";
            const string pconst_grdImpressions_TransactionNumber = "TransactionNumber";
            const string pconst_grdImpressions_ReferenceEntryNo = "ReferenceEntryNo";
            const string pconst_grdImpressions_Transactiondate = "Transactiondate";

            const int pconst_grdImpressions_ColIndex_JobEntryID = 0;
            const int pconst_grdImpressions_ColIndex_ReferenceID = 1;
            const int pconst_grdImpressions_ColIndex_Select = 2;
            const int pconst_grdImpressions_ColIndex_TransactionNumber = 3;
            const int pconst_grdImpressions_ColIndex_ReferenceEntryNo = 4;
            const int pconst_grdImpressions_ColIndex_Transactiondate = 5;  
        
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
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                       
                        ViewState["PP_TJobDelivery_Impression_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                        ViewState["CustomerID"] = Request.QueryString["CustomerID"];
                        ViewState["ImpressionSelect_Edit_Row"] = true;
                        Set_Grid_Value_From_DataSet_StageInformation();
                        btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdImpressions);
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

        protected void grdImpressions_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdImpressions.DataSource = (Session["pg_pp_TJobDelivery_Impression_Dataset"] as DataSet).Tables[pconstDataSet_Table_TJobDelivery_Impression].Select("CustomerID= " + Convert.ToInt32(ViewState["CustomerID"]) + "");
                //grdImpressions.DataSource = (Session["pg_pp_TJobDelivery_Impression_Dataset"] as DataSet);
            }
        }

        protected void grdImpressions_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImpressionSelect_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdImpressions.Items.Count; i++)
                {
                    grdImpressions.Items[i].Edit = true;
                }
                grdImpressions.Rebind();
                ViewState["ImpressionSelect_Edit_Row"] = false;
            }
        }
        protected void grdImpressions_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdImpressions_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdImpressions.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdImpressions.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }


        #region Set_Grid_Value_From_DataSet_StageInformation

        private void Set_Grid_Value_From_DataSet_StageInformation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Convert.ToInt32(ViewState["CustomerID"]) != 0)
            {                
                SQL_MyDataSet_Detail_Information = (DataSet)Session["pg_pp_TJobDelivery_Impression_Dataset"];
                //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Impressions(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, 0, 0, 0);
                DataRow[] drImpressionCustomerWise = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TJobDelivery_Impression].Select("CustomerID= " + Convert.ToInt32(ViewState["CustomerID"]) + "");
                if (drImpressionCustomerWise.Length > 0)
                {
                    grdImpressions.VirtualItemCount = drImpressionCustomerWise.Length;
                    grdImpressions.DataSource = drImpressionCustomerWise;
                    grdImpressions.DataBind();
                }
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdImpressions);
                Session["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                Session["PP_TJobDelivery_Detail_Original"] = (Session["PP_TJobDelivery_Detail"] as DataSet).Copy();
            }
            //if (Search_Impressions_Detail() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    grdImpressions.VirtualItemCount = (Session["pg_pp_TJobDelivery_Impression_Dataset"] as DataSet).Tables[pconstDataSet_Table_TJobDelivery_Impression].Rows.Count;
            //    grdImpressions.DataSource = (Session["pg_pp_TJobDelivery_Impression_Dataset"] as DataSet).Tables[pconstDataSet_Table_TJobDelivery_Impression];
            //    grdImpressions.DataBind();
            //}
        }

        #endregion

        #region Search_Impressions_Detail //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Impressions_Detail()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {                
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Impressions(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID);
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Impressions(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer,objLogin_Information.OrganizationLanguageID,objLogin_Information.LoginLanguageID,objLogin_Information.LoginRoleTypeID,objLogin_Information.LoginOrganizationUnitID,objLogin_Information.LoginUserID,0,objLogin_Information.LoginReferenceID,0,0,0, Convert.ToInt32(ViewState["CustomerID"]));
                Session["pg_pp_TJobDelivery_Impression_Dataset"] = SQL_MyDataSet_Detail_Information;
                ViewState["ImpressionSelect_Edit_Row"] = true;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion
        
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString());
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString()); 
            }
        }  
        //<<<<<  grid part codingg
        //>>>>


        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {          
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["pg_pp_TJobDelivery_Impression_Dataset"];
            //DataSet SQL_MyDataSet_ProductDetail_Information = new DataSet();
            try
            {
                DataRow[] drImpressionCustomerWise = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TJobDelivery_Impression].Select("CustomerID= " + Convert.ToInt32(ViewState["CustomerID"]) + "");
                if (drImpressionCustomerWise.Length > 0)
                {
                    for (int i = 0; i < drImpressionCustomerWise.Length; i++)
                    {
                        //drImpressionCustomerWise[i][pconst_grdImpressions_Select] =Convert.ToBoolean(grdImpressions.Items[i][].Text);
                        drImpressionCustomerWise[i][pconst_grdImpressions_Select] = (grdImpressions.Items[i]["Select"].Controls[0] as CheckBox).Checked;
                    }
                    Session["pg_pp_TJobDelivery_Impression_Dataset"] = SQL_MyDataSet_Detail_Information;
                    grdImpressions.VirtualItemCount = drImpressionCustomerWise.Length;
                    grdImpressions.DataSource = drImpressionCustomerWise;
                    grdImpressions.DataBind();         
                }
                
                //SQL_MyDataSet_Detail_Information = (Session["pg_pp_TJobDelivery_Impression_Dataset"] as DataSet);
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TJobDelivery_Impression].Rows.Count; i++)
                //{
                //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TJobDelivery_Impression].Rows[i][pconst_grdImpressions_Select] = (grdImpressions.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                //}
                //Session["pg_pp_TJobDelivery_Impression_Dataset"] = SQL_MyDataSet_Detail_Information;                
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {           
        }      
       
    }
}
