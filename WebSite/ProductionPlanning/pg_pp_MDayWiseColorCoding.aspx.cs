using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Collections;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MDayWiseColorCoding : System.Web.UI.Page
    {
        //*** Replace PP_MDayWiseColorCoding With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        int pvarDataSet_RowCounter = 0;
        const byte pconstDataSet_Table_DayWiseColorCoding = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;


        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdDAYWISECOLORDetail_Edit = "Edit";
        const string pconst_grdDAYWISECOLORDetail_Delete = "Delete";//
        const string pconst_grdDAYWISECOLORDetail_DayWiseColorCodingDetailID = "DayWiseColorCodingDetailID";
        const string pconst_grdDAYWISECOLORDetail_DayWiseColorCodingID = "DayWiseColorCodingID";
        const string pconst_grdDAYWISECOLORDetail_Days = "Days#";
        const string pconst_grdDAYWISECOLORDetail_cpDayColor = "DaysColor#";
        const string pconst_grdDAYWISECOLORDetail_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdDAYWISECOLORDetail_EffectiveTo = "EffectiveTo";
        const string pconst_grdDAYWISECOLORDetail_Remark = "Remark";
        const string pconst_grdDAYWISECOLORDetail_CreatedBy = "CreatedBy";
        const string pconst_grdDAYWISECOLORDetail_CreationDate = "CreationDate";
        const string pconst_grdDAYWISECOLORDetail_ModifyBy = "ModifyBy";
        const string pconst_grdDAYWISECOLORDetail_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdDAYWISECOLORDetail_ColIndex_Edit = 0;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_Delete = 1;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_DayWiseColorCodingDetailID = 2;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_DayWiseColorCodingID = 3;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_Days = 4;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_cpDayColor = 5;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_EffectiveFrom = 6;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_EffectiveTo = 7;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_ExpiryDate = 8;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_Remark = 9;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_CreatedBy = 10;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_CreationDate = 11;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_ModifyBy = 12;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_ModificationDate = 13;
        const int pconst_grdDAYWISECOLORDetail_ColIndex_AssetRuleAssignmentID = 14;
        //Grid New Code
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                //*** Screen wise changes
                ViewState["DayWiseColorCodingID"] = (Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["DayWiseColorCodingID"].ToString();
                cpEmergency.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Emergency"].ToString());
                cpSunday.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Sunday"].ToString());
                cpMonday.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Monday"].ToString());
                cpTuesday.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Tuesday"].ToString());
                cpWednesday.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Wednesday"].ToString());
                cpThursday.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Thursday"].ToString());
                cpFriday.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Friday"].ToString());
                cpSaturday.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Saturday"].ToString());

                cpOneDayRush.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["OneDayRush"].ToString());
                cpTwoDayRush.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["TwoDayRush"].ToString());
                cpMoreThanSevenDay.SelectedColor = ColorTranslator.FromHtml((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["SevenDayPlus"].ToString());
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet DataSet_PP_MDayWiseColorCoding_Detail = (Session["PP_MDayWiseColorCoding_Detail"] as DataSet);
            try
            {

                if ((ColorTranslator.ToHtml(cpEmergency.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpEmergency.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpEmergency.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpEmergency.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpEmergency.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpEmergency.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpEmergency.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (
                    (ColorTranslator.ToHtml(cpMonday.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpMonday.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpMonday.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpMonday.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpMonday.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpMonday.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (
                    (ColorTranslator.ToHtml(cpTuesday.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpTuesday.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpTuesday.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpTuesday.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpTuesday.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpTuesday.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (
                    (ColorTranslator.ToHtml(cpWednesday.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpWednesday.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpWednesday.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpWednesday.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpWednesday.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpWednesday.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (
                    (ColorTranslator.ToHtml(cpThursday.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpThursday.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpThursday.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpThursday.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpThursday.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpThursday.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (
                    (ColorTranslator.ToHtml(cpFriday.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpFriday.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpFriday.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpFriday.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpFriday.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpFriday.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (
                    (ColorTranslator.ToHtml(cpSaturday.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpSaturday.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpSaturday.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpSaturday.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpSaturday.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpSaturday.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                else if (
                    (ColorTranslator.ToHtml(cpOneDayRush.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpOneDayRush.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpOneDayRush.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpOneDayRush.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpOneDayRush.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpOneDayRush.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)) ||
                    (ColorTranslator.ToHtml(cpOneDayRush.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                else if (
                   (ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                else if (
                   (ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor) == ColorTranslator.ToHtml(cpSunday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor) == ColorTranslator.ToHtml(cpMonday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor) == ColorTranslator.ToHtml(cpTuesday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor) == ColorTranslator.ToHtml(cpWednesday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor) == ColorTranslator.ToHtml(cpThursday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor) == ColorTranslator.ToHtml(cpFriday.SelectedColor)) ||
                   (ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor) == ColorTranslator.ToHtml(cpSaturday.SelectedColor)))
                {
                    ajxmngr.Alert((ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdDAYWISECOLORDetail, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_MDayWiseColorCoding_Detail"] as DataSet).Tables[0], pconst_grdDAYWISECOLORDetail_ColIndex_DayWiseColorCodingDetailID, pconst_grdDAYWISECOLORDetail_ColIndex_Delete, false, pconst_grdDAYWISECOLORDetail_ColIndex_Days, pconst_grdDAYWISECOLORDetail_ColIndex_EffectiveFrom, pconst_grdDAYWISECOLORDetail_ColIndex_EffectiveTo) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDAYWISECOLORDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                int row = 0;
                int row1 = 0;
                for (int i = 0; i < DataSet_PP_MDayWiseColorCoding_Detail.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(DataSet_PP_MDayWiseColorCoding_Detail.Tables[0].Rows[i]["Delete"]) == true)
                    {
                        int varDays = Convert.ToInt32(DataSet_PP_MDayWiseColorCoding_Detail.Tables[0].Rows[i]["Days"]);
                        row = DataSet_PP_MDayWiseColorCoding_Detail.Tables[0].Select("Days = " + varDays.ToString()).Count();
                        row1 = 1;
                    }
                    if (row == 1 && row1 == 1)
                    {
                        ajxmngr.Alert("Atleast one row is required for each day of the week..");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDayWiseColorCoding, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MDayWiseColorCoding_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["DayWiseColorCodingID"] = 0;
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDayWiseColorCoding, hlnkHelp);
                    ViewState["ScreenInEditMode"] = false;
                    Search_Record();
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DayWiseColorCodingID"]), true);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                UpdateDataSetDate();
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MDayWiseColorCoding_Update(Convert.ToInt32((Session["PP_MDayWiseColorCoding_DataSet"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[pvarDataSet_RowCounter]["DayWiseColorCodingID"].ToString()), ColorTranslator.ToHtml(cpEmergency.SelectedColor), ColorTranslator.ToHtml(cpSunday.SelectedColor),
                                ColorTranslator.ToHtml(cpMonday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpTuesday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpWednesday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpThursday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpFriday.SelectedColor).ToString(),
                                ColorTranslator.ToHtml(cpSaturday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpOneDayRush.SelectedColor).ToString(), ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor).ToString(), ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor).ToString(), objLogin_Information.LoginUserID,
                                (Session["PP_MDayWiseColorCoding_Detail"] as DataSet));

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                Search_Record();
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DayWiseColorCodingID"]), true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                            }
                        }
                        //$$$ If Screen is in insert mode then insert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MDayWiseColorCoding_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDayWiseColorCoding, objLogin_Information.LoginLanguageID, ColorTranslator.ToHtml(cpEmergency.SelectedColor), ColorTranslator.ToHtml(cpSunday.SelectedColor).ToString(),
                                ColorTranslator.ToHtml(cpMonday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpTuesday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpWednesday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpThursday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpFriday.SelectedColor).ToString(),
                                ColorTranslator.ToHtml(cpSaturday.SelectedColor).ToString(), ColorTranslator.ToHtml(cpOneDayRush.SelectedColor).ToString(), ColorTranslator.ToHtml(cpTwoDayRush.SelectedColor).ToString(), ColorTranslator.ToHtml(cpMoreThanSevenDay.SelectedColor).ToString(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID,
                                (Session["PP_MDayWiseColorCoding_Detail"] as DataSet));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Search_Record();
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DayWiseColorCodingID"]), true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                            }
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        protected void Search_Record()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_ProductionPlanning.PP_MDayWiseColorCoding_Search(out Sql_MyDataSet, out SQL_MyDataAdapter);
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MDayWiseColorCoding_DataSet"] = Sql_MyDataSet;
                    Session["PP_MDayWiseColorCoding_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDayWiseColorCoding);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
            }
        }
        protected void grdDAYWISECOLORDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDAYWISECOLORDetail.DataSource = (DataSet)Session["PP_MDayWiseColorCoding_Detail"];
            }
        }

        protected void grdDAYWISECOLORDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdDAYWISECOLORDetail_Row"] = e;

                //((e.Item as GridEditableItem)[pconst_grdDAYWISECOLORDetail_DepreciationRule].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdDAYWISECOLORDetail_DepreciationRule].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationRule_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdDAYWISECOLORDetail.Columns[pconst_grdDAYWISECOLORDetail_ColIndex_DepreciationRule].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, ((e.Item as GridEditableItem)[pconst_grdDAYWISECOLORDetail_DepreciationRule].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDAYWISECOLORDetail_DepreciationRule.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDAYWISECOLORDetail.ID);

            }
        }

        protected void grdDAYWISECOLORDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDAYWISECOLORDetail, e);
           // BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDAYWISECOLORDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //(item[pconst_grdDAYWISECOLORDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdDAYWISECOLORDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdDAYWISECOLORDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdDAYWISECOLORDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                RadColorPicker colorLetraRadColorPicker = (RadColorPicker)item.FindControl("cpDaysColor");
                colorLetraRadColorPicker.SelectedColor = System.Drawing.ColorTranslator.FromHtml((DataBinder.Eval(e.Item.DataItem, "DaysColor").ToString()));
                //(item[pconst_grdDAYWISECOLORDetail_cpDayColor].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99); 
                (item[pconst_grdDAYWISECOLORDetail_Days].Controls[0] as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(99); 
                (item[pconst_grdDAYWISECOLORDetail_EffectiveFrom].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm tt";
                (item[pconst_grdDAYWISECOLORDetail_EffectiveFrom].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "hh:mm tt";
                (item[pconst_grdDAYWISECOLORDetail_EffectiveFrom].Controls[0] as RadTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grdDAYWISECOLORDetail_EffectiveTo].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm tt";
                (item[pconst_grdDAYWISECOLORDetail_EffectiveTo].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "hh:mm tt";
                (item[pconst_grdDAYWISECOLORDetail_EffectiveTo].Controls[0] as RadTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDAYWISECOLORDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdDAYWISECOLORDetail_Days].Controls[0] as RadComboBox), (item[pconst_grdDAYWISECOLORDetail_Remark].Controls[0] as TextBox));
            }
        }
        protected void grdDAYWISECOLORDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["PP_MDayWiseColorCoding_Detail"] = null;
                Session["PP_MDayWiseColorCoding_Detail"] = (Session["PP_MDayWiseColorCoding_Detail_Original"] as DataSet).Copy();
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
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDayWiseColorCoding_Detail"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdDAYWISECOLORDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        protected void grdDAYWISECOLORDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDayWiseColorCoding_Detail"];
                for (int i = 0; i < grdDAYWISECOLORDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDAYWISECOLORDetail, (Session["PP_MDayWiseColorCoding_Detail"] as DataSet).Tables[pconstDataSet_Table_DayWiseColorCoding], pconst_grdDAYWISECOLORDetail_Edit, pconst_grdDAYWISECOLORDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdDAYWISECOLORDetail, pconst_grdDAYWISECOLORDetail_cpDayColor, pconst_grdDAYWISECOLORDetail_CreationDate, pconst_grdDAYWISECOLORDetail_ModificationDate);
        }
        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDayWiseColorCoding_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;
                    GridEditableItem item = (GridEditableItem)e.Item;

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
                            RadColorPicker colorLetraRadColorPicker = (RadColorPicker)item.FindControl("cpDaysColor");
                            if (colorLetraRadColorPicker.SelectedColor != null)
                            {
                                //DataSet_Row["DaysColor"] = colorLetraRadColorPicker.SelectedColor;
                                //DataSet_Row["cpDaysColor"] = colorLetraRadColorPicker.SelectedColor;
                                DataSet_Row["DaysColor"] = ColorTranslator.ToHtml(colorLetraRadColorPicker.SelectedColor).ToString();
                                //DataSet_Row["cpDaysColor"] = ColorTranslator.ToHtml(colorLetraRadColorPicker.SelectedColor).ToString();
                            }
                            if (SQL_MyDataSet_Detail_Information != null && Convert.ToInt32(DataSet_Row["DayWiseColorCodingDetailID"]) == 0)
                            {
                                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                {
                                    DateTime varFromDate;
                                    DateTime varFromDate_New;

                                    DateTime varFromDate_Time;
                                    DateTime varFromDate_Time_New;

                                    varFromDate_New = Convert.ToDateTime(DataSet_Row["EffectiveFrom"]);
                                    varFromDate_Time_New = new DateTime(objLogin_Information.NullDate.Year, objLogin_Information.NullDate.Month, objLogin_Information.NullDate.Day, varFromDate_New.Hour, varFromDate_New.Minute, varFromDate_New.Second);

                                    if (DataSet_Row["Days"].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Days"].ToString())
                                    {
                                        varFromDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]);
                                        varFromDate_Time = new DateTime(varFromDate.Year, varFromDate.Month, varFromDate.Day, varFromDate.Hour, varFromDate.Minute, varFromDate.Second);

                                        //if (DateTime.Compare(varFromDate_Time_New.TimeOfDay, varFromDate_Time.TimeOfDay) == -1 || DateTime.Compare(varFromDate_Time.TimeOfDay, varFromDate_Time_New.TimeOfDay) == 0)
                                        //{
                                        //    ajxmngr.Alert("Please Check Given From time is the Greater then or same..");
                                        //    e.Canceled = true;
                                        //}

                                        if (varFromDate_Time_New.TimeOfDay < varFromDate_Time.TimeOfDay)
                                        {
                                            ajxmngr.Alert("Please Check Given From time is the Greater then or same..");
                                            e.Canceled = true;
                                        }
                                        if (varFromDate_Time_New.TimeOfDay == varFromDate_Time.TimeOfDay)
                                        {
                                            ajxmngr.Alert("Please Check Given From time is the Greater then or same..");
                                            e.Canceled = true;
                                        }
                                    }
                                }
                            }
                        }
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdDAYWISECOLORDetail_Delete] = false;
                                DataSet_Row[pconst_grdDAYWISECOLORDetail_DayWiseColorCodingDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["PP_MDayWiseColorCoding_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdDAYWISECOLORDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdDAYWISECOLORDetail_Edit] = true;
                                Session["PP_MDayWiseColorCoding_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdDAYWISECOLORDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDayWiseColorCoding_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[e.Item.ItemIndex][pconst_grdDAYWISECOLORDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[e.Item.ItemIndex][pconst_grdDAYWISECOLORDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_DayWiseColorCoding].Rows[e.Item.ItemIndex][pconst_grdDAYWISECOLORDetail_Delete].ToString()));
                    Session["PP_MDayWiseColorCoding_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDAYWISECOLORDetail);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdDAYWISECOLORDetail_Days)
                {
                    ajxmngr.Alert("Please Select Days.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDAYWISECOLORDetail, varItemIndex, pconst_grdDAYWISECOLORDetail_Days);
                }
                if (varColumnUniqueName == pconst_grdDAYWISECOLORDetail_cpDayColor)
                {
                    ajxmngr.Alert("Please Select colour.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDAYWISECOLORDetail, varItemIndex, pconst_grdDAYWISECOLORDetail_cpDayColor);
                }
                if (varColumnUniqueName == pconst_grdDAYWISECOLORDetail_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide Effective From Date.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDAYWISECOLORDetail, varItemIndex, pconst_grdDAYWISECOLORDetail_EffectiveFrom);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        private void Set_Grid_Value_From_DataSet(int varDepreciationCategoryID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varDepreciationCategoryID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdDAYWISECOLORDetail.DataSource = (DataSet)Session["PP_MDayWiseColorCoding_Detail"];
                    grdDAYWISECOLORDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDAYWISECOLORDetail);
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDepreciationCategoryID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdDAYWISECOLORDetail);
                if (varDepreciationCategoryID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDAYWISECOLORDetail);
                    Session["PP_MDayWiseColorCoding_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_MDayWiseColorCoding_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varDepreciationCategoryID == 0 && varFromPageLoad == false)
                {
                    (Session["PP_MDayWiseColorCoding_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_MDayWiseColorCoding_Detail_Original"] = (Session["PP_MDayWiseColorCoding_Detail"] as DataSet).Copy();
                }
                else
                {
                    returnVal = objWS_ProductionPlanning.PP_MDayWiseColorCoding_Search_Detail(varDepreciationCategoryID, out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                    //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    //{
                    //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    //    {
                    //        if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "01-Jan-00 12:00:00 AM")
                    //        {
                    //            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"] = "";
                    //        }
                    //    }
                    //}
                    Session["PP_MDayWiseColorCoding_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_MDayWiseColorCoding_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDepreciationRuleAssignmentDetail_Row"];
                    //if (objLogin_Information.MultiLanguageSupported == true)
                    //{
                    //    txtDepreciationRule_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox), e);
                    //}
                    //else
                    //{
                    //    txtDepreciationRule_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox), e);
                    //}
                }
            }
        }
        protected void dsDaysID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDaysID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Days, false);
        }
        private void UpdateDataSetDate()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet varNewDataSet = (Session["PP_MDayWiseColorCoding_Detail"] as DataSet);
            if (varNewDataSet != null)
            {
                for (int i = 0; i < varNewDataSet.Tables[0].Rows.Count; i++)
                {
                    DateTime? myFormDate = null;
                    DateTime? myToDate = null;
                    DateTime varEffectiveTodate;
                    DateTime varEffectiveFromdate = Convert.ToDateTime(varNewDataSet.Tables[0].Rows[i]["EffectiveFrom"].ToString());
                    myFormDate = new DateTime(objLogin_Information.NullDate.Year, objLogin_Information.NullDate.Month, objLogin_Information.NullDate.Day, varEffectiveFromdate.Hour, varEffectiveFromdate.Minute, varEffectiveFromdate.Second);

                    if (Convert.ToDateTime(varNewDataSet.Tables[0].Rows[i]["EffectiveTo"].ToString() == "" ? null : varNewDataSet.Tables[0].Rows[i]["EffectiveTo"].ToString()) != null)
                    {
                        varEffectiveTodate = Convert.ToDateTime(varNewDataSet.Tables[0].Rows[i]["EffectiveTo"].ToString() == "" ? null : varNewDataSet.Tables[0].Rows[i]["EffectiveTo"].ToString());
                        myToDate = new DateTime(objLogin_Information.NullDate.Year, objLogin_Information.NullDate.Month, objLogin_Information.NullDate.Day, varEffectiveTodate.Hour, varEffectiveTodate.Minute, varEffectiveTodate.Second);
                    }
                    if (myFormDate != null)
                    {
                        varNewDataSet.Tables[0].Rows[i]["EffectiveFrom"] = myFormDate.ToString();
                        if (myToDate != null)
                        {
                            varNewDataSet.Tables[0].Rows[i]["EffectiveTo"] = myToDate.ToString();
                        }
                    }
                }
                Session["PP_MDayWiseColorCoding_Detail"] = varNewDataSet;
            }
        }
    }
}
