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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TWeightBook : System.Web.UI.Page
    {

        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning;
        const byte pconstDataSet_Table_Common_TWeightBook = 0;
        const byte pconstDataSet_Table_PP_TWeightBook = 0;
        #endregion
        //WS_DentaSoft.WS_Admin objWS_Admin;
        const string pconst_grdCreditCasesInformation_Edit = "Edit";
        const string pconst_grdCreditCasesInformation_Delete = "Delete";
        const string pconst_grdTWeightBook_Value = "AlloyWeight#";
        const string pconst_grdTWeightBook_JobEntryID = "JobEntryID";
        const string pconst_grdTWeightBook_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdWeightBook_JobEntryNo = "JobEntryNo#";

        const string pconst_grdTWeightBook_CustCode = "CustCode";
        const string pconst_grdTWeightBook_CustDescription = "CustDescription";

        const string pconst_grdTWeightBook_RefCustCode = "RefCustCode";
        const string pconst_grdTWeightBook_RefCustDescription = "RefCustDescription";

        const string pconst_grdTWeightBook_OfficeCode = "OfficeCode";
        const string pconst_grdTWeightBook_OfficeDescription = "OfficeDescription";

        const string pconst_grdTWeightBook_ProductCode = "ProductCode";
        const string pconst_grdTWeightBook_ProductDescription = "ProductDescription";

        const string pconst_grdTWeightBook_AlloyCode = "AlloyCode";
        const string pconst_grdTWeightBook_AlloyDescription = "AlloyDescription";

        const string pconst_grdTWeightBook_ProductID = "ProductID";
        const string pconst_grdTWeightBook_WeightBookID = "WeightBookID";

        const string pconst_grdTWeightBook_JobDesignID = "JobDesignID";
        const string pconst_grdTWeightBook_JobDesign = "JobDesign";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    DataSet SearchResult = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TWeightBook_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Grid_Value_From_DataSet(true);

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, 0, 0, 1);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Bothcode, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, 0, 0, 4);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAlloy, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    //grdWeightBook.DataSource = SQL_MyDataSet_Detail_Information;
                    //grdWeightBook.DataBind();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
                }
                finally
                {
                    objLogin_Information = null;
                }
            }
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code
        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdWeightBook);
                if (Search_Detail_Information(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {


                    grdWeightBook.DataSource = (DataSet)ViewState["PP_TWeightBook_DataSet"];
                    grdWeightBook.VirtualItemCount = (ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[pconstDataSet_Table_Common_TWeightBook].Rows.Count;
                    grdWeightBook.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Search_Detail_Information //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdWeightBook);
                    ViewState["PP_TWeightBook_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TWeightBook_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }

                else
                {
                    objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_NumberingSystem_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginReferenceID, 0, varNumberingsystemID);
                    objWSProductionPlanning.PP_TWeightBook_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook,
                        objLogin_Information.LoginOrganizationUnitID,
                        objLogin_Information.LoginCompanyID,
                         Convert.ToInt32(cmbCustomer.SelectedValue),
                         Convert.ToInt32(cmbRefCustomer.SelectedValue),
                         Convert.ToInt32(cmbAlloy.SelectedValue),
                         0, txtImpNo.Text.Trim(),
                         Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                         Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                         out SQL_MyDataSet_Detail_Information);

                    ViewState["PP_TWeightBook_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TWeightBook_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            {
                ArrayList varControlArrayList = new ArrayList();
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook);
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
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {

                                                if (varSearchComponent_Grid[2] == grdWeightBook.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdWeightBook_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdWeightBook_JobEntryNo)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_JobEntryID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox);

                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_CustCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_CustDescription].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_RefCustCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_RefCustDescription].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_OfficeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_OfficeDescription].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_ProductCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_ProductDescription].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_AlloyCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_AlloyDescription].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_ProductID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_JobDesignID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTWeightBook_JobDesign].Controls[0] as TextBox);


                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdTWeightBook_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdTWeightBook_Value].Controls[0] as RadNumericTextBox));
                                                        }

                                                    }
                                                    Session["grdWeightBook_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                }
                                            }
                                        }

                                        break;

                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                        break;
                }
            }
        }

        protected void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            (ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[pconstDataSet_Table_Common_TWeightBook].Rows.Clear();
            grdWeightBook.DataSource = (DataSet)ViewState["PP_TWeightBook_DataSet"];
            grdWeightBook.DataBind();
        }

        protected void cmbRefCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            (ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[pconstDataSet_Table_Common_TWeightBook].Rows.Clear();
            grdWeightBook.DataSource = (DataSet)ViewState["PP_TWeightBook_DataSet"];
            grdWeightBook.DataBind();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[0].Copy();

            dt.Columns.Remove(pconst_grdCreditCasesInformation_Edit);
            dt.Columns.Remove(pconst_grdCreditCasesInformation_Delete);
            dt.Columns.Remove(pconst_grdTWeightBook_WeightBookID);
            dt.Columns.Remove(pconst_grdTWeightBook_JobEntryID);
            dt.Columns.Remove(pconst_grdTWeightBook_JobEntryReferenceID);
            dt.Columns.Remove(pconst_grdTWeightBook_ProductID);

            if ((ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                string FileName = "WeightBook";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                cmbCustomer.SelectedValue = "0";
                cmbCustomer.Text = "";
                cmbRefCustomer.SelectedValue = "0";
                cmbRefCustomer.Text = "";
                txtImpNo.Text = "";
                cmbAlloy.SelectedValue = "0";
                cmbAlloy.Text = "";
                lblMessage.Text = "";
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                if (ViewState["PP_TWeightBook_DataSet"] != null)
                {
                    (ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdWeightBook.DataSource = (ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[0];
                    grdWeightBook.DataBind();
                }
                ViewState["Set_Edit_Delete_Column"] = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(false);
            if ((ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[pconstDataSet_Table_Common_TWeightBook].Rows.Count == 0)
            {
                ajxmngr.Alert("No Records Found.");
                return;
            }
        }

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if ((grdWeightBook.EditItems.Count != 0) || (grdWeightBook.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWeightBook);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[0], pconst_grdWeightBook_JobEntryNo, "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWeightBook);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJobDelivery, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0], pconst_grdJobDelivery_ColIndex_JobDeliveryDetailID, pconst_grdJobDelivery_ColIndex_Delete, false, pconst_grdJobDelivery_ColIndex_JobEntryID, pconst_grdJobDelivery_ColIndex_JobEntryReferenceID, pconst_grdJobDelivery_ColIndex_ProductID, pconst_grdJobDelivery_ColIndex_JobDesignID) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                DataSet ds_result = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;

                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        varError_Number = objWSProductionPlanning.PP_TWeightBook_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook,
                        objLogin_Information.LoginOrganizationUnitID,
                        objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(cmbAlloy.SelectedValue), objLogin_Information.LoginUserID,
                        objLogin_Information.LoginUserID, (ViewState["PP_TWeightBook_DataSet"] as DataSet));


                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            //Clear_Page_Control();
                            Set_Grid_Value_From_DataSet(false);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
                }
                finally
                {
                    objWSProductionPlanning = null;
                }
            }
        }

        protected void grdWeightBook_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                for (int i = 0; i < grdWeightBook.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdWeightBook, (ViewState["PP_TWeightBook_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void grdWeightBook_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdWeightBook.DataSource = (ViewState["PP_TWeightBook_DataSet"] as DataSet);
            }
        }

        protected void grdWeightBook_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdWeightBook, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdWeightBook, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdTWeightBook_CustCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_CustCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_CustDescription].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_CustDescription].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_RefCustCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_RefCustCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_RefCustDescription].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_RefCustDescription].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_OfficeCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_OfficeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_OfficeDescription].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_OfficeDescription].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_ProductDescription].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_ProductDescription].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_AlloyCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_AlloyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_AlloyDescription].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_AlloyDescription].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdTWeightBook_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdTWeightBook_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdWeightBook, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdTWeightBook_Value].Controls[0] as RadNumericTextBox));
            }
        }

        protected void grdWeightBook_ItemCreated(object sender, GridItemEventArgs e)
        {
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    Session["grdWeightBook_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtImpressionNo_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdWeightBook_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWeightBook.ID);

                }
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdWeightBook_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdWeightBook_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                {
                    txtImpressionNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox), e);

                }
            }
        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (hdfOrganizationUnitID.Value != "")
            //{
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            //if (cmbDeliverytype.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer))
            //{
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdWeightBook_JobEntryNo.ToString()), out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbCustomer.SelectedValue),
                 Convert.ToInt32(cmbRefCustomer.SelectedValue), Convert.ToInt32(cmbAlloy.SelectedValue), 1, (sender as TextBox).Text.Trim(), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                 Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate));
            //}
            //else
            //{
            //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdWeightBook_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, "", Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), false, false);
            //}
            (varGridEditableItem[pconst_grdTWeightBook_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryID"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
            (varGridEditableItem[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["JobEntryNo"].ToString();

            (varGridEditableItem[pconst_grdTWeightBook_CustCode].Controls[0] as TextBox).Text = My_DataRow["CustCode"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_CustDescription].Controls[0] as TextBox).Text = My_DataRow["CustDescription"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_RefCustCode].Controls[0] as TextBox).Text = My_DataRow["RefCustCode"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_RefCustDescription].Controls[0] as TextBox).Text = My_DataRow["RefCustDescription"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_OfficeCode].Controls[0] as TextBox).Text = My_DataRow["OfficeCode"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_OfficeDescription].Controls[0] as TextBox).Text = My_DataRow["OfficeDescription"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_ProductDescription].Controls[0] as TextBox).Text = My_DataRow["ProductDescription"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_AlloyCode].Controls[0] as TextBox).Text = My_DataRow["AlloyCode"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_AlloyDescription].Controls[0] as TextBox).Text = My_DataRow["AlloyDescription"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
            (varGridEditableItem[pconst_grdTWeightBook_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();



            if ((varGridEditableItem[pconst_grdTWeightBook_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdWeightBook_JobEntryNo].Controls[0] as TextBox));

            }
            else
            {
                // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "fireCommand_Barcode", "fireCommand_Barcode(" + grdJobDelivery + ", " + varGridEditableItem.ItemIndex + ", " + grdJobDelivery.Items.Count + " );", true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTWeightBook_Value].Controls[0] as RadNumericTextBox));
            }
            ViewState["ImageButtonClicked"] = false;
            //}
            //else
            //{
            //    ajxmngr.Alert((Session["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //}
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdWeightBook_JobEntryNo)
                {
                    ajxmngr.Alert("Please provide Impression No.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWeightBook, varItemIndex, pconst_grdWeightBook_JobEntryNo);
                }

                if (varColumnUniqueName == pconst_grdTWeightBook_Value)
                {
                    ajxmngr.Alert("Please provide Value.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWeightBook, varItemIndex, pconst_grdTWeightBook_Value);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWeightBook);
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TWeightBook_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdWeightBook.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdWeightBook.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdWeightBook.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["Edit"] = false;
                                    DataSet_Row["WeightBookID"] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["PP_TWeightBook_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdWeightBook.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdWeightBook.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["PP_TWeightBook_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdWeightBook.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TWeightBook_DataSet"];
                    if (e.Item.OwnerGridID == grdWeightBook.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["PP_TWeightBook_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdWeightBook_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if ((grdWeightBook.EditItems.Count != 0) && (e.CommandName == RadGrid.EditCommandName))
            {
                e.Canceled = true;
                return;
            }

            //if (cmbCustomer.SelectedValue == "0")
            //{
            //    ajxmngr.Alert("Please select Customer.");
            //    e.Canceled = true;
            //    return;
            //}

            //if (cmbRefCustomer.SelectedValue == "0")
            //{
            //    ajxmngr.Alert("Please select Ref. Customer.");
            //    e.Canceled = true;
            //    return;
            //}


            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Attachment"] = true;
                        grdWeightBook.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdWeightBook.EditItems.Count != 0 || grdWeightBook.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }


                }
            }

        }
    }

}

