using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.LinkForms
{
    public partial class pg_PP_MCustomer_CreditCardAndeChecks : System.Web.UI.Page
    {
        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
       
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdCustomerCreditCard_Edit = "Edit";
        const string pconst_grdCustomerCreditCard_Delete = "Delete";
        const string pconst_grdCustomerCreditCard_CreditCardID = "CreditCardID";
        const string pconst_grdCustomerCreditCard_CustomerID = "CustomerID";
        const string pconst_grdCustomerCreditCard_CreditCardNo = "CreditCardNo#";
        const string pconst_grdCustomerCreditCard_Month = "Month#";
        const string pconst_grdCustomerCreditCard_Year = "Year#";
        const string pconst_grdCustomerCreditCard_Name = "Name#";
        const string pconst_grdCustomerCreditCard_Address1 = "Address1";
        const string pconst_grdCustomerCreditCard_Address2 = "Address2";
        const string pconst_grdCustomerCreditCard_City = "City";
        const string pconst_grdCustomerCreditCard_StateID = "StateID";
        const string pconst_grdCustomerCreditCard_ZipCode = "ZipCode";
        const string pconst_grdCustomerCreditCard_Country = "Country";
        const string pconst_grdCustomerCreditCard_SecurityCode = "SecurityCode#";
        const string pconst_grdCustomerCreditCard_IsDefault = "IsDefault";
        const string pconst_grdCustomerCreditCard_Remark = "Remark";
        const string pconst_grdCustomerCreditCard_Createdby = "Createdby";
        const string pconst_grdCustomerCreditCard_CreationDate = "CreationDate";
        const string pconst_grdCustomerCreditCard_ModifyBy = "ModifyBy";
        const string pconst_grdCustomerCreditCard_ModificationDate = "ModificationDate";



        const int pconst_grdCustomerCreditCard_ColIndex_Edit = 0;
        const int pconst_grdCustomerCreditCard_ColIndex_Delete = 1;
        const int pconst_grdCustomerCreditCard_ColIndex_CreditCardID = 2;
        const int pconst_grdCustomerCreditCard_ColIndex_CustomerID = 3;
        const int pconst_grdCustomerCreditCard_ColIndex_CreditCardNo = 4;
        const int pconst_grdCustomerCreditCard_ColIndex_Month = 5;
        const int pconst_grdCustomerCreditCard_ColIndex_Year = 6;
        const int pconst_grdCustomerCreditCard_ColIndex_Name = 7;
        const int pconst_grdCustomerCreditCard_ColIndex_Address1 = 8;
        const int pconst_grdCustomerCreditCard_ColIndex_Address2 = 9;
        const int pconst_grdCustomerCreditCard_ColIndex_City = 10;
        const int pconst_grdCustomerCreditCard_ColIndex_StateID = 11;
        const int pconst_grdCustomerCreditCard_ColIndex_ZipCode =12;
        const int pconst_grdCustomerCreditCard_ColIndex_Country = 13;
        const int pconst_grdCustomerCreditCard_ColIndex_SecurityCode = 14;
        const int pconst_grdCustomerCreditCard_ColIndex_IsDefault = 15;
        const int pconst_grdCustomerCreditCard_ColIndex_Remark = 16;
        const int pconst_grdCustomerCreditCard_ColIndex_Createdby = 17;
        const int pconst_grdCustomerCreditCard_ColIndex_CreationDate = 18;
        const int pconst_grdCustomerCreditCard_ColIndex_ModifyBy = 19;
        const int pconst_grdCustomerCreditCard_ColIndex_ModificationDate = 20;




        const string pconst_grdCustomer_eChecks_Edit = "Edit";
        const string pconst_grdCustomer_eChecks_Delete = "Delete";
        const string pconst_grdCustomer_eChecks_eCheckID = "eCheckID";
        const string pconst_grdCustomer_eChecks_CustomerID = "CustomerID";
        const string pconst_grdCustomer_eChecks_eChecksName = "eChecksName#";
        const string pconst_grdCustomer_eChecks_BankRoutingNumber = "BankRoutingNumber#";
        const string pconst_grdCustomer_eChecks_AccountNumber = "AccountNumber#";
        const string pconst_grdCustomer_eChecks_DriverLicense = "DriverLicense";
        const string pconst_grdCustomer_eChecks_TaxID = "TaxID#";
        const string pconst_grdCustomer_eChecks_Name = "Name#";
        const string pconst_grdCustomer_eChecks_Address1 = "Address1";
        const string pconst_grdCustomer_eChecks_Address2 = "Address2";
        const string pconst_grdCustomer_eChecks_City = "City";
        const string pconst_grdCustomer_eChecks_StateID = "StateID";
        const string pconst_grdCustomer_eChecks_ZipCode = "ZipCode";
        const string pconst_grdCustomer_eChecks_Country = "Country";
        const string pconst_grdCustomer_eChecks_CheckTypeID = "CheckTypeID#";
        const string pconst_grdCustomer_eChecks_CheckType = "CheckType";
        const string pconst_grdCustomer_eChecks_IsDefault = "IsDefault";
        const string pconst_grdCustomer_eChecks_Remark = "Remark";
        const string pconst_grdCustomer_eChecks_Createdby = "Createdby";
        const string pconst_grdCustomer_eChecks_CreationDate = "CreationDate";
        const string pconst_grdCustomer_eChecks_ModifyBy = "ModifyBy";
        const string pconst_grdCustomer_eChecks_ModificationDate = "ModificationDate";

        const int pconst_grdCustomer_eChecks_ColIndex_Edit = 0;
        const int pconst_grdCustomer_eChecks_ColIndex_Delete = 1;
        const int pconst_grdCustomer_eChecks_ColIndex_eCheckID = 2;
        const int pconst_grdCustomer_eChecks_ColIndex_CustomerID = 3;
        const int pconst_grdCustomer_eChecks_ColIndex_eChecksName = 4;
        const int pconst_grdCustomer_eChecks_ColIndex_BankRoutingNumber = 5;
        const int pconst_grdCustomer_eChecks_ColIndex_AccountNumber = 6;
        const int pconst_grdCustomer_eChecks_ColIndex_DriverLicense = 7;
        const int pconst_grdCustomer_eChecks_ColIndex_TaxID = 8;
        const int pconst_grdCustomer_eChecks_ColIndex_Name = 9;
        const int pconst_grdCustomer_eChecks_ColIndex_Address1 = 10;
        const int pconst_grdCustomer_eChecks_ColIndex_Address2 = 11;
        const int pconst_grdCustomer_eChecks_ColIndex_City = 12;
        const int pconst_grdCustomer_eChecks_ColIndex_StateID = 13;
        const int pconst_grdCustomer_eChecks_ColIndex_ZipCode = 14;
        const int pconst_grdCustomer_eChecks_ColIndex_Country = 15;
        const int pconst_grdCustomer_eChecks_ColIndex_CheckTypeID = 16;
        const int pconst_grdCustomer_eChecks_ColIndex_CheckType = 17;
        const int pconst_grdCustomer_eChecks_ColIndex_IsDefault = 18;
        const int pconst_grdCustomer_eChecks_ColIndex_Remark = 19;
        const int pconst_grdCustomer_eChecks_ColIndex_Createdby = 20;
        const int pconst_grdCustomer_eChecks_ColIndex_CreationDate = 21;
        const int pconst_grdCustomer_eChecks_ColIndex_ModifyBy = 22;
        const int pconst_grdCustomer_eChecks_ColIndex_ModificationDate = 23;





        #endregion

        #region grCreditCard

        //------------------------------------------------------------------grCreditCard----------------------------//
        protected void grdCustomerCreditCard_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCustomerCreditCard.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomerCreditCard, (ViewState["CustomerCreditCard_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdCustomerCreditCard_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerCreditCard.DataSource = (ViewState["CustomerCreditCard_DataSet"] as DataSet);
            }
        }

        protected void grdCustomerCreditCard_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerCreditCard, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerCreditCard, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //((TextBox)item[pconst_grdCustomerCreditCard_SecurityCode].Controls[0]).TextMode = TextBoxMode.Password;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerCreditCard, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox), (item[pconst_grdCustomerCreditCard_Remark].Controls[0] as TextBox));
            }
            
        }
       
        protected void grdCustomerCreditCard_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            //{
            //    if ((grdCustomerCreditCard.Items[e.Item.ItemIndex][pconst_grdCustomerCreditCard_CreditCardID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdCustomerCreditCard.Items[e.Item.ItemIndex][pconst_grdCustomerCreditCard_CreditCardID].Text != pconst_grdBlankSpace)
            //             && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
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
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["CustomerCreditCard_DataSet"] = null;
                ViewState["CustomerCreditCard_DataSet"] = (ViewState["CustomerCreditCard_DataSet"] as DataSet).Copy();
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
                        grdCustomerCreditCard.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerCreditCard_DataSet"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdCustomerCreditCard.EditItems.Count != 0 || grdCustomerCreditCard.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdCustomerCreditCard.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerCreditCard_DataSet"];
                ViewState["CustomerCreditCard_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerCreditCard_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdCustomerCreditCard.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdCustomerCreditCard.ID)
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
                                if (e.Item.OwnerGridID == grdCustomerCreditCard.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["CustomerCreditCard_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdCustomerCreditCard.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdCustomerCreditCard.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["CustomerCreditCard_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomerCreditCard.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerCreditCard_DataSet"];
                    if (e.Item.OwnerGridID == grdCustomerCreditCard.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["CustomerCreditCard_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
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

                if (varColumnUniqueName == pconst_grdCustomerCreditCard_CreditCardNo)
                {
                    ajxmngr.Alert("Please Provide CreditCard No.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerCreditCard, varItemIndex, pconst_grdCustomerCreditCard_CreditCardNo, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerCreditCard_Month)
                {
                    ajxmngr.Alert("Please Provide Month.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerCreditCard, varItemIndex, pconst_grdCustomerCreditCard_Month, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerCreditCard_Year)
                {
                    ajxmngr.Alert("Please Provide Year.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerCreditCard, varItemIndex, pconst_grdCustomerCreditCard_Year, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerCreditCard_Name)
                {
                    ajxmngr.Alert("Please Provide Name.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerCreditCard, varItemIndex, pconst_grdCustomerCreditCard_Name, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerCreditCard_SecurityCode)
                {
                    ajxmngr.Alert("Please Provide Security Code.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerCreditCard, varItemIndex, pconst_grdCustomerCreditCard_SecurityCode, false);
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerCreditCard);
            }
        }

        protected void grdCustomerCreditCard_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCustomerCreditCard_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdCustomerCreditCard_StateID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerCreditCard_StateID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerCreditCard_StateID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
                ((e.Item as GridEditableItem)[pconst_grdCustomerCreditCard_StateID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(State_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtCreditCardNo_TextChanged);

            }
        }

        void txtCreditCardNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
           
            if ((varGridEditableItem[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox).Text != "")
            {

                string CreditCardNo = (varGridEditableItem[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox).Text;
                if (CreditCardNo.Length != 20)
                {

                    ajxmngr.Alert("CreditCard No Should be 20 Digit Number Only");
                    (varGridEditableItem[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox));
                    return;
                }

                bool result = IsDigitsOnly(CreditCardNo);
                if(result ==false)
                {
                    ajxmngr.Alert("CreditCard No Should be 20 Digit Number Only");
                    (varGridEditableItem[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox));
                    return;
                }

                //int parsedValue;
                //if (!int.TryParse((varGridEditableItem[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox).Text, out parsedValue))
                //{
                //    ajxmngr.Alert("CreditCard No Should be 20 Digit Number Only");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerCreditCard_CreditCardNo].Controls[0] as TextBox));
                //    return;
                //}


            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerCreditCard_Month].Controls[0] as RadNumericTextBox));

            }
        }

        protected bool IsDigitsOnly(string str)
        {
            foreach (char c in str)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }
        protected void State_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (sender as RadComboBox).SelectedItem == null)
            {
                (sender as RadComboBox).Text = "";
                (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ajxmngr.Alert("Please Select Proper State ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerCreditCard_ZipCode].Controls[0] as TextBox));
            }

        }
        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerCreditCard_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCustomerCreditCard, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["CustomerCreditCard_DataSet"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerCreditCard);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCustomerCreditCard, (ViewState["CustomerCreditCard_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCustomerCreditCard_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCustomerCreditCard_ColIndex_CreditCardNo) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    var month = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerCreditCard_Month.Remove(pconst_grdCustomerCreditCard_Month.IndexOf("#"))]);
                    var credicardno = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerCreditCard_CreditCardNo.Remove(pconst_grdCustomerCreditCard_CreditCardNo.IndexOf("#"))]);
                    var year = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerCreditCard_Year.Remove(pconst_grdCustomerCreditCard_Year.IndexOf("#"))]);
                    var Currentyear = DateTime.Now.Year;
                    var NextLastYear= DateTime.Now.AddYears(20);
                    if (credicardno.Length != 20)
                    {
                        ajxmngr.Alert("Please Provide 20 Digit Credit Card No.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerCreditCard, i, pconst_grdCustomerCreditCard_CreditCardNo, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if ((year < Currentyear) || (year > NextLastYear.Year))
                    {
                        ajxmngr.Alert("Please Provide Proper Year");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerCreditCard, i, pconst_grdCustomerCreditCard_Year, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (month < 1 || (month > 12))
                    {
                        ajxmngr.Alert("Month Should be 1 To 12 Number");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerCreditCard, i, pconst_grdCustomerCreditCard_Month, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                   

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region grCreditCard
        //------------------------------------------------------------------grdCustomereChecks----------------------------//

        protected void grdCustomereChecks_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column_new"] == true)
            {
                for (int i = 0; i < grdCustomereChecks.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomereChecks, (ViewState["CustomereChecks_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Edit_Delete_Column_new"] = false;
            }
        }

        protected void grdCustomereChecks_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomereChecks.DataSource = (ViewState["CustomereChecks_DataSet"] as DataSet);
            }
        }

        protected void grdCustomereChecks_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomereChecks, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomereChecks, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerCreditCard, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdCustomer_eChecks_eChecksName].Controls[0] as TextBox), (item[pconst_grdCustomer_eChecks_Remark].Controls[0] as TextBox));
            }
           

        }

        protected void grdCustomereChecks_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            //{
            //    if ((grdCustomereChecks.Items[e.Item.ItemIndex][pconst_grdCustomer_eChecks_eCheckID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdCustomereChecks.Items[e.Item.ItemIndex][pconst_grdCustomer_eChecks_eCheckID].Text != pconst_grdBlankSpace)
            //             && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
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
                Update_Single_Row_In_Dataset1(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["CustomereChecks_DataSet"] = null;
                ViewState["CustomereChecks_DataSet"] = (ViewState["CustomereChecks_DataSet"] as DataSet).Copy();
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
                ViewState["Edit_Delete_Column_new"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdCustomereChecks.EditItems.Count != 0 || grdCustomereChecks.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdCustomereChecks.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomereChecks_DataSet"];
                ViewState["CustomereChecks_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void Update_Single_Row_In_Dataset1(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomereChecks_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdCustomereChecks.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdCustomereChecks.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column_grdCustomereChecks(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdCustomereChecks.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    //DataSet_Row["RemarkID"] = 0;
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["CustomereChecks_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdCustomereChecks.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdCustomereChecks.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["CustomereChecks_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomerCreditCard.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomereChecks_DataSet"];
                    if (e.Item.OwnerGridID == grdCustomereChecks.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["CustomereChecks_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void grdCustomereChecks_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdCustomer_eChecks_CheckTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomer_eChecks_CheckTypeID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomer_eChecks_CheckTypeID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
                ((e.Item as GridEditableItem)[pconst_grdCustomer_eChecks_CheckTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(CheckType_SelectedIndexChanged);
            }
        }

        protected void CheckType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (sender as RadComboBox).SelectedItem == null)
            {
                (sender as RadComboBox).Text = "";
                (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ajxmngr.Alert("Please Select Proper Check Type ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerCreditCard_IsDefault].Controls[0] as TextBox));
            }

        }


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_echakes()

        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomereChecks_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCustomereChecks, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["CustomereChecks_DataSet"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomereChecks);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCustomereChecks, (ViewState["CustomereChecks_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCustomer_eChecks_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCustomer_eChecks_ColIndex_eChecksName) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

               
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private void Display_Message_For_Compulsary_Column_grdCustomereChecks(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdCustomer_eChecks_Name)
                {
                    ajxmngr.Alert("Please Provide Name.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomereChecks, varItemIndex, pconst_grdCustomer_eChecks_Name, false);
                }
                if (varColumnUniqueName == pconst_grdCustomer_eChecks_BankRoutingNumber)
                {
                    ajxmngr.Alert("Please Provide BankRouting Number.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomereChecks, varItemIndex, pconst_grdCustomer_eChecks_BankRoutingNumber, false);
                }
                if (varColumnUniqueName == pconst_grdCustomer_eChecks_AccountNumber)
                {
                    ajxmngr.Alert("Please Provide Account Number.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomereChecks, varItemIndex, pconst_grdCustomer_eChecks_AccountNumber, false);
                }
                if (varColumnUniqueName == pconst_grdCustomer_eChecks_TaxID)
                {
                    ajxmngr.Alert("Please Provide TaxID.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomereChecks, varItemIndex, pconst_grdCustomer_eChecks_TaxID, false);
                }
                if (varColumnUniqueName == pconst_grdCustomer_eChecks_CheckTypeID)
                {
                    ajxmngr.Alert("Please Provide Check Type.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomereChecks, varItemIndex, pconst_grdCustomer_eChecks_CheckTypeID, false);
                }
                 if (varColumnUniqueName == pconst_grdCustomer_eChecks_eChecksName)
                {
                    ajxmngr.Alert("Please Provide echecks Name.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomereChecks, varItemIndex, pconst_grdCustomer_eChecks_eChecksName, false);
                }
                

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomereChecks);
            }
        }

        #endregion grdCustomereChecks

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                try
                {


                    ViewState["Edit_Delete_Column"] = true;
                    ViewState["Edit_Delete_Column_new"] = true;

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["CustomerID"] = Request.QueryString["ModuleID"];
                        hdfCustomerID.Value = Request.QueryString["ModuleID"];
                        txtCustomerCode.Text = Request.QueryString["Code"];
                        txtCustomer.Text = Request.QueryString["Description"];
                    }
                    else
                    {
                        ViewState["CustomerID"] = 0;
                    }


                    ViewState["CustomerID"] = Request.QueryString["ModuleID"];
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    SetGrid();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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

        private void SetGrid()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_MCustomer_CreditCardAndeChecks(Convert.ToInt32(ViewState["CustomerID"]));

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0)
            {

                ViewState["CustomerCreditCard_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["CustomerCreditCard_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdCustomerCreditCard.DataSource = (DataSet)ViewState["CustomerCreditCard_DataSet"];
                grdCustomerCreditCard.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerCreditCard);
                ViewState["CustomerCreditCard_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdCustomerCreditCard.DataSource = SQL_MyDataSet_Detail_Information;
                grdCustomerCreditCard.DataBind();

            }

            SQL_MyDataSet_Detail_Information1 = objWS_ProductionPlanning.Search_Detail_Information_MCustomer_eChecks(Convert.ToInt32(ViewState["CustomerID"]));
            if (SQL_MyDataSet_Detail_Information1 != null && SQL_MyDataSet_Detail_Information1.Tables.Count > 0)
            {
                ViewState["CustomereChecks_DataSet"] = SQL_MyDataSet_Detail_Information1;
                ViewState["CustomereChecks_DataSet"] = SQL_MyDataSet_Detail_Information1.Copy();

                grdCustomereChecks.DataSource = (DataSet)ViewState["CustomereChecks_DataSet"];
                grdCustomereChecks.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information1 = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomereChecks);
                ViewState["CustomereChecks_DataSet"] = SQL_MyDataSet_Detail_Information1.Copy();
                grdCustomereChecks.DataSource = SQL_MyDataSet_Detail_Information1;
                grdCustomereChecks.DataBind();

            }
            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
        }

        protected void dsState_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerCreditCard_Row"];
            try
            {
               // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMistakeProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, 0, 1);
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea,0,0);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerCreditCard_StateID].Controls[0] as RadComboBox));
            }
        }
        protected void dsState_Init1(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomereChecks_Row"];
            try
            {
                // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMistakeProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, 0, 1);
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsState1, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, 0, 0);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomer_eChecks_StateID].Controls[0] as RadComboBox));
            }
        }
        protected void dsCheckType_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomereChecks_Row"];
            try
            {
                // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMistakeProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, 0, 1);
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCheckType, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CheckType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomer_eChecks_CheckTypeID].Controls[0] as RadComboBox));
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_tOther_E_D);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                           
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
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
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varID = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {
                            varID = objWS_ProductionPlanning.Save_Detail_Information_MCustomer_CreditCard(Session, Convert.ToInt32(ViewState["CustomerID"]),objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["CustomerCreditCard_DataSet"] as DataSet));
                            if (varID == 0)
                            {

                                SetGrid();
                                ajxmngr.Alert("Record Saved Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }
        protected void btnSave_eChecks_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation_echakes() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varID = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    
                    try
                    {

                       varID = objWS_ProductionPlanning.Save_Detail_Information_MCustomer_eChakes(Session, Convert.ToInt32(ViewState["CustomerID"]), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["CustomereChecks_DataSet"] as DataSet));
                            if (varID == 0)
                            {
                                SetGrid();
                                ajxmngr.Alert("Record Saved Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnsaveDelivaryBoy);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                        
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }


    }
}
