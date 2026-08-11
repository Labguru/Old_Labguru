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
    public partial class pg_hr_TEmployeeAttendance : System.Web.UI.Page
    {
        //*** Replace HR_TEmployeeAttendance With the your table name
        //*** Replace WS_HR With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_TEmployeeAttendance = 0;
        const byte pconstDataSet_Table_HR_TEmployeeAttendance_Detail_DataSet = 0;
        const byte pconstDataSet_Table_SchedulingDetail = 1;

        TimeSpan varTimeIn = new TimeSpan();
        TimeSpan varTimeOut = new TimeSpan();
        TimeSpan varTimeIn_Actual = new TimeSpan();
        TimeSpan varTimeOut_Actual = new TimeSpan();
        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Common objWS_Common;
        //WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        const string pconst_grdAttendance_Edit = "Edit";
        const string pconst_grdAttendance_Delete = "Delete";
        const string pconst_grdAttendance_EmployeeAttendanceDetailID = "EmployeeAttendanceDetailID";
        const string pconst_grdAttendance_ReferenceID = "ReferenceID";
        const string pconst_grdAttendance_EmployeeAttendanceID = "EmployeeAttendanceID";
        const string pconst_grdAttendance_EmployeeID = "EmployeeID#";
        const string pconst_grdAttendance_EmployeeCode = "EmployeeCode@";
        const string pconst_grdAttendance_Employee = "Employee$";
        const string pconst_grdAttendance_ShiftID = "ShiftID#";
        const string pconst_grdAttendance_ShiftCode = "ShiftCode@";
        const string pconst_grdAttendance_Shift = "Shift$";
        const string pconst_grdAttendance_Absent = "Absent";
        const string pconst_grdAttendance_AbsentWithPermission = "AbsentWithPermission";
        const string pconst_grdAttendance_NA = "NA";
        const string pconst_grdAttendance_TimeIn = "TimeIn#";
        const string pconst_grdAttendance_TimeOut = "TimeOut#";
        const string pconst_grdAttendance_OverTime = "OverTime";
        const string pconst_grdAttendance_DeductionTime = "DeductionTime";
        const string pconst_grdAttendance_Remark = "Remark";
        const string pconst_grdAttendance_Remark1 = "Remark1";
        const string pconst_grdAttendance_Createdby = "Createdby";
        const string pconst_grdAttendance_CreationDate = "CreationDate";
        const string pconst_grdAttendance_Modificationby = "Modificationby";
        const string pconst_grdAttendance_ModificationDate = "ModificationDate";

        const int pconst_grdAttendance_ColIndex_Edit = 0;
        const int pconst_grdAttendance_ColIndex_Delete = 1;
        const int pconst_grdAttendance_ColIndex_EmployeeAttendanceDetailID = 2;
        const int pconst_grdAttendance_ColIndex_ReferenceID = 3;
        const int pconst_grdAttendance_ColIndex_EmployeeAttendanceID = 4;
        const int pconst_grdAttendance_ColIndex_EmployeeID = 5;
        const int pconst_grdAttendance_ColIndex_EmployeeCode = 6;
        const int pconst_grdAttendance_ColIndex_Employee = 7;
        const int pconst_grdAttendance_ColIndex_ShiftID = 8;
        const int pconst_grdAttendance_ColIndex_ShiftCode = 9;
        const int pconst_grdAttendance_ColIndex_Shift = 10;
        const int pconst_grdAttendance_ColIndex_Absent = 11;
        const int pconst_grdAttendance_ColIndex_AbsentWithPermission = 12;
        const int pconst_grdAttendance_ColIndex_NA = 13;
        const int pconst_grdAttendance_ColIndex_TimeIn = 14;
        const int pconst_grdAttendance_ColIndex_TimeOut = 15;
        const int pconst_grdAttendance_ColIndex_OverTime = 16;
        const int pconst_grdAttendance_ColIndex_DeductionTime = 17;
        const int pconst_grdAttendance_ColIndex_Remark = 18;
        const int pconst_grdAttendance_ColIndex_Remark1 = 19;
        const int pconst_grdAttendance_ColIndex_Createdby = 20;
        const int pconst_grdAttendance_ColIndex_CreationDate = 21;
        const int pconst_grdAttendance_ColIndex_Modificationby = 22;
        const int pconst_grdAttendance_ColIndex_ModificationDate = 23;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvNumberingSystem.ErrorMessage = (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvAttendanceNumber.ErrorMessage = (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAttendanceDate.ErrorMessage = (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        private bool Check_For_Holiday(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            // this function wiill retunr true if its a holiday on transaction date..
            objWS_HR = new WS_MetaCube.WS_HR();
            if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
            {
                if (objWS_HR.HR_TEmployeeAttendance_SavingValidations(Convert.ToDateTime(dtpAttendanceDate.SelectedDate)) == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack"] = true;

                    if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                    {
                        ViewState["FromSave"] = true;
                    }
                    else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                    {
                        ViewState["FromSave"] = false;
                    }

                    return true;
                }
            }
            return false;
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TEmployeeAttendance_Detail_DataSet"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            objWS_HR = new WS_MetaCube.WS_HR();
            objWS_Common = new WS_DentaSoft.WS_Common();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //int varEmployeeID = 0;
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblAttendanceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpAttendanceDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAttendanceDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblAttendanceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(dtpAttendanceDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance), Convert.ToInt32(ViewState["EmployeeAttendanceID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] = SQL_MyDataSet_MultiLanguage_Information;


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAttendance, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_TEmployeeAttendance_Detail_DataSet"] as DataSet).Tables[0], pconst_grdAttendance_EmployeeID, pconst_grdAttendance_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAttendance, (Session["HR_TEmployeeAttendance_Detail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAttendance_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAttendance_ColIndex_EmployeeID, pconst_grdAttendance_ColIndex_ShiftID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //Calculate_OtDed();
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session,ajxmngr, lblReversalDate, lblAttendanceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReversalDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(dtpAttendanceDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    int varValue = 0;
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendance_Delete]) == false)
                        {
                            varValue = 0;
                            varValue = objWS_HR.HR_TEmployeeAttendance_SavingValidations_Detail_Reverse(Convert.ToDateTime(dtpAttendanceDate.SelectedDate), objLogin_Information.LoginCompanyID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendance_EmployeeID.Remove(pconst_grdAttendance_EmployeeID.Length - 1)]));
                            switch (varValue)
                            {

                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                                    {
                                        ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_EmployeeCode);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_Employee);
                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                            }

                        }
                    }
                }


                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    int varReturnValue = 0;
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendance_Delete]) == false)
                        {
                            varReturnValue = objWS_HR.HR_TEmployeeAttendance_SavingValidations_Detail(Convert.ToDateTime(dtpAttendanceDate.SelectedDate), objLogin_Information.LoginCompanyID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendance_EmployeeID.Remove(pconst_grdAttendance_EmployeeID.Length - 1)]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendance_ShiftID.Remove(pconst_grdAttendance_ShiftID.Length - 1)]));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                                    {
                                        ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_ShiftCode);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_Shift);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                                    {
                                        ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_EmployeeCode);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_Employee);
                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen:
                                    {
                                        ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_EmployeeCode);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_Employee);
                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                            }
                            objWS_Common = new WS_DentaSoft.WS_Common();
                            varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendance_EmployeeID.Remove(pconst_grdAttendance_EmployeeID.Length - 1)]), objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, 0, 0, Convert.ToDateTime(dtpAttendanceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_EmployeeCode);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_Employee);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                            objWS_Common = new WS_DentaSoft.WS_Common();
                            varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendance_EmployeeID.Remove(pconst_grdAttendance_EmployeeID.Length - 1)]), objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, 0, 0, Convert.ToDateTime(dtpAttendanceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_EmployeeCode);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, i, pconst_grdAttendance_Employee);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                    }
                }
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_TEmployeeAttendance_DataSet"] == null ? null : (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_TEmployeeAttendance_DataSet"] == null ? null : (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                ViewState["EmployeeAttendanceID"] = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["EmployeeAttendanceID"].ToString();
                ViewState["ReferenceID"] = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                cmbStatus.SelectedValue = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                cmbNumberingSystem.SelectedValue = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtAttendanceNumber.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpAttendanceDate.SelectedDate = Convert.ToDateTime((Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                ViewState["AttendenceDate"] = dtpAttendanceDate.SelectedDate;
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtReferenceEntryNumber.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                txtReversalNumber.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"].ToString();

                if ((Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime((Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"]);
                }
                txtReversalRemark.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                lblCreatedBy.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                lblAuthorizedBy.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString();
                lblReversedBy.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows.Count.ToString();
                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows.Count.ToString();

                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["EmployeeAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
                throw ex;
            }

        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtAttendanceNumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpAttendanceDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_TEmployeeAttendance_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;

        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["EmployeeAttendanceID"] = 0;
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["StatusID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["HR_TEmployeeAttendance_DataAdapter"] = null;
                Session["HR_TEmployeeAttendance_DataSet"] = null;
                ViewState["ShiftPeriod_Min_Actual"] = 0;
                ViewState["ShiftPeriod_Min"] = 0;
                ViewState["AttendenceDate"] = objLogin_Information.NullDate;

                cmbNumberingSystem.Enabled = true;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtAttendanceNumber.Text = "";
                dtpAttendanceDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";

                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";

                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";

                hdfDepartmentID.Value = "";
                txtDepartmentCode.Text = "";
                txtDepartmentDescription.Text = "";

                hdfJobID.Value = "";
                txtJobCode.Text = "";
                txtJobDescription.Text = "";

                hdfPositionID.Value = "";
                txtPositionCode.Text = "";
                txtPositionDescription.Text = "";

                hdfGradeID.Value = "";
                txtGradeCode.Text = "";
                txtGradeDescription.Text = "";

                btnGetDetail.Enabled = true;

                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["EmployeeAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] = null;
                Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";

                }

                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
                Set_Focus_To_Next_Control(cmbNumberingSystem);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
                throw ex;
            }

        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblAttendanceNumber.Font.Bold = true;
                lblAttendanceNumber.Font.Italic = true;
                rqfvAttendanceNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblAttendanceNumber.Font.Bold = false;
                lblAttendanceNumber.Font.Italic = false;
                rqfvAttendanceNumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        #endregion


        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance, txtAttendanceNumber, txtAttendanceNumber.ID, imgbtnAttendanceNumber.ID, "", 0, "");
            
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode, txtGradeCode.ID, imgbtnGradeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode, txtJobCode.ID, imgbtnJobCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode, txtPositionCode.ID, imgbtnPositionCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendence_Reason);

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance);

        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance) + ",'" + ViewState["EmployeeAttendanceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance) + ",'" + ViewState["EmployeeAttendanceID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)", true);
            }
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpAttendanceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), 0, 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
            }
        }


        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtAttendanceNumber.Text == "")
                {
                    Set_Focus_To_Next_Control(txtAttendanceNumber);
                }
            }
            else if (sender == txtAttendanceNumber || sender == imgbtnAttendanceNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtAttendanceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
                }
                else if (dtpAttendanceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAttendanceDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
            }
            else if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtDepartmentCode);
                }
            }
            else if (sender == txtWareHouseCode || sender == imgbtnWareHouseCode)
            {
                if (txtWareHouseCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtDepartmentCode);
                }
            }
            else if (sender == txtDepartmentCode || sender == imgbtnDepartmentCode)
            {
                if (txtDepartmentCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtJobCode);
                }
            }
            else if (sender == txtJobCode || sender == imgbtnJobCode)
            {
                if (txtJobCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtGradeCode);
                }
            }
            else if (sender == txtGradeCode || sender == imgbtnGradeCode)
            {
                if (txtGradeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtPositionCode);
                }
            }
            else if (sender == txtPositionCode || sender == imgbtnPositionCode)
            {
                if (txtPositionCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendance);
                }
            }
            else if (sender == txtReversalNumber || sender == imgbtnReversalNumber)
            {
                if (txtReversalNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                }
            }
        }

        protected void imgbtnAttendanceNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAttendanceNumber_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWareHouseCode_TextChanged(sender, e);
        }

        protected void imgbtnDepartmentCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        protected void imgbtnGradeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGradeCode_OnTextChanged(sender, e);
        }

        protected void imgbtnJobCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobCode_TextChanged(sender, e);
        }

        protected void imgbtnPositionCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositionCode_OnTextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                   
                    //SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance);
                    Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                   // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmEmployeeAttendence);

                    Set_Validator_Error_Message();
                    FillCombo();
                    Set_Default_Value_In_Controls();
                    ViewState["AttendenceDate"] = dtpAttendanceDate.SelectedDate;
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["EmployeeAttendanceID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ShiftPeriod_Min_Actual"] = 0;
                    ViewState["ShiftPeriod_Min"] = 0;
                    ViewState["Confirmation_AttendenceDate"] = false;
                    ViewState["FromSave"] = false;
                    Set_Component_Search_Attribute();

                    Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["EmployeeAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAttendance, null);
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdAttendance.Columns[pconst_grdAttendance_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdAttendance.Columns[pconst_grdAttendance_ColIndex_Remark1].Visible = false;
                    }
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Focus_To_Next_Control(cmbNumberingSystem);

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtAttendanceNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    Set_Focus_To_Next_Control(txtNumberingSystem);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }


        protected void FillCombo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance), objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), 0, 0, 0, 0, true, true);
            //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //    Set_Numbering_System_ViewState();
            //}
            //else
            //{
            //    cmbNumberingSystem.Items.Clear();
            //    txtNumberingSystem.Text = "";
            //}
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, int varAttendanceID, int varReferenceID, bool varFromClearScreen, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdAttendance);
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttendance);
                    Session["HR_TEmployeeAttendance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_TEmployeeAttendance_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_TEmployeeAttendance_Search_Detail_Information(0, varReferenceID, varAttendanceID, Convert.ToDateTime(dtpAttendanceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAttendanceDate.SelectedDate), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    varEmployeeID,
                    Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                    Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                    Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                    Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value), varSituationID);

                    Session["HR_TEmployeeAttendance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_TEmployeeAttendance_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varEmployeeID, int varAttendanceID, int varReferenceID, bool varFromClearScreen, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID, varAttendanceID, varReferenceID, varFromClearScreen, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAttendance);
                    grdAttendance.VirtualItemCount = (Session["HR_TEmployeeAttendance_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdAttendance.CurrentPageIndex = 0;
                    grdAttendance.DataSource = (DataSet)Session["HR_TEmployeeAttendance_Detail_DataSet"];
                    grdAttendance.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, out string varTransactionNumber, Object sender)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varTransactionNumber = "";
            int varError_Number = 0;
            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.HR_TEmployeeAttendance_Insert(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtAttendanceNumber.Text.Trim(), Convert.ToDateTime(dtpAttendanceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAttendanceDate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), (bool)ViewState["AutomaticNumberingSystem"],
                (Session["HR_TEmployeeAttendance_Detail_DataSet"] as DataSet),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] as DataSet).Copy()), varFromAuthorized,
                out varTransactionNumber);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionNumber;
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
            }
            catch
            {
                varError_Number = -1;

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record
        private int Update_Record(bool varFromAuthorized)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            int varError_Number = 0;
            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.HR_TEmployeeAttendance_Update(Convert.ToInt32(ViewState["EmployeeAttendanceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["EmployeeAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                txtAttendanceNumber.Text.Trim(),
                Convert.ToDateTime(dtpAttendanceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAttendanceDate.SelectedDate),
                txtReferenceEntryNumber.Text.Trim(),
                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                (bool)ViewState["AutomaticNumberingSystem"],
                varFromAuthorized,
                (Session["HR_TEmployeeAttendance_Detail_DataSet"] as DataSet),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] as DataSet).Copy())
                );
                //$$$ If update into database is sucessful

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //$$$ If update suceesful then search for detail information again.
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["HR_TEmployeeAttendance_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance), Convert.ToInt32(ViewState["EmployeeAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }


        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //if (objWS_HR.HR_TEmployeeAttendance_SavingValidations(Convert.ToDateTime(dtpAttendanceDate.SelectedDate)) == true)
                //{
                //    BL_Common.Error_Message.ShowConfirm((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                //    ViewState["ConfirmationPostBack"] = true;
                //    ViewState["FromSave"] = true;
                //    return;
                //}

                if (Check_For_Holiday(BL_Common.Common.Enum_Operation_Button.Save) == true)
                {
                    return;
                }
                else
                {
                    Calculate_OtDed();
                    fn_Save(sender);
                }


            }

        }

        protected void fn_Save(object sender)
        {
            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                string varTransactionNumber = "";
                int varError_Number = 0;
                switch (Convert.ToByte(cmbStatus.SelectedValue))
                {
                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        {
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(false);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, out varTransactionNumber, sender);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        {
                            Update_Record(true);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                        {
                            Reverse_Record(sender);
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                        {
                            Cancel_Record();
                        }
                        break;
                }
            }

        }

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendence_Reason, 0, Convert.ToInt32(ViewState["EmployeeAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["StatusID"] = cmbStatus.SelectedValue;
                (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"] = varOutputReversalTransactionNumber;
                (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"] = dtpReversalDate.SelectedDate;
                (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();

                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblAttendanceNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        }

        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_HR.HR_TemployeeAttendance_Search(0, 0, 0, 0, txtAttendanceNumber.Text.Trim(), objLogin_Information.NullDate,
                    "", objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_TemployeeAttendance_Search(0,
                       Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                       Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                       Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                       txtAttendanceNumber.Text.Trim(),
                       Convert.ToDateTime(dtpAttendanceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAttendanceDate.SelectedDate)),
                       txtReferenceEntryNumber.Text.Trim(),
                       Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                       txtReversalNumber.Text.Trim(),
                       Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate),
                       txtReversalRemark.Text.Trim(),
                       out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_TEmployeeAttendance_DataSet"] = Sql_MyDataSet;
                    Session["HR_TEmployeeAttendance_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet((Session["HR_TEmployeeAttendance_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((Session["HR_TEmployeeAttendance_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((Session["HR_TEmployeeAttendance_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["HR_TEmployeeAttendance_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet((Session["HR_TEmployeeAttendance_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_TEmployeeAttendance_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_TEmployeeAttendance_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TEmployeeAttendance].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((Session["HR_TEmployeeAttendance_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    Set_Operation_Button();
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Check_For_Holiday(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == true)
                {
                    // when its a holiday confirmation will be 
                    return;
                }
                else
                {
                    Calculate_OtDed();
                    fn_Save_And_Authorize(sender);
                }
            }
        }

        protected void fn_Save_And_Authorize(object sender)
        {
            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                int varError_Number = 0;
                string varAttendanceNumber = "";
                switch (Convert.ToByte(cmbStatus.SelectedValue))
                {
                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varError_Number = Update_Record(true);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                            }
                        }
                        else
                        {
                            varError_Number = Insert_Record(true, out varAttendanceNumber, sender);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + "" + varAttendanceNumber;
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                            }
                        }
                        break;
                }
            }

        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (dtpAttendanceDate.SelectedDate != null)
                {
                    Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["EmployeeAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAttendanceDate);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void grdAttendance_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdAttendance.EditItems.Count != 0) || (grdAttendance.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdAttendance.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendance);
        }


        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdAttendance_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAttendance.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdAttendance, (Session["HR_TEmployeeAttendance_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TEmployeeAttendance_Detail_DataSet], pconst_grdAttendance_Edit, pconst_grdAttendance_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdAttendance_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttendance.DataSource = (DataSet)Session["HR_TEmployeeAttendance_Detail_DataSet"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.

        protected void grdAttendance_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAttendance, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttendance, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdAttendance_OverTime].Controls[0] as RadDateTimePicker).Enabled = false;
                (item[pconst_grdAttendance_DeductionTime].Controls[0] as RadDateTimePicker).Enabled = false;

                (item[pconst_grdAttendance_OverTime].Controls[0] as RadDateTimePicker).SelectedDate = objLogin_Information.NullDate;
                (item[pconst_grdAttendance_DeductionTime].Controls[0] as RadDateTimePicker).SelectedDate = objLogin_Information.NullDate;

                (item[pconst_grdAttendance_OverTime].Controls[0] as RadDateTimePicker).DateInput.DisplayDateFormat = "0 :HH:mm";
                (item[pconst_grdAttendance_DeductionTime].Controls[0] as RadDateTimePicker).DateInput.DisplayDateFormat = "0 :HH:mm";

                if ((item[pconst_grdAttendance_Absent].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdAttendance_AbsentWithPermission].Controls[0] as CheckBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdAttendance_AbsentWithPermission].Controls[0] as CheckBox).Enabled = false;
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {

                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttendance, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdAttendance_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttendance, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdAttendance_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttendance, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAttendance_Employee].Controls[0] as TextBox), (item[pconst_grdAttendance_Remark].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = grdAttendance.Columns[pconst_grdAttendance_ColIndex_EmployeeCode].UniqueName + "," + grdAttendance.Columns[pconst_grdAttendance_ColIndex_Employee].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.

        protected void grdAttendance_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    Session["grdAttendance_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_Employee].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAttendance_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAttendance.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtShiftCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MShift, ((e.Item as GridEditableItem)[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAttendance_ShiftCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAttendance.ID);

                }
                else
                {
                    Session["grdAttendance_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdAttendance_Employee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAttendance_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_Employee].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdAttendance_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAttendance_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAttendance.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAttendance_Shift].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAttendance_Shift].Controls[0] as TextBox).TextChanged += new EventHandler(txtShiftCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MShift, ((e.Item as GridEditableItem)[pconst_grdAttendance_Shift].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAttendance_Shift.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAttendance.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdAttendance_Absent].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAttendance_Absent].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkNA_CheckedChanged);


                ((e.Item as GridEditableItem)[pconst_grdAttendance_NA].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAttendance_NA].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkNA_CheckedChanged);

                //((e.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).AutoPostBack = true;
                //((e.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(dtpTimeIn_SelectedDateChanged);

                //((e.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).AutoPostBack = true;
                //((e.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(dtpTimeOut_SelectedDateChanged);
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            statusChanged();

            Set_Focus_To_Next_Control(cmbStatus);
        }

        private void statusChanged()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReversalInfo.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReversalInfo.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;

                    if (cmbStatus.SelectedValue == Convert.ToString(BL_Common.Common.Enum_Common_Status.Authorize))
                    {
                        btnGetDetail.Enabled = false;
                    }
                    else
                    {
                        btnGetDetail.Enabled = true;
                    }
                }
            }
            else
            {
                pnlReversalInfo.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }
        }


        protected void grdAttendance_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

            if (dtpAttendanceDate.SelectedDate == null)
            {
                ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAttendanceDate);
                e.Canceled = true;
                return;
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
                Session["HR_TEmployeeAttendance_Detail_DataSet"] = null;
                Session["HR_TEmployeeAttendance_Detail_DataSet"] = (Session["HR_TEmployeeAttendance_Detail_DataSet_Original"] as DataSet).Copy();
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
                    if (grdAttendance.EditItems.Count != 0 || grdAttendance.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TEmployeeAttendance_Detail_DataSet"];
                Session["HR_TEmployeeAttendance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAttendance_EmployeeID)
                {
                    ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, varItemIndex, pconst_grdAttendance_EmployeeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, varItemIndex, pconst_grdAttendance_Employee);
                    }
                }
                if (varColumnUniqueName == pconst_grdAttendance_ShiftID)
                {
                    ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, varItemIndex, pconst_grdAttendance_ShiftCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, varItemIndex, pconst_grdAttendance_Shift);
                    }
                }

                if (varColumnUniqueName == pconst_grdAttendance_TimeIn)
                {
                    ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, varItemIndex, pconst_grdAttendance_TimeIn);
                }

                if (varColumnUniqueName == pconst_grdAttendance_TimeOut)
                {
                    ajxmngr.Alert((Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdAttendance, varItemIndex, pconst_grdAttendance_TimeOut);
                }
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TEmployeeAttendance_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttendance.PageSize * grdAttendance.CurrentPageIndex) + e.Item.ItemIndex];
                    }
                    //string dr = grdAttendance.Columns[pconst_grdAttendance_ColIndex_Item].UniqueName;
                    //if (dr.Contains("#") == false)
                    //{
                    //    grdAttendance.Columns[pconst_grdAttendance_ColIndex_Item].UniqueName = pconst_grdAttendance_ItemComp;
                    //}
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row( e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdAttendance.PageSize * grdAttendance.CurrentPageIndex) + e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdAttendance_Delete] = false;
                                DataSet_Row[pconst_grdAttendance_EmployeeAttendanceDetailID] = 0;
                                DataSet_Row[pconst_grdAttendance_ReferenceID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TEmployeeAttendance_Detail_DataSet].Rows.Add(DataSet_Row);
                                Session["HR_TEmployeeAttendance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAttendance_Edit] = true;
                                Session["HR_TEmployeeAttendance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdAttendance.PageSize * grdAttendance.CurrentPageIndex) + e.Item.ItemIndex + ", " + grdAttendance.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TEmployeeAttendance_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttendance.PageSize * grdAttendance.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdAttendance_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttendance.PageSize * grdAttendance.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdAttendance_Delete]);
                    Session["HR_TEmployeeAttendance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendance);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion


        protected void txtAttendanceNumber_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow = null;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance, txtAttendanceNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAttendanceNumber.ID, out My_DataRow);

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtAttendanceNumber.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    txtReversalNumber.Text = "";

                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow MyDataRow;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out MyDataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            hdfOrganizationUnitID.Value = MyDataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = MyDataRow["Code"].ToString();
            txtOrganizationUnit.Text = MyDataRow["Description"].ToString();

            if (hdfOrganizationUnitID.Value != "")
            {
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
            }
            else
            {
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtWareHouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow MyDataRow;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWareHouseCode.ID, out MyDataRow,
                Convert.ToInt32(objLogin_Information.LoginCompanyID), 0, txtWareHouseCode.Text, 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

            hdfWarehouseID.Value = MyDataRow["ID"].ToString();
            txtWareHouseCode.Text = MyDataRow["Code"].ToString();
            txtWareHouse.Text = MyDataRow["Description"].ToString();

            if (hdfWarehouseID.Value != "")
            {
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
            }
            else
            {
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
            }
            Set_Focus_To_Next_Control(txtWareHouseCode);
            ViewState["ImageButtonClicked"] = false;
        }


        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow MyDataRow;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out MyDataRow, 0, txtDepartmentCode.Text, 0, BL_Common.Common.Enum_SituationID.None);

            hdfDepartmentID.Value = MyDataRow["ID"].ToString();
            txtDepartmentCode.Text = MyDataRow["Code"].ToString();
            txtDepartmentDescription.Text = MyDataRow["Description"].ToString();

            Set_Focus_To_Next_Control(txtDepartmentCode);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtGradeCode_OnTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow MyDataRow;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGradeCode.ID, out MyDataRow, 0,
            0, txtGradeCode.Text.Trim(), Convert.ToDateTime(dtpAttendanceDate.SelectedDate), Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

            hdfGradeID.Value = MyDataRow["ParentGradeID"].ToString();
            txtGradeCode.Text = MyDataRow["Code"].ToString();
            txtGradeDescription.Text = MyDataRow["Description"].ToString();

            Set_Focus_To_Next_Control(txtGradeCode);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtJobCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow MyDataRow;
            DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCode.ID, out MyDataRow,
                0, 0, txtJobCode.Text.Trim(), 0, 0, 0, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            hdfJobID.Value = MyDataRow["ParentJobID"].ToString();
            txtJobCode.Text = MyDataRow["Code"].ToString();
            txtJobDescription.Text = MyDataRow["Description"].ToString();
            Set_Focus_To_Next_Control(txtJobCode);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPositionCode_OnTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow MyDataRow;
            DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out MyDataRow,
                0, 0, txtPositionCode.Text.Trim(), Convert.ToDateTime(dtpAttendanceDate.SelectedDate),
                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value), 0,
                0, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            hdfPositionID.Value = MyDataRow["ID"].ToString();
            txtPositionCode.Text = MyDataRow["Code"].ToString();
            txtPositionDescription.Text = MyDataRow["Description"].ToString();
            Set_Focus_To_Next_Control(txtPositionCode);
            ViewState["ImageButtonClicked"] = false;
        }


        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAttendance_EmployeeCode.ToString()), out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, 0, 0, 0, (sender as TextBox).Text.Trim(), 0, 0, Convert.ToDateTime(dtpAttendanceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAttendanceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_EmployeeID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAttendance_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            Set_Employee_Row(varGridEditableItem);

            if ((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_EmployeeID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_Employee].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_Shift].Controls[0] as TextBox));
                }

                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdAttendance, (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text);
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        private void Set_Employee_Row(GridEditableItem varGridEditableItem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32((varGridEditableItem[pconst_grdAttendance_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAttendance_EmployeeID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                DataSet SQL_MyDataSet_For_Employee = new DataSet();
                objWS_HR = new WS_MetaCube.WS_HR();

                SQL_MyDataSet_For_Employee = objWS_HR.HR_TEmployeeAttendance_Search_Detail_Information(0, Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToDateTime(dtpAttendanceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpAttendanceDate.SelectedDate)), objLogin_Information.LoginCompanyID, 0,
                    Convert.ToInt32((varGridEditableItem[pconst_grdAttendance_EmployeeID].Controls[0] as RadNumericTextBox).Text),
                    0, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                if (SQL_MyDataSet_For_Employee.Tables[0].Rows.Count == 1)
                {

                    (varGridEditableItem[pconst_grdAttendance_ShiftID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_ShiftID.Remove(pconst_grdAttendance_ShiftID.Length - 1)].ToString();
                    (varGridEditableItem[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_ShiftCode.Remove(pconst_grdAttendance_ShiftCode.Length - 1)].ToString();
                    (varGridEditableItem[pconst_grdAttendance_Shift].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_Shift.Remove(pconst_grdAttendance_Shift.Length - 1)].ToString();
                    (varGridEditableItem[pconst_grdAttendance_Absent].Controls[0] as CheckBox).Checked = (bool)SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_Absent];
                    (varGridEditableItem[pconst_grdAttendance_NA].Controls[0] as CheckBox).Checked = (bool)SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_NA];
                    (varGridEditableItem[pconst_grdAttendance_TimeIn].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_TimeIn.Remove(pconst_grdAttendance_TimeIn.Length - 1)]).ToString() == "" ? null : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_TimeIn.Remove(pconst_grdAttendance_TimeIn.Length - 1)]).ToString());
                    (varGridEditableItem[pconst_grdAttendance_TimeOut].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_TimeOut.Remove(pconst_grdAttendance_TimeOut.Length - 1)]).ToString() == "" ? null : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_TimeOut.Remove(pconst_grdAttendance_TimeOut.Length - 1)]).ToString());
                    (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_OverTime]).ToString() == "" ? objLogin_Information.NullDate.ToString() : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_OverTime]).ToString());
                    (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_DeductionTime]).ToString() == "" ? objLogin_Information.NullDate.ToString() : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_DeductionTime]).ToString());

                    (varGridEditableItem[pconst_grdAttendance_Createdby].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_Createdby].ToString();
                    (varGridEditableItem[pconst_grdAttendance_CreationDate].Controls[0] as TextBox).Text = (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_CreationDate]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_CreationDate]).ToString();
                    (varGridEditableItem[pconst_grdAttendance_Modificationby].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_Modificationby].ToString();
                    (varGridEditableItem[pconst_grdAttendance_ModificationDate].Controls[0] as TextBox).Text = (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_ModificationDate]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdAttendance_ModificationDate]).ToString();
                }
                else
                {
                    (varGridEditableItem[pconst_grdAttendance_Absent].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdAttendance_NA].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdAttendance_TimeIn].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdAttendance_TimeOut].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadDatePicker).SelectedDate = null;
                }
            }

        }

        protected void txtShiftCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MShift, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAttendance_ShiftCode.ToString()), out My_DataRow, (sender as TextBox).Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_ShiftID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAttendance_Shift].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["TimeIn"].ToString() == "" ? objLogin_Information.NullDate : My_DataRow["TimeIn"]);
            (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["TimeOut"].ToString() == "" ? objLogin_Information.NullDate : My_DataRow["TimeOut"]);

            //if ((Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate) != objLogin_Information.NullDate)
            //    && (Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate) != objLogin_Information.NullDate))
            //{
            //    varTimeIn = Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;
            //    varTimeOut = Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;

            //    TimeSpan TS = varTimeOut - varTimeIn;
            //    //ViewState["ShiftPeriod_Hours"] = TS.Hours;
            //    ViewState["ShiftPeriod_Min"] = TS.TotalMinutes;
            //}

            if ((varGridEditableItem[pconst_grdAttendance_ShiftID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_Shift].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as TextBox));
            }

            (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
            (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadDateTimePicker).SelectedDate = null;

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }



        //protected void dtpTimeIn_SelectedDateChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadDateTimePicker).NamingContainer as GridEditableItem;

        //    //Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker)  = Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).AddHours(1);
        //    //Convert.ToDateTime(varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).AddMinutes(30);

        //    /*
        //                //varTimeIn_Actual = Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;
        //                //varTimeOut_Actual = Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;

        //                //TimeSpan TS = varTimeOut_Actual - varTimeIn_Actual;
        //                ////TimeSpan TS = Convert.ToDateTime(ViewState["TimeOut_Actual"]) - Convert.ToDateTime(ViewState["TimeIn_Actual"]);
        //                ////ViewState["ShiftPeriod_Hours_Actual"] = TS.Hours;
        //                //ViewState["ShiftPeriod_Min_Actual"] = TS.TotalMinutes;

        //                ////int OtDedHours = Convert.ToInt32(ViewState["ShiftPeriod_Hours_Actual"]) - Convert.ToInt32(ViewState["ShiftPeriod_Hours"]);
        //                //int OtDedMin = Convert.ToInt32(ViewState["ShiftPeriod_Min_Actual"]) - Convert.ToInt32(ViewState["ShiftPeriod_Min"]);

        //                //if ((OtDedMin > 0))
        //                //{
        //                //    (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadNumericTextBox).Text = (OtDedMin / 60).ToString();
        //                //    (varGridEditableItem[pconst_grdAttendance_OverTimeMinutes].Controls[0] as RadNumericTextBox).Text = (OtDedMin % 60).ToString();

        //                //    (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                //    (varGridEditableItem[pconst_grdAttendance_DeductionTimeMinutes].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                //}
        //                //else if ((OtDedMin < 0))
        //                //{
        //                //    (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadNumericTextBox).Text = Math.Abs(OtDedMin / 60).ToString();
        //                //    (varGridEditableItem[pconst_grdAttendance_DeductionTimeMinutes].Controls[0] as RadNumericTextBox).Text = Math.Abs(OtDedMin % 60).ToString();

        //                //    (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                //    (varGridEditableItem[pconst_grdAttendance_OverTimeMinutes].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                //}
        //                //else
        //                //{
        //                //    (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                //    (varGridEditableItem[pconst_grdAttendance_OverTimeMinutes].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;

        //                //    (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                //    (varGridEditableItem[pconst_grdAttendance_DeductionTimeMinutes].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //                //}
        //                */
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_Remark].Controls[0] as TextBox));
        //}

        //protected void dtpTimeOut_SelectedDateChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadDateTimePicker).NamingContainer as GridEditableItem;

        //    varTimeIn_Actual = Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;
        //    varTimeOut_Actual = Convert.ToDateTime((varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;

        //    TimeSpan TS = varTimeOut_Actual - varTimeIn_Actual;
        //    //TimeSpan TS = Convert.ToDateTime(ViewState["TimeOut_Actual"]) - Convert.ToDateTime(ViewState["TimeIn_Actual"]);
        //    //ViewState["ShiftPeriod_Hours_Actual"] = TS.Hours;
        //    ViewState["ShiftPeriod_Min_Actual"] = TS.TotalMinutes;

        //    //int OtDedHours = Convert.ToInt32(ViewState["ShiftPeriod_Hours_Actual"]) - Convert.ToInt32(ViewState["ShiftPeriod_Hours"]);
        //    int OtDedMin = Convert.ToInt32(ViewState["ShiftPeriod_Min_Actual"]) - Convert.ToInt32(ViewState["ShiftPeriod_Min"]);

        //    if ((OtDedMin > 0))
        //    {
        //        (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadNumericTextBox).Text = (OtDedMin / 60).ToString();
        //        (varGridEditableItem[pconst_grdAttendance_OverTimeMinutes].Controls[0] as RadNumericTextBox).Text = (OtDedMin % 60).ToString();

        //        (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //        (varGridEditableItem[pconst_grdAttendance_DeductionTimeMinutes].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //    }
        //    else if ((OtDedMin < 0))
        //    {
        //        (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadNumericTextBox).Text = Math.Abs(OtDedMin / 60).ToString();
        //        (varGridEditableItem[pconst_grdAttendance_DeductionTimeMinutes].Controls[0] as RadNumericTextBox).Text = Math.Abs(OtDedMin % 60).ToString();

        //        (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //        (varGridEditableItem[pconst_grdAttendance_OverTimeMinutes].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //    }
        //    else
        //    {
        //        (varGridEditableItem[pconst_grdAttendance_OverTime].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //        (varGridEditableItem[pconst_grdAttendance_OverTimeMinutes].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;

        //        (varGridEditableItem[pconst_grdAttendance_DeductionTime].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //        (varGridEditableItem[pconst_grdAttendance_DeductionTimeMinutes].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_Remark].Controls[0] as TextBox));
        //}

        private void Calculate_OtDed()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_TEmployeeAttendance_Detail_DataSet"];

            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
           
            TimeSpan TSA, TS;
            TSA = Convert.ToDateTime(objLogin_Information.NullDate).TimeOfDay;
            TS = Convert.ToDateTime(objLogin_Information.NullDate).TimeOfDay;

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAttendance_Delete]) == false)
                {

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"] != System.DBNull.Value &&
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"] != System.DBNull.Value)
                    {
                        varTimeIn_Actual = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"]).TimeOfDay;
                        varTimeOut_Actual = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]).TimeOfDay;

                        DateTime varShiftTimeIn, varShiftTimeOut;

                        varShiftTimeIn = objLogin_Information.NullDate;
                        varShiftTimeIn = varShiftTimeIn.AddMinutes(varTimeIn_Actual.TotalMinutes);
                        varShiftTimeOut = objLogin_Information.NullDate;
                        varShiftTimeOut = varShiftTimeOut.AddMinutes(varTimeOut_Actual.TotalMinutes);

                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"] = varShiftTimeIn;
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"] = varShiftTimeOut;

                        varTimeIn_Actual = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"]).TimeOfDay;
                        varTimeOut_Actual = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]).TimeOfDay;

                        TSA = varTimeOut_Actual - varTimeIn_Actual;
                        ViewState["ShiftPeriod_Min_Actual"] = TSA.TotalMinutes;
                    }

                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MShift, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftCode"].ToString().Trim(), false, true, HttpUtility.UrlEncode(pconst_grdAttendance_ShiftCode.ToString()), out My_DataRow, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftCode"].ToString().Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    if (My_DataRow["TimeIn"].ToString() != "" && My_DataRow["TimeOut"].ToString() != "")
                    {
                        varTimeIn = Convert.ToDateTime(My_DataRow["TimeIn"]).TimeOfDay;
                        varTimeOut = Convert.ToDateTime(My_DataRow["TimeOut"]).TimeOfDay;

                        TS = varTimeOut - varTimeIn;
                        ViewState["ShiftPeriod_Min"] = TS.TotalMinutes;
                    }

                    TimeSpan OtDedMin = TSA - TS;

                    if ((OtDedMin.TotalMinutes > 0))
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverTime"] != System.DBNull.Value)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverTime"] = objLogin_Information.NullDate.AddMinutes(OtDedMin.TotalMinutes);
                        }
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductionTime"] = Convert.ToDateTime(objLogin_Information.NullDate);
                    }
                    else if ((OtDedMin.TotalMinutes < 0))
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductionTime"] != System.DBNull.Value)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductionTime"] = objLogin_Information.NullDate.AddMinutes(Math.Abs(OtDedMin.TotalMinutes));
                        }
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverTime"] = Convert.ToDateTime(objLogin_Information.NullDate);
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverTime"] = Convert.ToDateTime(objLogin_Information.NullDate);
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductionTime"] = Convert.ToDateTime(objLogin_Information.NullDate);
                    }



                }
            }

            Session["HR_TEmployeeAttendance_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;

        }

        protected void btnCalculateOTDed_Click(object sender, EventArgs e)
        {
            Calculate_OtDed();
            grdAttendance.DataSource = (DataSet)Session["HR_TEmployeeAttendance_Detail_DataSet"];
            grdAttendance.DataBind();
        }

        protected void chkNA_CheckedChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate = null;
            (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate = null;

            if ((varGridEditableItem[pconst_grdAttendance_Absent].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).Enabled = false;
                (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).Enabled = false;

                (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_AbsentWithPermission].UniqueName].Controls[0] as CheckBox).Checked = true;
                (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_AbsentWithPermission].UniqueName].Controls[0] as CheckBox).Enabled = true;
                //if ((grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName.Contains("#")))
                //{
                //    grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName = grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName.Remove(grdAttendance.MasterTableView.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName.IndexOf("#"));
                //}

                //if ((grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName.Contains("#")))
                //{
                //    grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName = grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName.Remove(grdAttendance.MasterTableView.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName.IndexOf("#"));
                //}

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendance_Remark].Controls[0] as TextBox));
            }
            else
            {
                (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).Enabled = true;

                (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_AbsentWithPermission].UniqueName].Controls[0] as CheckBox).Enabled = false;
                (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_AbsentWithPermission].UniqueName].Controls[0] as CheckBox).Checked = false;

                //if ((grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName.Contains("#")) == false)
                //{
                //    grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName = pconst_grdAttendance_TimeIn;
                //}

                //if ((grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName.Contains("#")) == false)
                //{
                //    grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName = pconst_grdAttendance_TimeIn;
                //}
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker));
            }
        }

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord_Top.Text != "")
            {
                txtRecord.Text = txtRecord_Top.Text;
            }
            else
            {
                txtRecord_Top.Text = "";
            }
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord.Text != "")
            {
                txtRecord_Top.Text = txtRecord.Text;
            }
            else
            {
                txtRecord.Text = "";
            }
        }

        #endregion

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingSystem.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }

        protected void dtpAttendanceDate_DateChanged(object sender, EventArgs e)
        {
            if (grdAttendance.Items.Count > 0 || grdAttendance.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Confirmation_AttendenceDate"] = true;
                return;
            }
            ViewState["AttendenceDate"] = dtpAttendanceDate.SelectedDate;
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text, BL_Common.Common.Enum_SituationID.Ten);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfRevarsalEmployeeAttendanceID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;

                txtAttendanceNumber.Text = "";
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), 0, 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }
        #endregion


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);
                        Search_For_NumberingSystem();

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance), (Session["HR_TEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }
                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["Confirmation_AttendenceDate"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAttendance.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                            }
                            else
                            {
                                if (Convert.ToDateTime(ViewState["AttendenceDate"]) == objLogin_Information.NullDate)
                                {
                                    dtpAttendanceDate.SelectedDate = null;
                                }
                                else
                                {
                                    dtpAttendanceDate.SelectedDate = Convert.ToDateTime(ViewState["AttendenceDate"]);
                                }
                            }

                            ViewState["Confirmation_AttendenceDate"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if (Convert.ToBoolean(ViewState["FromSave"]) == true)
                                {
                                    // this case is from save confirmation .. when it is a holiday system prompted confirmation 
                                    // message and user clicks yes..
                                    fn_Save(btnSave);
                                }
                                else
                                {
                                    // this case is from save and authorizze confirmation .. when it is a holiday system prompted confirmation 
                                    // message and user clicks yes..
                                    fn_Save_And_Authorize(btnSaveAndAuthorize);
                                }
                            }
                            else
                            {
                                // this case is from confirmation .. when it is a holiday system prompted confirmation 
                                // message and user clicks no..
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAttendanceDate);
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance));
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
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance):
                                    {
                                        if (varSearchComponent[2].ToString() == txtAttendanceNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAttendanceID);
                                            varControlArrayList.Add(txtAttendanceNumber);
                                            varControlArrayList.Add(dtpAttendanceDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAttendanceID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                txtReversalNumber.Text = "";
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAttendanceNumber);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRevarsalEmployeeAttendanceID);
                                            varControlArrayList.Add(txtReversalNumber);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            if (hdfRevarsalEmployeeAttendanceID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                txtAttendanceNumber.Text = "";
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtReversalNumber);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                txtWareHouseCode.ReadOnly = true;
                                                imgbtnWareHouseCode.Enabled = false;
                                            }
                                            else
                                            {
                                                txtWareHouseCode.ReadOnly = false;
                                                imgbtnWareHouseCode.Enabled = true;
                                            }
                                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWareHouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWareHouseCode);
                                            varControlArrayList.Add(txtWareHouse);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfWarehouseID.Value != "")
                                            {
                                                txtOrganizationUnitCode.ReadOnly = true;
                                                imgbtnOrganizationUnit.Enabled = false;
                                            }
                                            else
                                            {
                                                txtOrganizationUnitCode.ReadOnly = false;
                                                imgbtnOrganizationUnit.Enabled = true;
                                            }
                                            Set_Focus_To_Next_Control(txtWareHouseCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentID);
                                            varControlArrayList.Add(txtDepartmentCode);
                                            varControlArrayList.Add(txtDepartmentDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtDepartmentCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGradeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGradeID);
                                            varControlArrayList.Add(txtGradeCode);
                                            varControlArrayList.Add(txtGradeDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtGradeCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob:
                                    {
                                        if (varSearchComponent[2].ToString() == txtJobCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobID);
                                            varControlArrayList.Add(txtJobCode);
                                            varControlArrayList.Add(txtJobDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtJobCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPositionCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPositionID);
                                            varControlArrayList.Add(txtPositionCode);
                                            varControlArrayList.Add(txtPositionDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtPositionCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAttendance.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttendance_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAttendance_EmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendance_EmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendance_Employee].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    Set_Employee_Row((e1.Item as GridEditableItem));

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdAttendance_EmployeeID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAttendance_Shift].Controls[0] as TextBox));

                                                        }
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdAttendance, ((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker));
                                                        }
                                                    }
                                                }
                                                Session["grdAttendance_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MShift:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAttendance.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttendance_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAttendance_ShiftCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendance_ShiftID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendance_Shift].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    //if (Convert.ToDateTime(((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).ToString() != "" && Convert.ToDateTime(((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).ToString() != "")
                                                    //{
                                                    //    //ViewState["TimeIn"] = Convert.ToDateTime(((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;
                                                    //    //ViewState["TimeOut"] = Convert.ToDateTime(((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;

                                                    //    varTimeIn = Convert.ToDateTime(((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;
                                                    //    varTimeOut = Convert.ToDateTime(((e1.Item as GridEditableItem)[grdAttendance.Columns[pconst_grdAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadDateTimePicker).SelectedDate).TimeOfDay;

                                                    //    TimeSpan TS = varTimeOut - varTimeIn;
                                                    //    //ViewState["ShiftPeriod_Hours"] = TS.Hours;
                                                    //    ViewState["ShiftPeriod_Min"] = TS.TotalMinutes;
                                                    //}

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdAttendance_ShiftID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAttendance_Remark].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAttendance_Shift].Controls[0] as TextBox));
                                                        }
                                                    }

                                                    ((e1.Item as GridEditableItem)[pconst_grdAttendance_OverTime].Controls[0] as RadDateTimePicker).SelectedDate = objLogin_Information.NullDate;
                                                    ((e1.Item as GridEditableItem)[pconst_grdAttendance_DeductionTime].Controls[0] as RadDateTimePicker).SelectedDate = objLogin_Information.NullDate;
                                                }
                                                Session["grdAttendance_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttendance_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdAttendance_EmployeeCode.ToString()))
                        {
                            txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAttendance_EmployeeCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdAttendance_Employee.ToString()))
                        {
                            txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAttendance_Employee].Controls[0] as TextBox), e);
                        }
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MShift))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttendance_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdAttendance_ShiftCode.ToString()))
                        {
                            txtShiftCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAttendance_ShiftCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdAttendance_Shift.ToString()))
                        {
                            txtShiftCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAttendance_Shift].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }



        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}
