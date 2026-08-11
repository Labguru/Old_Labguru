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

namespace DentaSoft.HR1
{
    public partial class pg_HR_TIncomeTax_Slab : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_ProcessTargetDefination = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;



        ///Grid New Code
        //*** Changes required grid column uniquename constants

        const string pconst_grdProcessTargetUnits_ITSlabDetailID = "ITSlabDetailID";
        const string pconst_grdProcessTargetUnits_ITSlabID = "ITSlabID";

        const string pconst_grdProcessTargetUnits_SlabID = "SlabID";
        const string pconst_grdProcessTargetUnits_Min = "Min";
        const string pconst_grdProcessTargetUnits_max = "max";


        const string pconst_grdProcessTargetUnits_Percents = "Percents";
        const string pconst_grdProcessTargetUnits_Taxable_Income = "Taxable_Income";
        const string pconst_grdProcessTargetUnits_Rebate87A = "Rebate87A";


        const string pconst_grdProcessTargetUnits_Createdby = "Createdby";
        const string pconst_grdProcessTargetUnits_CreationDate = "CreationDate";
        const string pconst_grdProcessTargetUnits_ModifyBy = "ModifyBy";
        const string pconst_grdProcessTargetUnits_ModificationDate = "ModificationDate";


        ///Grid New Code

        #endregion





        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varITSlabID, bool varFromPageLoad)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdProcessTargetUnits);

                {
                    WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    objWS_HR = new WS_MetaCube.WS_HR();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_TIncomeTax_Slab(varITSlabID, Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue));

                    ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MProcessTargetUnits_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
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

        private void Set_Grid_Value_From_DataSet(int varITSlabID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varITSlabID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProcessTargetUnits.DataSource = (DataSet)ViewState["PP_MProcessTargetUnits_Detail"];
                    grdProcessTargetUnits.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        //#region Set_Control_Value_From_DataSet

        //private void Set_Control_Value_From_DataSet()
        //{
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {

        //        ViewState["Set_Edit_Delete_Column"] = true;
        //        Set_Grid_Value_From_DataSet(0, false);


        //    }
        //    catch (Exception)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }
        //}

        //#endregion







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

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ITSlabID"] = 0;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProcessTargetUnits, null);


                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
                    cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                    btnSearch_Click(null, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalendar);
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
        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                ViewState["ScreenInEditMode"] = false;
                Set_Grid_Value_From_DataSet(0, true);
                txtDescription.Text = "";
                txtHealth_Edu_Cess.Text = "";
                txtRemarks.Text = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                txtAuthSignFatherName.Text = "";
                txtAuthSignName.Text = "";
                txtDesignation.Text = "";
                ViewState["ITSlabID"] = 0;
            }
            catch
            {

            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varID = 0;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    if ((Update_Into_Detail_DataSet_LotNumber() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varID = objWS_HR.HR_TIncomeTax_Slab_Update_Information(Session,
                                    Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue),
                                    txtRemarks.Text.Trim(),
                                    Convert.ToDecimal(txtHealth_Edu_Cess.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtHealth_Edu_Cess.Text),
                                    Convert.ToInt32((ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["ITSlabID"].ToString()),
                                    objLogin_Information.LoginUserID,
                                    txtAuthSignName.Text.Trim(), txtAuthSignFatherName.Text.Trim(), txtDesignation.Text.Trim(),
                                    (ViewState["PP_MProcessTargetUnits_Detail"] as DataSet));

                            if (varID == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    //Clear_Page_Control();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varID == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                            }

                        }
                        else
                        {
                            varID = objWS_HR.HR_TIncomeTax_Slab_Save_Information(Session,
                                    Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue), txtDescription.Text.Trim(), txtRemarks.Text.Trim(),
                                    Convert.ToDecimal(txtHealth_Edu_Cess.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtHealth_Edu_Cess.Text),
                                    objLogin_Information.LoginUserID,
                                    txtAuthSignName.Text.Trim(), txtAuthSignFatherName.Text.Trim(), txtDesignation.Text.Trim(),
                                    (ViewState["PP_MProcessTargetUnits_Detail"] as DataSet));


                            //if (varID == 0)
                            //{
                            //    Clear_Page_Control();                               
                            //}
                            ////$$$ If insert into database is not sucessful
                            //else
                            //{
                            //$$$ If Unique Key Violation 
                            if (varID == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                            //}
                        }
                    }
                    if (varID == 0)
                    {

                        //Set_Grid_Value_From_DataSet(Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue), false);
                        btnSearch_Click(null, null);
                        ajxmngr.Alert("Record Saved Successfully");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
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
            }
        }

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_TIncomeTax_Slab"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[0].Rows[0]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["Health_Edu_Cess"] = txtHealth_Edu_Cess.Text;
                Sql_MyDataSet.Tables[0].Rows[0]["CalendarID"] = cmbCalendar.SelectedValue;
                Sql_MyDataSet.Tables[0].Rows[0]["Designation"] = txtDesignation.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["AuthSignName"] = txtAuthSignName.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["AuthSignFatherName"] = txtAuthSignFatherName.Text.Trim();

                //*** Screen wise changes
                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_TIncomeTax_Slab"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }


        private void Set_Control_Value_From_DataSet()
        {
            try
            {


                //*** Screen wise changes
                ViewState["ITSlabID"] = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["ITSlabID"].ToString();
                txtDescription.Text = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["Description"].ToString();
                txtRemarks.Text = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["Remark"].ToString();
                txtHealth_Edu_Cess.Text = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["Health_Edu_Cess"].ToString();

                txtAuthSignName.Text = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["AuthSignName"].ToString();
                txtAuthSignFatherName.Text = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["AuthSignFatherName"].ToString();
                txtDesignation.Text = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["Designation"].ToString();

                cmbCalendar.SelectedValue = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["CalendarID"].ToString();

                lblCreatedBy.Text = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["ModificationDate"].ToString());
                ViewState["BtnSave"] = 0;
                ViewState["BtnSave"] = Convert.ToBoolean((ViewState["HR_TIncomeTax_Slab"] as DataSet).Tables[0].Rows[0]["Save"]);

                if (Convert.ToBoolean(ViewState["BtnSave"]) == true)
                {
                    btnSave.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                }

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ITSlabID"]), false);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                throw ex;
            }
        }

        protected void grdProcessTargetUnits_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdProcessTargetUnits.Items.Count; i++)
                {
                    grdProcessTargetUnits.Items[i].Edit = true;
                }
                ViewState["Set_Edit_Delete_Column"] = false;
                grdProcessTargetUnits.Rebind();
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
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProcessTargetUnits, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                (item[pconst_grdProcessTargetUnits_Percents].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdProcessTargetUnits_Percents].Controls[0] as RadNumericTextBox).MaxValue = 100;
                //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProcessTargetUnits, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProcessTargetUnits_Min].Controls[0] as TextBox), (item[pconst_grdProcessTargetUnits_max].Controls[0] as TextBox));
            }

        }

        protected void grdProcessTargetUnits_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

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
                            //DataSet_Row[pconst_grdProcessTargetUnits_Delete] = false;
                            //DataSet_Row[pconst_grdProcessTargetUnits_TargetID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
                            grdProcessTargetUnits.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            //DataSet_Row[pconst_grdProcessTargetUnits_Edit] = true;
                            ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
                        }

                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProcessTargetUnits.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MProcessTargetUnits_Detail"];
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessTargetUnits_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessTargetUnits_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProcessTargetUnits_Delete].ToString()));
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




                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessTargetUnits_Row"];



                }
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
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_LotNumber()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["PP_MProcessTargetUnits_Detail"] as DataSet);
                for (int i = 0; i < grdProcessTargetUnits.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Percents"] = (grdProcessTargetUnits.Items[i]["Percents"].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Taxable_Income"] = (grdProcessTargetUnits.Items[i]["Taxable_Income"].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rebate87A"] = (grdProcessTargetUnits.Items[i]["Rebate87A"].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SlabID"] = (grdProcessTargetUnits.Items[i]["SlabID"].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdProcessTargetUnits.PageSize * grdProcessTargetUnits.CurrentPageIndex) + i]["Rebate87A"] = (grdProcessTargetUnits.Items[i]["Rebate87A"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdProcessTargetUnits.Items[i]["Rebate87A"].Controls[0] as RadNumericTextBox).Text;

                }
                ViewState["PP_MProcessTargetUnits_Detail"] = SQL_MyDataSet_Detail_Information;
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

        protected void cmbCalendar_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            try
            {
                btnSearch_Click(null, null);
                //ViewState["ScreenInEditMode"] = true;
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            objWS_HR = new WS_MetaCube.WS_HR();


            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataSet_Detail_Information = objWS_HR.HR_TIncomeTax_Slab_Header(Convert.ToInt32(cmbCalendar.SelectedValue == "" ? "0" : cmbCalendar.SelectedValue));

                ViewState["HR_TIncomeTax_Slab"] = SQL_MyDataSet_Detail_Information;
                Session["HR_TIncomeTax_Slab_DataAdapter"] = SQL_MyDataAdapter;
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                {
                    Set_Control_Value_From_DataSet();
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    Clear_Page_Control();
                }
                lblMessage.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                SQL_MyDataSet_Detail_Information = null;
                SQL_MyDataAdapter = null;
            }
        }


    }
}