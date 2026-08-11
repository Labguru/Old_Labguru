using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_TJobEntry_SupplierWarrantyInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration    
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdSupplierWarrantyDetail_JobEntryID = "JobEntryID";
        const string pconst_grdSupplierWarrantyDetail_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdSupplierWarrantyDetail_JobEntryNo = "JobEntryNo";
        const string pconst_grdSupplierWarrantyDetail_ProductID = "ProductID";
        const string pconst_grdSupplierWarrantyDetail_ProductCode = "ProductCode";
        const string pconst_grdSupplierWarrantyDetail_Product = "Product";
        const string pconst_grdSupplierWarrantyDetail_WarrantyCardNo = "WarrantyCardNo";
        const string pconst_grdSupplierWarrantyDetail_Remark = "Remark";

        const int pconst_grdSupplierWarrantyDetail_ColIndex_JobEntryID = 0;
        const int pconst_grdSupplierWarrantyDetail_ColIndex_JobEntryReferenceID = 1;
        const int pconst_grdSupplierWarrantyDetail_ColIndex_JobEntryNo = 2;
        const int pconst_grdSupplierWarrantyDetail_ColIndex_ProductID = 3;
        const int pconst_grdSupplierWarrantyDetail_ColIndex_ProductCode = 4;
        const int pconst_grdSupplierWarrantyDetail_ColIndex_Product = 5;
        const int pconst_grdSupplierWarrantyDetail_ColIndex_WarrantyCardNo = 6;
        const int pconst_grdSupplierWarrantyDetail_ColIndex_Remark = 7;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString()); ;
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSupplierWarrantyDetail.DataSource = (DataSet)Session["PP_TSupplierWarranty_Detail"];
                    grdSupplierWarrantyDetail.VirtualItemCount = (Session["PP_TSupplierWarranty_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdSupplierWarrantyDetail.CurrentPageIndex = 0;
                    grdSupplierWarrantyDetail.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSupplierWarrantyDetail);
                    Session["PP_TSupplierWarranty_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_TSupplierWarranty_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_SupplierWarranty_Detail_Information(Convert.ToInt32(ViewState["JobEntryID"]),
                    Convert.ToInt32(ViewState["JobEntryReferenceID"]), out SQL_MyDataAdapter);

                    Session["PP_TSupplierWarranty_DataAdapter"] = SQL_MyDataAdapter;
                    Session["PP_TSupplierWarranty_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TSupplierWarranty_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch(Exception)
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Comments_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["JobEntryID"] = Request.QueryString["JobEntryID"];
                    ViewState["JobEntryReferenceID"] = Request.QueryString["JobEntryReferenceID"];
                     
                    
                    ViewState["Set_Edit_Delete_Column"] = true;
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_JobEntryProduct, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["JobEntryReferenceID"]));

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, hlnkHelp);
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(false);

                    //Set_Validator_Error_Message();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    lblScreenInformation.Text = lblScreenInformation.Text + " for " + Convert.ToString(Request.QueryString["ImpressionNo"]);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_TSupplierWarranty_Detail"] != null))
            {
                
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)Session["PP_TComments_DataSet"];

                        //*** Screen wise changes for parameters                    
                        varError_Number = objWS_ProductionPlanning.PP_TJobEntry_SupplierWarranty_Save_Detail_Information(
                        Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["JobEntryReferenceID"]), objLogin_Information.LoginUserID, 
                        (Session["PP_TSupplierWarranty_Detail"] as DataSet));
                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(false);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    }

                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TSupplierWarranty_Detail"];

                for (int i = 0; i < grdSupplierWarrantyDetail.Items.Count; i++)
                {
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"] = true;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierWarrantyDetail_WarrantyCardNo] = (grdSupplierWarrantyDetail.Items[i][pconst_grdSupplierWarrantyDetail_WarrantyCardNo].Controls[0] as TextBox).Text.Trim();
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierWarrantyDetail_Remark] = (grdSupplierWarrantyDetail.Items[i][pconst_grdSupplierWarrantyDetail_Remark].Controls[0] as TextBox).Text.Trim();
                   
                }

                Session["PP_TSupplierWarranty_Detail"] = SQL_MyDataSet_Detail_Information;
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
                        // BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments);
                        Session.Remove("PP_TSupplierWarranty_Detail");
                        //Session.Remove("Login_Information");
                        Session.Remove("PP_TSupplierWarranty_Detail_Original");
                        Session.Remove("PP_TSupplierWarranty_DataAdapter");
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }
        }

        protected void grdSupplierWarrantyDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSupplierWarrantyDetail.Items.Count; i++)
                {
                    grdSupplierWarrantyDetail.Items[i].Edit = true;
                    //BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTeethCouponDetail, (Session["PP_TApplyCoupon_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TComments], pconst_grdTeethCouponDetail_Edit, pconst_grdTeethCouponDetail_Delete, i);
                }
                grdSupplierWarrantyDetail.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdSupplierWarrantyDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            //if (e.RebindReason == GridRebindReason.ExplicitRebind)
            //{
            //    grdSupplierWarrantyDetail.DataSource = (DataSet)Session["PP_TSupplierWarranty_Detail"];
            //}
        }

        protected void grdSupplierWarrantyDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
        }
        protected void grdSupplierWarrantyDetail_ItemCommand(object source, GridCommandEventArgs e)
        {        
        }
        protected void grdSupplierWarrantyDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSupplierWarrantyDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSupplierWarrantyDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }
        protected void grdSupplierWarrantyDetail_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdSupplierWarrantyDetail.EditItems.Count != 0) || (grdSupplierWarrantyDetail.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdSupplierWarrantyDetail.Rebind();
        }
       
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}