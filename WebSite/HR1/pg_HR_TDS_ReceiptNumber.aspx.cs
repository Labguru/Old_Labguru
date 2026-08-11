
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.HR
{
    public partial class pg_HR_TDS_ReceiptNumber : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Reports objWS_Report;
        const string pconst_grdBlankSpace = "&nbsp;";
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_HR_TDS_ReceiptNumber = 0;
        const byte pconstDataSet_Table_HR_TDS_ReceiptNumber_Details = 0;
        //*** Changes required if module is different
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdTDS_ReceiptNumber_Edit = "Edit";
        const string pconst_grdTDS_ReceiptNumber_Delete = "Delete";
        const string pconst_grdTDS_ReceiptNumber_TDSID = "TDSID";
        const string pconst_grdTDS_ReceiptNumber_QuarterID = "QuarterID#";
        const string pconst_grdTDS_ReceiptNumber_ReceiptNumber = "ReceiptNumber#";
        const string pconst_grdTDS_ReceiptNumber_CreatedBy = "CreatedBy";
        const string pconst_grdTDS_ReceiptNumber_CreationDate = "CreationDate";
        const string pconst_grdTDS_ReceiptNumber_ModifyBy = "ModifyBy";
        const string pconst_grdTDS_ReceiptNumber_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdTDS_ReceiptNumber_ColIndex_Edit = 0;
        const int pconst_grdTDS_ReceiptNumber_ColIndex_Delete = 1;
        const int pconst_grdTDS_ReceiptNumber_ColIndex_TDSID = 2;
        const int pconst_grdTDS_ReceiptNumber_ColIndex_QuarterID = 3;
        const int pconst_grdTDS_ReceiptNumber_ColIndex_ReceiptNumber = 4;
        const int pconst_grdTDS_ReceiptNumber_ColIndex_CreatedBy = 5;
        const int pconst_grdTDS_ReceiptNumber_ColIndex_CreationDate = 6;
        const int pconst_grdTDS_ReceiptNumber_ColIndex_ModifyBy = 7;
        const int pconst_grdTDS_ReceiptNumber_ColIndex_ModificationDate = 8;



        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_HR_TDS_ReceiptNumberDetails"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdTDS_ReceiptNumber, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Tables[0], pconst_grdTDS_ReceiptNumber_TDSID, pconst_grdTDS_ReceiptNumber_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTDS_ReceiptNumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdTDS_ReceiptNumber, (ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Integer, pconst_grdTDS_ReceiptNumber_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdTDS_ReceiptNumber_ColIndex_QuarterID) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 4)
                {
                    ajxmngr.Alert("Maximun 4 Rows Allow Only.");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion






        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                try
                {

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TDS_ReceiptNumber, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["hr_HR_TDS_ReceiptNumberDetails_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    ViewState["FinancialYearID"] = 0;


                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
                    cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalendar);
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdTDS_ReceiptNumber);
                    ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdTDS_ReceiptNumber.DataSource = SQL_MyDataSet_Detail_Information;
                    grdTDS_ReceiptNumber.DataBind();

                    Set_Grid_Value_From_DataSet_HR_TDS_ReceiptNumber(Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue), false);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                    objLogin_Information = null;
                }
            }
        }





        protected void grdTDS_ReceiptNumber_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdTDS_ReceiptNumber.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTDS_ReceiptNumber, (ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Tables[pconstDataSet_Table_HR_TDS_ReceiptNumber_Details], pconst_grdTDS_ReceiptNumber_Edit, pconst_grdTDS_ReceiptNumber_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }


        protected void grdTDS_ReceiptNumber_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTDS_ReceiptNumber.DataSource = (DataSet)ViewState["hr_HR_TDS_ReceiptNumberDetails"];

                //   hr_HR_TDS_ReceiptNumberDetails
            }
        }


        protected void grdTDS_ReceiptNumber_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTDS_ReceiptNumber, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTDS_ReceiptNumber, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdTDS_ReceiptNumber);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTDS_ReceiptNumber, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdTDS_ReceiptNumber_QuarterID].Controls[0] as RadComboBox), (item[pconst_grdTDS_ReceiptNumber_ReceiptNumber].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTDS_ReceiptNumber, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdTDS_ReceiptNumber_QuarterID].Controls[0] as RadComboBox), (item[pconst_grdTDS_ReceiptNumber_ReceiptNumber].Controls[0] as TextBox));
                }
            }



        }


        protected void grdTDS_ReceiptNumber_ItemCreated(object sender, GridItemEventArgs e)
        {


        }


        protected void grdTDS_ReceiptNumber_ItemCommand(object source, GridCommandEventArgs e)
        {

            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdTDS_ReceiptNumber.Items[e.Item.ItemIndex][pconst_grdTDS_ReceiptNumber_TDSID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdTDS_ReceiptNumber.Items[e.Item.ItemIndex][pconst_grdTDS_ReceiptNumber_TDSID].Text != pconst_grdBlankSpace)
                         && (e.CommandName == RadGrid.DeleteCommandName))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Delete Not Allowed.");
                    return;
                }
            }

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
                ViewState["hr_HR_TDS_ReceiptNumberDetails"] = null;
                ViewState["hr_HR_TDS_ReceiptNumberDetails"] = (ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Copy();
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
                ViewState["Edit_Delete_Column"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdTDS_ReceiptNumber.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_HR_TDS_ReceiptNumberDetails"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdTDS_ReceiptNumber.EditItems.Count != 0 || grdTDS_ReceiptNumber.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdTDS_ReceiptNumber.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_HR_TDS_ReceiptNumberDetails"];
                ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information;
            }



        }


        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdTDS_ReceiptNumber_QuarterID)
                {
                    ajxmngr.Alert("Please Select Quarter.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTDS_ReceiptNumber, varItemIndex, pconst_grdTDS_ReceiptNumber_QuarterID, false);

                }
                if (varColumnUniqueName == pconst_grdTDS_ReceiptNumber_ReceiptNumber)
                {
                    ajxmngr.Alert("Please Provide Receipt Number.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTDS_ReceiptNumber, varItemIndex, pconst_grdTDS_ReceiptNumber_ReceiptNumber, false);

                }


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }


        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_HR_TDS_ReceiptNumberDetails"];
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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdTDS_ReceiptNumber_Delete] = false;
                                DataSet_Row[pconst_grdTDS_ReceiptNumber_Edit] = false;
                                DataSet_Row[pconst_grdTDS_ReceiptNumber_TDSID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information;
                                grdTDS_ReceiptNumber.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;


                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdTDS_ReceiptNumber.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdTDS_ReceiptNumber.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_HR_TDS_ReceiptNumberDetails"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTDS_ReceiptNumber_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTDS_ReceiptNumber_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTDS_ReceiptNumber_Delete].ToString()));
                    ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        protected void dsQuarterID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsQuarterID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_Quarter);

        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TDS_ReceiptNumber);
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


                        break;
                    }
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });


            }
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }




        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    int varID = 0;
                    try
                    {

                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            varID = objWS_HR.Save_Detail_Information_HR_TDS_ReceiptNumberDetails(
                              Convert.ToInt32(cmbCalendar.SelectedValue), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet));
                            if (varID == 0)
                            {
                                Set_Grid_Value_From_DataSet_HR_TDS_ReceiptNumber(Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue), false);

                                ajxmngr.Alert("Record Saved Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }





        private void Set_Grid_Value_From_DataSet_HR_TDS_ReceiptNumber(int FinancialYearID, bool varFromPageLoad)
        {
            try
            {

                if (Search_Detail_Information_HR_TDS_ReceiptNumber(FinancialYearID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdTDS_ReceiptNumber);
                    grdTDS_ReceiptNumber.DataSource = (DataSet)ViewState["hr_HR_TDS_ReceiptNumberDetails"];
                    grdTDS_ReceiptNumber.DataBind();

                   
                }
               
            }
            catch (Exception)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_HR_TDS_ReceiptNumber(int varFinancialYearID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdTDS_ReceiptNumber);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdTDS_ReceiptNumber);
                    ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information;
                    Session["hr_HR_TDS_ReceiptNumberDetails_new"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == true)
                {
                    (ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Tables[0].Rows.Clear();
                    Session["hr_HR_TDS_ReceiptNumberDetails_new"] = (ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Copy();
                }

                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();


                    SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_HR_TDS_ReceiptNumber(Convert.ToInt32(cmbCalendar.SelectedValue), varFinancialYearID);
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information;
                        ViewState["hr_HR_TDS_ReceiptNumberDetails_new"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information;
                        ViewState["hr_HR_TDS_ReceiptNumberDetails_new"] = SQL_MyDataSet_Detail_Information.Copy();
                        ajxmngr.Alert("No Record Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalendar);
                    }

                   
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        protected void cmbCalendar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCalendar.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Grid_Value_From_DataSet_HR_TDS_ReceiptNumber(Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue), false);

            }
            else
            {
                grdTDS_ReceiptNumber.DataBind();
            }
        }




        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalendar);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {


            try
            {
                // Search_Detail_Information_HR_TDS_ReceiptNumber(0, true);
                //(ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Tables[0].Rows.Clear();
                //Session["hr_HR_TDS_ReceiptNumberDetails_new"] = (ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Copy();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdTDS_ReceiptNumber);
                ViewState["hr_HR_TDS_ReceiptNumberDetails"] = SQL_MyDataSet_Detail_Information.Copy();
                grdTDS_ReceiptNumber.DataSource = SQL_MyDataSet_Detail_Information;
                grdTDS_ReceiptNumber.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalendar);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            dt = (ViewState["hr_HR_TDS_ReceiptNumberDetails"] as DataSet).Tables[0].Copy();

            dt.Columns.Remove(pconst_grdTDS_ReceiptNumber_Delete);
            dt.Columns.Remove(pconst_grdTDS_ReceiptNumber_Edit);
            dt.Columns.Remove("QuarterID");
            string FileName = "TDS Receipt Number";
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
}
