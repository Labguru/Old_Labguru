using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;


namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployee_FAMI_SPDate : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_FamilyDetail = 0;
        const byte pconstDataSet_Table_HR_SpecialDateDetail = 1;

        //*** Changes required if module is different

        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Admin objWS_Admin;

        //grdFamilyDetail
        const string pconst_grdFamilyDetail_Edit = "Edit";
        const string pconst_grdFamilyDetail_Delete = "Delete";
        const string pconst_grdFamilyDetail_FamilyDetailID = "FamilyDetailID";
        const string pconst_grdFamilyDetail_EmployeeID = "EmployeeID";
        const string pconst_grdFamilyDetail_Name = "Name#";
        const string pconst_grdFamilyDetail_Name1 = "Name1";
        const string pconst_grdFamilyDetail_RelationUserDefineTypeID = "RelationUserDefineTypeID";
        const string pconst_grdFamilyDetail_RelationUserDefineTypeCode = "RelationUserDefineTypeCode@";
        const string pconst_grdFamilyDetail_RelationUserDefineType = "RelationUserDefineType";
        const string pconst_grdFamilyDetail_GenderID = "GenderID";
        const string pconst_grdFamilyDetail_Gender = "Gender";
        const string pconst_grdFamilyDetail_DateOfBirth = "DateOfBirth";
        const string pconst_grdFamilyDetail_Dependent = "Dependent";
        const string pconst_grdFamilyDetail_Remark = "Remark";
        const string pconst_grdFamilyDetail_Remark1 = "Remark1";
        const string pconst_grdFamilyDetail_Language = "Language";
        const string pconst_grdFamilyDetail_Createdby = "Createdby";
        const string pconst_grdFamilyDetail_CreationDate = "CreationDate";
        const string pconst_grdFamilyDetail_ModifyBy = "ModifyBy";
        const string pconst_grdFamilyDetail_ModificationDate = "ModificationDate";
        const string pconst_grdFamilyDetail_RelationUserDefineTypeID_Old = "RelationUserDefineTypeID_Old";

        const int pconst_grdFamilyDetail_ColIndex_Edit = 0;
        const int pconst_grdFamilyDetail_ColIndex_Delete = 1;
        const int pconst_grdFamilyDetail_ColIndex_FamilyDetailID = 2;
        const int pconst_grdFamilyDetail_ColIndex_EmployeeID = 3;
        const int pconst_grdFamilyDetail_ColIndex_Name = 4;
        const int pconst_grdFamilyDetail_ColIndex_Name1 = 5;
        const int pconst_grdFamilyDetail_ColIndex_RelationUserDefineTypeID = 6;
        const int pconst_grdFamilyDetail_ColIndex_RelationUserDefineTypeCode = 7;
        const int pconst_grdFamilyDetail_ColIndex_RelationUserDefineType = 8;
        const int pconst_grdFamilyDetail_ColIndex_GenderID = 9;
        const int pconst_grdFamilyDetail_ColIndex_Gender = 10;
        const int pconst_grdFamilyDetail_ColIndex_DateOfBirth = 11;
        const int pconst_grdFamilyDetail_ColIndex_Dependent = 12;
        const int pconst_grdFamilyDetail_ColIndex_Remark = 13;
        const int pconst_grdFamilyDetail_ColIndex_Remark1 = 14;
        const int pconst_grdFamilyDetail_ColIndex_Language = 15;
        const int pconst_grdFamilyDetail_ColIndex_Createdby = 16;
        const int pconst_grdFamilyDetail_ColIndex_CreationDate = 17;
        const int pconst_grdFamilyDetail_ColIndex_ModifyBy = 18;
        const int pconst_grdFamilyDetail_ColIndex_ModificationDate = 19;

        //grdSpecialDate
        const string pconst_grdSpecialDate_Select = "Select";
        const string pconst_grdSpecialDate_SpecialDateID = "SpecialDateID";
        const string pconst_grdSpecialDate_EmployeeID = "EmployeeID";
        const string pconst_grdSpecialDate_SpecialDateUserDefineTypeID = "SpecialDateUserDefineTypeID";
        const string pconst_grdSpecialDate_Description = "Description";
        const string pconst_grdSpecialDate_Description1 = "Description1";
        const string pconst_grdSpecialDate_Date = "Date#";
        const string pconst_grdSpecialDate_Date1 = "Date";
        const string pconst_grdSpecialDate_Yearly = "Yearly";
        const string pconst_grdSpecialDate_Remark = "Remark";
        const string pconst_grdSpecialDate_Remark1 = "Remark1";
        const string pconst_grdSpecialDate_Language = "Language";
        const string pconst_grdSpecialDate_Createdby = "Createdby";
        const string pconst_grdSpecialDate_CreationDate = "CreationDate";
        const string pconst_grdSpecialDate_ModifyBy = "ModifyBy";
        const string pconst_grdSpecialDate_ModificationDate = "ModificationDate";

        const int pconst_grdSpecialDate_ColIndex_Select = 0;
        const int pconst_grdSpecialDate_ColIndex_SpecialDateID = 1;
        const int pconst_grdSpecialDate_ColIndex_EmployeeID = 2;
        const int pconst_grdSpecialDate_ColIndex_SpecialDateUserDefineTypeID = 3;
        const int pconst_grdSpecialDate_ColIndex_Description = 4;
        const int pconst_grdSpecialDate_ColIndex_Description1 = 5;
        const int pconst_grdSpecialDate_ColIndex_Date = 6;
        const int pconst_grdSpecialDate_ColIndex_Yearly = 7;
        const int pconst_grdSpecialDate_ColIndex_Remark = 8;
        const int pconst_grdSpecialDate_ColIndex_Remark1 = 9;
        const int pconst_grdSpecialDate_ColIndex_Language = 10;
        const int pconst_grdSpecialDate_ColIndex_Createdby = 11;
        const int pconst_grdSpecialDate_ColIndex_CreationDate = 12;
        const int pconst_grdSpecialDate_ColIndex_ModifyBy = 13;
        const int pconst_grdSpecialDate_ColIndex_ModificationDate = 14;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCode.ErrorMessage = (Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if ((grdFamilyDetail.EditItems.Count != 0) || (grdFamilyDetail.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFamilyDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                Boolean var_FamilyDetail_hasSufficient_Row, var_specialdate_hasSufficient_Row;

                var_FamilyDetail_hasSufficient_Row = BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail], pconst_grdFamilyDetail_Name, pconst_grdFamilyDetail_Delete, false);
                var_specialdate_hasSufficient_Row = BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail], pconst_grdSpecialDate_Select);

                if (var_FamilyDetail_hasSufficient_Row == false && var_specialdate_hasSufficient_Row == false)
                {
                    ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFamilyDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdFamilyDetail, (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdFamilyDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdFamilyDetail_ColIndex_Name) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFamilyDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdFamilyDetail, (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdFamilyDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdFamilyDetail_ColIndex_Name1) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFamilyDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (Check_Compulsory_Column_for_Selected_Cell() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < grdFamilyDetail.Items.Count; i++)
                {
                    DateTime varDate;
                    if ((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["DateOfBirth"] == DBNull.Value)
                    {
                        varDate = Convert.ToDateTime(null);
                    }
                    else
                    {
                        varDate = Convert.ToDateTime((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["DateOfBirth"]);
                    }

                    if (Convert.ToBoolean((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i][pconst_grdFamilyDetail_Delete]) == false)
                    {
                        if (varDate >= objLogin_Information.ServerDate)
                        {
                            ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                            rdtabdetails.SelectedIndex = 0;
                            rdmulpagedetails.SelectedIndex = 0;
                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdFamilyDetail, i, pconst_grdFamilyDetail_DateOfBirth);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                objWS_HR = new WS_MetaCube.WS_HR();
                int varReturnValue = 0;
                for (int i = 0; i < (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i][pconst_grdFamilyDetail_Delete]) == false)
                    {
                        varReturnValue = (objWS_HR.HR_MEmployee_WorkExp_SavingValidations_Detail(Convert.ToBoolean(ViewState["ScreenInEditMode"]),
                                        Convert.ToInt32((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["RelationUserDefineTypeID"]),
                                        Convert.ToInt32((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["RelationUserDefineTypeID_Old"])));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                                {
                                    ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdFamilyDetail, i, pconst_grdFamilyDetail_RelationUserDefineTypeCode);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdFamilyDetail, i, pconst_grdFamilyDetail_RelationUserDefineType);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }
                //for (int i = 0; i < grdSpecialDate.Items.Count; i++)
                //{
                //    DateTime varDate;
                //    if ((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail].Rows[i]["Date"] == DBNull.Value)
                //    {
                //        varDate = Convert.ToDateTime(null);
                //    }
                //    else
                //    {
                //        varDate = Convert.ToDateTime((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail].Rows[i]["Date"]);
                //    }

                //    if (Convert.ToBoolean((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail].Rows[i][pconst_grdSpecialDate_Select]) == true)
                //    {
                //        if (varDate >= DateTime.Today)
                //        {
                //            ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                //            rdtabdetails.SelectedIndex = 1;
                //            rdmulpagedetails.SelectedIndex = 1;
                //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr,grdSpecialDate, i, pconst_grdSpecialDate_Date);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }

                //    if (Convert.ToBoolean((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail].Rows[i][pconst_grdSpecialDate_Select]) == true)
                //    {
                //        if ((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail].Rows[i]["Date"] == DBNull.Value)
                //        {
                //            Display_Message_For_Compulsary_Column(pconst_grdSpecialDate_Date);
                //            rdtabdetails.SelectedIndex = 1;
                //            rdmulpagedetails.SelectedIndex = 1;
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Compulsory_Column_for_Selected_Cell()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            for (int i = 0; i < grdSpecialDate.Items.Count; i++)
            {
                if (Convert.ToBoolean((grdSpecialDate.Items[i][pconst_grdSpecialDate_Select].Controls[0] as CheckBox).Checked))
                {
                    if ((grdSpecialDate.Items[i][pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).SelectedDate == null)
                    {
                        ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 1;
                        rdmulpagedetails.SelectedIndex = 1;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSpecialDate);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdSpecialDate, i, pconst_grdSpecialDate_Date);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else
                    {

                        if (Convert.ToDateTime((grdSpecialDate.Items[i][pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).SelectedDate) < objLogin_Information.ServerDate)
                        {
                            ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                            rdtabdetails.SelectedIndex = 1;
                            rdmulpagedetails.SelectedIndex = 1;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSpecialDate);
                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSpecialDate, i, pconst_grdSpecialDate_Date);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Set_Grid_Value_From_DataSet
        //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varEmployeeID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdFamilyDetail);
                    //BL_Common.Grid_Common_Function.Clear_Grid(grdSpecialDate);

                    grdFamilyDetail.DataSource = ((DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"]).Tables[pconstDataSet_Table_HR_FamilyDetail];
                    grdFamilyDetail.VirtualItemCount = ((DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"]).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Count;
                    grdFamilyDetail.DataBind();

                    grdSpecialDate.DataSource = ((DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"]).Tables[pconstDataSet_Table_HR_SpecialDateDetail];
                    grdSpecialDate.VirtualItemCount = ((DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"]).Tables[pconstDataSet_Table_HR_SpecialDateDetail].Rows.Count;
                    grdSpecialDate.DataBind();


                    if (((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Count > 0) || (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail], pconst_grdSpecialDate_Select) == true))
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                    }
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEmployee_FAMI_SPDate_search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, varEmployeeID);
                Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["HR_MEmployee_FamilyAndSpecialDates_DataSet_Original"] = (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Copy();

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


        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                imgbtnSearchCode.Enabled = true;

                Session["HR_MEmployee_FamilyAndSpecialDatese_DataAdapter"] = null;
                Session["HR_MEmployee_FamilyAndSpecialDatese_DataSet"] = null;

                BL_Common.Grid_Common_Function.Clear_Grid(grdFamilyDetail);
                BL_Common.Grid_Common_Function.Clear_Grid(grdSpecialDate);

                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Work_Experience_Detail)] = null;


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column_FamilyDetail"] = true;
                ViewState["Set_Edit_Delete_Column_SpecialDate"] = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion


        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
        }

        #endregion

        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;
            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Work_Experience_Detail)] = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtCode.Text.ToString(), true,Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "")
            {
                ViewState["EmployeeID"] = hdfEmployeeID.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFamilyDetail);
            }

            else
            {
                hdfEmployeeID.Value = "";
                txtCode.Text = "";
                txtDescription.Text = "";


                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Work_Experience_Detail)] = null;


                ViewState["EmployeeID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                //objWS_MaterialManagement = new MetaCube.WebRef_Admin.WS_MaterialManagement();
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                   // SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates);
                    Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;



                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmPages_MEmployee_FAMI_SPDate);
                    }
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmPages_MEmployee_FAMI_SPDate, 9051, 2, "A", "Metacube", "Common_i18N", 0);
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["EmployeeID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column_FamilyDetail"] = true;
                    ViewState["Set_Edit_Delete_Column_SpecialDate"] = true;

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtDescription.Text = Server.UrlDecode(Request.QueryString["Description"]); ;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                    }
                    else
                    {
                        ViewState["EmployeeID"] = 0;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true);
                    }


                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdFamilyDetail, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSpecialDate, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdFamilyDetail.Columns[pconst_grdFamilyDetail_ColIndex_Remark1].Visible = true;
                        grdFamilyDetail.Columns[pconst_grdFamilyDetail_ColIndex_Name1].Visible = true;

                        grdSpecialDate.Columns[pconst_grdSpecialDate_ColIndex_Remark1].Visible = true;
                        grdFamilyDetail.Columns[pconst_grdFamilyDetail_ColIndex_Language].Visible = false;
                        grdSpecialDate.Columns[pconst_grdSpecialDate_ColIndex_Language].Visible = false;
                    }
                    else
                    {
                        grdFamilyDetail.Columns[pconst_grdFamilyDetail_ColIndex_Remark1].Visible = false;
                        grdFamilyDetail.Columns[pconst_grdFamilyDetail_ColIndex_Name1].Visible = false;

                        grdSpecialDate.Columns[pconst_grdSpecialDate_ColIndex_Remark1].Visible = false;
                        grdFamilyDetail.Columns[pconst_grdFamilyDetail_ColIndex_Language].Visible = true;
                        grdSpecialDate.Columns[pconst_grdSpecialDate_ColIndex_Language].Visible = true;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdFamilyDetail.Columns[pconst_grdFamilyDetail_ColIndex_RelationUserDefineType].HeaderStyle.Font.Italic = true;
                    }

                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_HR = null;

                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdFamilyDetail_Name)
                {
                    ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdFamilyDetail, varItemIndex, pconst_grdFamilyDetail_Name);
                }
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (varColumnUniqueName == pconst_grdFamilyDetail_Name1)
                    {
                        ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdFamilyDetail, varItemIndex, pconst_grdFamilyDetail_Name1);
                    }
                }

                //if (varColumnUniqueName == pconst_grdFamilyDetail_RelationUserDefineTypeID)
                //{
                //    ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr,grdFamilyDetail, varItemIndex, pconst_grdFamilyDetail_RelationUserDefineTypeCode);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr,grdFamilyDetail, varItemIndex, pconst_grdFamilyDetail_RelationUserDefineType);
                //    }
                //}

                //if (varColumnUniqueName == pconst_grdFamilyDetail_GenderID)
                //{
                //    ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr,grdFamilyDetail, varItemIndex, pconst_grdFamilyDetail_GenderID);
                //}

                if (varColumnUniqueName == pconst_grdSpecialDate_Date)
                {
                    ajxmngr.Alert((Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSpecialDate, varItemIndex, pconst_grdSpecialDate_Date);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        //Grid New Code

        private void Update_Single_Row_In_FamilyDetail_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row( e, DataSet_Row, out varCompulsary_Column_UniqueName);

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
                                // DataSet_Row[pconst_grdAccountDefinationInformtaion_Description] = 1;
                                DataSet_Row[pconst_grdFamilyDetail_Delete] = false;
                                DataSet_Row[pconst_grdFamilyDetail_FamilyDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Add(DataSet_Row);

                                Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdFamilyDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdFamilyDetail_Edit] = true;
                                Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdFamilyDetail.Items.Count + " );", true);
                        }

                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[e.Item.ItemIndex][pconst_grdFamilyDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[e.Item.ItemIndex][pconst_grdFamilyDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[e.Item.ItemIndex][pconst_grdFamilyDetail_Delete].ToString()));
                    Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFamilyDetail);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        //  Start grdFamilyDetail

        protected void grdFamilyDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_FamilyDetail_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = null;
                Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column_FamilyDetail"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdFamilyDetail.EditItems.Count != 0 || (grdFamilyDetail.MasterTableView.IsItemInserted == true))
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
                SQL_MyDataSet_Detail_Information = (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet);
                Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }


        protected void grdFamilyDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdFamilyDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtRelationUserDefineTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdFamilyDetail_RelationUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdFamilyDetail.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtRelationUserDefineTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdFamilyDetail_RelationUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdFamilyDetail.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation);

                }
            }
        }

        protected void txtRelationUserDefineTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdFamilyDetail_RelationUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdFamilyDetail_GenderID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void grdFamilyDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //int pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;

            int varModuleDetailID = 0;
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdFamilyDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdFamilyDetail, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    //SearchResult = objWS_Admin.UserDefineCode_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", true, false, out  SQL_MyDataAdapter, out Sql_MyDataSet);

                    //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    //}
                    //else
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox).Text = "";
                    //}
                }


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox).ReadOnly = false;
                }
                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdFamilyDetail_Language].FindControl("imgbtnLanguage");

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdFamilyDetail, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdFamilyDetail_Name].Controls[0] as TextBox), (item[pconst_grdFamilyDetail_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdFamilyDetail, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdFamilyDetail_Name].Controls[0] as TextBox), imgbtnLanguage);
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdFamilyDetail, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdFamilyDetail_Name].Controls[0] as TextBox), imgbtnLanguage);
                }


                varModuleDetailID = Convert.ToInt32((item[pconst_grdFamilyDetail_FamilyDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdFamilyDetail_FamilyDetailID].Controls[0] as RadNumericTextBox).Text);

                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdFamilyDetail_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdFamilyDetail_ItemsCount"] = grdFamilyDetail.Items.Count;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdFamilyDetail_ItemsCount"].ToString() + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Family_Detail) + ")");
               //imgbtnLanguage.Attributes.Add("onkeydown", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdFamilyDetail_ItemsCount"].ToString() + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Family_Detail) + ")");
            }
            if (e.Item is GridCommandItem)
            {
                //Comment by gokul
                hdfFixedColumnText1.Value = pconst_grdFamilyDetail_Name + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["MEmployee_FamilyAndSpecialDates_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void grdFamilyDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFamilyDetail.DataSource = (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail];
            }
        }

        protected void grdFamilyDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_FamilyDetail"]) == true)
            {
                for (int i = 0; i < grdFamilyDetail.Items.Count; i++)
                {
                    //grdFamilyDetail.Items[i][pconst_grdFamilyDetail_SerialNo].Text = Convert.ToString((grdFamilyDetail.CurrentPageIndex * grdFamilyDetail.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdFamilyDetail, (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail], pconst_grdFamilyDetail_Edit, pconst_grdFamilyDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_FamilyDetail"] = false;
            }
        }


        #region Update_Into_SpecialDate_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_SpecialDate_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"];

                for (int i = 0; i < grdSpecialDate.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_Select] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_Select].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_SpecialDateID] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_SpecialDateID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_EmployeeID] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_EmployeeID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_SpecialDateUserDefineTypeID] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_SpecialDateUserDefineTypeID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_Description] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_Description].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_Description1] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_Description1].Controls[0] as TextBox).Text;
                    // SQL_MyDataSet_Detail_Information.Tables[1].Rows[(grdSpecialDate.CurrentPageIndex * grdSpecialDate.PageSize) + i][pconst_grdSpecialDate_Dt] =  Convert.ToDateTime((grdSpecialDate.Items[i][pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).SelectedDate==null ? Convert.ToDateTime(DBNull.Value) : Convert.ToDateTime((grdSpecialDate.Items[i][pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).SelectedDate));
                    if ((grdSpecialDate.Items[i][pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).SelectedDate == null)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_Date1] = DBNull.Value;
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_Date1] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).SelectedDate;

                    }
                    //Convert.IsDBNull((grdSpecialDate.Items[i][pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).SelectedDate)==true ? objLogin_Information.NullDate : (grdSpecialDate.Items[i][pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).SelectedDate;                    
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_Yearly] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_Yearly].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_Remark] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_Remark].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[1].Rows[i][pconst_grdSpecialDate_Remark1] = (grdSpecialDate.Items[i][pconst_grdSpecialDate_Remark1].Controls[0] as TextBox).Text;
                }
                Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = SQL_MyDataSet_Detail_Information;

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

        protected void grdSpecialDate_ItemDataBound(object sender, GridItemEventArgs e)
        {
            int varModuleDetailID = 0;

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSpecialDate, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSpecialDate, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdSpecialDate_Language].FindControl("imgbtnLanguage");

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSpecialDate, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSpecialDate_Date].Controls[0] as TextBox), (item[pconst_grdSpecialDate_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSpecialDate, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSpecialDate_Date].Controls[0] as TextBox), imgbtnLanguage);
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSpecialDate, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSpecialDate_Date].Controls[0] as TextBox), imgbtnLanguage);
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdSpecialDate_SpecialDateID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdSpecialDate_SpecialDateID].Controls[0] as RadNumericTextBox).Text);

                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdSpecialDate_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdSpecialDate_ItemsCount"] = grdSpecialDate.Items.Count;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdSpecialDate_ItemsCount"].ToString() + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SpecialDates_Detail) + ")");
                //imgbtnLanguage.Attributes.Add("onkeydown", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdSpecialDate_ItemsCount"].ToString() + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SpecialDates_Detail) + ")");
            }
        }

        protected void grdSpecialDate_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSpecialDate.DataSource = (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail];
            }
        }

        protected void grdSpecialDate_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_SpecialDate"]) == true)
            {
                for (int i = 0; i < grdSpecialDate.Items.Count; i++)
                {
                    grdSpecialDate.Items[i].Edit = true;
                    //BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(false, grdSpecialDate, (Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_SpecialDateDetail], pconst_grdSpecialDate_Edit, pconst_grdSpecialDate_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_SpecialDate"] = false;
                grdSpecialDate.Rebind();
            }
        }

        protected void grdSpecialDate_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSpecialDate_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdSpecialDate_Select].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSpecialDate_Select].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkSelect_CheckChanged);

            }

        }

        protected void chkSelect_CheckChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;

            if ((varGridEditableItem[pconst_grdSpecialDate_Select].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdSpecialDate_Yearly].Controls[0] as CheckBox).Checked = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker));
            }
            else
            {
                (varGridEditableItem[pconst_grdSpecialDate_Yearly].Controls[0] as CheckBox).Checked = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSpecialDate_Select].Controls[0] as CheckBox));
            }
        }

        //End grdSpecialDate


        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code

            if (Update_Into_SpecialDate_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //string varUOMGroupCode;
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_HR.HR_MEmployee_FAMI_SPDate_save((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates, Convert.ToInt32(ViewState["EmployeeID"]), objLogin_Information.LoginUserID, (DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"],
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Family_Detail)] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Family_Detail)] as DataSet))), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SpecialDates_Detail)] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SpecialDates_Detail)] as DataSet))));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            //change msg as save successful
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            //Grid New Code
                            //$$$ If update suceesful then search for detail information again.
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    catch
                    {
                        //change msg as save fail
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    finally
                    {
                        objWS_HR = null;

                    }
                }

            }

        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_HR = new WS_MetaCube.WS_HR();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"];

                    //*** Screen wise changes for parameter
                    varError_Number = objWS_HR.HR_MEmployee_FAMI_SPDate_Delete(Convert.ToInt32(ViewState["EmployeeID"]));

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"] = Sql_MyDataSet;
                        ViewState["EmployeeID"] = 0;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true);
                        ViewState["ScreenInEditMode"] = false;
                        Clear_Page_Control();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        Sql_MyDataSet.RejectChanges();
                        if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }

                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;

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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                DataSet Sql_MyDataSet = new DataSet();

                try
                {

                    Sql_MyDataSet = (DataSet)Session["HR_MEmployee_FamilyAndSpecialDates_DataSet"];

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && ((Sql_MyDataSet.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Count != 0) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_SpecialDateDetail].Rows.Count != 0)) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                        Set_Operation_Button();

                        // Sql_MyDataSet.Tables[pconstDataSet_Table_UsageAccountDefinition].Rows.Count.ToString() + 
                        lblMessage.Text = " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch
                {

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    Sql_MyDataSet = null;

                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void dsGender_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsGender, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_gender);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                if (varSearchComponent.Length > 1)
                {
                    switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                    {
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                            {
                                BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                            {
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates);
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
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfEmployeeID);
                                                    varControlArrayList.Add(txtCode);
                                                    varControlArrayList.Add(txtDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;
                                                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Work_Experience_Detail)] = null;

                                                    if (hdfEmployeeID.Value != "")
                                                    {
                                                        ViewState["EmployeeID"] = hdfEmployeeID.Value;
                                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFamilyDetail);
                                                    }

                                                    else
                                                    {
                                                        hdfEmployeeID.Value = "";
                                                        txtCode.Text = "";
                                                        txtDescription.Text = "";


                                                        Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;
                                                        Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_FamilyAndSpecialDates) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Work_Experience_Detail)] = null;

                                                        ViewState["EmployeeID"] = 0;
                                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);

                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                            {
                                                if (varSearchComponent_Grid[2] == grdFamilyDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdFamilyDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdFamilyDetail_RelationUserDefineTypeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_GenderID].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox));
                                                            }

                                                        }
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdFamilyDetail_Row"] = null;
                                                }
                                            }
                                            break;
                                    }
                                    Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                    hdfSoftwareSubComponentID.Value = "";
                                }
                            }
                            break;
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

                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdFamilyDetail_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtRelationUserDefineTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineTypeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtRelationUserDefineTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdFamilyDetail_RelationUserDefineType].Controls[0] as TextBox), e);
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
