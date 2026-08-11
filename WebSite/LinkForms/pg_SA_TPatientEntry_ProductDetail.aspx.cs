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
using MetaCube;
using System.Collections;
using AjaxControlToolkit;

namespace DentaSoft.LinkForms
{
    public partial class pg_SA_TPatientEntry_ProductDetail : System.Web.UI.Page
    {
        #region Varibles_Declaration


        const byte pconstDataSet_Table_PatientDetailID = 0;
        //*** Changes required if module is different
       
         
        WS_DentaSoft.WS_Aligners objWS_Aligners;
       

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdPatientDetail_Edit = "Edit";
        const string pconst_grdPatientDetail_Delete = "Delete";
        const string pconst_grdPatientDetail_PatientEntryProductDetailID = "PatientDetailID";
        const string pconst_grdPatientDetail_PatientID = "PatientID";
        const string pconst_grdPatientDetail_ReferenceID = "ReferenceID";
        const string pconst_grdPatientDetail_ProductID = "ProductID#";
        const string pconst_grdPatientDetail_Discount = "Discount#";
        const string pconst_grdPatientDetail_Remarks = "Remarks";
        const string pconst_grdPatientDetail_Createdby = "Createdby";
        const string pconst_grdPatientDetail_CreationDate = "CreationDate";
        const string pconst_grdPatientDetail_ModifyBy = "ModifyBy";
        const string pconst_grdPatientDetail_ModificationDate = "ModificationDate";

        const int pconst_grdPatientDetail_ColIndex_Edit = 0;
        const int pconst_grdPatientDetail_ColIndex_Delete = 1;
        const int pconst_grdPatientDetail_ColIndex_PatientDetailID = 2;
        const int pconst_grdPatientDetail_ColIndex_PatientID = 3;
        const int pconst_grdPatientDetail_ColIndex_ReferenceID = 4;
        const int pconst_grdPatientDetail_ColIndex_ProductID = 5;
        const int pconst_grdPatientDetail_ColIndex_Product = 6;
        const int pconst_grdPatientDetail_ColIndex_Discount = 7;
        const int pconst_grdPatientDetail_ColIndex_Remarks = 8;
        const int pconst_grdPatientDetail_ColIndex_Createdby = 9;
        const int pconst_grdPatientDetail_ColIndex_CreationDate = 10;
        const int pconst_grdPatientDetail_ColIndex_ModifyBy = 11;
        const int pconst_grdPatientDetail_ColIndex_ModificationDate = 12;


        //Grid New Code

        #endregion          

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varExpenseTypeAccountDefinationID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    (ViewState["SA_TPatientEntry"] as DataSet).Tables[pconstDataSet_Table_PatientDetailID].Rows.Clear();
                    ViewState["SA_TPatientEntry_Original"] = (ViewState["SA_TPatientEntry"] as DataSet).Copy();
                }
                else
                {                    
                    //Grid New Code
                    //*** Screen wise changes for parameter 
                    objWS_Aligners = new WS_DentaSoft.WS_Aligners();
                    SQL_MyDataSet_Detail_Information = objWS_Aligners.Search_Detail_Information(0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["PatientID"]));

                    string varErrorMsg = "";
                    varErrorMsg = objWS_Aligners.Check_Patient_Validation(Convert.ToInt32(ViewState["PatientID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0);

                    grdPatientDetail.Enabled = true;
                    btnSave.Visible = true;
                    //if (varErrorMsg != "")
                    //{
                    //    grdPatientDetail.Enabled = false;
                    //    btnSave.Visible = false;
                    //}
                    //else
                    //{
                    //    grdPatientDetail.Enabled = true;
                    //    btnSave.Visible = true;
                    //}
                    ViewState["SA_TPatientEntry"] = SQL_MyDataSet_Detail_Information;
                    ViewState["SA_TPatientEntry_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid()
        {
            DataSet SQL_My_DataSet;
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdPatientDetail);
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPatientDetail);
                ViewState["SA_TPatientEntry"] = SQL_My_DataSet;
                grdPatientDetail.DataSource = (DataSet)ViewState["SA_TPatientEntry"];
                grdPatientDetail.DataBind();
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Set_Grid_Value_From_DataSet
        //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varExpenseTypeAccountDefinationID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varExpenseTypeAccountDefinationID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPatientDetail.DataSource = (DataSet)ViewState["SA_TPatientEntry"];
                    grdPatientDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);

            if (!Page.IsPostBack)
            {  

                try
                {
                    //DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    //ViewState["SA_TPatientEntryDetail"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["PatientID"] = Request.QueryString["PatientID"];
                    ViewState["ReferenceID"] = Request.QueryString["ReferenceID"];
                    ViewState["PatientEntryNo"] = Request.QueryString["PatientEntryNo"];
                    
                    
                    //Grid New Code
                    ViewState["ExpenseTypeAccountDefinationID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    lblScreenInformation.Text = "ADD PRODUCT FOR DISCOUNT FOR PATIENT ID - " + Convert.ToString(ViewState["PatientEntryNo"]);

                    //Set_Grid();
                    Set_Grid_Value_From_DataSet(0, false);                    

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_Aligners = null;
                    
                }
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPatientDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdPatientDetail, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SA_TPatientEntry"] as DataSet).Tables[0], pconst_grdPatientDetail_ColIndex_PatientDetailID, pconst_grdPatientDetail_ColIndex_Delete, false, pconst_grdPatientDetail_ColIndex_ProductID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPatientDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["SA_TPatientEntry"] as DataSet).Tables[0], pconst_grdPatientDetail_PatientEntryProductDetailID, pconst_grdPatientDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPatientDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                
                    objWS_Aligners = new WS_DentaSoft.WS_Aligners();
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Aligners.Save_MIS_Information(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["PatientID"]), ViewState["SA_TPatientEntry"] as DataSet, objLogin_Information.LoginUserID);

                        Set_Grid_Value_From_DataSet(0, false);

                        //$$$ If insert into database is sucessful 
                        lblMessage.Text = ("Record saved successfully.");
                        ajxmngr.Alert("Record saved successfully.");
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_Aligners = null;
                    }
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

        protected void grdPatientDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdPatientDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPatientDetail, (ViewState["SA_TPatientEntry"] as DataSet).Tables[pconstDataSet_Table_PatientDetailID], pconst_grdPatientDetail_Edit, pconst_grdPatientDetail_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdPatientDetail, pconst_grdPatientDetail_CreationDate, pconst_grdPatientDetail_ModificationDate);
        }

        //Grid New Code
        protected void grdPatientDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPatientDetail.DataSource = (DataSet)ViewState["SA_TPatientEntry"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdPatientDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPatientDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPatientDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

          
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                              
                (item[pconst_grdPatientDetail_Discount].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdPatientDetail_Discount].Controls[0] as RadNumericTextBox).MaxValue = 100;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPatientDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdPatientDetail_ProductID].Controls[0] as RadComboBox), (item[pconst_grdPatientDetail_Remarks].Controls[0] as TextBox));
            }
            
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdPatientDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;
                ((e.Item as GridEditableItem)[pconst_grdPatientDetail_ProductID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdPatientDetail_ProductID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
            }
        }

        //Grid New Code
        protected void grdPatientDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                ViewState["SA_TPatientEntry"] = null;
                ViewState["SA_TPatientEntry"] = (ViewState["SA_TPatientEntry_Original"] as DataSet).Copy();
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
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdPatientDetail.EditItems.Count != 0 || (grdPatientDetail.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdPatientDetail_ProductID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPatientDetail, varRowIndex, pconst_grdPatientDetail_ProductID, false);
                    ajxmngr.Alert("Please select Product");
                }
                if (varColumnUniqueName == pconst_grdPatientDetail_Discount)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPatientDetail, varRowIndex, pconst_grdPatientDetail_Discount, false);
                    ajxmngr.Alert("Please Provide Discount %");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SA_TPatientEntry"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PatientDetailID].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PatientDetailID].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdPatientDetail_Delete] = false;
                                DataSet_Row[pconst_grdPatientDetail_PatientEntryProductDetailID] = 0;
                                //if (Convert.ToInt32(DataSet_Row.ItemArray[3]) == Convert.ToInt32(DataSet_Row.ItemArray[5]))
                                //{
                                //    e.Canceled = true;
                                //    ajxmngr.Alert("Expense Ledger Account and Payable Ledger Account Should not be same.");
                                //    ViewState["SA_TPatientEntry"] = SQL_MyDataSet_Detail_Information;
                                //    return;
                                //}
                                //else
                                //{
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PatientDetailID].Rows.Add(DataSet_Row);
                                // }
                                ViewState["SA_TPatientEntry"] = SQL_MyDataSet_Detail_Information;
                                grdPatientDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PatientDetailID].Rows.Count;
                            }
                            else
                            {
                                //if (Convert.ToInt32(DataSet_Row.ItemArray[3]) == Convert.ToInt32(DataSet_Row.ItemArray[5]))
                                //{
                                //    e.Canceled = true;
                                //    ajxmngr.Alert("Expense Ledger Account and Payable Ledger Account Should not be same.");
                                //    ViewState["SA_TPatientEntry"] = SQL_MyDataSet_Detail_Information;
                                //    return;
                                //}
                                DataSet_Row[pconst_grdPatientDetail_Edit] = true;
                                ViewState["SA_TPatientEntry"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdPatientDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SA_TPatientEntry"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PatientDetailID].Rows[e.Item.ItemIndex][pconst_grdPatientDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PatientDetailID].Rows[e.Item.ItemIndex][pconst_grdPatientDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PatientDetailID].Rows[e.Item.ItemIndex][pconst_grdPatientDetail_Delete].ToString()));
                    ViewState["SA_TPatientEntry"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
        }

        protected void dsProduct_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.SA_MDesignProduct, 0, 0);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
