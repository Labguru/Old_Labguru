using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_HR_TOTForm_Bulk : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        const byte pconstDataSet_Table_OTFormBulk = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdOTFormBulk_Select = "Select";
        const string pconst_grdOTFormBulk_Edit = "Edit";
        const string pconst_grdOTFormBulk_Delete = "Delete";
        const string pconst_grdOTFormBulk_TransactionNo = "TransactionNo";
        const string pconst_grdOTFormBulk_Date = "Date";
        const string pconst_grdOTFormBulk_EmployeeID = "EmployeeID";
        const string pconst_grdOTFormBulk_EmployeeCode = "EmployeeCode";
        const string pconst_grdOTFormBulk_Employee = "Employee";
        const string pconst_grdOTFormBulk_DepartmentID = "DepartmentID";
        const string pconst_grdOTFormBulk_Department = "Department";
        const string pconst_grdOTFormBulk_DepartmentCode = "DepartmentCode";
        const string pconst_grdOTFormBulk_TotalUnitNormalTime = "TotalUnitNormalTime";
        const string pconst_grdOTFormBulk_TotalUnitOverTime = "TotalUnitOverTime";
        const string pconst_grdOTFormBulk_TimeIn = "TimeIn";
        const string pconst_grdOTFormBulk_TimeOut = "TimeOut";
        const string pconst_grdOTFormBulk_ExtraHrs = "ExtraHrs";
        const string pconst_grdOTFormBulk_TotalTime = "TotalTime";
        const string pconst_grdOTFormBulk_OTHrs = "OTHrs";
        const string pconst_grdOTFormBulk_Applicable_For = "Applicable_For";

        //*** Changes required grid column index constants
        const int pconst_grdOTFormBulk_ColIndex_Edit = 0;
        const int pconst_grdOTFormBulk_ColIndex_Delete = 1;
        const int pconst_grdOTFormBulk_ColIndex_TransactionNo = 3;
        const int pconst_grdOTFormBulk_ColIndex_EmployeeID = 4;
        const int pconst_grdOTFormBulk_ColIndex_EmployeeCode = 5;
        const int pconst_grdOTFormBulk_ColIndex_Employee = 6;
        const int pconst_grdOTFormBulk_ColIndex_DepartmentID = 7;
        const int pconst_grdOTFormBulk_ColIndex_Department = 8;
        const int pconst_grdOTFormBulk_ColIndex_DepartmentCode = 9;
        const int pconst_grdOTFormBulk_ColIndex_TotalUnitNormalTime = 10;
        const int pconst_grdOTFormBulk_ColIndex_TotalUnitOverTime = 11;
        const int pconst_grdOTFormBulk_ColIndex_TimeIn = 12;
        const int pconst_grdOTFormBulk_ColIndex_TimeOut = 13;
        const int pconst_grdOTFormBulk_ColIndex_ExtraHrs = 14;
        const int pconst_grdOTFormBulk_ColIndex_TotalTime = 15;
        const int pconst_grdOTFormBulk_ColIndex_OTHrs = 16;



        #endregion
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_TOTForm_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_TOTForm_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, string varEmployeeCode_Split, int varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                // BL_Common.Grid_Common_Function.Clear_Grid(grdOTFormBulk);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOTFormBulk);
                    Session["HR_TOTForm_Bulk_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["HR_TOTForm_Bulk_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DateTime vardate;
                    if (cmbDuration.SelectedValue == "2")
                    {
                        vardate = objLogin_Information.NullDate;
                    }
                    else
                    {
                        vardate = Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate);
                    }

                    SQL_MyDataSet_Detail_Information = objWS_HR.Search_TOTForm_Bulk(vardate
                    , Convert.ToByte(cmbOTType.SelectedValue)
                    , Convert.ToString(txtEmployeeCode.Text.Trim()),
                    Convert.ToInt32(cmblocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmblocation.SelectedValue),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    varEmployeeCode_Split, varSituationID,
                    Convert.ToInt32(cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue),
                    Convert.ToInt32((cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text)
                    , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                    Session["HR_TOTForm_Bulk_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_TOTForm_Bulk_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found !!!");
                        grdOTFormBulk.DataSource = (DataSet)Session["HR_TOTForm_Bulk_Detail"];
                        grdOTFormBulk.VirtualItemCount = (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows.Count;
                        grdOTFormBulk.DataBind();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception e)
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

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, string varEmployeeCode, int varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varEmployeeCode, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOTFormBulk.DataSource = (DataSet)Session["HR_TOTForm_Bulk_Detail"];
                    grdOTFormBulk.VirtualItemCount = (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdOTFormBulk.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                throw ex;
            }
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
                    SQL_MyScreenInitialInformation_DataSet =   objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TOT_Form_Bulk, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_TOTForm_Bulk_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate;
                    Set_Grid_Value_From_DataSet(true, "", 0);
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                   // BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Payroll);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (chkIsApproveByRM.Checked && txtApproveByRM.Text == "")
                {
                    ajxmngr.Alert("Please provide Approve By RM");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByRM);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkIsApproveByHR.Checked && txtApproveByHR.Text == "")
                {
                    ajxmngr.Alert("Please provide Approve By HR");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByHR);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[pconstDataSet_Table_OTFormBulk], pconst_grdOTFormBulk_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOTFormBulk);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["HR_TOTForm_Bulk_Detail"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        int varError_Number = 0;
                        objWS_HR = new WS_MetaCube.WS_HR();
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        DataSet My_DataSet_CustomerInvoice = (Session["HR_TOTForm_Bulk_Detail"] as DataSet);

                        string varEmployeeCode = "";
                        try
                        {
                            varError_Number = objWS_HR.Save_TOTForm_Bulk
                                (Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToByte(cmbOTType.SelectedValue), Convert.ToBoolean(chkIsApproveByRM.Checked),
                                Convert.ToInt32((hdfApproveByRMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfApproveByRMID.Value)),
                                Convert.ToBoolean(chkIsApproveByHR.Checked), Convert.ToInt32((hdfApproveByHRID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfApproveByHRID.Value)),
                                true, objLogin_Information.LoginUserID, (DataSet)Session["HR_TOTForm_Bulk_Detail"]);
                            if (varError_Number == 0)
                            {

                                //DataView view = new DataView((Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0]);
                                //DataTable distinctValues = view.ToTable(true, "EmployeeCode");
                                for (int i = 0; i < (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                                {
                                    if (Convert.ToBoolean((Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows[i]["Select"]) == true)
                                    {
                                        if (varEmployeeCode == "")
                                        {
                                            varEmployeeCode += ((Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows[i]["EmployeeCode"]).ToString();
                                        }
                                        else
                                        {
                                            varEmployeeCode += "," + ((Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows[i]["EmployeeCode"]).ToString();
                                        }
                                    }
                                }
                                lblMessage.Text = ("Record Inserted Successfully");
                                ajxmngr.Alert("Record Inserted Successfully");
                                Set_Grid_Value_From_DataSet(false, varEmployeeCode, 1);
                                btnSave.Enabled = false;
                                btnGetDetails.Enabled = false;
                                txtEmployeeCode.ReadOnly = true;
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(true, "", 0);
                chkIsApproveByRM.Checked = false;
                hdfApproveByHRID.Value = "";
                txtApproveByRM.Text = "";
                txtApproveByRMDescription.Text = "";
                txtApproveByRM.Enabled = false;
                imgbtnApproveByRM.Enabled = false;
                cmblocation.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbMonth.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDuration_SelectedIndexChanged(null, null);
                txtEmployeeCode.ReadOnly = false;
                chkIsApproveByHR.Checked = false;
                hdfApproveByRMID.Value = "";
                txtApproveByHR.Text = "";
                txtApproveByHRDescription.Text = "";
                txtApproveByHR.Enabled = false;
                imgbtnApproveByHR.Enabled = false;
                Set_Operation_Button();
                btnSave.Enabled = true;
                btnGetDetails.Enabled = true;
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        #region Grid Related code

        protected void grdOTFormBulk_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdOTFormBulk_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOTFormBulk.DataSource = (DataSet)Session["HR_TOTForm_Bulk_Detail"];
            }
        }

        protected void grdOTFormBulk_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOTFormBulk, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[grdOTFormBulk.Columns[pconst_grdOTFormBulk_ColIndex_TimeIn].UniqueName].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "HH:mm:ss";
                (item[grdOTFormBulk.Columns[pconst_grdOTFormBulk_ColIndex_TimeOut].UniqueName].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "HH:mm:ss";
            }
        }

        protected void grdOTFormBulk_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdOTFormBulk_Row"] = e;
            }
        }

        protected void grdOTFormBulk_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_TOTForm_Bulk_Detail"] = null;
                Session["HR_TOTForm_Bulk_Detail"] = (Session["HR_TOTForm_Bulk_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column"] = true;
            }
        }


        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TOTForm_Bulk_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OTFormBulk].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OTFormBulk].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            DataSet_Row[pconst_grdOTFormBulk_Edit] = true;
                            Session["HR_TOTForm_Bulk_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TOTForm_Bulk_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OTFormBulk].Rows[e.Item.ItemIndex][pconst_grdOTFormBulk_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OTFormBulk].Rows[e.Item.ItemIndex][pconst_grdOTFormBulk_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OTFormBulk].Rows[e.Item.ItemIndex][pconst_grdOTFormBulk_Delete].ToString()));
                    Session["HR_TOTForm_Bulk_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            //Exit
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TOT_Form_Bulk);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                        if (varSearchComponent[2].ToString() == txtApproveByRM.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfApproveByRMID);
                                            varControlArrayList.Add(txtApproveByRM);
                                            varControlArrayList.Add(txtApproveByRMDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            if (hdfApproveByRMID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByRM);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByHR);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtApproveByHR.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfApproveByHRID);
                                            varControlArrayList.Add(txtApproveByHR);
                                            varControlArrayList.Add(txtApproveByHRDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            if (hdfApproveByHRID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByHR);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }

                    }
                    break;
            }
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtApproveByRM, txtApproveByRM.ID, imgbtnApproveByRM.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtApproveByHR, txtApproveByHR.ID, imgbtnApproveByHR.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
        }

        #endregion


        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbDuration.SelectedValue == "1" && dtpStartingDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Select Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }

            if (cmbDuration.SelectedValue == "2" && cmbMonth.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("Please select Month.");
                txtEmployeeCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }
            Set_Grid_Value_From_DataSet(false, "", 0);
        }

        protected void grdOTFormBulk_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }

        protected void grdOTFormBulk_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["HR_TOTForm_Bulk_Detail"] != null)
                {
                    foreach (DataRow row in (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdOTFormBulk_Select] = true;
                    }
                }
                foreach (GridDataItem dataItem in grdOTFormBulk.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (Session["HR_TOTForm_Bulk_Detail"] != null)
                {
                    foreach (DataRow row in (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdOTFormBulk_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdOTFormBulk.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
        }

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (Session["HR_TOTForm_Bulk_Detail"] as DataSet);
                for (int i = 0; i < grdOTFormBulk.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdOTFormBulk.PageSize * grdOTFormBulk.CurrentPageIndex) + i][pconst_grdOTFormBulk_Select] = (grdOTFormBulk.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["HR_TOTForm_Bulk_Detail"] = SQL_MyDataSet_Detail_Information;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void grdOTFormBulk_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdOTFormBulk.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }
        protected void chkIsApproveByRM_CheckedChanged(object sender, EventArgs e)
        {
            txtApproveByRM.Text = "";
            txtApproveByRMDescription.Text = "";
            hdfApproveByRMID.Value = "";
            if (chkIsApproveByRM.Checked)
            {
                txtApproveByRM.Enabled = true;
                imgbtnApproveByRM.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByRM);
            }
            else
            {
                txtApproveByRM.Enabled = false;
                imgbtnApproveByRM.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByHR);
            }
        }
        protected void chkIsApproveByHR_CheckedChanged(object sender, EventArgs e)
        {
            txtApproveByHR.Text = "";
            txtApproveByHRDescription.Text = "";
            hdfApproveByHRID.Value = "";
            if (chkIsApproveByHR.Checked)
            {
                txtApproveByHR.Enabled = true;
                imgbtnApproveByHR.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByHR);
            }
            else
            {
                txtApproveByHR.Enabled = false;
                imgbtnApproveByHR.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void imgbtnApproveByRM_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtApproveByRM_TextChanged(sender, e);
        }

        protected void txtApproveByRM_TextChanged(object sender, EventArgs e)
        {
            if (chkIsApproveByRM.Checked == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByRM);
                ajxmngr.Alert("Please tick IsApprove By RM.");
                return;
            }
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtApproveByRM.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByRM.ID, out My_DataRow);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtApproveByRM.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByRM.ID, out My_DataRow
                             //0, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0
                             , (byte)BL_Common.Common.Enum_SituationID.None, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                             );
            ViewState["ImageButtonClicked"] = false;
            hdfApproveByRMID.Value = My_DataRow["ID"].ToString();
            txtApproveByRM.Text = My_DataRow["Code"].ToString();
            txtApproveByRMDescription.Text = My_DataRow["Description"].ToString();
            if (txtApproveByRM.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByHR);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByRM);
            }
        }

        protected void imgbtnApproveByHR_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtApproveByHR_TextChanged(sender, e);
        }

        protected void txtApproveByHR_TextChanged(object sender, EventArgs e)
        {
            if (chkIsApproveByHR.Checked == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByHR);
                ajxmngr.Alert("Please tick IsApprove By HR.");
                return;
            }
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtApproveByHR.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByHR.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtApproveByHR.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByHR.ID, out My_DataRow
  //0, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0
  , (byte)BL_Common.Common.Enum_SituationID.Twelve, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
  );
            ViewState["ImageButtonClicked"] = false;
            hdfApproveByHRID.Value = My_DataRow["ID"].ToString();
            txtApproveByHR.Text = My_DataRow["Code"].ToString();
            txtApproveByHRDescription.Text = My_DataRow["Description"].ToString();
            if (txtApproveByHR.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByHR);
            }
        }

        protected void cmbOTType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Grid_Value_From_DataSet(false, "", 0);
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (cmbDuration.SelectedValue == "1" && dtpStartingDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Select Date.");
                txtEmployeeCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }
            if (txtEmployeeCode.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Provide Employee Code.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            if (cmbDuration.SelectedValue == "2" && cmbMonth.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("Please select Month.");
                txtEmployeeCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }
            //if (cmbDuration.SelectedValue == "2" && cmbMonth.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            if ((Session["HR_TOTForm_Bulk_Detail"] as DataSet) != null)
            {
                //DataRow[] drExisting = (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Select("EmployeeCode = '" + txtEmployeeCode.Text.Trim() + "' and Select = true");
                DataRow[] drExisting = (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Select("EmployeeCode = '" + txtEmployeeCode.Text.Trim() + "'");
                if (drExisting.Length > 0)
                {
                    txtEmployeeCode.Text = "";
                    ajxmngr.Alert("Provided Employee Code. already exists.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    return;
                }
            }
            //}
            objWS_HR = new WS_MetaCube.WS_HR();
            DataSet ds = new DataSet();
            //*** Screen wise changes for parameter 
            DateTime vardate;
            if (cmbDuration.SelectedValue == "2")
            {
                vardate = objLogin_Information.NullDate;
            }
            else
            {
                vardate = Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate);
            }
            ds = objWS_HR.Search_TOTForm_Bulk(vardate, Convert.ToByte(cmbOTType.SelectedValue), Convert.ToString(txtEmployeeCode.Text.Trim())
                , Convert.ToInt32(cmblocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmblocation.SelectedValue),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", 0, Convert.ToInt32(cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue),
                    Convert.ToInt32((cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text)
                    , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DataRow dr = (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].NewRow();
                    dr["Select"] = true;
                    dr["Date"] = ds.Tables[0].Rows[i]["Date"].ToString();
                    dr["EmployeeID"] = ds.Tables[0].Rows[i]["EmployeeID"].ToString();
                    dr["EmployeeCode"] = ds.Tables[0].Rows[i]["EmployeeCode"].ToString();
                    dr["Employee"] = ds.Tables[0].Rows[i]["Employee"].ToString();
                    dr["DepartmentID"] = ds.Tables[0].Rows[i]["DepartmentID"].ToString();
                    dr["DepartmentCode"] = ds.Tables[0].Rows[i]["DepartmentCode"].ToString();
                    dr["Department"] = ds.Tables[0].Rows[i]["Department"].ToString();
                    dr["TimeIn"] = ds.Tables[0].Rows[i]["TimeIn"].ToString();
                    dr["TimeOut"] = ds.Tables[0].Rows[i]["TimeOut"].ToString();
                    dr["TotalTime"] = ds.Tables[0].Rows[i]["TotalTime"].ToString();
                    dr["TotalUnitsNormalTime"] = ds.Tables[0].Rows[i]["TotalUnitsNormalTime"].ToString();
                    dr["TotalUnitsOverTime"] = ds.Tables[0].Rows[i]["TotalUnitsOverTime"].ToString();
                    dr["OTHrs"] = ds.Tables[0].Rows[i]["OTHrs"].ToString();
                    dr["IsNightShift"] = ds.Tables[0].Rows[i]["IsNightShift"].ToString();
                    dr["ExtraHrs"] = ds.Tables[0].Rows[i]["ExtraHrs"].ToString();
                    dr["Applicable_For"] = ds.Tables[0].Rows[i]["Applicable_For"].ToString();
                    (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows.Add(dr);
                }
                grdOTFormBulk.DataSource = (Session["HR_TOTForm_Bulk_Detail"] as DataSet);
                grdOTFormBulk.VirtualItemCount = (Session["HR_TOTForm_Bulk_Detail"] as DataSet).Tables[0].Rows.Count;
                grdOTFormBulk.DataBind();
                txtEmployeeCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                ViewState["grdOTFormBulk_Row"] = true;
            }
            else
            {
                ajxmngr.Alert("No Record Found !");
                txtEmployeeCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

            }
        }


        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void cmbDuration_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbDuration.SelectedValue == "2")
            {
                lblMonth.Font.Bold = true;
                cmbMonth.Enabled = true;
                Set_Grid_Value_From_DataSet(true, "", 0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            }
            else
            {
                cmbMonth.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbMonth.Enabled = false;
                lblMonth.Font.Bold = false;
                Set_Grid_Value_From_DataSet(true, "", 0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void cmbMonth_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Grid_Value_From_DataSet(true, "", 0);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        }
    }
}