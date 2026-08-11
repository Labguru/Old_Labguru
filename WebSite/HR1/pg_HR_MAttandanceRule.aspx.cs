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
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Ionic.Zip;
using System.Globalization;

namespace DentaSoft.HR1
{
    public partial class pg_HR_MAttandanceRule : System.Web.UI.Page
    {
        WS_MetaCube.WS_HR objWS_HR;
        const byte pconstDataSet_Table_hr_AttendanceRule = 0;
        int pvarDataSet_RowCounter;
        const string pconst_grdAttendanceRule_IsAdvanceProcessed = "IsAdvanceProcessed";
        const string pconst_grdBlankSpace = "&nbsp;";
        const byte pconstDataSet_Table_hr_MAttendanceRule = 0;
        const string pconst_grdAttendanceRule_AdvancedetailID = "AdvancedetailID";


        const string pconst_grdAttendanceRule_Edit = "Edit";
        const string pconst_grdAttendanceRule_Delete = "Delete";
        const string pconst_grdAttendanceRule_RuleDetailID = "RuleDetailID";
        const string pconst_grdAttendanceRule_RuleID = "RuleID";
        const string pconst_grdAttendanceRule_EffectiveFrom = "EffectiveFrom";
        const string pconst_grdAttendanceRule_EffectiveTo = "EffectiveTo";
        const string pconst_grdAttendanceRule_IsAllowanceApplicable = "IsAllowanceApplicable";
        const string pconst_grdAttendanceRule_MalePercentage = "MalePercentage";
        const string pconst_grdAttendanceRule_FemalePercentage = "FemalePercentage";
        const string pconst_grdAttendanceRule_TimeIn = "TimeIn";
        const string pconst_grdAttendanceRule_TimeOut = "TimeOut";
        const string pconst_grdAttendanceRule_Duration = "Duration";
        const string pconst_grdAttendanceRule_Remark = "Remarks";
        const string pconst_grdAttendanceRule_IsDefault = "IsDefault";
        

        const int pconst_grdAttendanceRule_ColIndex_Update = 0;
        const int pconst_grdAttendanceRule_ColIndex_Delete = 1;
        const int pconst_grdAttendanceRule_ColIndex_RuleDetailID = 2;
        const int pconst_grdAttendanceRule_ColIndex_RuleID = 3;
        const int pconst_grdAttendanceRule_ColIndex_EffectiveFrom = 4;
        const int pconst_grdAttendanceRule_ColIndex_EffectiveTo = 5;
        const int pconst_grdAttendanceRule_ColIndex_IsAllowanceApplicable = 6;
        const int pconst_grdAttendanceRule_ColIndex_MalePercentage = 7;
        const int pconst_grdAttendanceRule_ColIndex_FemalePercentage = 8;
        const int pconst_grdAttendanceRule_ColIndex_TimeIn = 9;
        const int pconst_grdAttendanceRule_ColIndex_TimeOut = 10;
        const int pconst_grdAttendanceRule_ColIndex_Duration = 11;
        const int pconst_grdAttendanceRule_ColIndex_Remark = 12;
        const int pconst_grdAttendanceRule_ColIndex_IsDefault = 13;




        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_AttendanceRule_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAttendanceRule, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["hr_AttendanceRule_DataSet"] as DataSet).Tables[0], pconst_grdAttendanceRule_RuleDetailID, pconst_grdAttendanceRule_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendanceRule);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAttendanceRule, (ViewState["hr_AttendanceRule_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAttendanceRule_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAttendanceRule_ColIndex_EffectiveFrom) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdEmployeeInformation, (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0], pconst_grdEmployeeInformation_ColIndex_EffectiveFrom, grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EffectiveFrom].UniqueName, pconst_grdEmployeeInformation_ColIndex_EffectiveTo, grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EffectiveTo].UniqueName, pconst_grdEmployeeInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdEmployeeInformation_ColIndex_EmployeeID) == false)
                //{
                //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExpenseTypeAccountDefination);
                //    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdEmployeeInformation, 0, pconst_grdEmployeeInformation_EffectiveFrom, "txtEffectiveFrom", true);
                //    ViewState["Set_Edit_Delete_Column"] = true;
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                DateTime varOldEffectiveFrom = objLogin_Information.NullDate;
                DateTime varEffectiveFrom = objLogin_Information.NullDate;
                DateTime varDuration = objLogin_Information.NullDate;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {


                    varOldEffectiveFrom = varEffectiveFrom;
                    // varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());
                    varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                    varDuration = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Duration"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Duration"]));

                    DateTime varLastProcessedDate;
                    string varErrorMsg = "";

                     if ((cmbType.SelectedItem.Text.ToUpper() == "WORKINGHOURS") && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Duration"].ToString() == "")
                    {
                        ajxmngr.Alert("Please Provide Duration");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if ( SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"].ToString() != "" && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"].ToString() == "" && (cmbType.SelectedItem.Text.ToUpper() == "ALLOWANCE"))
                    {
                        ajxmngr.Alert("Please Provide TimeOut");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_TimeIn, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"].ToString() != "" && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"].ToString() == "" && (cmbType.SelectedItem.Text.ToUpper() == "ALLOWANCE"))
                    {
                        ajxmngr.Alert("Please Provide TimeIn");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_TimeOut, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"].ToString() != "" && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"].ToString() != "" && (cmbType.SelectedItem.Text.ToUpper() == "ALLOWANCE"))
                    {
                        var timeoutdate = DateTime.Parse(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"].ToString());
                        var timeout = timeoutdate - timeoutdate.Date;
                        var timeindate = DateTime.Parse(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"].ToString());
                        var timein = timeindate - timeindate.Date;
                       
                        if ( timeout< timein)
                        {
                            
                            ajxmngr.Alert("TimeOut Should Be Greater Then TimeIn");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_TimeOut, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                           
                    }

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() != "" )
                    {
                      

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendanceRule_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleDetailID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendanceRule_Delete].ToString()) == false)
                    {
                        

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("RuleDetailID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");
                      
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleDetailID"]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendanceRule_Delete].ToString()) == true)
                    {
                      

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");

                       
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }


                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {

                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

               

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleDetailID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendanceRule_Delete].ToString()) == false)
                    {
                   
                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("RuleDetailID <> 0  and  EffectiveFrom < '" + varEffectiveFrom.ToShortDateString() + "'");
                       
                       if (dr != null && dr.Length > 0)
                        {
                            if(cmbType.SelectedItem.Text.ToUpper() == "WORKINGHOURS")
                            {
                                DateTime dt1 =Convert.ToDateTime(dr[0].ItemArray[4]);
                                string day1 = dt1.Day.ToString();
                                DateTime dt2 = Convert.ToDateTime(varEffectiveFrom);
                                string day2 = dt2.Day.ToString();
                                if(dt1.Date < dt2.Date)
                                {
                                    if (day2 != "1")
                                    {
                                        ajxmngr.Alert("Please Provide 1st day of month");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceRule, i, pconst_grdAttendanceRule_EffectiveFrom, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                else
                                {
                                    ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                                }
                            }                            
                        }
                    }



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




        protected void grdAttendanceRule_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {

                grdAttendanceRule.DataSource = (ViewState["hr_AttendanceRule_DataSet"] as DataSet);
            }
        }

        protected void grdAttendanceRule_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdAttendanceRule.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttendanceRule, (ViewState["hr_AttendanceRule_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_AttendanceRule], pconst_grdAttendanceRule_Edit, pconst_grdAttendanceRule_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;

            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdAttendanceRule_EffectiveFrom)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttendanceRule, varItemIndex, pconst_grdAttendanceRule_EffectiveFrom);
                    ajxmngr.Alert("Please provide Effective Date");//                    
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void grdAttendanceRule_ItemCommand(object source, GridCommandEventArgs e)
        {

            if ((e.CommandName == RadGrid.DeleteCommandName) || (e.CommandName == RadGrid.EditCommandName))
            {
                
                    if (grdAttendanceRule.Items[e.Item.ItemIndex][pconst_grdAttendanceRule_IsDefault].Text == "" ||
                                       grdAttendanceRule.Items[e.Item.ItemIndex][pconst_grdAttendanceRule_IsDefault].Text == pconst_grdBlankSpace ? false : Convert.ToBoolean(grdAttendanceRule.Items[e.Item.ItemIndex][pconst_grdAttendanceRule_IsDefault].Text) == true
                                      )

                    {
                    e.Canceled = true;
                    ajxmngr.Alert("Cannot be Delete or Update. Record Added by Administrator.");
                    return;
                }
            }

            hdfSoftwareSubComponentID.Value = "";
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
                        grdAttendanceRule.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_AttendanceRule_DataSet"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if ( Convert.ToString(cmbType.Text)=="" || Convert.ToString(cmbRule.Text) == "")

                    {
                        e.Canceled = true;
                        ajxmngr.Alert("Please Select Type And Rule");
                        return;
                    }
                    else
                   {
                        if ((grdAttendanceRule.EditItems.Count != 0) || (grdAttendanceRule.MasterTableView.IsItemInserted == true))
                        {
                            e.Canceled = true;
                        }
                        else
                        {
                            grdAttendanceRule.Rebind();
                        }
                    }
                   
                }
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_AttendanceRule_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdAttendanceRule.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_MAttendanceRule].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdAttendanceRule.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_MAttendanceRule].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (DataSet_Row[pconst_grdAttendanceRule_IsAllowanceApplicable].ToString() == "0")
                    {
                        DataSet_Row[pconst_grdAttendanceRule_IsAdvanceProcessed] = "False";
                        //DataSet_Row[pconst_grdEmployeeAdvance_StatusID] = "0";
                    }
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
                                if (e.Item.OwnerGridID == grdAttendanceRule.ID)
                                {
                                    DataSet_Row[pconst_grdAttendanceRule_Delete] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_AttendanceRule].Rows.Add(DataSet_Row);
                                }

                                ViewState["hr_AttendanceRule_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdAttendanceRule.ID)
                                {
                                    DataSet_Row[pconst_grdAttendanceRule_Edit] = true;
                                }
                                ViewState["hr_AttendanceRule_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAttendanceRule.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_AttendanceRule_DataSet"];
                    if (e.Item.OwnerGridID == grdAttendanceRule.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_AttendanceRule].Rows[e.Item.ItemIndex][pconst_grdAttendanceRule_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_AttendanceRule].Rows[e.Item.ItemIndex][pconst_grdAttendanceRule_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_AttendanceRule].Rows[e.Item.ItemIndex][pconst_grdAttendanceRule_Delete].ToString()));
                        ViewState["hr_AttendanceRule_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                }
            }
            //    catch(Exception )
            //   {
            //    e.Canceled = true;
            //    }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }



        protected void grdAttendanceRule_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttendanceRule, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdAttendanceRule);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdAttendanceRule_TimeIn].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm tt";
                (item[pconst_grdAttendanceRule_TimeIn].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "hh:mm tt";
                (item[pconst_grdAttendanceRule_TimeIn].Controls[0] as RadTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grdAttendanceRule_Duration].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm tt";
                (item[pconst_grdAttendanceRule_Duration].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "hh:mm tt";
                (item[pconst_grdAttendanceRule_Duration].Controls[0] as RadTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grdAttendanceRule_TimeOut].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm tt";
                (item[pconst_grdAttendanceRule_TimeOut].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "hh:mm tt";
                (item[pconst_grdAttendanceRule_TimeOut].Controls[0] as RadTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);
               (item[pconst_grdAttendanceRule_EffectiveTo].Controls[0] as RadDatePicker).Enabled = false;


                if ((item[pconst_grdAttendanceRule_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate != null && (item[pconst_grdAttendanceRule_RuleDetailID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdAttendanceRule_TimeIn].Controls[0] as RadTimePicker).Enabled = false;
                    (item[pconst_grdAttendanceRule_TimeOut].Controls[0] as RadTimePicker).Enabled = false;
                    (item[pconst_grdAttendanceRule_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdAttendanceRule_Duration].Controls[0] as RadTimePicker).Enabled = false;
                    (item[pconst_grdAttendanceRule_Remark].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdAttendanceRule_IsAllowanceApplicable].Controls[0] as CheckBox).Enabled = false;
                    (item[pconst_grdAttendanceRule_MalePercentage].Controls[0] as RadNumericTextBox).Enabled = false;
                    (item[pconst_grdAttendanceRule_FemalePercentage].Controls[0] as RadNumericTextBox).Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAttendanceRule_EffectiveFrom].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdAttendanceRule_TimeIn].Controls[0] as RadTimePicker).Enabled = true;
                    (item[pconst_grdAttendanceRule_TimeOut].Controls[0] as RadTimePicker).Enabled = true;
                    (item[pconst_grdAttendanceRule_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdAttendanceRule_Duration].Controls[0] as RadTimePicker).Enabled = true;
                    (item[pconst_grdAttendanceRule_Remark].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdAttendanceRule_IsAllowanceApplicable].Controls[0] as CheckBox).Enabled = true;
                    (item[pconst_grdAttendanceRule_MalePercentage].Controls[0] as RadNumericTextBox).Enabled = true;
                    (item[pconst_grdAttendanceRule_FemalePercentage].Controls[0] as RadNumericTextBox).Enabled = true;
                }

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttendanceRule, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAttendanceRule_EffectiveFrom].Controls[0] as RadDatePicker), (item[pconst_grdAttendanceRule_Remark].Controls[0] as TextBox));







            }
        }

        protected void grdAttendanceRule_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAttendanceRule_Row"] = e;
             
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_MAttandanceRule, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Page_pg_HR_MAttandanceRule_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttendanceRule);
                    ViewState["hr_AttendanceRule_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdAttendanceRule.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAttendanceRule.DataBind();
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {

                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                    }

                    Fill_Combo();
                    // btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                    //lnkbtnViewErrorDetails.Visible = false;
                }
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }

        }


        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbType, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_MAttandanceRule, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, 0, null);

        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Set_Grid_Value_From_DataSet(cmbType.Text, cmbRule.SelectedValue);

        }

        private void Set_Grid_Value_From_DataSet(string vartype, string varrule)
        {

            try
            {
                if (Search_Detail_Information(vartype, varrule) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAttendanceRule);

                    grdAttendanceRule.DataSource = (DataSet)ViewState["hr_AttendanceRule_DataSet"];
                    grdAttendanceRule.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }

        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(string vartype, string varrule)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Header = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                returnVal = objWS_HR.Select_HR_MAttendanceRule_Data(cmbType.Text, cmbRule.SelectedValue, out Sql_MyDataSet, out SQL_MyDataAdapter);

                ViewState["hr_AttendanceRule_DataSet"] = Sql_MyDataSet;
                grdAttendanceRule.DataSource = (DataSet)ViewState["hr_AttendanceRule_DataSet"];
                grdAttendanceRule.DataBind();
                if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record(s) Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendanceRule);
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

        protected void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {

            string Typevalue = cmbType.Text;

            if (string.IsNullOrEmpty(Typevalue))
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                cmbRule.Items.Clear();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttendanceRule);
                ViewState["hr_AttendanceRule_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdAttendanceRule.DataSource = SQL_MyDataSet_Detail_Information;
                grdAttendanceRule.DataBind();
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRule, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_MAttandanceRule, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, 1, cmbType.Text);
            }


            if (Typevalue != "WorkingHours" && Typevalue == "Allowance" && Typevalue != "OT")
            {
                
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_Duration].Visible = false;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_IsAllowanceApplicable].Visible = true;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_MalePercentage].Visible = true;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_FemalePercentage].Visible = true;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_TimeIn].Visible = true;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_TimeOut].Visible = true;

            }
            else
            {
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_EffectiveFrom].Visible = true;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_EffectiveTo].Visible = true;            
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_Duration].Visible = true;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_Remark].Visible = true;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_IsAllowanceApplicable].Visible = false;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_MalePercentage].Visible = false;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_FemalePercentage].Visible = false;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_TimeIn].Visible = false;
                grdAttendanceRule.Columns[pconst_grdAttendanceRule_ColIndex_TimeOut].Visible = false;

            }
            //cmbType.SelectedValue = Typevalue;

            cmbRule_SelectedIndexChanged(null, null);            

        }

        protected void cmbRule_SelectedIndexChanged(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Header = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                SearchResult = objWS_HR.Select_HR_MAttendanceRule_Data(cmbType.Text, cmbRule.SelectedValue, out Sql_MyDataSet_Header, out SQL_MyDataAdapter);
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Set_Control_Value_From_DataSet();

                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    Clear_Grid();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }


        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {

                cmbType.SelectedIndex = 0;
                cmbRule.Items.Clear();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                Clear_Grid();

            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }


        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Page_pg_HR_MAttandanceRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Page_pg_HR_MAttandanceRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
               
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);



            //Grid New Code
              if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
               {
            objWS_HR = new WS_MetaCube.WS_HR();

            //string varUOMGroupCode;
            int varError_Number = 0;

            try
            {
                DataTable dtFilter;
                DataView v = (ViewState["hr_AttendanceRule_DataSet"] as DataSet).Tables[0].DefaultView;
                v.Sort = "EffectiveFrom";
                v.RowFilter = "Edit = 'True'  or RuleDetailID = 0";
                dtFilter = v.ToTable();
                DateTime dtMax;
                DateTime dtMin;

                if (dtFilter != null && dtFilter.Rows.Count != 0)
                {
                    dtMin = Convert.ToDateTime(dtFilter.Rows[0]["EffectiveFrom"]).AddDays(-1);

                    dtMax = Convert.ToDateTime(Convert.ToString(dtFilter.Rows[dtFilter.Rows.Count - 1]["EffectiveTo"]) == "" ? Convert.ToString(DateTime.Now) : Convert.ToString(dtFilter.Rows[dtFilter.Rows.Count - 1]["EffectiveTo"]));
                }
                else
                {
                    dtMax = objLogin_Information.NullDate;
                    dtMin = objLogin_Information.NullDate;
                }


                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.HR_MAttendanceRule_Save_Detail_Information(cmbRule.SelectedValue, (ViewState["hr_AttendanceRule_DataSet"] as DataSet));

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {

                     if (dtMax.Date != objLogin_Information.NullDate && dtMin != objLogin_Information.NullDate)
                 
                    {
                        

                        if (varError_Number == 0)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            Set_Grid_Value_From_DataSet(cmbType.Text, cmbRule.SelectedValue);
                        }
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert("Re-Sync Attendance Failed.");
                            }

                            lblMessage.Text = "Re-Sync Attendance Failed.";
                             Set_Grid_Value_From_DataSet(cmbType.Text, cmbRule.SelectedValue);

                        }
                    }
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        Set_Grid_Value_From_DataSet(cmbType.Text, cmbRule.SelectedValue);
                    }
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_HR = null;

            }
             }
        }

        private void Clear_Grid()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Grid_Common_Function.Clear_Grid(grdAttendanceRule);

            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttendanceRule);
            ViewState["hr_AttendanceRule_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
            grdAttendanceRule.DataSource = SQL_MyDataSet_Detail_Information;
            grdAttendanceRule.DataBind();
        }




    }


}
