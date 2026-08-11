using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Telerik.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
namespace BL_Common
{
    public class Common_Admin_ClassDetailInformation
    {
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Description = "Description";
        const string pconst_grd_Description1 = "Description1";
        const string pconst_grd_AttributeID = "AttributeID";
        const string pconst_grd_ValidRange = "ValidRange";
        const string pconst_grd_AttributeFormatTypeID = "AttributeFormatTypeID";
        const string pconst_grd_CharValue = "CharValue";
        const string pconst_grd_DateValue = "DateValue";
        const string pconst_grd_NumberValue = "NumberValue";
        const string pconst_grd_CharValue1 = "CharValue1";
        const string pconst_grd_InfoTypeID = "InfoTypeID";
        const string pconst_grd_Compulsory = "Compulsory";
        const string pconst_grd_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grd_ClassManagementID = "ClassManagementID";
        const string pconst_grd_Cntl_CharValue1 = "txtCharValue1";
        const string pconst_grd_Cntl_CharValue = "txtCharValue";
        const string pconst_grd_Cntl_NumberValue = "txtNumberValue";
        const string pconst_grd_Cntl_DateTimeValue = "dtpDateTimeValue";
        const string pconst_grd_Cntl_ValidRanges = "cmbValidRanges";


        public static int Save_Common_Admin_ClassDetailInformation
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varModuleID,
                int varModuleReferenceID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_DetailInformation,
                bool varCheckForAddressContactUpdate,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;

            try
            {
                if ((varCheckForAddressContactUpdate == true) && (SQL_MyDataSet_DetailInformation != null))
                {
                    for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
                    {   //$$$ Check case for delete 

                        if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"].ToString()) != 0))
                        {
                            if ((SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"].ToString() == "0" || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"].ToString() == "") && SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"].ToString() == "" && Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]) == 0 && SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"] == DBNull.Value)
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Admin_mclassdetailInformation";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"])); ;
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

                                //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                                SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }

                        //$$$ Check case for insert 
                        if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"].ToString()) == 0))
                        {
                            if (SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID_Old"].ToString() || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue_Old"].ToString() || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1_Old"].ToString() || Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]) != Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue_Old"]) || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue_Old"].ToString())
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_mclassdetailInformation";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["InfoTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassManagementID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeFormatTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ValidRange"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateValue", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberValue", Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue1", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                                //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                                SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"].ToString()) != 0))
                        {
                            if ((SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID_Old"].ToString()
                                && SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"].ToString() != 0.ToString())
                                || (SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue_Old"].ToString()
                                && SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"].ToString() != "")
                                || (Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]) != Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue_Old"])
                                && Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]) != 0)
                                || (SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue_Old"].ToString()
                                && SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"] != DBNull.Value))
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_mclassdetailInformation";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"])); ;
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["InfoTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeFormatTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ValidRange"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateValue", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberValue", Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue1", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                                //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                                SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }
                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public static DataSet Search_Detail_Information
           (
                byte varOrganizationlanguageID,
                byte varLoginLanguageID,
                int varLoginUserID,
                byte varInfoTypeID,
                int varModuleID,
                int varModuleReferenceID,
                short varSoftwareSubcomponentID)
        {
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mclassdetailInformation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationlanguageID", varOrganizationlanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubcomponentID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }

        #region Update_AddressContactInfo_Into_DataSet

        public static DataSet Update_AddressContactInfo_Into_DataSet(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet, RadGrid grdAddressInformation, int varManagementID)
        {
            DataRow[] My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                My_DataRow = SQL_MyDataSet.Tables[0].Select("ClassManagementID = " + varManagementID);

                for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                {
                    if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                    {
                        if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                        {
                            My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                            My_DataRow[i][pconst_grd_CharValue1] = (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text;
                        }
                        else
                        {
                            My_DataRow[i][pconst_grd_CharValue] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtCharValue") as RadTextBox).Text;
                            My_DataRow[i][pconst_grd_CharValue1] = (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text;
                        }
                    }
                    else if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                    {
                        if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                        {
                            My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                        }
                        else
                        {
                            if ((grdAddressInformation.Items[i][pconst_grd_Description].FindControl("dtpDateTimeValue") as RadDatePicker).SelectedDate == null)
                            {
                                My_DataRow[i][pconst_grd_DateValue] = objLogin_Information.NullDate;
                            }
                            else
                            {
                                My_DataRow[i][pconst_grd_DateValue] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("dtpDateTimeValue") as RadDatePicker).SelectedDate;
                            }
                        }
                    }
                    else if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                    {
                        if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                        {
                            My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                        }
                        else
                        {
                            if ((grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text == "")
                            {
                                My_DataRow[i][pconst_grd_NumberValue] = 0;
                            }
                            else
                            {
                                My_DataRow[i][pconst_grd_NumberValue] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text;
                            }

                        }
                    }
                }
            }
            catch
            {
                SQL_MyDataSet = null;
            }
            finally
            {
                My_DataRow = null;
            }
            return SQL_MyDataSet;
        }

        #endregion

        #region Set_AddressContact_Value_From_Datail_DataSet

        public static Common.Enum_ProcedureSuccessfulUnsuccessful Set_AddressContact_Value_From_Datail_DataSet(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet, RadGrid grdAddressInformation, int varManagementID)
        {
            Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            returnVal = Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            byte varAttributeFormatTypeID;
            int varAttributeID;
            bool varValidRange;
            int varClassManagementID;
            DataRow[] My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                My_DataRow = SQL_MyDataSet.Tables[0].Select("ClassManagementID = " + varManagementID);

                for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                {
                    varAttributeFormatTypeID = Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text);
                    varAttributeID = Convert.ToInt32((grdAddressInformation.Items[i][pconst_grd_AttributeID].Controls[0] as TextBox).Text);
                    varValidRange = (grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked;
                    varClassManagementID = Convert.ToInt32((grdAddressInformation.Items[i][pconst_grd_ClassManagementID].Controls[0] as TextBox).Text);
                    if (varAttributeFormatTypeID != 0)
                    {
                        if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                        {
                            if (varValidRange == true)
                            {
                                BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varClassManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                if (My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                }
                                (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue1].ToString();
                            }
                            else
                            {
                                (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtCharValue") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue].ToString();
                                (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue1].ToString();

                            }
                        }

                        if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                        {
                            if (varValidRange == true)
                            {
                                BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varClassManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                if (My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                }
                            }
                            else
                            {
                                (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtNumberValue") as RadNumericTextBox).Text = My_DataRow[i][pconst_grd_NumberValue].ToString();
                            }
                        }
                        if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                        {
                            if (varValidRange == true)
                            {
                                BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varClassManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                if (My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                }

                            }

                            else
                            {
                                if (My_DataRow[i][pconst_grd_DateValue].ToString().Equals(objLogin_Information.NullDate.ToString()))
                                {
                                    (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("dtpDateTimeValue") as RadDatePicker).Clear();
                                }
                                else
                                {
                                    (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("dtpDateTimeValue") as RadDatePicker).SelectedDate = Convert.ToDateTime(My_DataRow[i][pconst_grd_DateValue]);
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                returnVal = Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                My_DataRow = null;
            }
            return returnVal;
        }

        #endregion

        #region Address_SavingContact_Validation

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful AddressContact_Saving_Validation(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information, int varManagementID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataRow[] My_DataRow = SQL_MyDataSet_Detail_Information.Tables[0].Select("ClassManagementID = " + varManagementID);
                for (int i = 0; i < My_DataRow.Length; i++)
                {
                    if (Convert.ToBoolean((My_DataRow[i][pconst_grd_Compulsory])) == true)
                    {
                        if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                        {
                            if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                            {
                                if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "0")
                                {
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                            else
                            {
                                if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "") //&& Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                {
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                        }
                        if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                        {
                            if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                            {
                                if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "0")
                                {
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                            else
                            {
                                if (Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == "0")
                                {
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            }
                        }
                        if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                        {
                            if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                            {
                                if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "0")
                                {
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                            else
                            {
                                if ((Convert.ToString(My_DataRow[i][pconst_grd_DateValue]) == objLogin_Information.NullDate.ToShortDateString()))
                                {
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }

                }



            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Deselect_For_Repeated_Infosubtype

        public static void Deselect_For_Repeated_Infosubtype(RadComboBox cmbAddress)
        {
            for (int i = 0; i < cmbAddress.Items.Count; i++)
            {
                for (int j = 0; j < cmbAddress.Items.Count; j++)
                {
                    if ((cmbAddress.Items[i].FindControl("ckInfoAvailable") as CheckBox).Checked == true)
                    {
                        if (i != j)
                        {
                            if ((cmbAddress.Items[i].FindControl("hdfInfosubtypeID") as HiddenField).Value == (cmbAddress.Items[j].FindControl("hdfInfosubtypeID") as HiddenField).Value)
                            {
                                cmbAddress.Items[j].Enabled = false;
                            }
                        }
                    }
                }
            }
        }

        #endregion

        #region Select_For_Repeated_Infosubtype

        public static void Select_For_Repeated_Infosubtype(RadComboBox cmbAddress)
        {
            for (int i = 0; i < cmbAddress.Items.Count; i++)
            {
                for (int j = 0; j < cmbAddress.Items.Count; j++)
                {
                    if ((cmbAddress.Items[i].FindControl("ckInfoAvailable") as CheckBox).Checked == false)
                    {
                        if (i != j)
                        {
                            if ((cmbAddress.Items[i].FindControl("hdfInfosubtypeID") as HiddenField).Value == (cmbAddress.Items[j].FindControl("hdfInfosubtypeID") as HiddenField).Value)
                            {
                                cmbAddress.Items[j].Enabled = true;
                            }
                        }
                    }
                }
            }
        }

        #endregion

        #region AddreessContact_Information_Exists

        public static bool AddreessContact_Information_Exists(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information, int varManagementID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataRow[] My_DataRow = SQL_MyDataSet_Detail_Information.Tables[0].Select("ClassManagementID = " + varManagementID);
                for (int i = 0; i < My_DataRow.Length; i++)
                {
                    if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                    {
                        if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                        {
                            if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) != "0")
                            {
                                return true;
                            }

                        }
                        else
                        {
                            if ((Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) != "")) //&& Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) != ""))
                            {
                                return true;
                            }
                        }

                    }
                    if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                    {
                        if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                        {
                            if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) != "0")
                            {
                                return true;
                            }

                        }
                        else
                        {
                            if (Convert.ToDecimal(My_DataRow[i][pconst_grd_NumberValue]) != 0)
                            {
                                return true;
                            }
                        }

                    }
                    if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                    {
                        if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                        {
                            if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) != "0")
                            {
                                return true;
                            }

                        }
                        else
                        {
                            if (Convert.ToString(My_DataRow[i][pconst_grd_DateValue]) != objLogin_Information.NullDate.ToString())
                            {
                                return true;

                            }
                        }

                    }
                }

            }
            catch
            {
                return false;
            }
            finally
            {

            }
            return false;

        }

        #endregion

        #region Reset_GridAndDataSet_AddressContactInfo

        public static DataSet Reset_GridAndDataSet_AddressContactInfo(DataSet SQL_MyDataSet, DataSet SQL_MyDataSet_MultiLang, int varManagementID, bool varClearAll)
        {
            DataRow[] My_DataRow;
            DataRow[] My_DataRow_MultiLang;
            try
            {
                if (varClearAll == true)
                {
                    for (int i = 0; i < SQL_MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        SQL_MyDataSet.Tables[0].Rows[i][pconst_grd_AttributeValidRangeID] = 0;
                        SQL_MyDataSet.Tables[0].Rows[i][pconst_grd_CharValue] = "";
                        SQL_MyDataSet.Tables[0].Rows[i][pconst_grd_CharValue1] = "";
                        SQL_MyDataSet.Tables[0].Rows[i][pconst_grd_DateValue] = System.DBNull.Value;
                        SQL_MyDataSet.Tables[0].Rows[i][pconst_grd_NumberValue] = 0;

                    }
                    if (SQL_MyDataSet_MultiLang != null)
                    {
                        for (int i = 0; i < SQL_MyDataSet_MultiLang.Tables[0].Rows.Count; i++)
                        {
                            SQL_MyDataSet_MultiLang.Tables[0].Rows[i][pconst_grd_CharValue] = "";
                        }
                    }
                }
                else
                {
                    My_DataRow = SQL_MyDataSet.Tables[0].Select("ClassManagementID = " + varManagementID);

                    for (int i = 0; i < My_DataRow.Length; i++)
                    {
                        My_DataRow[i][pconst_grd_AttributeValidRangeID] = 0;
                        My_DataRow[i][pconst_grd_CharValue] = "";
                        My_DataRow[i][pconst_grd_CharValue1] = "";
                        My_DataRow[i][pconst_grd_DateValue] = System.DBNull.Value;
                        My_DataRow[i][pconst_grd_NumberValue] = 0;

                    }
                    if (SQL_MyDataSet_MultiLang != null)
                    {
                        My_DataRow_MultiLang = SQL_MyDataSet_MultiLang.Tables[0].Select("ClassManagementID = " + varManagementID);

                        for (int i = 0; i < My_DataRow_MultiLang.Length; i++)
                        {
                            My_DataRow_MultiLang[i][pconst_grd_CharValue] = "";


                        }
                    }
                }

            }
            catch (Exception ex)
            {
                SQL_MyDataSet = null;
                throw ex;
            }
            finally
            {
                My_DataRow = null;
            }
            return SQL_MyDataSet;
        }
        #endregion

        public static void Set_Grid_Control(System.Web.SessionState.HttpSessionState Session, RadGrid grd, RadComboBox rdCombo, ImageButton imgbtnCancel, ImageButton imgbtnConfirm, string varOtherLanguageUniqueName, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                byte varAttributeFormatTypeID = Convert.ToByte((item[pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text);
                bool varValidRange = (item[pconst_grd_ValidRange].Controls[0] as CheckBox).Checked;
                int varAttributeID = Convert.ToInt32((item[pconst_grd_AttributeID].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grd_AttributeID].Controls[0] as TextBox).Text);
                int varClassManagementID = Convert.ToInt32(rdCombo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : rdCombo.SelectedValue);
                bool varIsDeactivate = Convert.ToBoolean((rdCombo.Items[rdCombo.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (rdCombo.Items[rdCombo.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value);
                ImageButton btnOtherLanguage = (ImageButton)item[varOtherLanguageUniqueName].FindControl("imgbtnLanguage");
                if (varIsDeactivate == true)
                {
                    imgbtnCancel.Enabled = false;
                    imgbtnConfirm.Enabled = false;
                }
                else
                {
                    imgbtnCancel.Enabled = true;
                    imgbtnConfirm.Enabled = true;
                }

                if (varAttributeFormatTypeID != 0)
                {
                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                    {
                        if (varValidRange == true)
                        {
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Visible = true;
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            btnOtherLanguage.Visible = false;
                            if (varIsDeactivate == true)
                            {
                                (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = false;
                            }
                            else
                            {
                                (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = true;
                            }
                        }
                        else
                        {
                            (e.Item.FindControl("txtCharValue") as RadTextBox).Visible = true;
                            (e.Item.FindControl("txtCharValue") as RadTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            if (varIsDeactivate == true)
                            {
                                (e.Item.FindControl("txtCharValue") as RadTextBox).ReadOnly = true;
                                btnOtherLanguage.Enabled = false;

                            }
                            else
                            {
                                (e.Item.FindControl("txtCharValue") as RadTextBox).ReadOnly = false;
                                btnOtherLanguage.Enabled = true;
                            }
                            if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                            {
                                (e.Item.FindControl("txtCharValue1") as RadTextBox).Visible = true;
                                (e.Item.FindControl("txtCharValue1") as RadTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                                if (varIsDeactivate == true)
                                {
                                    (e.Item.FindControl("txtCharValue1") as RadTextBox).ReadOnly = true;
                                }
                                else
                                {
                                    (e.Item.FindControl("txtCharValue1") as RadTextBox).ReadOnly = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        btnOtherLanguage.Visible = false;
                    }
                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                    {
                        if (varValidRange == true)
                        {
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Visible = true;
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            if (varIsDeactivate == true)
                            {
                                (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = false;
                            }
                            else
                            {
                                (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = true;
                            }
                        }
                        else
                        {
                            (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Visible = true;
                            (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                            (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            if (varIsDeactivate == true)
                            {
                                (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).ReadOnly = true;
                            }
                            else
                            {
                                (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).ReadOnly = false;
                            }
                        }

                    }

                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                    {
                        if (varValidRange == true)
                        {
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Visible = true;
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            if (varIsDeactivate == true)
                            {
                                (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = false;
                            }
                            else
                            {
                                (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = true;
                            }
                        }
                        else
                        {
                            (e.Item.FindControl("dtpDateTimeValue") as RadDatePicker).Visible = true;
                            (e.Item.FindControl("dtpDateTimeValue") as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            if (varIsDeactivate == true)
                            {
                                (e.Item.FindControl("dtpDateTimeValue") as RadDatePicker).Enabled = false;
                            }
                            else
                            {
                                (e.Item.FindControl("dtpDateTimeValue") as RadDatePicker).Enabled = true;
                            }
                        }
                    }
                }
            }
        }

        public static int Save_Common_Admin_ClassDetailInformation_New
        (System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            int varModuleID,
            int varModuleReferenceID,
            DataSet SQL_MyDataSet_DetailInformation,
            bool varCheckForAddressContactUpdate,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varCheckForAddressContactUpdate == true)
                {
                    for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
                    {   //$$$ Check case for delete 

                        if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"].ToString()) != 0))
                        {
                            if (SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"].ToString() == Common.Const_Zero_Value_In_String_DataType && SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"].ToString() == "" && SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1"].ToString() == "" && (Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"].ToString()) == 0) && (SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"].ToString() == objLogin_Information.NullDate.ToString() || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"].ToString() == ""))
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Admin_mclassdetailInformation";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["InfoTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                            }
                        }

                        //$$$ Check case for insert
                        if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"].ToString()) == 0))
                        {
                            if (SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID_Old"].ToString() || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue_Old"].ToString() || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1_Old"].ToString() || Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]) != Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue_Old"]) || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue_Old"].ToString())
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_mclassdetailInformation";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["InfoTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassManagementID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeFormatTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ValidRange"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"]);
                                //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                                //{
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue1", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1"]);
                                //}
                                //else
                                //{
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"]);
                                //}
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateValue", Convert.ToDateTime(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberValue", Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"].ToString()) != 0))
                        {
                            if (SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID_Old"].ToString() || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue_Old"].ToString() || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1_Old"].ToString() || Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]) != Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue_Old"]) || SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"].ToString() != SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue_Old"].ToString())
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_mclassdetailInformation";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassDetailInformationID"])); ;
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["InfoTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeFormatTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ValidRange"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeValidRangeID"]);
                                //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                                //{
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue1", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue1"]);
                                //}
                                //else
                                //{
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CharValue"]);
                                //}
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateValue", Convert.ToDateTime(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DateValue"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberValue", Convert.ToDecimal(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["NumberValue"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }
                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }
                    }

                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SetGridControlFocus_New(RadGrid grdAddressInformation, RadAjaxManager ajxmngr)
        {
            try
            {
                if (grdAddressInformation.Items.Count > 0)
                {
                    if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).Visible == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox));
                    }
                    else if ((grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue") as RadTextBox).Visible == true || (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Visible == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue") as RadTextBox));
                    }
                    else if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Visible == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox));
                    }
                    else if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("txtDateTimeValue") as TextBox).Visible == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("txtDateTimeValue") as TextBox));
                    }
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch 
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

        }


        #region common function for page supplier customer address information save..........

        public static int Save_Common_Admin_ClassInformation_Address
          (
              System.Web.SessionState.HttpSessionState Session,
              short varSoftwareSubComponentID,
              string varSerialNo,
              int varClassManagementID,
              int varModuleID,
              int varModuleReferenceID,

              DataSet SQL_MyDataSet_DetailInformation,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;
            DataRow[] My_DataRow;
            //My_DataRow = SQL_MyDataSet_DetailInformation.Tables[varSerialNo].Select(("ClassManagementID = " + varClassManagementID + "and SerialNo =" + varSerialNo));
            My_DataRow = SQL_MyDataSet_DetailInformation.Tables[varSerialNo].Select("ClassManagementID = " + varClassManagementID);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < My_DataRow.Length; i++)
                {   //$$$ Check case for delete 

                    if ((Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"].ToString()) != 0))
                    {
                        if (My_DataRow[i]["AttributeValidRangeID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType && My_DataRow[i]["CharValue"].ToString() == "" && My_DataRow[i]["CharValue1"].ToString() == "" && My_DataRow[i]["NumberValue"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType && My_DataRow[i]["DateValue"].ToString() == objLogin_Information.NullDate.ToString())
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Admin_mclassdetailInformation";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(My_DataRow[i]["InfoTypeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"].ToString()) == 0))
                    {
                        if (My_DataRow[i]["AttributeValidRangeID"].ToString() != My_DataRow[i]["AttributeValidRangeID_Old"].ToString() || My_DataRow[i]["CharValue"].ToString() != My_DataRow[i]["CharValue_Old"].ToString() || My_DataRow[i]["CharValue1"].ToString() != My_DataRow[i]["CharValue1_Old"].ToString() || Convert.ToInt64(My_DataRow[i]["NumberValue"]) != Convert.ToInt64(My_DataRow[i]["NumberValue_Old"]) || My_DataRow[i]["DateValue"].ToString() != My_DataRow[i]["DateValue_Old"].ToString())
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_mclassdetailInformation";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(My_DataRow[i]["InfoTypeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", Convert.ToInt32(My_DataRow[i]["ClassManagementID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(My_DataRow[i]["AttributeFormatTypeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", My_DataRow[i]["ValidRange"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(My_DataRow[i]["ClassAttributeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", My_DataRow[i]["AttributeValidRangeID"]);
                            if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", My_DataRow[i]["CharValue1"]);
                            }
                            else
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", My_DataRow[i]["CharValue"]);
                            }

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateValue", My_DataRow[i]["DateValue"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberValue", Convert.ToDecimal(My_DataRow[i]["NumberValue"]));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"].ToString()) != 0))
                    {
                        if (My_DataRow[i]["AttributeValidRangeID"].ToString() != My_DataRow[i]["AttributeValidRangeID_Old"].ToString() || My_DataRow[i]["CharValue"].ToString() != My_DataRow[i]["CharValue_Old"].ToString() || My_DataRow[i]["CharValue1"].ToString() != My_DataRow[i]["CharValue1_Old"].ToString() || Convert.ToInt64(My_DataRow[i]["NumberValue"]) != Convert.ToInt64(My_DataRow[i]["NumberValue_Old"]) || My_DataRow[i]["DateValue"].ToString() != My_DataRow[i]["DateValue_Old"].ToString())
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_mclassdetailInformation";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToInt32(My_DataRow[i]["ClassDetailInformationID"])); ;
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(My_DataRow[i]["InfoTypeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(My_DataRow[i]["AttributeFormatTypeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", My_DataRow[i]["ValidRange"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(My_DataRow[i]["ClassAttributeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", My_DataRow[i]["AttributeValidRangeID"]);
                            if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", My_DataRow[i]["CharValue1"]);
                            }
                            else
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CharValue", My_DataRow[i]["CharValue"]);
                            }
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateValue", My_DataRow[i]["DateValue"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberValue", Convert.ToDecimal(My_DataRow[i]["NumberValue"]));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        #endregion

        public static int Remove_Common_Admin_ClassInformation_Address
              (
                  System.Web.SessionState.HttpSessionState Session,
                  short varModuleSoftwareSubComponentID,
                  byte varInfoTypeID,
                  int varModuleID,
                  int varModuleReferenceID,
                  SqlCommand SQL_MyCommand,
                  SqlTransaction SQL_MyTran,
                  SqlConnection SQL_MyConnection
              )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_Admin_mclassdetailInformation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.Parameters.AddWithValue("@ClassDetailInformationID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

                SQL_MyCommand.Connection = SQL_MyConnection;
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }
        #region Address_SavingContact_Validation

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful AddressContact_Saving_Validation_MM(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, RadGrid grdAddressContact, DataSet SQL_MyDataSet_Detail_Information, int varManagementID, params short[] arrArgumentSerialNo)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (arrArgumentSerialNo.GetUpperBound(0) == -1)
                {
                    DataRow[] My_DataRow = SQL_MyDataSet_Detail_Information.Tables[0].Select("ClassManagementID = " + varManagementID);
                    for (int i = 0; i < My_DataRow.Length; i++)
                    {
                        if (Convert.ToBoolean((My_DataRow[i][pconst_grd_Compulsory])) == true)
                        {
                            if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                            {
                                if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                }
                                else
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "")
                                    {
                                        if ((objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description1, pconst_grd_CharValue1, false);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_CharValue, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                    else
                                    {
                                        if ((objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description1, pconst_grd_Cntl_CharValue1, false);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                    }
                                }

                            }
                            if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                            {
                                if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                }
                                else
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_NumberValue, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                    }
                                }
                            }
                            if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                            {
                                if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                }
                                else
                                {
                                    if ((Convert.ToString(My_DataRow[i][pconst_grd_DateValue]) == objLogin_Information.NullDate.ToShortDateString()))
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_DateTimeValue, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }

                    }
                }
                else
                {
                    DataRow[] My_DataRow = SQL_MyDataSet_Detail_Information.Tables[arrArgumentSerialNo[0].ToString()].Select("ClassManagementID = " + varManagementID);
                    for (int i = 0; i < My_DataRow.Length; i++)
                    {
                        if (Convert.ToBoolean((My_DataRow[i][pconst_grd_Compulsory])) == true)
                        {
                            if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                            {
                                if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                }
                                else
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "")
                                    {
                                        if ((objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description1, pconst_grd_Cntl_CharValue1, false);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                        else
                                        {
                                            if ((objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                            {
                                                if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_CharValue, false);
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            }
                                        }
                                    }

                                }
                                if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                                {
                                    if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                    {
                                        if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    }
                                    else
                                    {
                                        if (Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == Common.Const_Zero_Value_In_String_DataType)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_NumberValue, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                        }
                                    }
                                }
                                if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                                {
                                    if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                    {
                                        if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    }
                                    else
                                    {
                                        if ((Convert.ToString(My_DataRow[i][pconst_grd_DateValue]) == objLogin_Information.NullDate.ToShortDateString()))
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_DateTimeValue, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }

                        }
                    }
                    //
                }
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        
        public static void Set_Grid_Control_New(System.Web.SessionState.HttpSessionState Session, RadGrid grd, RadComboBox rdCombo, ImageButton imgbtnCancel, ImageButton imgbtnConfirm, string varOtherLanguageUniqueName, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                byte varAttributeFormatTypeID = Convert.ToByte((item[pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text);
                bool varValidRange = (item[pconst_grd_ValidRange].Controls[0] as CheckBox).Checked;
                int varAttributeID = Convert.ToInt32((item[pconst_grd_AttributeID].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grd_AttributeID].Controls[0] as TextBox).Text);
                int varClassManagementID = Convert.ToInt32(rdCombo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : rdCombo.SelectedValue);
            //    bool varDeactivate = Convert.ToBoolean((rdCombo.Items[rdCombo.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (rdCombo.Items[rdCombo.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value);
                ImageButton btnOtherLanguage = (ImageButton)item[varOtherLanguageUniqueName].FindControl("imgbtnLanguage");
                //if (varDeactivate == true)
                //{
                //    imgbtnCancel.Enabled = false;
                //    imgbtnConfirm.Enabled = false;
                //}
                //else
                //{
                //    imgbtnCancel.Enabled = true;
                //    imgbtnConfirm.Enabled = true;
                //}

                if (varAttributeFormatTypeID != 0)
                {
                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                    {
                        if (varValidRange == true)
                        {
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Visible = true;
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            btnOtherLanguage.Visible = false;
                            //if (varDeactivate == true)
                            //{
                            //    (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = false;
                            //}
                            //else
                            //{
                            //    (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = true;
                            //}
                        }
                        else
                        {
                            (e.Item.FindControl("txtCharValue") as RadTextBox).Visible = true;
                            (e.Item.FindControl("txtCharValue") as RadTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            (e.Item.FindControl("txtCharValue") as RadTextBox).AutoCompleteType = AutoCompleteType.Disabled;
                            //if (varDeactivate == true)
                            //{
                            //    (e.Item.FindControl("txtCharValue") as RadTextBox).ReadOnly = true;
                            //    btnOtherLanguage.Enabled = false;

                            //}
                            //else
                            //{
                            //    (e.Item.FindControl("txtCharValue") as RadTextBox).ReadOnly = false;
                            //    btnOtherLanguage.Enabled = true;
                            //}
                            if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                            {
                                (e.Item.FindControl("txtCharValue1") as RadTextBox).Visible = true;
                                (e.Item.FindControl("txtCharValue1") as RadTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                                (e.Item.FindControl("txtCharValue1") as RadTextBox).AutoCompleteType = AutoCompleteType.Disabled;
                                //if (varDeactivate == true)
                                //{
                                //    (e.Item.FindControl("txtCharValue1") as RadTextBox).ReadOnly = true;
                                //}
                                //else
                                //{
                                //    (e.Item.FindControl("txtCharValue1") as RadTextBox).ReadOnly = false;
                                //}
                            }

                            btnOtherLanguage.AccessKey = "L";
                        }
                    }
                    else
                    {
                        btnOtherLanguage.Visible = false;
                    }
                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                    {
                        if (varValidRange == true)
                        {
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Visible = true;
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            //if (varDeactivate == true)
                            //{
                            //    (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = false;
                            //}
                            //else
                            //{
                            //    (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = true;
                            //}
                        }
                        else
                        {
                            (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Visible = true;
                            (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).EnabledStyle.HorizontalAlign = HorizontalAlign.Right;
                            (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            //if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
                            //{
                            //    (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Attributes.Add("onkeyup", "ConvertNumbersToOtherLanguage(2,this)");
                            //    (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,0,922337203685476.5807,true,false)");
                            //}
                            //if (varDeactivate == true)
                            //{
                            //    (e.Item.FindControl("txtNumberValue") as RadTextBox).ReadOnly = true;
                            //}
                            //else
                            //{
                            //    (e.Item.FindControl("txtNumberValue") as RadTextBox).ReadOnly = false;
                            //}
                        }

                    }

                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                    {
                        if (varValidRange == true)
                        {
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Visible = true;
                            (e.Item.FindControl("cmbValidRanges") as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            //if (varDeactivate == true)
                            //{
                            //    (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = false;
                            //}
                            //else
                            //{
                            //    (e.Item.FindControl("cmbValidRanges") as RadComboBox).Enabled = true;
                            //}
                        }
                        else
                        {
                            (e.Item.FindControl("txtDateTimeValue") as TextBox).Visible = true;
                            (e.Item.FindControl("txtDateTimeValue") as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            //if (varDeactivate == true)
                            //{
                            //    (e.Item.FindControl("txtDateTimeValue") as TextBox).Enabled = false;
                            //}
                            //else
                            //{
                            //    (e.Item.FindControl("txtDateTimeValue") as TextBox).Enabled = true;
                            //}
                        }
                    }
                }
            }
        }

        #region Set_AddressContact_Value_From_Datail_DataSet_New

        public static Common.Enum_ProcedureSuccessfulUnsuccessful Set_AddressContact_Value_From_Datail_DataSet_New(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, DataSet SQL_MyDataSet, RadGrid grdAddressInformation, int varManagementID, params short[] arrArgumentSerialNo)
        {
            Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            returnVal = Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            byte varAttributeFormatTypeID;
            int varAttributeID;
            bool varValidRange;
            DataRow[] My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (arrArgumentSerialNo.GetUpperBound(0) == -1)
                {
                    My_DataRow = SQL_MyDataSet.Tables[0].Select("ClassManagementID = " + varManagementID);

                    for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                    {
                        if (grdAddressInformation.Items[i].IsInEditMode == true)
                        {
                            varAttributeFormatTypeID = Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text);
                            varAttributeID = Convert.ToInt32((grdAddressInformation.Items[i][pconst_grd_AttributeID].Controls[0] as TextBox).Text);
                            varValidRange = (grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked;

                            if (varAttributeFormatTypeID != 0)
                            {
                                if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                                {
                                    if (varValidRange == true)
                                    {
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue1].ToString();
                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox));
                                        }
                                    }
                                    else
                                    {
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtCharValue") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue].ToString();
                                        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue1].ToString();
                                            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox));
                                        }

                                    }
                                }

                                if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                                {
                                    if (varValidRange == true)
                                    {
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox));
                                    }
                                    else
                                    {
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow[i][pconst_grd_NumberValue].ToString());

                                        if ((grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text != "")
                                        {
                                            if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text)) == 0)
                                            {
                                                (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text = "";
                                            }
                                            else
                                            {
                                                (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Math.Round(Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text)), 0).ToString());
                                            }
                                        }
                                    }
                                }
                                if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                                {
                                    if (varValidRange == true)
                                    {
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox));
                                    }

                                    else
                                    {
                                        if (My_DataRow[i][pconst_grd_DateValue].ToString().Equals(objLogin_Information.NullDate.ToString()))
                                        {
                                            (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox).Text = "";
                                            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,(grdAddressInformation.Items[0][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox)); 
                                        }
                                        else
                                        {
                                            (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow[i][pconst_grd_DateValue].ToString());
                                            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,(grdAddressInformation.Items[0][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox)); 
                                        }

                                    }

                                }
                            }
                        }
                    }
                    //if (grdAddressInformation.Items.Count > 0)
                    //{
                    //    if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).Visible == true)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox));
                    //    }
                    //    else if ((grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue") as RadTextBox).Visible == true || (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Visible == true)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue") as RadTextBox));
                    //    }
                    //    else if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Visible == true)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox));
                    //    }
                    //    else if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox).Visible == true)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox));
                    //    }
                    //}

                }
                else
                {
                    My_DataRow = SQL_MyDataSet.Tables[arrArgumentSerialNo[0].ToString()].Select("ClassManagementID = " + varManagementID);

                    for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                    {
                        if (grdAddressInformation.Items[i].IsInEditMode == true)
                        {
                            varAttributeFormatTypeID = Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text);
                            varAttributeID = Convert.ToInt32((grdAddressInformation.Items[i][pconst_grd_AttributeID].Controls[0] as TextBox).Text);
                            varValidRange = (grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked;

                            if (varAttributeFormatTypeID != 0)
                            {
                                if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                                {
                                    if (varValidRange == true)
                                    {
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue1].ToString();
                                            //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox));
                                        }
                                    }
                                    else
                                    {
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtCharValue") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue].ToString();
                                        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text = My_DataRow[i][pconst_grd_CharValue1].ToString();
                                            //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox));
                                        }

                                    }
                                }

                                if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                                {
                                    if (varValidRange == true)
                                    {
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox));
                                    }
                                    else
                                    {
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow[i][pconst_grd_NumberValue].ToString());
                                        if ((grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text != "")
                                        {
                                            if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text)) == 0)
                                            {
                                                (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text = "";
                                            }
                                            else
                                            {
                                                (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Math.Round(Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Text)), 0).ToString());
                                            }
                                        }
                                    }
                                }
                                if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                                {
                                    if (varValidRange == true)
                                    {
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varManagementID, varAttributeID, objLogin_Information.LoginLanguageID, false, true);
                                        (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue = My_DataRow[i][pconst_grd_AttributeValidRangeID].ToString();
                                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox));
                                    }

                                    else
                                    {
                                        if (My_DataRow[i][pconst_grd_DateValue].ToString().Equals(objLogin_Information.NullDate.ToString()))
                                        {
                                            (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox).Text = "";
                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox));
                                        }
                                        else
                                        {
                                            (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow[i][pconst_grd_DateValue].ToString());
                                            //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,(grdAddressInformation.Items[0][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox)); 
                                        }

                                    }

                                }
                            }
                        }
                    }
                    //if (grdAddressInformation.Items.Count > 0)
                    //{
                    //    if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).Visible == true)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox));
                    //    }
                    //    else if ((grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue") as RadTextBox).Visible == true || (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Visible == true)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description1].FindControl("txtCharValue") as RadTextBox));
                    //    }
                    //    else if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox).Visible == true)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("txtNumberValue") as RadNumericTextBox));
                    //    }
                    //    else if ((grdAddressInformation.Items[0][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox).Visible == true)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAddressInformation.Items[0][pconst_grd_Description].FindControl("dtpDateTimeValue") as TextBox));
                    //    }
                    //}


                }
            }
            catch
            {
                returnVal = Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                My_DataRow = null;
            }
            return returnVal;
        }

        #endregion

        #region Address_Contact_Validation

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Address_Contact_Validation(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, DataSet SQL_MyDataSet_Detail_Information, BL_Common.Common.Enum_Auto_admin_infotype enuminfotype, RadComboBox rdCombo, RadTextBox txtDescription, RadGrid rdgrid, RadTabStrip rdtabstrip, RadMultiPage rdmulpage)
        {
            //for (int i = 0; i < rdCombo.Items.Count; i++)
            //{
            //    if ((rdCombo.Items[i].FindControl("ckValidationFailed") as CheckBox).Checked == true)
            //    {
            //        rdCombo.SelectedIndex = i;
            //        txtDescription.Text = (rdCombo.Items[rdCombo.SelectedIndex].FindControl("lblDescription") as Label).Text;

            //        if (enuminfotype == Common.Enum_Auto_admin_infotype.Address)
            //        {
            //            rdtabstrip.SelectedIndex = 0;
            //            rdmulpage.SelectedIndex = 0;
            //        }
            //        else if (enuminfotype == Common.Enum_Auto_admin_infotype.Contact)
            //        {
            //            rdtabstrip.SelectedIndex = 1;
            //            rdmulpage.SelectedIndex = 1;
            //        }
            //        else
            //        {
            //            rdtabstrip.SelectedIndex = 2;
            //            rdmulpage.SelectedIndex = 2;
            //        }

            //        int varClassManagementID = Convert.ToInt32(rdCombo.SelectedValue);
            //        rdgrid.DataSource = SQL_MyDataSet_Detail_Information.Tables[0].Select("ClassManagementID = " + varClassManagementID);
            //        rdgrid.Rebind();

            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //}

            return Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion
        #region Update_AddressContactInfo_Into_DataSet_New
        //Gokul
        public static DataSet Update_AddressContactInfo_Into_DataSet_New(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet, RadGrid grdAddressInformation, int varManagementID, params short[] arrArgumentSerialNo)
        {
            DataRow[] My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (arrArgumentSerialNo.GetUpperBound(0) == -1)
                {
                    My_DataRow = SQL_MyDataSet.Tables[0].Select("ClassManagementID = " + varManagementID);

                    for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                    {
                        if (grdAddressInformation.Items[i].IsInEditMode == true)
                        {
                            if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                            {
                                if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                                {
                                    My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                    {
                                        My_DataRow[i][pconst_grd_CharValue1] = (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text;
                                    }
                                }
                                else
                                {
                                    My_DataRow[i][pconst_grd_CharValue] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtCharValue") as RadTextBox).Text;
                                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                    {
                                        My_DataRow[i][pconst_grd_CharValue1] = (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text;
                                    }
                                }
                            }
                            else if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                            {
                                if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                                {
                                    My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                                }
                                else
                                {
                                    if ((grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtDateTimeValue") as TextBox).Text == "")
                                    {
                                        My_DataRow[i][pconst_grd_DateValue] = objLogin_Information.NullDate;
                                    }
                                    else
                                    {
                                        My_DataRow[i][pconst_grd_DateValue] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtDateTimeValue") as TextBox).Text));
                                    }
                                }
                            }
                            else if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                            {
                                if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                                {
                                    My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                                }
                                else
                                {
                                    if ((grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadTextBox).Text == "")
                                    {
                                        My_DataRow[i][pconst_grd_NumberValue] = 0;
                                    }
                                    else
                                    {
                                        My_DataRow[i][pconst_grd_NumberValue] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadTextBox).Text);
                                    }

                                }
                            }
                        }
                    }
                }
                else
                {
                    My_DataRow = SQL_MyDataSet.Tables[arrArgumentSerialNo[0].ToString()].Select("ClassManagementID = " + varManagementID);

                    for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                    {
                        if (grdAddressInformation.Items[i].IsInEditMode == true)
                        {
                            if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                            {
                                if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                                {
                                    My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                    {
                                        My_DataRow[i][pconst_grd_CharValue1] = (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text;
                                    }
                                }
                                else
                                {
                                    My_DataRow[i][pconst_grd_CharValue] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtCharValue") as RadTextBox).Text;
                                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                    {
                                        My_DataRow[i][pconst_grd_CharValue1] = (grdAddressInformation.Items[i][pconst_grd_Description1].FindControl("txtCharValue1") as RadTextBox).Text;
                                    }
                                }
                            }
                            else if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                            {
                                if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                                {
                                    My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                                }
                                else
                                {
                                    if ((grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtDateTimeValue") as TextBox).Text == "")
                                    {
                                        My_DataRow[i][pconst_grd_DateValue] = objLogin_Information.NullDate;
                                    }
                                    else
                                    {
                                        My_DataRow[i][pconst_grd_DateValue] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtDateTimeValue") as TextBox).Text));
                                    }
                                }
                            }
                            else if (Convert.ToByte((grdAddressInformation.Items[i][pconst_grd_AttributeFormatTypeID].Controls[0] as TextBox).Text) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                            {
                                if (Convert.ToBoolean((grdAddressInformation.Items[i][pconst_grd_ValidRange].Controls[0] as CheckBox).Checked == true))
                                {
                                    My_DataRow[i][pconst_grd_AttributeValidRangeID] = (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("cmbValidRanges") as RadComboBox).SelectedValue;
                                }
                                else
                                {
                                    if ((grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadTextBox).Text == "")
                                    {
                                        My_DataRow[i][pconst_grd_NumberValue] = 0;
                                    }
                                    else
                                    {
                                        My_DataRow[i][pconst_grd_NumberValue] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAddressInformation.Items[i][pconst_grd_Description].FindControl("txtNumberValue") as RadTextBox).Text);
                                    }

                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SQL_MyDataSet = null;
                throw ex;
            }
            finally
            {
                My_DataRow = null;
            }
            return SQL_MyDataSet;
        }

        #endregion
        #region Address_SavingContact_Validation 
        //Gokul

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful AddressContact_Saving_Validation(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, RadGrid grdAddressContact, DataSet SQL_MyDataSet_Detail_Information, int varManagementID, params short[] arrArgumentSerialNo)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (arrArgumentSerialNo.GetUpperBound(0) == -1)
                {
                    DataRow[] My_DataRow = SQL_MyDataSet_Detail_Information.Tables[0].Select("ClassManagementID = " + varManagementID);
                    for (int i = 0; i < My_DataRow.Length; i++)
                    {
                        if (Convert.ToBoolean((My_DataRow[i][pconst_grd_Compulsory])) == true)
                        {
                            if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                            {
                                if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                }
                                else
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "")
                                    {
                                        if ((objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description1, pconst_grd_CharValue1, false);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_CharValue, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                    else
                                    {
                                        if ((objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description1, pconst_grd_Cntl_CharValue1, false);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                    }
                                }

                            }
                            if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                            {
                                if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                }
                                else
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_NumberValue, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                    }
                                }
                            }
                            if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                            {
                                if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                }
                                else
                                {
                                    if ((Convert.ToString(My_DataRow[i][pconst_grd_DateValue]) == objLogin_Information.NullDate.ToShortDateString()))
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_DateTimeValue, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }

                    }
                }
                else
                {
                    DataRow[] My_DataRow = SQL_MyDataSet_Detail_Information.Tables[arrArgumentSerialNo[0].ToString()].Select("ClassManagementID = " + varManagementID);
                    for (int i = 0; i < My_DataRow.Length; i++)
                    {
                        if (Convert.ToBoolean((My_DataRow[i][pconst_grd_Compulsory])) == true)
                        {
                            if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                            {
                                if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                }
                                else
                                {
                                    if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "")
                                    {
                                        if ((objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                        {
                                            if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description1, pconst_grd_Cntl_CharValue1, false);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                        else
                                        {
                                            if ((objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                            {
                                                if (Convert.ToString(My_DataRow[i][pconst_grd_CharValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_CharValue1]) == "")
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_CharValue, false);
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            }
                                        }
                                    }

                                }
                                if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                                {
                                    if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                    {
                                        if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    }
                                    else
                                    {
                                        if (Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_NumberValue]) == Common.Const_Zero_Value_In_String_DataType)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_NumberValue, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                        }
                                    }
                                }
                                if (Convert.ToByte(My_DataRow[i][pconst_grd_AttributeFormatTypeID]) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                                {
                                    if (Convert.ToBoolean(My_DataRow[i][pconst_grd_ValidRange]) == true)
                                    {
                                        if (Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == "" || Convert.ToString(My_DataRow[i][pconst_grd_AttributeValidRangeID]) == Common.Const_Zero_Value_In_String_DataType)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_ValidRanges, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    }
                                    else
                                    {
                                        if ((Convert.ToString(My_DataRow[i][pconst_grd_DateValue]) == objLogin_Information.NullDate.ToShortDateString()))
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_AddressContact(ajxmngr, grdAddressContact, i, pconst_grd_Description, pconst_grd_Cntl_DateTimeValue, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }

                        }
                    }
                    //
                }
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion
    }
}
