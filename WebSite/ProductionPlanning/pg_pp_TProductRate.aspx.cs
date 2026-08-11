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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TProductRate : System.Web.UI.Page
    {
        #region Variable Declaration
        
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //byte pvarInvoiceGenerated = 0;

        const byte pconstDataSet_Table_PP_TComments = 0;
        const byte pconstDataSet_Table_PP_TProductRate = 0;
        const byte pconstDataSet_Table_PP_TProductRateDetail = 1;

        const string pconst_grdProductInformation_ProductRateID = "ProductRateID";
        const string pconst_grdProductInformation_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdProductInformation_ModuleID = "ModuleID";
        const string pconst_grdProductInformation_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdProductInformation_JobEntryID = "JobEntryID";
        const string pconst_grdProductInformation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdProductInformation_ProductID = "ProductID";
        const string pconst_grdProductInformation_ProductCode = "ProductCode";
        const string pconst_grdProductInformation_Product = "Product";
        const string pconst_grdProductInformation_Unit = "Unit";
        const string pconst_grdProductInformation_UnitRate = "UnitRate";
        const string pconst_grdProductInformation_ActualAmount = "ActualAmount";
        
        const int pconst_grdProductInformation_ColIndex_ProductRateID = 0;
        const int pconst_grdProductInformation_ColIndex_ModuleReferenceID = 1;
        const int pconst_grdProductInformation_ColIndex_ModuleID = 2;
        const int pconst_grdProductInformation_ColIndex_ModuleSoftwareSubComponentID = 3;
        const int pconst_grdProductInformation_ColIndex_JobEntryID = 4;
        const int pconst_grdProductInformation_ColIndex_JobEntryReferenceID = 5;
        const int pconst_grdProductInformation_ColIndex_ProductID = 6;
        const int pconst_grdProductInformation_ColIndex_ProductCode = 7;
        const int pconst_grdProductInformation_ColIndex_Product = 8;
        const int pconst_grdProductInformation_ColIndex_Unit = 9;
        const int pconst_grdProductInformation_ColIndex_UnitRate = 10;
        const int pconst_grdProductInformation_ColIndex_ActualAmount = 11;

        #endregion        
        
        #region Fill_Combo

        protected void Fill_Combo()
        {
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Report, BL_Common.Common.Enum_SoftwareSubComponent.General_Material_Summary, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Report, BL_Common.Common.Enum_SoftwareSubComponent.General_Material_Summary, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), ViewState["ImpressionNumber"].ToString(), false);
            
        }

        #endregion                       
        
        #region Clear_Page_Control
        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                ViewState["JobInquiryID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["JobInquiry_EntryID"] = "";
                ViewState["JobInquiry_EntryReferenceID"] = "";
                ViewState["ProductID"] = "";
               // pvarInvoiceGenerated = 0;
                cmbImpressionNo.Text = "";                

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["DataSet_RowCounter"] = -1;
                Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                Session["PP_TProductRate_DataAdapter"] = null;
                ViewState["PP_TProductRate_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobEntryID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (varJobEntryID == 0 && varFromClearScreen == true)
                //{
                //    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProductInformation);                    

                //    ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                //    ViewState["Comments_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                //}
                //else 
                if (varJobEntryID == 0 && varFromClearScreen == false)
                {
                    (ViewState["Comments_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["Comments_Detail_Original"] = (ViewState["PP_TProductRate_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TProductRate_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,objLogin_Information.LoginRoleTypeID,objLogin_Information.LoginOrganizationUnitID,objLogin_Information.LoginUserID,varJobEntryID, varReferenceID , 0,out SQL_MyDataSet_Detail_Information , out SQL_MyDataAdapter);
                    Session["Comments_DataAdapter"] = SQL_MyDataAdapter;
                    ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Comments_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varJobEntryID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varJobEntryID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProductInformation.DataSource = (DataSet)ViewState["Comments_Detail"];
                    grdProductInformation.VirtualItemCount = (ViewState["Comments_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdProductInformation.CurrentPageIndex = 0;
                    grdProductInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion                
        
        protected void cmbImpressionNo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbImpressionNo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToBoolean(ViewState["SearchDataChanged"]) == true)
                {
                    ViewState["SearchDataChanged"] = false;
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();

                    try
                    {
                        Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = null;
                        ViewState["JobEntryID"] = cmbImpressionNo.SelectedValue;
                        ViewState["ReferenceID"] = ((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text);
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(cmbImpressionNo.SelectedValue), Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text), false);
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdProductInformation.Rebind();                        
                    }
                    catch  
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);

                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                        Sql_MyDataSet = null;
                        SQL_MyDataAdapter = null;
                    }
                }
            }
            else
            {
                ViewState["JobEntryID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["ProductID"] = 0;
                grdProductInformation.DataSource = (Session["PP_TStageAndTeethConfiguration_ProductDetail_DataSet"] as DataSet);
                grdProductInformation.DataBind();
            }

        }
                
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    //SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TProductRate, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TProductRate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["ModuleSoftwareSubComponentID"] = Request["ModuleSoftwareSubComponentID"];
                    ViewState["ModuleID"] = Request["ModuleID"];
                    ViewState["ModuleReferenceID"] = Request["ModuleReferenceID"];
                    ViewState["ImpressionNumber"] = Request["ImpressionNumber"];

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["JobInquiryID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["JobInquiry_EntryID"] = 0;
                    ViewState["JobInquiry_EntryReferenceID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["SetReadOnlyColumn_JobInquiry"] = true;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ProductID"] = "";

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TProductRate, hlnkHelp);
                    Fill_Combo();

                    //cmbImpressionNo.SelectedValue = Request.QueryString["ImpressionID"].ToString();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(cmbImpressionNo.SelectedValue), Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text), true);
                    //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProductInformation, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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
       
        protected void grdProductInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProductInformation.DataSource = (ViewState["Comments_Detail"] as DataSet);
            }
        }

        protected void grdProductInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            //double varTotalBaseAmount = 0;
            if ((ViewState["Comments_Detail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["Comments_Detail"] as DataSet).Tables[0].Rows)
                {
                    varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdProductInformation_ActualAmount] == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdProductInformation_ActualAmount]);
                }
            }
            e.Result = varTotalAmount;
            ViewState["TotalAmount"] = varTotalAmount;            
        }        
    }
}
