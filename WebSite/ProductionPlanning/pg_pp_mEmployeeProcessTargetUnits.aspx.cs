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
    public partial class pg_pp_mEmployeeProcessTargetUnits : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_ProcessTargetDefination = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        

        ///Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdProcessTargetUnits_Edit = "Edit";
        const string pconst_grdProcessTargetUnits_Delete = "Delete";
        const string pconst_grdProcessTargetUnits_TargetID = "TargetID";

        const string pconst_grdProcessTargetUnits_EmployeeID = "EmployeeID#";
        const string pconst_grdProcessTargetUnits_EmployeeCode = "EmployeeCode@";
        const string pconst_grdProcessTargetUnits_Employee = "Employee$";


        const string pconst_grdProcessTargetUnits_ProcessID = "ProcessID#";
        const string pconst_grdProcessTargetUnits_ProcessCode = "ProcessCode@";
        const string pconst_grdProcessTargetUnits_Process = "Process$";

        const string pconst_grdProcessTargetUnits_Units = "Units#";
        const string pconst_grdProcessTargetUnits_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdProcessTargetUnits_EffectiveTo = "EffectiveTo";
        const string pconst_grdProcessTargetUnits_Createdby = "Createdby";
        const string pconst_grdProcessTargetUnits_CreationDate = "CreationDate";
        const string pconst_grdProcessTargetUnits_ModifyBy = "ModifyBy";
        const string pconst_grdProcessTargetUnits_ModificationDate = "ModificationDate";
        const string pconst_grdProcessTargetUnits_Remarks = "Remarks";

        const int pconst_grdProcessTargetUnits_ColIndex_Edit = 0;
        const int pconst_grdProcessTargetUnits_ColIndex_Delete = 1;
        const int pconst_grdProcessTargetUnits_ColIndex_TargetID = 2;

        const int pconst_grdProcessTargetUnits_ColIndex_EmployeeID = 3;
        const int pconst_grdProcessTargetUnits_ColIndex_EmployeeCode = 4;
        const int pconst_grdProcessTargetUnits_ColIndex_Employee = 5;

        const int pconst_grdProcessTargetUnits_ColIndex_ProcessID = 6;
        const int pconst_grdProcessTargetUnits_ColIndex_ProcessCode = 7;
        const int pconst_grdProcessTargetUnits_ColIndex_Process = 8;
        const int pconst_grdProcessTargetUnits_ColIndex_Units = 9;
        const int pconst_grdProcessTargetUnits_ColIndex_EffectiveFrom = 10;
        const int pconst_grdProcessTargetUnits_ColIndex_EffectiveTo = 11;
        const int pconst_grdProcessTargetUnits_ColIndex_Remarks = 12;
        const int pconst_grdProcessTargetUnits_ColIndex_Createdby = 13;
        const int pconst_grdProcessTargetUnits_ColIndex_CreationDate = 14;
        const int pconst_grdProcessTargetUnits_ColIndex_ModifyBy = 15;
        const int pconst_grdProcessTargetUnits_ColIndex_ModificationDate = 16;

        ///Grid New Code

        #endregion



        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");

        }

        #endregion



        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                if ((grdProcessTargetUnits.EditItems.Count != 0) || (grdProcessTargetUnits.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessTargetUnits);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_MProcessTargetUnits_Detail"] as DataSet).Tables[0], pconst_grdProcessTargetUnits_EmployeeID, pconst_grdProcessTargetUnits_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessTargetUnits);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                // if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdProcessTargetUnits, (ViewState["PP_MProcessTargetUnits_Detail"] as DataSet).Tables[pconstDataSet_Table_ProcessTargetDefination], pconst_grdProcessTargetUnits_ColIndex_EffectiveFrom, pconst_grdProcessTargetUnits_EffectiveFrom, pconst_grdProcessTargetUnits_ColIndex_EffectiveTo, pconst_grdProcessTargetUnits_EffectiveTo, pconst_grdProcessTargetUnits_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdProcessTargetUnits_ColIndex_EmployeeID, pconst_grdProcessTargetUnits_ColIndex_ProcessID, pconst_grdProcessTargetUnits_ColIndex_EffectiveFrom) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessTargetUnits);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, bool varFromPageLoad)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdProcessTargetUnits);

                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MProcessTargetUnits_Search_Detail_Information(varEmployeeID,objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID,
                        objLogin_Information.LoginOrganizationUnitID);

                    ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MProcessTargetUnits_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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

        #region Set_Grid_Value_From_DataSet //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varEmployeeID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProcessTargetUnits.DataSource = (DataSet)ViewState["PP_MProcessTargetUnits_Detail"];
                    grdProcessTargetUnits.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(0, false);


            }
            catch (Exception)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion







        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    ViewState["EmployeeID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(0, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProcessTargetUnits, null);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_MProcessTargetUnits_Insert(objLogin_Information.LoginUserID, (ViewState["PP_MProcessTargetUnits_Detail"] as DataSet));
                        ajxmngr.Alert("Record Saved Successfully.");
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), false);

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }


        protected void grdProcessTargetUnits_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdProcessTargetUnits.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProcessTargetUnits, (ViewState["PP_MProcessTargetUnits_Detail"] as DataSet).Tables[pconstDataSet_Table_ProcessTargetDefination], pconst_grdProcessTargetUnits_Edit, pconst_grdProcessTargetUnits_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdProcessTargetUnits_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProcessTargetUnits.DataSource = ((DataSet)ViewState["PP_MProcessTargetUnits_Detail"]);
            }
        }

        protected void grdProcessTargetUnits_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProcessTargetUnits, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProcessTargetUnits, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProcessTargetUnits, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox), (item[pconst_grdProcessTargetUnits_Remarks].Controls[0] as TextBox));
            }

        }

        protected void grdProcessTargetUnits_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdProcessTargetUnits_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox).AutoPostBack = true;
                   ((e.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdProcessTargetUnits.Columns[pconst_grdProcessTargetUnits_ColIndex_Employee].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessTargetUnits_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessTargetUnits.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessTargetUnits_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessTargetUnits.ID);// ""

                ((e.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox).TextChanged += new EventHandler(txtProcessCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, ((e.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessTargetUnits_Process.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessTargetUnits.ID);

            }
        }

        protected void grdProcessTargetUnits_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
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
                ViewState["PP_MProcessTargetUnits_Detail"] = null;
                ViewState["PP_MProcessTargetUnits_Detail"] = (ViewState["PP_MProcessTargetUnits_Detail_Original"] as DataSet).Copy();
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
                        grdProcessTargetUnits.Rebind();
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {


                    if ((grdProcessTargetUnits.EditItems.Count != 0) || (grdProcessTargetUnits.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdProcessTargetUnits.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MProcessTargetUnits_Detail"];
                ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MProcessTargetUnits_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdProcessTargetUnits_Delete] = false;
                            DataSet_Row[pconst_grdProcessTargetUnits_TargetID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
                            grdProcessTargetUnits.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdProcessTargetUnits_Edit] = true;
                            ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
                        }

                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProcessTargetUnits.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MProcessTargetUnits_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessTargetUnits_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessTargetUnits_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessTargetUnits_Delete].ToString()));
                    ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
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

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (varColumnUniqueName == pconst_grdProcessTargetUnits_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessTargetUnits, varItemIndex, pconst_grdProcessTargetUnits_Employee);

                }

                if (varColumnUniqueName == pconst_grdProcessTargetUnits_ProcessID)
                {
                    ajxmngr.Alert("Please Provide Process.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessTargetUnits, varItemIndex, pconst_grdProcessTargetUnits_Process);

                }
                if (varColumnUniqueName == pconst_grdProcessTargetUnits_Units)
                {
                    ajxmngr.Alert("Please Provide Units.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessTargetUnits, varItemIndex, pconst_grdProcessTargetUnits_Units);

                }

                if (varColumnUniqueName == pconst_grdProcessTargetUnits_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide Effective From Date.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessTargetUnits, varItemIndex, pconst_grdProcessTargetUnits_EffectiveFrom);

                }


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessTargetUnits_Row"];

                    txtProcessCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox), e);

                }


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessTargetUnits_Row"];

                    txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox), e);

                }
            }
        }

        protected void txtProcessCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess,
                    (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                    HttpUtility.UrlEncode(pconst_grdProcessTargetUnits_ProcessCode.ToString()), out My_DataRow);


                if (My_DataRow != null)
                {
                    (varGridEditableItem[pconst_grdProcessTargetUnits_ProcessID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                    (varGridEditableItem[pconst_grdProcessTargetUnits_ProcessCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    (varGridEditableItem[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                }
            }


            if ((varGridEditableItem[pconst_grdProcessTargetUnits_ProcessID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessTargetUnits_Units].Controls[0] as RadNumericTextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessTargetUnits_ProcessCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
            //    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false,
            //    Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProcessTargetUnits_EmployeeCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdProcessTargetUnits_EmployeeCode.ToString()), out My_DataRow,
           (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, objLogin_Information.LoginOrganizationUnitID
           , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
           );

            (varGridEditableItem[pconst_grdProcessTargetUnits_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProcessTargetUnits_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdProcessTargetUnits_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdProcessTargetUnits, (varGridEditableItem[grdProcessTargetUnits.Columns[pconst_grdProcessTargetUnits_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdProcessTargetUnits.Columns[pconst_grdProcessTargetUnits_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox));
            }
        }

        protected void imgbtnEmployee_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }
        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, objLogin_Information.LoginOrganizationUnitID
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                                                                                       //1, 0, 0
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDesc.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                ViewState["EmployeeID"] = hdfEmployeeID.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), false);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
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
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployee.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployee);
                                            varControlArrayList.Add(txtEmployeeDesc);                                            
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfEmployeeID.Value != "")
                                            {
                                                ViewState["EmployeeID"] = hdfEmployeeID.Value;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), false);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                            }

                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdProcessTargetUnits.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessTargetUnits_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdProcessTargetUnits_EmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_EmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_EmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                    Session["grdProcessTargetUnits_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdProcessTargetUnits, ((e1.Item as GridEditableItem)[grdProcessTargetUnits.Columns[pconst_grdProcessTargetUnits_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdProcessTargetUnits.Columns[pconst_grdProcessTargetUnits_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdProcessTargetUnits_Row"] = null;
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployee.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeDesc);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfEmployeeID.Value != "")
                                            {
                                                ViewState["EmployeeID"] = hdfEmployeeID.Value;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), false);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                            }

                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdProcessTargetUnits.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessTargetUnits_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdProcessTargetUnits_EmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_EmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_EmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdProcessTargetUnits_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdProcessTargetUnits, ((e1.Item as GridEditableItem)[grdProcessTargetUnits.Columns[pconst_grdProcessTargetUnits_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdProcessTargetUnits.Columns[pconst_grdProcessTargetUnits_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Employee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdProcessTargetUnits_Row"] = null;
                                            }

                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdProcessTargetUnits.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessTargetUnits_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProcessTargetUnits_ProcessCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_ProcessID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_ProcessCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Process].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_ProcessID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_Units].Controls[0] as RadNumericTextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessTargetUnits_ProcessCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdProcessTargetUnits_Row"] = null;
                                        }
                                    }
                                    break;


                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


    }
}