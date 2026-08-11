using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;

namespace DentaSoft.Finance
{
    public partial class pg_Fi_acc_TAccrual_Setup : System.Web.UI.Page
    {
        //*** Replace PP_MProductBrand With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PageLockSystem = 0;


        const string pconst_grdPageLockSystem_AccrualID = "AccrualID";
        const string pconst_grdPageLockSystem_Parent = "Parent";
        const string pconst_grdPageLockSystem_Code = "Code";
        const string pconst_grdPageLockSystem_Particulars = "Particulars";
        const string pconst_grdPageLockSystem_FromDate = "Date";
        const string pconst_grdPageLockSystem_Amount = "Amount";
        const string pconst_grdPageLockSystem_Createdby = "ModifyBy";
        const string pconst_grdPageLockSystem_CreationDate = "ModificationDate";


        const int pconst_grdPageLockSystem_ColIndex_AccrualID = 1;
        const int pconst_grdPageLockSystem_ColIndex_Parent = 2;
        const int pconst_grdPageLockSystem_ColIndex_Code = 3;
        const int pconst_grdPageLockSystem_ColIndex_Particulars = 4;
        const int pconst_grdPageLockSystem_ColIndex_FromDate = 6;
        const int pconst_grdPageLockSystem_ColIndex_Amount = 7;
        const int pconst_grdPageLockSystem_ColIndex_Createdby = 8;
        const int pconst_grdPageLockSystem_ColIndex_CreationDate = 9;


        int pvarDataSet_RowCounter;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        WS_DentaSoft.WS_Finance objWS_Finance;
        #endregion
        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PP_MProductBrand_DataSet"] == null ? null : (ViewState["PP_MProductBrand_DataSet"] as DataSet).Tables[pconstDataSet_Table_PageLockSystem]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MProductBrand_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MProductBrand_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                throw ex;
            }
        }

        #endregion         

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes




                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                ViewState["AccrualID"] = 0;
                Set_Grid_Value_From_DataSet();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MProductBrand_DataAdapter"] = null;
                ViewState["PP_MProductBrand_DataSet"] = null;
                ViewState["Set_Edit_Delete_Column"] = true;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TAccrual_Setup)] = null;
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                DataSet Sql_MyDataSet_Select;
                Sql_MyDataSet_Select = (DataSet)ViewState["Fi_acc_tPageLockingSystem"];
                for (int i = 0; i < Sql_MyDataSet_Select.Tables[0].Rows.Count; i++)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {
                        if (Convert.ToDecimal(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_Amount]) != 0 && Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate]) == objLogin_Information.NullDate) // == System.DBNull.Value
                        {
                            {
                                ajxmngr.Alert("Please Select Date.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPageLockSystem, i, pconst_grdPageLockSystem_FromDate, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate]) > objLogin_Information.ServerDate.Date))
                        {
                            ajxmngr.Alert("Date can not be Greater than server date");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //if (Convert.ToBoolean(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_Select]) == false)
                        //{
                        //    if (Convert.ToDateTime(Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate]) != objLogin_Information.NullDate)
                        //    {
                        //        Sql_MyDataSet_Select.Tables[0].Rows[i][pconst_grdPageLockSystem_FromDate] = objLogin_Information.NullDate;
                        //    }
                        //}
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion



        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TAccrual_Setup, hlnkHelp);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TAccrual_Setup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MProductBrand_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmProductType);
                    }

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;


                    ViewState["DepartmentDetail_Edit_Row"] = true;
                    ViewState["DepartmentSelected"] = false;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet()
        {
            try
            {
                if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPageLockSystem.DataSource = (DataSet)ViewState["Fi_acc_tPageLockingSystem"];
                    grdPageLockSystem.VirtualItemCount = (ViewState["Fi_acc_tPageLockingSystem"] as DataSet).Tables[0].Rows.Count;
                    grdPageLockSystem.DataBind();
                    ViewState["DepartmentDetail_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }


        #endregion         
        #region Search_Detail_Information  //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Finance.ACCRUAL_SETUP_Search();
                ViewState["Fi_acc_tPageLockingSystem"] = SQL_MyDataSet_Detail_Information;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]).ToString() == "") ||
                        (Convert.ToDateTime((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"])) == objLogin_Information.NullDate))
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]) = System.DBNull.Value;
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


        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["Fi_acc_tPageLockingSystem"] as DataSet);
                for (int i = 0; i < grdPageLockSystem.Items.Count; i++)
                {
                    for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                    {
                        if ((grdPageLockSystem.Items[i]["AccrualID"].Controls[0] as RadNumericTextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j]["AccrualID"].ToString())
                        {
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PageLockSystem].Rows[(grdPageLockSystem.PageSize * grdPageLockSystem.CurrentPageIndex) + j][pconst_grdPageLockSystem_FromDate] = (grdPageLockSystem.Items[i][pconst_grdPageLockSystem_FromDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdPageLockSystem.Items[i][pconst_grdPageLockSystem_FromDate].Controls[0] as RadDatePicker).SelectedDate.ToString()));
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PageLockSystem].Rows[(grdPageLockSystem.PageSize * grdPageLockSystem.CurrentPageIndex) + j][pconst_grdPageLockSystem_Amount] = (grdPageLockSystem.Items[i][pconst_grdPageLockSystem_Amount].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdPageLockSystem.Items[i][pconst_grdPageLockSystem_Amount].Controls[0] as RadNumericTextBox).Text;
                        }
                    }
                }
                ViewState["Fi_acc_tPageLockingSystem"] = (ViewState["Fi_acc_tPageLockingSystem"] as DataSet);

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception EX)
            {
                ajxmngr.Alert(EX.Message);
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
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["Fi_acc_tPageLockingSystem"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        int varError_Number = 0;

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            DataSet Sql_MyDataSet_Select = new DataSet();
                            Sql_MyDataSet_Select = (DataSet)ViewState["Fi_acc_tPageLockingSystem"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters                                
                            varError_Number = objWS_Finance.Save_Accrual_setup_Select(Sql_MyDataSet_Select, objLogin_Information.LoginUserID);

                            Sql_MyDataSet_Select = null;
                            //$$$ If Screen is in insert mode then inseert record

                            if (varError_Number == 0)
                            {
                                lblMessage.Text = ("Information Update Successfuly.");
                                Set_Grid_Value_From_DataSet();
                            }
                            ajxmngr.Alert("Information Update Successfuly.");
                        }
                        catch (Exception ex)
                        {
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPageLockSystem);
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;

                        }
                    }
                }
            }
        }

        protected void grdPageLockSystem_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPageLockSystem.DataSource = (ViewState["Fi_acc_tPageLockingSystem"] as DataSet);
            }
        }

        protected void grdPageLockSystem_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DepartmentDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdPageLockSystem.Items.Count; i++)
                {
                    grdPageLockSystem.Items[i].Edit = true;
                }
                grdPageLockSystem.Rebind();
                SetSelectColumnForAttributes();
                ViewState["DepartmentDetail_Edit_Row"] = false;
            }
        }
        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["Fi_acc_tPageLockingSystem"] as DataSet;

        }
        protected void grdPageLockSystem_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPageLockSystem, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPageLockSystem, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdPageLockSystem_Amount].Controls[0] as RadNumericTextBox).MinValue = 0;
            }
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Fi_ACC_TAccrual_Setup);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }
        protected void btnExpandAll_Click(object sender, EventArgs e)
        {
            if ((sender as Button).Text == "Expand All")
            {
                (sender as Button).Text = "Collapse All";
                grdPageLockSystem.MasterTableView.GroupsDefaultExpanded = true;
                grdPageLockSystem.MasterTableView.HierarchyDefaultExpanded = true;
                foreach (GridDataItem item in grdPageLockSystem.MasterTableView.Items)
                {
                    item.Expanded = true;
                }
            }
            else if ((sender as Button).Text == "Collapse All")
            {
                (sender as Button).Text = "Expand All";
                grdPageLockSystem.MasterTableView.GroupsDefaultExpanded = false;
                grdPageLockSystem.MasterTableView.HierarchyDefaultExpanded = false;
                foreach (GridDataItem item in grdPageLockSystem.MasterTableView.Items)
                {
                    item.Expanded = false;
                }

            }
            if (ViewState["Fi_acc_tPageLockingSystem"] != null)
                grdPageLockSystem.Rebind();
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void grdPageLockSystem_GroupsChanging(object sender, GridGroupsChangingEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "err_msg", "alert('" + "in" + "');", true);
        }
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
            }
        }
    }
}
