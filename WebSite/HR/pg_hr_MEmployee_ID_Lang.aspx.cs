using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployee_ID_Lang : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MEmployee_ID_Lang = 0;
        const byte pconstDataSet_Table_HR_MEmployee_IdentificationDetail = 0;
        const byte pconstDataSet_Table_HR_MEmployee_LanguageKnownDetail = 1;
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Admin objWS_Admin;

        //grdIdentificationDetail
        const string pconst_grdIdentificationDetail_Edit = "Edit";
        const string pconst_grdIdentificationDetail_Delete = "Delete";
        const string pconst_grdIdentificationDetail_IdentificationDetailID = "IdentificationDetailID";
        const string pconst_grdIdentificationDetail_EmployeeID = "EmployeeID";
        const string pconst_grdIdentificationDetail_IdentificationUserDefineTypeID = "IdentificationUserDefineTypeID#";
        const string pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode = "IdentificationUserDefineTypeCode@";
        const string pconst_grdIdentificationDetail_IdentificationUserDefineType = "IdentificationUserDefineType$";
        const string pconst_grdIdentificationDetail_DocumentNumber = "DocumentNumber#";
        const string pconst_grdIdentificationDetail_DocumentNumber1 = "DocumentNumber1";
        const string pconst_grdIdentificationDetail_PlaceOfIssue = "PlaceOfIssue";
        const string pconst_grdIdentificationDetail_PlaceOfIssue1 = "PlaceOfIssue1";
        const string pconst_grdIdentificationDetail_IssuingAuthority = "IssuingAuthority";
        const string pconst_grdIdentificationDetail_IssuingAuthority1 = "IssuingAuthority1";
        const string pconst_grdIdentificationDetail_IsHijari = "IsHijari";
        const string pconst_grdIdentificationDetail_DateOfIssue = "DateOfIssue";
        const string pconst_grdIdentificationDetail_ValidFrom = "ValidFrom";
        const string pconst_grdIdentificationDetail_ValidTill = "ValidTill";
        const string pconst_grdIdentificationDetail_Remark = "Remark";
        const string pconst_grdIdentificationDetail_Remark1 = "Remark1";
        const string pconst_grdIdentificationDetail_Language = "Language";
        const string pconst_grdIdentificationDetail_CreatedBy = "CreatedBy";
        const string pconst_grdIdentificationDetail_CreationDate = "CreationDate";
        const string pconst_grdIdentificationDetail_ModifyBy = "ModifyBy";
        const string pconst_grdIdentificationDetail_ModificationDate = "ModificationDate";
        const string pconst_grdIdentificationDetail_IdentificationUserDefineTypeID_Old = "IdentificationUserDefineTypeID_Old";

        const int pconst_grdIdentificationDetail_ColIndex_Edit = 0;
        const int pconst_grdIdentificationDetail_ColIndex_Delete = 1;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationDetailID = 2;
        const int pconst_grdIdentificationDetail_ColIndex_EmployeeID = 3;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeID = 4;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeCode = 5;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineType = 6;
        const int pconst_grdIdentificationDetail_ColIndex_DocumentNumber = 7;
        const int pconst_grdIdentificationDetail_ColIndex_DocumentNumber1 = 8;
        const int pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue = 9;
        const int pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue1 = 10;
        const int pconst_grdIdentificationDetail_ColIndex_IssuingAuthority = 11;
        const int pconst_grdIdentificationDetail_ColIndex_IssuingAuthority1 = 12;
        const int pconst_grdIdentificationDetail_ColIndex_Consider = 13;
        const int pconst_grdIdentificationDetail_ColIndex_DateOfIssue = 14;
        const int pconst_grdIdentificationDetail_ColIndex_ValidFrom = 15;
        const int pconst_grdIdentificationDetail_ColIndex_ValidTill = 16;
        const int pconst_grdIdentificationDetail_ColIndex_Remark = 17;
        const int pconst_grdIdentificationDetail_ColIndex_Remark1 = 18;
        const int pconst_grdIdentificationDetail_ColIndex_Language = 19;
        const int pconst_grdIdentificationDetail_ColIndex_Createdby = 20;
        const int pconst_grdIdentificationDetail_ColIndex_CreationDate = 21;
        const int pconst_grdIdentificationDetail_ColIndex_ModifyBy = 22;
        const int pconst_grdIdentificationDetail_ColIndex_ModificationDate = 23;

        //grdLanguage
        const string pconst_grdLanguagesKnown_Select = "Select";
        const string pconst_grdLanguagesKnown_EmployeeID = "EmployeeID";
        const string pconst_grdLanguagesKnown_LanguageID = "LanguageID";
        const string pconst_grdLanguagesKnown_Language = "Language";
        const string pconst_grdLanguagesKnown_CreatedBy = "CreatedBy";
        const string pconst_grdLanguagesKnown_CreationDate = "CreationDate";

        const int pconst_grdLanguagesKnown_ColIndex_Select = 0;
        const int pconst_grdLanguagesKnown_ColIndex_EmployeeID = 1;
        const int pconst_grdLanguagesKnown_ColIndex_LanguageID = 2;
        const int pconst_grdLanguagesKnown_ColIndex_Language = 3;
        const int pconst_grdLanguagesKnown_ColIndex_CreatedBy = 4;
        const int pconst_grdLanguagesKnown_ColIndex_CreationDate = 5;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvEmployeeCode.ErrorMessage = (Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet);
            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                int varReturnValue = 0;

                for (int i = 0; i < grdIdentification.Items.Count; i++)
                {
                    varReturnValue = objWS_HR.Check_Employee_identificationdetail_DocumentNumber(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID"]),
                        Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i]["DocumentNumber"]),
                        Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i]["DocumentNumber1"]), Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));

                    if (varReturnValue == 1)
                    {
                        ajxmngr.Alert((Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }

                if ((grdIdentification.EditItems.Count != 0) || (grdIdentification.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail], pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode, pconst_grdIdentificationDetail_Delete, false) == false)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_LanguageKnownDetail], pconst_grdLanguagesKnown_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }



                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdIdentification, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdIdentificationDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeID, pconst_grdIdentificationDetail_ColIndex_DocumentNumber, pconst_grdIdentificationDetail_ColIndex_DocumentNumber1) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdIdentification, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdIdentificationDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeID, pconst_grdIdentificationDetail_ColIndex_DocumentNumber) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_Delete]) == false)
                    {
                        if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidFrom]) == false && Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidTill]) == false)
                        {
                            DateTime varValidFromDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidFrom]);
                            DateTime varValidTillDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidTill]);
                            if (varValidTillDate < varValidFromDate)
                            {
                                ajxmngr.Alert((Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                                rdtabdetails.SelectedIndex = 0;
                                rdmulpagedetails.SelectedIndex = 0;
                                BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, i, pconst_grdIdentificationDetail_ValidFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidFrom]) == false && Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_DateOfIssue]) == false)
                        {
                            DateTime varValidFromDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidFrom]);
                            DateTime varDateofIssue = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_DateOfIssue]);
                            if (varValidFromDate < varDateofIssue)
                            {
                                ajxmngr.Alert((Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                rdtabdetails.SelectedIndex = 0;
                                rdmulpagedetails.SelectedIndex = 0;
                                BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, i, pconst_grdIdentificationDetail_DateOfIssue);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidTill]) == false && Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_DateOfIssue]) == false)
                        {
                            DateTime varValidTillDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_ValidTill]);
                            DateTime varDateofIssue = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ColIndex_DateOfIssue]);
                            if (varValidTillDate < varDateofIssue)
                            {
                                ajxmngr.Alert((Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                rdtabdetails.SelectedIndex = 0;
                                rdmulpagedetails.SelectedIndex = 0;
                                BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, i, pconst_grdIdentificationDetail_DateOfIssue);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_Delete]) == false)
                        {
                            varReturnValue = (objWS_HR.HR_MEmployee_ID_SavingValidations_Detail(Convert.ToBoolean(ViewState["ScreenInEditMode"]),
                                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID"]),
                                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID_Old"])));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                                    {
                                        ajxmngr.Alert((Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, i, pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, i, pconst_grdIdentificationDetail_IdentificationUserDefineType);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                    }
                }


                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEmployee_ID_Lang_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, varEmployeeID);
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["HR_MEmployee_ID_Lang_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varEmployeeID)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdIdentification);
                    //BL_Common.Grid_Common_Function.Clear_Grid(grdLanguagesKnown);

                    grdIdentification.DataSource = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail];
                    grdIdentification.VirtualItemCount = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows.Count;
                    grdIdentification.DataBind();

                    grdLanguagesKnown.DataSource = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_LanguageKnownDetail];
                    grdLanguagesKnown.VirtualItemCount = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_LanguageKnownDetail].Rows.Count;
                    grdLanguagesKnown.DataBind();

                    if (grdIdentification.VirtualItemCount != 0 || BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_LanguageKnownDetail], pconst_grdLanguagesKnown_Select) == true)
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        lblMessage.Text = "";
                    }
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployeeCode.ID, "", 0, "");
        }

        #endregion

        protected void imgbtnEmployeeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }


        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.ToString(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "")
            {
                ViewState["EmployeeID"] = hdfEmployeeID.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
            }

            else
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";

                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;

                ViewState["EmployeeID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        #region Page_Load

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                    
                   // SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang);
                    Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;




                    {
                     //   BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMEmployeeIDLang);
                    }
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMEmployeeIDLang, 9050, 2, "A", "Metacube", "Common_i18N", 0);
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;


                    ViewState["SetReadOnlyColumn_Identification"] = true;
                    ViewState["SetReadOnlyColumn_Language"] = true;


                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtEmployeeCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtEmployee.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                    }
                    else
                    {
                        ViewState["EmployeeID"] = 0;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                    }

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdIdentification, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdLanguagesKnown, null);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_Remark1].Visible = true;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_DocumentNumber1].Visible = true;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue1].Visible = true;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_IssuingAuthority1].Visible = true;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_Language].Visible = false;
                    }
                    else
                    {
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_Remark1].Visible = false;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_DocumentNumber1].Visible = false;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue1].Visible = false;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_IssuingAuthority1].Visible = false;
                        grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_Language].Visible = true;
                    }


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            ViewState["SetReadOnlyColumn_Identification"] = true;
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_ID_Lang_Detail_DataSet"];

                for (int i = 0; i < grdLanguagesKnown.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_LanguageKnownDetail].Rows[i][pconst_grdLanguagesKnown_Select] = (grdLanguagesKnown.Items[i][pconst_grdLanguagesKnown_Select].Controls[0] as CheckBox).Checked;
                }
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] != null))
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();


                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_HR.HR_MEmployee_ID_Lang_Save(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang,
                            Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                            objLogin_Information.LoginUserID, (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet))));

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful

                            //$$$ If update suceesful then search for detail information again.
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value));
                            //Grid New Code
                            ViewState["ScreenInEditMode"] = true;
                            Set_Operation_Button();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());

                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());

                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                            //Clear_Page_Control();
                            ViewState["ScreenInEditMode"] = false;
                            Set_Operation_Button();
                        }
                    }
                    //$$$ If update into database is not sucessful
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
            }
        }

        #endregion

        #region btnDelete_Click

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
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet);


                    //$$$ If delete from dataset is successful
                    //*** Screen wise changes for parameter
                    varError_Number = objWS_HR.HR_MEmployee_ID_Lang_Delete(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = Sql_MyDataSet;
                        txtEmployeeCode.Text = "";
                        txtEmployee.Text = "";
                        hdfEmployeeID.Value = "";

                        Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
                        //$$$ If only one record was present and that was deleted suceessfully.
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        Sql_MyDataSet.RejectChanges();
                        if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                        {
                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        }
                        else
                        {
                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    }
                }
                //$$$ If delete from dataset is not successful
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        #endregion

        #region btnRefresh_Click

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            ViewState["SetReadOnlyColumn_Identification"] = true;
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion

        protected void grdIdentification_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Identification"] == true)
            {
                for (int i = 0; i < grdIdentification.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdIdentification, (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail], pconst_grdIdentificationDetail_Edit, pconst_grdIdentificationDetail_Delete, i);
                    // hijary related

                    RadDatePicker varDateOfIssue = (grdIdentification.Items[i][pconst_grdIdentificationDetail_DateOfIssue].FindControl("dtpDateOfIssue") as RadDatePicker);
                    RadDatePicker varValidFrom = (grdIdentification.Items[i][pconst_grdIdentificationDetail_ValidFrom].FindControl("dtpValidFrom") as RadDatePicker);
                    RadDatePicker varValidTill = (grdIdentification.Items[i][pconst_grdIdentificationDetail_ValidTill].FindControl("dtpValidTill") as RadDatePicker);
                    CheckBox chkIsHijary = (grdIdentification.Items[i][pconst_grdIdentificationDetail_IsHijari].Controls[0] as CheckBox);

                    string DateOfIssue = Convert.ToString((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_DateOfIssue].ToString() == "" ? "" : (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_DateOfIssue].ToString());
                    string ValidFrom = Convert.ToString((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ValidFrom].ToString() == "" ? "" : (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ValidFrom].ToString());
                    string ValidTill = Convert.ToString((Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ValidTill].ToString() == "" ? "" : (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[i][pconst_grdIdentificationDetail_ValidTill].ToString());
                    //varDateOfIssue.AutoPostBack = true;
                    //varValidFrom.AutoPostBack = true;
                    //varValidTill.AutoPostBack = true;
                    if (DateOfIssue == "")
                    {
                        varDateOfIssue.SelectedDate = null;
                    }
                    else
                    {
                        varDateOfIssue.SelectedDate = Convert.ToDateTime(DateOfIssue);
                    }
                    if (ValidFrom == "")
                    {
                        varValidFrom.SelectedDate = null;
                    }
                    else
                    {
                        varValidFrom.SelectedDate = Convert.ToDateTime(ValidFrom);
                    }
                    if (ValidTill == "")
                    {
                        varValidTill.SelectedDate = null;
                    }
                    else
                    {
                        varValidTill.SelectedDate = Convert.ToDateTime(ValidTill);
                    }

                    if (chkIsHijary.Checked == true)
                    {
                        varDateOfIssue.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                        varValidFrom.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                        varValidTill.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                        varDateOfIssue.DateInput.DateFormat = "dd/MM/yyyy";
                        varValidFrom.DateInput.DateFormat = "dd/MM/yyyy";
                        varValidTill.DateInput.DateFormat = "dd/MM/yyyy";
                    }
                    else
                    {
                        varDateOfIssue.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                        varValidFrom.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                        varValidTill.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);

                    }
                    //


                }


                ViewState["SetReadOnlyColumn_Identification"] = false;
            }
        }

        protected void grdIdentification_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdIdentification.DataSource = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail];
            }
        }
        protected void grdIdentification_ItemDataBound(object sender, GridItemEventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //int pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;

            int varModuleDetailID = 0;
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdIdentification, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdIdentification, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdIdentificationDetail_Language].FindControl("imgbtnLanguage");

                if (((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    //SearchResult = objWS_Admin.UserDefineCode_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", true, false, out  SQL_MyDataAdapter, out Sql_MyDataSet);

                    //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    //}
                    //else
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).Text = "";
                    //}
                }


                if ((objLogin_Information.MultiLanguageSupported == true))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdIdentification, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox), imgbtnLanguage);
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdIdentification, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox), (item[pconst_grdIdentificationDetail_Remark].Controls[0] as TextBox));
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdIdentificationDetail_IdentificationDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdIdentificationDetail_IdentificationDetailID].Controls[0] as RadNumericTextBox).Text);

                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdIdentificationDetail_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdIdentificationDetail_ItemsCount"] = grdIdentification.Items.Count;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdIdentificationDetail_ItemsCount"].ToString() + ", false, 0)");
                //imgbtnLanguage.Attributes.Add("onkeydown", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdIdentificationDetail_ItemsCount"].ToString() + ", false, 0)");

                CheckBox varIsHijari = (item[pconst_grdIdentificationDetail_IsHijari].Controls[0] as CheckBox);
                RadDatePicker varDateOfIssue = (item[pconst_grdIdentificationDetail_DateOfIssue].FindControl("dtpDateOfIssue") as RadDatePicker);
                RadDatePicker varValidFrom = (item[pconst_grdIdentificationDetail_ValidFrom].FindControl("dtpValidFrom") as RadDatePicker);
                RadDatePicker varValidTill = (item[pconst_grdIdentificationDetail_ValidTill].FindControl("dtpValidTill") as RadDatePicker);
                //varDateOfIssue.AutoPostBack = true;
                //varValidFrom.AutoPostBack = true;
                //varValidTill.AutoPostBack = true;
                varDateOfIssue.Width = System.Web.UI.WebControls.Unit.Pixel(110);
                varValidFrom.Width = System.Web.UI.WebControls.Unit.Pixel(110);
                varValidTill.Width = System.Web.UI.WebControls.Unit.Pixel(110);
                //if (varIsHijari.Checked == true)
                //{
                //    varDateOfIssue.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                //    varValidFrom.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                //    varValidTill.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                //    varDateOfIssue.Calendar.CultureInfo = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                //    varValidFrom.Calendar.CultureInfo = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                //    varValidTill.Calendar.CultureInfo = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                //}
                //else
                //{
                //    varDateOfIssue.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                //    varValidFrom.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                //    varValidTill.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                //    varDateOfIssue.Calendar.CultureInfo = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                //    varValidFrom.Calendar.CultureInfo = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                //    varValidTill.Calendar.CultureInfo = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);

                //}

            }
            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdIdentificationDetail_IdentificationUserDefineType + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //Comment by gokul
                hdfFixedColumnText1.Value = pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode + "," + pconst_grdIdentificationDetail_IdentificationUserDefineType + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
               // BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }

        }

        protected void grdIdentification_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdIdentification_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtIdentificationUserDefineTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineType].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdIdentification.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtIdentificationUserDefineTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdIdentification.Columns[pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineType].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdIdentificationDetail_IdentificationUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdIdentification.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification);
                }
                ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IsHijari].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_IsHijari].Controls[0] as CheckBox).CheckedChanged += new EventHandler(IsHijari_CheckedChanged);
                RadDatePicker varDateOfIssue = ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_DateOfIssue].FindControl("dtpDateOfIssue") as RadDatePicker);
                RadDatePicker varValidFrom = ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_ValidFrom].FindControl("dtpValidFrom") as RadDatePicker);
                RadDatePicker varValidTill = ((e.Item as GridEditableItem)[pconst_grdIdentificationDetail_ValidTill].FindControl("dtpValidTill") as RadDatePicker);
                varValidFrom.AutoPostBack = true;
                varValidTill.AutoPostBack = true;
                varDateOfIssue.AutoPostBack = true;
                varDateOfIssue.SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(varValidTill_SelectedDateChanged);
                varValidFrom.SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(varValidTill_SelectedDateChanged);
                varValidTill.SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(varValidTill_SelectedDateChanged);

            }
        }
        protected void varValidTill_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadDatePicker).NamingContainer as GridEditableItem;
            
            RadDatePicker varDateOfIssue = (varGridEditableItem[pconst_grdIdentificationDetail_DateOfIssue].FindControl("dtpDateOfIssue") as RadDatePicker);
            RadDatePicker varValidFrom = (varGridEditableItem[pconst_grdIdentificationDetail_ValidFrom].FindControl("dtpValidFrom") as RadDatePicker);
            RadDatePicker varValidTill = (varGridEditableItem[pconst_grdIdentificationDetail_ValidTill].FindControl("dtpValidTill") as RadDatePicker);
            ajxmngr.FindControl(varDateOfIssue.Calendar.ID);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdIdentificationDetail_Remark].Controls[0] as TextBox);
        }
        protected void IsHijari_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;

            RadDatePicker varDateOfIssue = (varGridEditableItem[pconst_grdIdentificationDetail_DateOfIssue].FindControl("dtpDateOfIssue") as RadDatePicker);
            RadDatePicker varValidFrom = (varGridEditableItem[pconst_grdIdentificationDetail_ValidFrom].FindControl("dtpValidFrom") as RadDatePicker);
            RadDatePicker varValidTill = (varGridEditableItem[pconst_grdIdentificationDetail_ValidTill].FindControl("dtpValidTill") as RadDatePicker);

            //varValidFrom.AutoPostBack = true;
            //varValidTill.AutoPostBack = true;
            //varDateOfIssue.AutoPostBack = true;


            if ((sender as CheckBox).Checked == true)
            {
                varValidFrom.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                varValidTill.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                varDateOfIssue.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_Arabic);
                varDateOfIssue.DateInput.DateFormat = "dd/MM/yyyy";
                varValidFrom.DateInput.DateFormat = "dd/MM/yyyy";
                varValidTill.DateInput.DateFormat = "dd/MM/yyyy";
            }
            else
            {
                varDateOfIssue.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                varValidFrom.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                varValidTill.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);
                varDateOfIssue.Culture = new System.Globalization.CultureInfo(BL_Common.Common.Const_CultureInfo_English);

            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
        }
        protected void grdIdentification_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = null;
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = (Session["HR_MEmployee_ID_Lang_Detail_DataSet_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_Identification"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdIdentification.EditItems.Count != 0) || (grdIdentification.MasterTableView.IsItemInserted == true))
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
                SQL_MyDataSet_Detail_Information = (Session["HR_MEmployee_ID_Lang_Detail_DataSet"] as DataSet);
                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_ID_Lang_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdIdentification.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdIdentification.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row( e, DataSet_Row, out varCompulsary_Column_UniqueName);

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
                                if (e.Item.OwnerGridID == grdIdentification.ID)
                                {
                                    DataSet_Row[pconst_grdIdentificationDetail_Delete] = false;
                                    DataSet_Row[pconst_grdIdentificationDetail_IdentificationDetailID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows.Add(DataSet_Row);
                                }
                                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdIdentification.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdIdentification.ID)
                                {
                                    DataSet_Row[pconst_grdIdentificationDetail_Edit] = true;
                                }
                                Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdIdentification.Items.Count + " );", true);
                        }

                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {

                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_ID_Lang_Detail_DataSet"];
                    if (e.Item.OwnerGridID == grdIdentification.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MEmployee_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete].ToString()));
                    }
                    Session["HR_MEmployee_ID_Lang_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdLanguagesKnown_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdLanguagesKnown.Items.Count; i++)
            {
                grdLanguagesKnown.Items[i].Edit = true;
            }
            grdLanguagesKnown.Rebind();
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdIdentificationDetail_IdentificationUserDefineTypeID)
                {
                    ajxmngr.Alert((Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, varItemIndex, pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, varItemIndex, pconst_grdIdentificationDetail_IdentificationUserDefineType);
                    }
                }

                if (varColumnUniqueName == pconst_grdIdentificationDetail_DocumentNumber)
                {
                    ajxmngr.Alert((Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, varItemIndex, pconst_grdIdentificationDetail_DocumentNumber);
                }
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (varColumnUniqueName == pconst_grdIdentificationDetail_DocumentNumber1)
                    {
                        ajxmngr.Alert((Session["HR_MEmployee_ID_Language_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdIdentification, varItemIndex, pconst_grdIdentificationDetail_DocumentNumber1);
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void txtIdentificationUserDefineTypeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdIdentificationDetail_DocumentNumber].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdIdentification, (varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            ArrayList varControlArrayList = new ArrayList();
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
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang);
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
                                                if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfEmployeeID);
                                                    varControlArrayList.Add(txtEmployeeCode);
                                                    varControlArrayList.Add(txtEmployee);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                                                    if (hdfEmployeeID.Value != "")
                                                    {
                                                        ViewState["EmployeeID"] = hdfEmployeeID.Value;
                                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdIdentification);
                                                    }

                                                    else
                                                    {
                                                        hdfEmployeeID.Value = "";
                                                        txtEmployeeCode.Text = "";
                                                        txtEmployee.Text = "";

                                                        Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;

                                                        ViewState["EmployeeID"] = 0;
                                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]));
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                    }

                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                            {
                                                if (varSearchComponent_Grid[2] == grdIdentification.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdIdentification_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_DocumentNumber].Controls[0] as TextBox));
                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdIdentification, ((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox));
                                                            }
                                                        }

                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdIdentification_Row"] = null;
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
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdIdentification_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtIdentificationUserDefineTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineTypeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtIdentificationUserDefineTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdIdentificationDetail_IdentificationUserDefineType].Controls[0] as TextBox), e);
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
