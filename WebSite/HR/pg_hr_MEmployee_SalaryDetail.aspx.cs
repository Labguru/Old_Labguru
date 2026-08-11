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
using System.Globalization;

namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployee_SalaryDetail : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;


        const byte pconstDataSet_Table_HR_memployeeshiftmapping = 0;
        const string pconst_grdBlankSpace = "&nbsp;";

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdEmployeeInformation_SalaryDetail_Edit = "Edit";
        const string pconst_grdEmployeeInformation_SalaryDetail_Delete = "Delete";
        const string pconst_grdEmployeeInformation_SalaryDetail_EmployeeSalaryDetailID = "EmployeeSalaryDetailID";
        const string pconst_grdEmployeeInformation_SalaryDetail_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeInformation_SalaryDetail_Salary = "Salary#";
        const string pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdEmployeeInformation_SalaryDetail_EffectiveTo = "EffectiveTo";
        const string pconst_grdEmployeeInformation_SalaryDetail_FromMonth = "FromMonth";
        const string pconst_grdEmployeeInformation_SalaryDetail_FromYear = "FromYear";
        const string pconst_grdEmployeeInformation_SalaryDetail_ToMonth = "ToMonth";
        const string pconst_grdEmployeeInformation_SalaryDetail_ToYear = "ToYear";
        const string pconst_grdEmployeeInformation_SalaryDetail_Remark = "Remark";
        const string pconst_grdEmployeeInformation_SalaryDetail_Createdby = "Createdby";
        const string pconst_grdEmployeeInformation_SalaryDetail_CreationDate = "CreationDate";
        const string pconst_grdEmployeeInformation_SalaryDetail_Modificationby = "Modificationby";
        const string pconst_grdEmployeeInformation_SalaryDetail_ModificationDate = "ModificationDate";


        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_Edit = 0;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_Delete = 1;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_EmployeeSalaryDetailID = 2;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_EmployeeID = 3;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_Salary = 4;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_EffectiveFrom = 5;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_EffectiveTo = 6;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_FromMonth = 7;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_FromYear = 8;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_ToMonth = 9;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_ToYear = 10;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_Remark = 11;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_Createdby = 12;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_CreationDate = 13;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_Modificationby = 14;
        const int pconst_grdEmployeeInformation_SalaryDetail_ColIndex_ModificationDate = 15;

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartment.ID, "", 0, "");
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_SalaryDetail"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEmployeeInformation_SalaryDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MEmployee_SalaryDetail"] as DataSet).Tables[0], pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, pconst_grdEmployeeInformation_SalaryDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdEmployeeInformation_SalaryDetail, (Session["HR_MEmployee_SalaryDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdEmployeeInformation_SalaryDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdEmployeeInformation_SalaryDetail_ColIndex_EmployeeID, pconst_grdEmployeeInformation_SalaryDetail_ColIndex_EffectiveFrom) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdEmployeeInformation_SalaryDetail, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MEmployee_SalaryDetail"] as DataSet).Tables[0], pconst_grdEmployeeInformation_SalaryDetail_ColIndex_EmployeeID, pconst_grdEmployeeInformation_SalaryDetail_ColIndex_Delete, false, pconst_grdEmployeeInformation_SalaryDetail_ColIndex_FromMonth, pconst_grdEmployeeInformation_SalaryDetail_ColIndex_FromYear, pconst_grdEmployeeInformation_SalaryDetail_ColIndex_ToMonth, pconst_grdEmployeeInformation_SalaryDetail_ColIndex_ToYear) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["FromYear"].ToString()) > Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["ToYear"].ToString()))
                //{
                //    ajxmngr.Alert("From Year is Not Be Greater Then To Year.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["FromYear"].ToString()) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["ToYear"].ToString()))
                //{
                //    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["FromMonth"].ToString()) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["ToMonth"].ToString()))
                //    {
                //        ajxmngr.Alert("Should not be Same From Month and To Month.");
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["FromMonth"].ToString()) > Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["ToMonth"].ToString()))
                //    {
                //        ajxmngr.Alert("From Month is not be greater then To Month.");
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["FromYear"].ToString()) > Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"].ToString()))
                //{
                //    ajxmngr.Alert("From Year is not be greater than Provided To Year.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["FromYear"].ToString()) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToYear"].ToString()))
                //{
                //    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1]["FromMonth"].ToString()) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToMonth"].ToString()))
                //    {
                //        ajxmngr.Alert("From Month is not be greater then Provided To Month.");
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //}

                DateTime varOldEffectiveFrom = objLogin_Information.NullDate;
                DateTime varEffectiveFrom = objLogin_Information.NullDate; ;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {


                    varOldEffectiveFrom = varEffectiveFrom;
                    varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());
                    DateTime varLastProcessedDate;
                    string varErrorMsg = "";



                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() != "")
                    {
                        varLastProcessedDate = new BL_Common.Form_Common_Method().Get_EmployeeLastSalaryProcessedDate(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), out varErrorMsg);

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"].ToString() == "0" && varEffectiveFrom.Date < varLastProcessedDate.Date)
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Last Salary Processed Date:" + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(varLastProcessedDate.Month) + " " + Convert.ToString(varLastProcessedDate.Year));
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, i, pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                            && varEffectiveFrom.Date < varLastProcessedDate.Date
                            && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Last Salary Processed Date:" + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(varLastProcessedDate.Month) + " " + Convert.ToString(varLastProcessedDate.Year));
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, i, pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, i, pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_SalaryDetail_Delete].ToString()) == false)
                    {
                        // DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("EmployeeSalaryDetailID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, i, pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSalaryDetailID"]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_SalaryDetail_Edit].ToString()) == true)
                    {
                        //DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, i, pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_SalaryDetail_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, i, pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {

                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, i, pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

            }
            catch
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


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            //try
            //{
            //    BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MEmployeeShiftMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MEmployeeShiftMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            //    //Set_Navigate_Button();
            //}
            //catch (Exception ex)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            //    throw ex;
            //}
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeInformation_SalaryDetail);
                    Session["HR_MEmployee_SalaryDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEmployee_SalaryDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == true)
                {
                    (Session["HR_MEmployee_SalaryDetail"] as DataSet).Tables[0].Rows.Clear();
                    Session["HR_MEmployee_SalaryDetail_Original"] = (Session["HR_MEmployee_SalaryDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEmployeeShiftMapping_Search_SalaryDetail_Information(
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value));
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        Session["HR_MEmployee_SalaryDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_MEmployee_SalaryDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        Session["HR_MEmployee_SalaryDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_MEmployee_SalaryDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        ajxmngr.Alert("No Record Found.");
                    }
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeInformation_SalaryDetail);
                    grdEmployeeInformation_SalaryDetail.DataSource = (DataSet)Session["HR_MEmployee_SalaryDetail"];
                    grdEmployeeInformation_SalaryDetail.DataBind();

                    if (((DataSet)Session["HR_MEmployee_SalaryDetail"] != null) && ((Session["HR_MEmployee_SalaryDetail"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)Session["HR_MEmployee_SalaryDetail"]).IsInitialized != false))
                    {
                        ViewState["ScreenInEditMode"] = true;
                        Set_Operation_Button();
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                    }

                }
            }
            catch (Exception e)
            {
                ajxmngr.Alert(e.Message);
            }
        }

        #endregion


        #region Clear_Page_Control

        private void Clear_Page_Control()
        {

            try
            {
                //*** Screen wise changes
                hdfDepartmentID.Value = "";
                hdfEmployeeID.Value = "";
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";
                txtEmployee.Text = "";
                txtEmployeeCode.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeInformation_SalaryDetail);
                Set_Grid_Value_From_DataSet(false, true);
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

        #endregion




        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCodeHeader_TextChanged(sender, e);
        }
        protected void txtEmployeeCodeHeader_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false,
            //        Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
               //  1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
               (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
               );
            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                var Status = BL_Common.Form_Common_Method.Check_UserSalaryLimit(objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID, 0, Convert.ToInt32(hdfEmployeeID.Value), "", 0, 0, 0);
                if (Status != "")
                {
                    btnSave.Enabled = false;
                    ajxmngr.Alert(Status);
                    return;
                }
                else
                {
                    btnSave.Enabled = true;
                    if (hdfEmployeeID.Value != "")
                    {
                        Set_Grid_Value_From_DataSet(false, false);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    }
                }
            }
            else
            {
                ajxmngr.Alert("No records founds.");
                return;
            }


            

            
        }







        protected void imgbtnDepartment_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }
        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();
            if (hdfDepartmentID.Value != "")
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    ViewState["EmployeeID"] = 0;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtEmployeeCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtEmployee.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        Set_Grid_Value_From_DataSet(false, false);
                    }
                    else
                    {
                        Set_Grid_Value_From_DataSet(true, false);
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeInformation_SalaryDetail, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                //string varUOMGroupCode;
                int varError_Number = 0;

                try
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_HR.hr_MEmployee_SalaryDetail_Save_Detail_Information((Session["HR_MEmployee_SalaryDetail"] as DataSet));

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        Set_Grid_Value_From_DataSet(false, false);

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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(false, false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdEmployeeInformation_SalaryDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdEmployeeInformation_SalaryDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmployeeInformation_SalaryDetail, (Session["HR_MEmployee_SalaryDetail"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeshiftmapping], pconst_grdEmployeeInformation_SalaryDetail_Edit, pconst_grdEmployeeInformation_SalaryDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdEmployeeInformation_SalaryDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeInformation_SalaryDetail.DataSource = (DataSet)Session["HR_MEmployee_SalaryDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdEmployeeInformation_SalaryDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeInformation_SalaryDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeInformation_SalaryDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEmployeeInformation_SalaryDetail);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdEmployeeInformation_SalaryDetail_EmployeeID].Controls[0] as RadNumericTextBox).Text = hdfEmployeeID.Value;

                (item[pconst_grdEmployeeInformation_SalaryDetail_EffectiveTo].Controls[0] as RadDatePicker).Enabled = false;


                if ((item[pconst_grdEmployeeInformation_SalaryDetail_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate != null && (item[pconst_grdEmployeeInformation_SalaryDetail_EmployeeSalaryDetailID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;
                }
                else
                {
                    (item[pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = true;
                }

                //if ((item[pconst_grdEmployeeInformation_SalaryDetail_FromYear].Controls[0] as RadComboBox).SelectedValue == "" || (item[pconst_grdEmployeeInformation_SalaryDetail_FromYear].Controls[0] as RadComboBox).SelectedValue == "2000")
                //{
                //    (item[pconst_grdEmployeeInformation_SalaryDetail_FromYear].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.ServerDate.Year.ToString();
                //}
                //if ((item[pconst_grdEmployeeInformation_SalaryDetail_EmployeeSalaryDetailID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdEmployeeInformation_SalaryDetail_EmployeeSalaryDetailID].Controls[0] as RadNumericTextBox).Text != "0")
                //{
                //    (item[pconst_grdEmployeeInformation_SalaryDetail_FromMonth].Controls[0] as RadComboBox).Enabled = false;
                //    (item[pconst_grdEmployeeInformation_SalaryDetail_FromYear].Controls[0] as RadComboBox).Enabled = false;
                //    (item[pconst_grdEmployeeInformation_SalaryDetail_ToYear].Controls[0] as RadComboBox).Enabled = false;
                //    (item[pconst_grdEmployeeInformation_SalaryDetail_ToMonth].Controls[0] as RadComboBox).Enabled = false;
                //}
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeInformation_SalaryDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdEmployeeInformation_SalaryDetail_Salary].Controls[0] as TextBox), (item[pconst_grdEmployeeInformation_SalaryDetail_Remark].Controls[0] as TextBox));
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdEmployeeInformation_SalaryDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["EmployeeInformation"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                }
                else
                {
                }
            }
        }

        //Grid New Code
        protected void grdEmployeeInformation_SalaryDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            //(e.CommandName == RadGrid.EditCommandName) || 
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdEmployeeInformation_SalaryDetail.Items[e.Item.ItemIndex][pconst_grdEmployeeInformation_SalaryDetail_EmployeeSalaryDetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdEmployeeInformation_SalaryDetail.Items[e.Item.ItemIndex][pconst_grdEmployeeInformation_SalaryDetail_EmployeeSalaryDetailID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete Not Allowed."); //Edit/
                    return;
                }
            }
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
                Session["HR_MEmployee_SalaryDetail"] = null;
                Session["HR_MEmployee_SalaryDetail"] = (Session["HR_MEmployee_SalaryDetail_Original"] as DataSet).Copy();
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
                    if (grdEmployeeInformation_SalaryDetail.EditItems.Count != 0 || grdEmployeeInformation_SalaryDetail.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    if (Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value) == 0)
                    {
                        ajxmngr.Alert("Please Provide Employee.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        e.Canceled = true;
                        return;
                    }
                }
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_SalaryDetail"];
                Session["HR_MEmployee_SalaryDetail"] = SQL_MyDataSet_Detail_Information;
            }

        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdEmployeeInformation_SalaryDetail_Salary)
                {
                    ajxmngr.Alert("Please Provide Salary.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, varItemIndex, pconst_grdEmployeeInformation_SalaryDetail_Salary, false);
                }
                if (varColumnUniqueName == pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide Effective From Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, varItemIndex, pconst_grdEmployeeInformation_SalaryDetail_EffectiveFrom, false);
                }
                //if (varColumnUniqueName == pconst_grdEmployeeInformation_SalaryDetail_FromMonth)
                //{
                //    ajxmngr.Alert("Please Select From Month");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, varItemIndex, pconst_grdEmployeeInformation_SalaryDetail_FromMonth, false);
                //}
                //if (varColumnUniqueName == pconst_grdEmployeeInformation_SalaryDetail_FromYear)
                //{
                //    ajxmngr.Alert("Please Select From Year");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, varItemIndex, pconst_grdEmployeeInformation_SalaryDetail_FromYear, false);
                //}
                //if (varColumnUniqueName == pconst_grdEmployeeInformation_SalaryDetail_ToMonth)
                //{
                //    ajxmngr.Alert("Please Select To Year");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, varItemIndex, pconst_grdEmployeeInformation_SalaryDetail_ToMonth, false);
                //}
                //if (varColumnUniqueName == pconst_grdEmployeeInformation_SalaryDetail_ToYear)
                //{
                //    ajxmngr.Alert("Please Select To Year");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation_SalaryDetail, varItemIndex, pconst_grdEmployeeInformation_SalaryDetail_ToYear, false);
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_SalaryDetail"];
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
                                DataSet_Row[pconst_grdEmployeeInformation_SalaryDetail_Delete] = false;
                                DataSet_Row[pconst_grdEmployeeInformation_SalaryDetail_EmployeeSalaryDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["HR_MEmployee_SalaryDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdEmployeeInformation_SalaryDetail_Edit] = true;
                                Session["HR_MEmployee_SalaryDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeInformation_SalaryDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_SalaryDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_SalaryDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_SalaryDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_SalaryDetail_Delete].ToString()));
                    Session["HR_MEmployee_SalaryDetail"] = SQL_MyDataSet_Detail_Information;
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeShiftMapping);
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

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDepartmentID);
                                                varControlArrayList.Add(txtDepartmentCode);
                                                varControlArrayList.Add(txtDepartment);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfDepartmentID.Value != "")
                                                {
                                                    hdfEmployeeID.Value = "";
                                                    txtEmployeeCode.Text = "";
                                                    txtEmployee.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "")
                                                {
                                                    Set_Grid_Value_From_DataSet(false, false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation_SalaryDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }

                                            }
                                        }
                                        break;
                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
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

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
        protected void dsFromMonthID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFromMonthID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current);
        }
        protected void dsFromYearID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFromYearID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Year);
        }
        protected void dsToMonthID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsToMonthID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current);
        }
        protected void dsToYearID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsToYearID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Year);
        }

    }
}
