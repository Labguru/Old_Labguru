
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;

namespace DentaSoft.HR1
{
    public partial class pg_HR_TPointsAdjustment_WithProcess : System.Web.UI.Page
    {

        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdBlankSpace = "&nbsp;";

        const string pconst_grdPointsAdjustmentWithProcess_Edit = "Edit";
        const string pconst_grdPointsAdjustmentWithProcess_Delete = "Delete";
        const string pconst_grdPointsAdjustmentWithProcess_PointsAdjustment_WithProcessID = "PointsAdjustment_WithProcessID";
        const string pconst_grdPointsAdjustmentWithProcess_Date = "Date#";
        const string pconst_grdPointsAdjustmentWithProcess_JobEntryID = "JobEntryID";
        const string pconst_grdPointsAdjustmentWithProcess_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdPointsAdjustmentWithProcess_JobEntryNo = "JobEntryNo#";
        const string pconst_grdPointsAdjustmentWithProcess_ProcessID = "ProcessID#";
        const string pconst_grdPointsAdjustmentWithProcess_EmployeeID = "EmployeeID#";
        const string pconst_grdPointsAdjustmentWithProcess_Code = "Code";
        const string pconst_grdPointsAdjustmentWithProcess_Employee = "Employee";
        const string pconst_grdPointsAdjustmentWithProcess_Type = "Type#";
        const string pconst_grdPointsAdjustmentWithProcess_Point = "Point#";
        const string pconst_grdPointsAdjustmentWithProcess_Remark = "Remark";
        const string pconst_grdPointsAdjustmentWithProcess_CreatedBy = "CreatedBy";
        const string pconst_grdPointsAdjustmentWithProcess_CreationDate = "CreationDate";
        const string pconst_grdPointsAdjustmentWithProcess_ModifyByID = "ModifyBy";
        const string pconst_grdPointsAdjustmentWithProcess_ModificationDate = "ModificationDate";

        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_Edit = 0;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_Delete = 1;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_PointsAdjustment_WithProcessID = 2;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_Date = 3;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_JobEntryID = 4;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_JobEntryReferenceID = 5;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_JobEntryNo = 6;
        const int pconst_grdPointsAdjustmentWithProces_ColIndex_ProcessID = 7;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_EmployeeID = 8;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_Code = 9;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_Employee = 10;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_Type = 11;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_Point = 12;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_Remark = 13;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_CreatedBy = 14;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_CreationDate = 15;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_ModifyByID = 16;
        const int pconst_grdPointsAdjustmentWithProcess_ColIndex_ModificationDate = 17;


        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_HR_PointsAdjustmentWithProcess"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_HR_PointsAdjustmentWithProcess"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Clear_Page_Control()
        {
            try
            {


                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Grid_Common_Function.Clear_Grid(grdPointsAdjustmentWithProcess);
                (ViewState["HR_PointsAdjWithProcess"] as DataSet).Tables[0].Rows.Clear();
                grdPointsAdjustmentWithProcess.DataSource = ViewState["HR_PointsAdjWithProcess"] as DataSet;
                grdPointsAdjustmentWithProcess.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_TPointsAdjustment_WithProcess)] = null;
                BL_Common.Grid_Common_Function.Clear_Grid(grdPointsAdjustmentWithProcess);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_TPointsAdjustment_WithProcess, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_HR_PointsAdjustmentWithProcess"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    dtpDate.SelectedDate = System.DateTime.Now;
                    Set_Operation_Button();
                    btnGetDetails_Click(null, null);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();




                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = objWS_HR.Search_TPointsAdjustment_WithProcess(
                    Convert.ToString(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue),
                    Convert.ToDateTime(dtpDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDate.SelectedDate)
                     );
                ViewState["HR_PointsAdjWithProcess"] = Sql_MyDataSet;
                grdPointsAdjustmentWithProcess.DataSource = ViewState["HR_PointsAdjWithProcess"];
                grdPointsAdjustmentWithProcess.DataBind();
                ViewState["Set_Edit_Delete_Column"] = true;
                if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDate);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDate);
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(bool varbtn)
        {
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPointsAdjustmentWithProcess, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            try
            {
                if (varbtn)
                {

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_PointsAdjWithProcess"] as DataSet).Tables[0], pconst_grdPointsAdjustmentWithProcess_Code, pconst_grdPointsAdjustmentWithProcess_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPointsAdjustmentWithProcess);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdPointsAdjustmentWithProcess, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["HR_PointsAdjWithProcess"] as DataSet).Tables[0], pconst_grdPointsAdjustmentWithProcess_ColIndex_PointsAdjustment_WithProcessID, pconst_grdPointsAdjustmentWithProcess_ColIndex_Delete, false, pconst_grdPointsAdjustmentWithProcess_ColIndex_Date, pconst_grdPointsAdjustmentWithProcess_ColIndex_JobEntryNo, pconst_grdPointsAdjustmentWithProces_ColIndex_ProcessID, pconst_grdPointsAdjustmentWithProcess_ColIndex_EmployeeID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPointsAdjustmentWithProcess);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    DataSet dsAdj = (ViewState["HR_PointsAdjWithProcess"] as DataSet);
                    if (dsAdj != null)
                    {
                        for (int i = 0; i < dsAdj.Tables[0].Rows.Count; i++)
                        {
                            if(((Convert.ToInt32(dsAdj.Tables[0].Rows[i]["PointsAdjustment_WithProcessID"]) == 0) && (Convert.ToBoolean(dsAdj.Tables[0].Rows[i]["Delete"]) == false))
                                ||
                                ((Convert.ToInt32(dsAdj.Tables[0].Rows[i]["PointsAdjustment_WithProcessID"].ToString()) != 0) && (Convert.ToBoolean(dsAdj.Tables[0].Rows[i]["Edit"]) == true))
                                )
                            {

                                bool varIsTechnicianPointExists;
                                string varErrorMsg = "";

                                DateTime dt= Convert.ToDateTime(dsAdj.Tables[0].Rows[i]["Date"].ToString() == "" ? null : dsAdj.Tables[0].Rows[i]["Date"]);
                                varIsTechnicianPointExists = new BL_Common.Form_Common_Method().IsTechnicianPointExists(dt, Convert.ToInt32(dsAdj.Tables[0].Rows[i]["EmployeeID"]), Convert.ToInt32(dsAdj.Tables[0].Rows[i]["ProcessID"]),0, out varErrorMsg);

                                if (varErrorMsg == "" && varIsTechnicianPointExists == false)
                                {
                                    ajxmngr.Alert("Record not found for selected Employee, Date and Process");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPointsAdjustmentWithProcess, i, pconst_grdPointsAdjustmentWithProcess_Date, true);
                                    
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                else if (varErrorMsg != "")
                                {
                                    
                                    ajxmngr.Alert(varErrorMsg);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                 
                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varID = 0;
                    WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                    objWS_HR = new WS_MetaCube.WS_HR();
                    DataSet Sql_MyDataSet = new DataSet();
                    try
                    {
                        varID = objWS_HR.Save_PointsAdjustment_WithProcess_Information(Session, (ViewState["HR_PointsAdjWithProcess"] as DataSet), objLogin_Information.LoginUserID);
                        if (varID == 0)
                        {
                            btnGetDetails_Click(null, null);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                    //$$$ If Screen is in edit mode then update record
                }
            }
        }

        protected void grdPointsAdjustmentWithProcess_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdPointsAdjustmentWithProcess_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdPointsAdjustmentWithProcess.Columns[pconst_grdPointsAdjustmentWithProcess_ColIndex_Code].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPointsAdjustmentWithProcess_Code.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPointsAdjustmentWithProcess.ID);

                ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
                ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbProcess_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdFamilyDetail_RelationUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdFamilyDetail.ID);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM, ((e.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPointsAdjustmentWithProcess_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPointsAdjustmentWithProcess.ID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM));
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_PointsAdjWithProcess"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdPointsAdjustmentWithProcess.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdPointsAdjustmentWithProcess.ID)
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
                                if (e.Item.OwnerGridID == grdPointsAdjustmentWithProcess.ID)
                                {
                                    DataSet_Row[pconst_grdPointsAdjustmentWithProcess_Delete] = false;

                                    if (BL_Common.Form_Common_Method.Check_AdjustmentEmployeeCode(Convert.ToInt32(DataSet_Row.ItemArray[pconst_grdPointsAdjustmentWithProcess_ColIndex_EmployeeID]), Convert.ToDateTime(DataSet_Row.ItemArray[pconst_grdPointsAdjustmentWithProcess_ColIndex_Date]), 1))
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Record Already Exist For Selected Employee & Date, kindly Search The Record");
                                        ViewState["HR_PointsAdjWithProcess"] = SQL_MyDataSet_Detail_Information;
                                        return;


                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);


                                    }
                                }

                                ViewState["HR_PointsAdjWithProcess"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdPointsAdjustmentWithProcess.ID)
                                {
                                    DataSet_Row[pconst_grdPointsAdjustmentWithProcess_Edit] = true;
                                }
                                ViewState["HR_PointsAdjWithProcess"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdPointsAdjustmentWithProcess.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_PointsAdjWithProcess"];
                    if (e.Item.OwnerGridID == grdPointsAdjustmentWithProcess.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPointsAdjustmentWithProcess_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPointsAdjustmentWithProcess_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPointsAdjustmentWithProcess_Delete].ToString()));
                        ViewState["HR_PointsAdjWithProcess"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                //lblMessage.Text = ex.Message;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdPointsAdjustmentWithProcess_Date)
                {
                    ajxmngr.Alert("Please Select Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPointsAdjustmentWithProcess, varItemIndex, pconst_grdPointsAdjustmentWithProcess_Date, false);
                }
                if (varColumnUniqueName == pconst_grdPointsAdjustmentWithProcess_JobEntryNo)
                {
                    ajxmngr.Alert("Please Provide Imp. No.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPointsAdjustmentWithProcess, varItemIndex, pconst_grdPointsAdjustmentWithProcess_JobEntryNo, false);
                }
                if (varColumnUniqueName == pconst_grdPointsAdjustmentWithProcess_ProcessID)
                {
                    ajxmngr.Alert("Please Select Process.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPointsAdjustmentWithProcess, varItemIndex, pconst_grdPointsAdjustmentWithProcess_ProcessID, false);
                }
                if (varColumnUniqueName == pconst_grdPointsAdjustmentWithProcess_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPointsAdjustmentWithProcess, varItemIndex, pconst_grdPointsAdjustmentWithProcess_Code, false);
                }

                if (varColumnUniqueName == pconst_grdPointsAdjustmentWithProcess_Type)
                {
                    ajxmngr.Alert("Please Select Type.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPointsAdjustmentWithProcess, varItemIndex, pconst_grdPointsAdjustmentWithProcess_Type, false);
                }
                if (varColumnUniqueName == pconst_grdPointsAdjustmentWithProcess_Point)
                {
                    ajxmngr.Alert("Please Provide Point.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPointsAdjustmentWithProcess, varItemIndex, pconst_grdPointsAdjustmentWithProcess_Point, false);
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        protected void grdPointsAdjustmentWithProcess_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPointsAdjustmentWithProcess.DataSource = (ViewState["HR_PointsAdjWithProcess"] as DataSet);
            }
        }

        protected void grdPointsAdjustmentWithProcess_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPointsAdjustmentWithProcess, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdPointsAdjustmentWithProcess);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdPointsAdjustmentWithProcess_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPointsAdjustmentWithProcess_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPointsAdjustmentWithProcess_Date].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grdPointsAdjustmentWithProcess_Date].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";

                if ((item[pconst_grdPointsAdjustmentWithProcess_Date].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item[pconst_grdPointsAdjustmentWithProcess_Date].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now.Date;
                }

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPointsAdjustmentWithProcess, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdPointsAdjustmentWithProcess_JobEntryID].Controls[0] as TextBox), (item[pconst_grdPointsAdjustmentWithProcess_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdPointsAdjustmentWithProcess_ItemCommand(object source, GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            //{
            //    if ((grdPointsAdjustmentWithProcess.Items[e.Item.ItemIndex][pconst_grdPointsAdjustmentWithProcess_PointsAdjustment_WithOutProcessID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdPointsAdjustmentWithProcess.Items[e.Item.ItemIndex][pconst_grdPointsAdjustmentWithProcess_PointsAdjustment_WithOutProcessID].Text != pconst_grdBlankSpace)
            //         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
            //    {
            //        e.Canceled = true;
            //        ajxmngr.Alert("Edit/Delete Not Allowed.");
            //        return;
            //    }
            //}




            hdfSearchComponent.Value = "";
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

                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdPointsAdjustmentWithProcess.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_PointsAdjWithProcess"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdPointsAdjustmentWithProcess.EditItems.Count != 0) || (grdPointsAdjustmentWithProcess.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdPointsAdjustmentWithProcess.Rebind();
                    }
                }
            }
        }

        protected void grdPointsAdjustmentWithProcess_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPointsAdjustmentWithProcess.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPointsAdjustmentWithProcess, (ViewState["HR_PointsAdjWithProcess"] as DataSet).Tables[0], pconst_grdPointsAdjustmentWithProcess_Edit, pconst_grdPointsAdjustmentWithProcess_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;

            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_TPointsAdjustment_WithProcess);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {

                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdPointsAdjustmentWithProcess.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPointsAdjustmentWithProcess_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdPointsAdjustmentWithProcess_Code)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        Session["grdPointsAdjustmentWithProcess_Row"] = null;

                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Type].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Employee].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdPointsAdjustmentWithProcess_Row"] = null;
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_TPointsAdjustment_WithProcess:
                                        {
                                            if (varSearchComponent_Grid[2] == grdPointsAdjustmentWithProcess.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPointsAdjustmentWithProcess_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdPointsAdjustmentWithProcess_JobEntryNo)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryReferenceID].Controls[0] as RadNumericTextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox));
                                                    }
                                                }
                                            }
                                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                            hdfSoftwareSubComponentID.Value = "";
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDate);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPointsAdjustmentWithProcess_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdPointsAdjustmentWithProcess_Row"];
            }
        }

        protected void dsType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_AllowanceAdjustment_Fields, 3);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPointsAdjustmentWithProcess_Code.ToString()), out My_DataRow,
                     (byte)BL_Common.Common.Enum_SituationID.Ten, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                   );  //change Enum_SituationID.Forteen----Enum_SituationID.Ten (Rupesh)
            (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_Type].Controls[0] as RadComboBox));

            }
        }

        protected void btnSearchComponent_Click1(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPointsAdjustmentWithProcess_Row"];
            ViewState["ImageButtonClicked"] = true;
            string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

            if (hdfSearchComponent.Value != "")
            {
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox), e);
                }
                if (e1 != null && varGridSearchComponent[1] == HttpUtility.UrlEncode(pconst_grdPointsAdjustmentWithProcess_JobEntryNo))
                {
                    txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox), e);
                }
            }
        }


        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if ((sender as TextBox).Text.ToString() == "")
            {
                ajxmngr.Alert("Please Provide Job Entry No");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox));
                return;
            }
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_TPointsAdjustment_WithProcess,
              (sender as TextBox).Text.ToString(),
               false,
               Convert.ToBoolean(ViewState["ImageButtonClicked"]),
                 HttpUtility.UrlEncode(pconst_grdPointsAdjustmentWithProcess_JobEntryNo.ToString()),
                out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["JobEntryNo"].ToString();
            (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
            string varProcessIDs = My_DataRow["ProcessIDs"].ToString();
            if (varProcessIDs != "")
            {
                var varIDs = varProcessIDs.ToString().Split(',');
                for (int i = 0; i < (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox).Items.Count; i++)
                {
                    if (!varIDs.Contains((varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox).Items[i].Value))
                    {
                        (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox).Items[i].Visible = false;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox).Items[i].Visible = true;
                    }
                }
            }

            if ((varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_JobEntryNo].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as RadComboBox));
            }
        }

        protected void dsProcess_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPointsAdjustmentWithProcess_Row"];
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, 0, 1);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPointsAdjustmentWithProcess_ProcessID].Controls[0] as TextBox));
            }
        }

        protected void cmbProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (sender as RadComboBox).SelectedItem == null)
            {
                (sender as RadComboBox).Text = "";
                (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ajxmngr.Alert("Please Select Proper Process ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdPointsAdjustmentWithProcess_Code].Controls[0] as TextBox));
            }

        }

    }
}

