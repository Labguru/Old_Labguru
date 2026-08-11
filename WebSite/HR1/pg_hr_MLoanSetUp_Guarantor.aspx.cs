using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.HR1
{
    public partial class pg_hr_MLoanSetUp_Guarantor : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_grdLoanGuarantor = 0;        
        WS_MetaCube.WS_HR objWS_HR;

        //int pvarDataSet_RowCounter;
        const string pconst_grdLoanGuarantor_Edit = "Edit";
        const string pconst_grdLoanGuarantor_Delete = "Delete";
        const string pconst_grdLoanGuarantor_LoanGuarantorID = "LoanGuarantorID";
        const string pconst_grdLoanGuarantor_EmployeeID = "EmployeeID#";
        const string pconst_grdLoanGuarantor_EmployeeCode = "EmployeeCode";
        const string pconst_grdLoanGuarantor_Employee = "Employee";

        const string pconst_grdLoanGuarantor_Remarks = "Remarks";
        const string pconst_grdLoanGuarantor_CreatedBy = "CreatedBy";
        const string pconst_grdLoanGuarantor_CreationDate = "CreationDate";



        ////*** Changes required grid column index constants
        const int pconst_grdLoanGuarantor_ColIndex_Edit = 0;
        const int pconst_grdLoanGuarantor_ColIndex_Delete = 1;
        const int pconst_grdLoanGuarantor_ColIndex_LoanGuarantorID = 2;
        const int pconst_grdLoanGuarantor_ColIndex_EmployeeID = 3;
        const int pconst_grdLoanGuarantor_ColIndex_EmployeeCode = 4;
        const int pconst_grdLoanGuarantor_ColIndex_Employee = 5;
        const int pconst_grdLoanGuarantor_ColIndex_Remarks = 6;
        const int pconst_grdLoanGuarantor_ColIndex_CreatedBy = 7;
        const int pconst_grdLoanGuarantor_ColIndex_CreationDate = 8;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    ViewState["EmployeeID"] = Request.QueryString["EmployeeID"].ToString();
                    ViewState["LoanID"] = Request.QueryString["LoanID"].ToString();
                    ViewState["EmployeeCode"] = Request.QueryString["EmployeeCode"].ToString();
                    ViewState["Employee"] = Request.QueryString["Employee"].ToString();
                    lblScreenInformation.Text = "LOAN GUARANTOR DETAIL FOR EMPLOYEE : " + (ViewState["EmployeeCode"].ToString()).ToUpper() + " - " + (ViewState["Employee"].ToString()).ToUpper();
                    Search_Detail_Information_Grid(Convert.ToInt32(ViewState["LoanID"]), Convert.ToInt32(ViewState["EmployeeID"]));
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Grid(int varLoanID, int varEmployeeID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                SQL_MyDataSet_Detail_Information = objWS_HR.Search_Guarantor_Detail(varLoanID, varEmployeeID);

                grdLoanGuarantor.DataSource = SQL_MyDataSet_Detail_Information;
                grdLoanGuarantor.DataBind();
                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                ViewState["Set_Edit_Delete_Column"] = true;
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


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (varSearchComponent_Grid[2] == grdLoanGuarantor.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLoanGuarantor_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdLoanGuarantor_EmployeeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanGuarantor_EmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanGuarantor_Employee].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (((e1.Item as GridEditableItem)[pconst_grdLoanGuarantor_EmployeeID].Controls[0] as RadNumericTextBox).Text != "0")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdLoanGuarantor_Remarks].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox);
                                                }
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
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    int varLoanID = 0;
                    varLoanID = Convert.ToInt32(ViewState["LoanID"]);
                    int varEmployeeID = 0;
                    varEmployeeID = Convert.ToInt32(ViewState["EmployeeID"]);
                    try
                    {
                        varError_Number = objWS_HR.Save_Guarantor_Detail_Insert(varLoanID, objLogin_Information.LoginUserID, (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"]);

                        //*** Screen wise changes for parameters                             

                        if (varError_Number == 0)
                        {
                            Search_Detail_Information_Grid(Convert.ToInt32(ViewState["LoanID"]), Convert.ToInt32(ViewState["EmployeeID"]));
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        }

                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                if ((grdLoanGuarantor.EditItems.Count != 0) || (grdLoanGuarantor.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanGuarantor);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdLoanGuarantor, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdLoanGuarantor_ColIndex_EmployeeID, pconst_grdLoanGuarantor_ColIndex_Delete, false, pconst_grdLoanGuarantor_ColIndex_EmployeeCode) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanGuarantor);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdLoanGuarantor_EmployeeCode, pconst_grdLoanGuarantor_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanGuarantor);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Count < 2)
                {
                    ajxmngr.Alert("Insufficient grid information, Atleast Two row information is compulsary to save data.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanGuarantor);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Count <= 2)
                {
                    for (int i = 0; i < (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0].Rows[i]["Delete"].ToString()))
                        {
                            ajxmngr.Alert("Insufficient grid information, Atleast Two row information is compulsary to save data.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanGuarantor);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #region Grid AttemptsDetailInfo


        protected void grdLoanGuarantor_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLoanGuarantor.DataSource = (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet);
            }
        }

        protected void grdLoanGuarantor_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {

                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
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
                        grdLoanGuarantor.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdLoanGuarantor.EditItems.Count != 0 || grdLoanGuarantor.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdLoanGuarantor_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdLoanGuarantor, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdLoanGuarantor, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdLoanGuarantor_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdLoanGuarantor_Employee].Controls[0] as TextBox).ReadOnly = true;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdLoanGuarantor, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdLoanGuarantor_Remarks].Controls[0] as TextBox));

            }
        }
        protected void grdLoanGuarantor_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdLoanGuarantor.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdLoanGuarantor, (Session["SQL_MyDataSet_Detail_Information_Grid"] as DataSet).Tables[0], pconst_grdLoanGuarantor_Edit, pconst_grdLoanGuarantor_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdLoanGuarantor_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Item.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanGuarantor, varItemIndex, pconst_grdLoanGuarantor_EmployeeCode, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdLoanGuarantor.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdLoanGuarantor.ID)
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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdLoanGuarantor.ID)
                                {
                                    DataSet_Row[pconst_grdLoanGuarantor_Delete] = false;
                                    DataSet_Row[pconst_grdLoanGuarantor_Edit] = false;
                                    DataSet_Row[pconst_grdLoanGuarantor_LoanGuarantorID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                                grdLoanGuarantor.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdLoanGuarantor.ID)
                                {
                                    DataSet_Row[pconst_grdLoanGuarantor_Edit] = true;
                                }
                                Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdLoanGuarantor.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SQL_MyDataSet_Detail_Information_Grid"];
                    if (e.Item.OwnerGridID == grdLoanGuarantor.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdLoanGuarantor_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdLoanGuarantor_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdLoanGuarantor_Delete].ToString()));
                    }
                    Session["SQL_MyDataSet_Detail_Information_Grid"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        #endregion

        protected void btnClear_Click(object sender, EventArgs e)
        {

        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

        }
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLoanGuarantor_Row"];
                    txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox), e);
                }
            }
        }
        protected void grdLoanGuarantor_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdLoanGuarantor_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanGuarantor_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdLoanGuarantor.ID);// ""
            }
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            {
                GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch,
                    (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdLoanGuarantor_EmployeeCode.ToString()), out My_DataRow, 
                    //2, Convert.ToInt32(ViewState["EmployeeID"]), 0
                    (byte)BL_Common.Common.Enum_SituationID.Two, Convert.ToInt32(ViewState["EmployeeID"]),0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                    );

                (varGridEditableItem[pconst_grdLoanGuarantor_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdLoanGuarantor_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                if ((varGridEditableItem[pconst_grdLoanGuarantor_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanGuarantor_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanGuarantor_Remarks].Controls[0] as TextBox));
                }
                ViewState["SearchComponentButtonClicked"] = false;
            }
            hdfSearchComponent.Value = "";
        }

    }
}
