using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MTCDSlabeDetails : System.Web.UI.Page
    {

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSlabBasis, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_tcdslabbasis, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, objLogin_Information.LoginLanguageID, true);
        }

        #region Varibles_Declaration

        const byte pconstDataSet_Table_Fi_Acc_MTCDSlab = 0;
        const byte pconstDataSet_Table_Fi_Acc_MTCDSlabDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        //Grid New MinimumQuantity
        //*** Changes required grid column uniquename constants
        const string pconst_grdTCDSlabDetail_Edit = "Edit";
        const string pconst_grdTCDSlabDetail_Delete = "Delete";
        const string pconst_grdTCDSlabDetail_MinimumQuantity = "MinimumQuantity";
        const string pconst_grdTCDSlabDetail_MaximumQuantity = "MaximumQuantity";
        const string pconst_grdTCDSlabDetail_MinimumValue = "MinimumValue";
        const string pconst_grdTCDSlabDetail_MaximumValue = "MaximumValue";
        const string pconst_grdTCDSlabDetail_TCDValue = "TCDValue#";
        const string pconst_grdTCDSlabDetail_TCDSlabDetailID = "TCDSlabDetailID";
        const string pconst_grdTCDSlabDetail_TCDSlabID = "TCDSlabID";

        //*** Changes required grid column index constants
        const int pconst_grdTCDSlabDetail_ColIndex_Edit = 0;
        const int pconst_grdTCDSlabDetail_ColIndex_Delete = 1;
        const int pconst_grdTCDSlabDetail_ColIndex_MinimumQuantity = 2;
        const int pconst_grdTCDSlabDetail_ColIndex_MaximumQuantity = 3;
        const int pconst_grdTCDSlabDetail_ColIndex_MinimumValue = 4;
        const int pconst_grdTCDSlabDetail_ColIndex_MaximumValue = 5;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDValue = 6;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDSlabDetailID = 7;
        const int pconst_grdTCDSlabDetail_ColIndex_TCDSlabID = 8;
        //Grid New MinimumQuantity

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvSlabBasis.ErrorMessage = (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvEffectiveFrom.ErrorMessage = (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Effective_From()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (dtpEffectiveFrom.SelectedDate <= objLogin_Information.ServerDate)
            {
                ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                dtpEffectiveFrom.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            //DataSet SQL_MyDataSet_Detail_Information;
            try
            {
                int pconst_error_row; int pcont_error_field; string pconst_unique_name;
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["SlabScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    cmbStatus.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (hdfEffectiveFrom.Value != "")
                //{
                //    if (Convert.ToDateTime(dtpEffectiveFrom.SelectedDate) < Convert.ToDateTime(hdfEffectiveFrom.Value))
                //    {
                //        ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //        dtpEffectiveFrom.Focus();
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                if (dtpEffectiveto.SelectedDate != null)
                {
                    if (Convert.ToDateTime(dtpEffectiveFrom.SelectedDate) > Convert.ToDateTime(dtpEffectiveto.SelectedDate))
                    {
                        ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        dtpEffectiveto.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //if ((hdfEffectiveTo.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfEffectiveTo.Value)) != objLogin_Information.NullDate)
                    //{
                    //    if (Convert.ToDateTime(dtpEffectiveto.SelectedDate) > (hdfEffectiveTo.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfEffectiveTo.Value)))
                    //    {
                    //        ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    //        dtpEffectiveto.Focus();
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}
                }
                if ((bool)ViewState["SlabScreenInEditMode"] == false)
                {
                    if (Check_Effective_From() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (dtpEffectiveFrom.SelectedDate != Convert.ToDateTime((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["EffectiveFrom"].ToString()))
                    {
                        if (Check_Effective_From() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }



                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdTCDSlabDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0], pconst_grdTCDSlabDetail_TCDValue, pconst_grdTCDSlabDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdTCDSlabDetail.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdTCDSlabDetail, (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdTCDSlabDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages]) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdTCDSlabDetail.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // to Check that slab basis is same throughout the grid

                //SQL_MyDataSet_Detail_Information = (DataSet)(Session["Fi_Acc_TCDSlab_Detail"]);
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if (cmbSlabBasis.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalQuantity).ToString())
                //    {
                //        if ( 
                //                (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_ColIndex_MinimumValue]) != 0 ||
                //                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_ColIndex_MaximumValue]) != 0)
                //                // ||
                //                //( Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_ColIndex_MinimumValue]) != "" || 
                //                //  Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_ColIndex_MinimumValue]) != ""
                //                //)
                //            )
                //        {
                //            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_ColIndex_Delete]) == false)
                //            {
                //                ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                //                cmbSlabBasis.Focus();
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }


                //    }

                //    if (cmbSlabBasis.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue).ToString())
                //    {
                //        if (
                //                (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_MinimumQuantity]) != 0 ||
                //                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_MaximumQuantity]) != 0
                //                // ||
                //                //Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_MinimumQuantity]) != "" ||
                //                //  Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_MaximumQuantity]) != ""
                //                )
                //            )
                //        {
                //            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdTCDSlabDetail_ColIndex_Delete]) == false)
                //            {
                //                ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                //                cmbSlabBasis.Focus();                                   
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //    }

                //}

                if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalQuantity)
                {
                    if (BL_Common.Grid_Common_Function.CheckForGridValue((DataSet)Session["Fi_Acc_TCDSlab_Detail"], ((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages]), pconst_grdTCDSlabDetail_ColIndex_MinimumQuantity, pconst_grdTCDSlabDetail_ColIndex_MaximumQuantity, false, false, out pconst_error_row, out pcont_error_field) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        //ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        pconst_unique_name = grdTCDSlabDetail.Columns[pcont_error_field].UniqueName; //MasterTableView.;
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDSlabDetail, pconst_error_row, pconst_unique_name, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue)
                {
                    if (BL_Common.Grid_Common_Function.CheckForGridValue((DataSet)Session["Fi_Acc_TCDSlab_Detail"], ((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages]), pconst_grdTCDSlabDetail_ColIndex_MinimumValue, pconst_grdTCDSlabDetail_ColIndex_MaximumValue, false, false, out pconst_error_row, out pcont_error_field) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        //ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        pconst_unique_name = grdTCDSlabDetail.Columns[pcont_error_field].UniqueName; //MasterTableView.;
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdTCDSlabDetail, pconst_error_row, pconst_unique_name, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["SlabScreenInEditMode"], false, pnlOperationButton, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_TCDDetail_From_DataSet

        private void Set_Control_TCDdetail_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDReadonly_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                txtTCDCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtTCDDescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
                txtType.Text = Sql_MyDataSet.Tables[0].Rows[0]["TCDType"].ToString();
                txtBasis.Text = Sql_MyDataSet.Tables[0].Rows[0]["TCDBasis"].ToString();
                txtAppliedOn.Text = Sql_MyDataSet.Tables[0].Rows[0]["TCDAppliedOn"].ToString();
                hdfUOMID.Value = Sql_MyDataSet.Tables[0].Rows[0]["UOMID"].ToString();
                txtUOMCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["UOMCode"].ToString();
                txtUOMdescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["UOM"].ToString();


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                ViewState["TCDID"] = null;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {
            //DataSet Sql_MyDataSet = new DataSet();
            try
            {
                //Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDSlab_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                //Grid New MinimumQuantity
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ViewState["TCDSlabID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["TCDSlabID"];
                cmbVersionNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["VersionNo"].ToString();
                cmbSlabBasis.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["TCDSlabBasisID"].ToString();
                ViewState["SlabQuantityValue"] = cmbSlabBasis.SelectedValue;
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                hdfUOMID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["UOMID"].ToString();
                txtUOMCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["UOMCode"].ToString();
                txtUOMdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["UOM"].ToString();
                dtpEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["EffectiveTo"]) == System.DBNull.Value)
                {
                    dtpEffectiveto.SelectedDate = null;
                }
                else
                {
                    dtpEffectiveto.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["EffectiveTo"]);
                }

                //Grid New MinimumQuantity
                ViewState["SetReadOnlyColumn"] = true;
                BL_Common.Grid_Common_Function.Clear_Grid(grdTCDSlabDetail);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDSlabID"]), false);

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionNo.SelectedValue);
                }
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                ViewState["TCDID"] = null;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New MinimumQuantity

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varTCDSlabID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["Fi_Acc_TCDSlab_Detail_Original"] = (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New MinimumQuantity
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MTCDSlabDetail_Search_Detail_Information(varTCDSlabID);


                    Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["Fi_Acc_TCDSlab_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet//Grid New MinimumQuantity

        private void Set_Grid_Value_From_DataSet(int varTCDSlabID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varTCDSlabID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdTCDSlabDetail.DataSource = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
                    grdTCDSlabDetail.VirtualItemCount = (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdTCDSlabDetail.CurrentPageIndex = 0;
                    grdTCDSlabDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varVersionno)
        {
            cmbVersionNo.Items.Clear();
            for (int i = Convert.ToByte(varVersionno); i >= 0; i--)
            {
                if (varVersionno == 0)
                {
                    cmbVersionNo.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbVersionNo.Items.Add(new RadComboBoxItem("" + "0", "0"));
                }
                else
                {
                    cmbVersionNo.Items.Add(new RadComboBoxItem("" + i, "" + i));
                }
            }
            cmbVersionNo.SelectedValue = varVersionno.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbVersionNo.SelectedValue;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet(bool varFromAmendment, bool varFromAuthorized)
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDSlab_Dataset"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                DataRow dr = null;

                //*** Screen wise changes
                if ((bool)ViewState["SlabScreenInEditMode"] == true)
                {
                    dr = Sql_MyDataSet.Tables[0].Rows[pvarDataSet_RowCounter];
                    dr["VersionNo"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                    dr["TCDSlabBasisID"] = cmbSlabBasis.SelectedValue;
                    dr["StatusID"] = cmbStatus.SelectedValue;
                    dr["UOMID"] = hdfUOMID.Value;
                    dr["UOMCode"] = txtUOMCode.Text;
                    dr["UOM"] = txtUOMdescription.Text;
                    dr["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;
                    if (dtpEffectiveto.SelectedDate == null)
                    {
                        dr["EffectiveTo"] = System.DBNull.Value;
                    }
                    else
                    {
                        dr["EffectiveTo"] = dtpEffectiveto.SelectedDate;
                    }
                }
                else
                {
                    dr = Sql_MyDataSet.Tables[0].NewRow();
                    dr["VersionNo"] = Convert.ToByte(cmbVersionNo.SelectedValue == "" ? "0" : cmbVersionNo.SelectedValue);
                    dr["TCDSlabBasisID"] = cmbSlabBasis.SelectedValue;
                    dr["StatusID"] = cmbStatus.SelectedValue;
                    dr["UOMID"] = hdfUOMID.Value;
                    dr["UOMCode"] = txtUOMCode.Text;
                    dr["UOM"] = txtUOMdescription.Text;
                    dr["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;
                    if (dtpEffectiveto.SelectedDate == null)
                    {
                        dr["EffectiveTo"] = System.DBNull.Value;
                    }
                    else
                    {
                        dr["EffectiveTo"] = dtpEffectiveto.SelectedDate;
                    }

                    Sql_MyDataSet.Tables[0].Rows.Add(dr);
                    dr["FromAmend"] = varFromAmendment;
                    dr["FromAuthorization"] = varFromAuthorized;

                }


                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Fi_Acc_MTCDSlab_Dataset"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());



                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {

            try
            {
                //*** Screen wise changes               

                //Grid New MinimumQuantity
                // ViewState["TCDID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;
                cmbVersionNo.SelectedValue = "0";
                hdfUOMID.Value = "";
                txtUOMdescription.Text = "";
                cmbSlabBasis.SelectedValue = "0";
                dtpEffectiveFrom.SelectedDate = null;
                dtpEffectiveto.SelectedDate = null;
                BL_Common.Grid_Common_Function.Clear_Grid(grdTCDSlabDetail);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDSlabID"]), true);
                //Grid New MinimumQuantity

                //*** Screen wise changes              
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["SlabScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Detail_Info_Changed"] = false;


                Session["Fi_Acc_MTCDSlab_Dataset_DataAdapter"] = null;
                Session["Fi_Acc_MTCDSlab_Dataset"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If MinimumQuantity generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #endregion

        #region Update Record

        private int Update_Record(bool varFromAuthorized)
        {
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDSlab_Dataset"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            //*** Screen wise changes for parameters

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varError_Number = objWS_Account.FI_ACC_MTCDSlabDetail_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["TCDSlabID"], Convert.ToInt32(ViewState["TCDID"]), Convert.ToByte(cmbSlabBasis.SelectedValue == "" ? "0" : cmbSlabBasis.SelectedValue), Convert.ToInt32(hdfUOMID.Value == "" ? "0" : hdfUOMID.Value), Convert.ToByte(cmbVersionNo.SelectedValue == "" ? "0" : cmbVersionNo.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveto.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEffectiveto.SelectedDate)), varFromAuthorized, (DataSet)Session["Fi_Acc_TCDSlab_Detail"]);

            Sql_MyDataSet = null;

            //$$$ If update into database is sucessful
            if (varError_Number == 0)
            {
                if (varFromAuthorized)
                {
                    cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                }
                //$$$ If insert into dataset is sucessful
                if (Update_Into_DataSet(false, varFromAuthorized))
                {
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDSlabID"]), false);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                }
                //$$$ If update into dataset is not sucessful
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                }
            }
            //$$$ If update into database is not sucessful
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
            }
            return varError_Number;
        }
        #endregion

        #region Insert Record
        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized)
        {
            int varTCDSlabID = 0;
            if (Update_Into_DataSet(varFromAmendment, varFromAuthorized))
            {
                hdfTCDSlabID.Value = varTCDSlabID.ToString();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
            }
            return varTCDSlabID;
        }
        #endregion

        #region Authorize_Record

        protected void Authorize_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, Convert.ToInt32(ViewState["TCDSlabID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
            }
        }

        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, Convert.ToInt32(ViewState["TCDSlabID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Amend Record
        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if (
                    (cmbSlabBasis.SelectedValue != (Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["TCDSlabBasisID"].ToString())
                    || (dtpEffectiveFrom.SelectedDate != Convert.ToDateTime((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["EffectiveFrom"]))
                   )
                {
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        #endregion


        protected int Amend_Record(bool varFromAuthorized)
        {
            int varTCDSlabID = 0;
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {

                    //varError_Number = objWS_Account.FI_ACC_MTCDSlabDetail_Insert(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab,
                    //    Convert.ToByte(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue),
                    //    Convert.ToInt32(ViewState["TCDID"]),
                    //    Convert.ToByte(cmbSlabBasis.SelectedValue),
                    //    Convert.ToInt32(hdfUOMID.Value),
                    //    Convert.ToByte(cmbVersionNo.SelectedValue == "" ? Convert.ToByte("0") : Convert.ToByte(cmbVersionNo.SelectedValue) + 1),
                    //    Convert.ToDateTime(dtpEffectiveFrom.SelectedDate),
                    //    Convert.ToDateTime(dtpEffectiveto.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveto.SelectedDate),
                    //    (DataSet)Session["Fi_Acc_TCDSlab_Detail"],
                    //    out varTCDSlabID);

                    //varError_Number = Insert_Record(true, varFromAuthorized);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["TCDSlabID"] = varTCDSlabID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend);
                        if (Update_Into_DataSet(false, varFromAuthorized) == true)
                        {
                            //Grid New Code
                            //$$$ If update suceesful then search for detail information again.
                            Set_Grid_Value_From_DataSet((int)ViewState["TCDSlabID"], false);
                            //Grid New Code
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));

                            Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        protected void Set_Default_Value_In_Controls()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        protected void cmbVersionno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbVersionNo.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
            }
            else
            {
                Search_Slab(true);

                if ((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet) != null && ((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows.Count != 0) && ((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet).IsInitialized != false))
                {
                    Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet), BL_Common.Common.Const_On_First_Record, false);
                    btnSave.Enabled = false;
                    btnSaveAndAuthorize.Enabled = false;
                }
            }
        }

        protected void cmbSlabBasis_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbSlabBasis.SelectedValue != "")
            {
                DataSet My_SQL_Dataset = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
                if (ViewState["SlabQuantityValue"].ToString() != cmbSlabBasis.SelectedValue)
                {
                    if (My_SQL_Dataset.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail].Rows.Count >= 1)
                    {
                        cmbSlabBasis.SelectedValue = Convert.ToByte(ViewState["SlabQuantityValue"]).ToString();
                        ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    }
                }
                ViewState["SlabQuantityValue"] = cmbSlabBasis.SelectedValue;
            }
        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["Fi_Acc_MTCDSlab_Dataset"] = null;
                Session["Fi_Acc_TCDSlab_Detail"] = null;

            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDSlab, HyperLinkScreen_Help);
                    Fill_Combo();
                    Set_Validator_Error_Message();
                    ViewState["SlabScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    //Grid New MinimumQuantity
                    ViewState["TCDID"] = Request.QueryString["TCDID"];
                    ViewState["TCDSlabID"] = 0;
                    ViewState["SetReadOnlyColumn"] = true;
                    ViewState["SlabQuantityValue"] = 0;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["RecordWise_Max_Versionno"] = 0;
                    // Set_Screen_Default_Information();
                    if (Convert.ToInt32(ViewState["TCDID"]) != 0)
                    {
                        SearchTCDDetail(Convert.ToInt32(ViewState["TCDID"].ToString() == "" ? "0" : ViewState["TCDID"]));
                    }
                    SearchTCDSlabDetail(Convert.ToInt32(ViewState["TCDID"].ToString() == "" ? "0" : ViewState["TCDID"]));
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TCDSlabID"].ToString() == "" ? "0" : ViewState["TCDSlabID"]), false);
                    //Grid New MinimumQuantity

                    hdfEffectiveFrom.Value = Request.QueryString["EffectiveFrom"];
                    hdfEffectiveTo.Value = Request.QueryString["EffectiveTo"];
                    hdfStatusID.Value = Request.QueryString["Status"];

                    Set_Operation_Button();


                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());

                }
                finally
                {
                    objWS_Account = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varError_Number = 0;
                    //int varTCDSlabID = 0;

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["SlabScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                if (Convert.ToByte(hdfStatusID.Value) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                                {
                                    Authorize_Record();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());

                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                {
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(false);
                                }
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
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;

                    if (Convert.ToByte(hdfStatusID.Value) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                    {
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                if ((bool)ViewState["SlabScreenInEditMode"] == true)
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
                                    varError_Number = Insert_Record(false, true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(true);
                                }
                                else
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
                                break;
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Search_Slab(false);
        }

        private void Search_Slab(bool varVersionNOWise)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;


            try
            {


                //*** Screen wise changes for parameter
                SearchResult = objWS_Account.FI_ACC_MTCDSlabDetail_Search(Convert.ToInt32(ViewState["TCDID"]), Convert.ToInt32(cmbVersionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionNo.SelectedValue), varVersionNOWise, out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["Fi_Acc_MTCDSlab_Dataset"] = Sql_MyDataSet;
                    Session["Fi_Acc_MTCDSlab_Dataset_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["SlabScreenInEditMode"] = true;



                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }

        }

        private void SearchTCDDetail(int varTCDID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Account.FI_ACC_MTCD_Search(
                        varTCDID, Convert.ToByte(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), 0, 0, txtTCDCode.Text.Trim(), "", "", 0, Convert.ToByte(cmbVersionNo.SelectedValue == "" ? "0" : cmbVersionNo.SelectedValue),
                        true,
                        0,
                        0,
                        0, 0,
                        "", false, true,
                        out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Fi_Acc_MTCDReadonly_Dataset"] = Sql_MyDataSet;
                    Session["Fi_Acc_MTCD_Dataset_DataAdapter"] = SQL_MyDataAdapter;
                    Set_Control_TCDdetail_From_DataSet();
                    lblMessage.Text = Sql_MyDataSet.Tables[0].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }

        }
        private void SearchTCDSlabDetail(int varTCDID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {


                //*** Screen wise changes for parameter
                SearchResult = objWS_Account.FI_ACC_MTCDSlabDetail_Search(varTCDID,
                    Convert.ToInt32(cmbVersionNo.SelectedValue == "" ? "0" : cmbVersionNo.SelectedValue),
                    false, out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records

                Session["Fi_Acc_MTCDSlab_Dataset"] = Sql_MyDataSet;
                Session["Fi_Acc_MTCDSlab_Dataset_DataAdapter"] = SQL_MyDataAdapter;

                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;


                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["SlabScreenInEditMode"] = true;
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["VersionNo"]));
                    Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
            //    objWS_Account = new WS_MetaCube.WS_Account();

            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();


            //    try
            //    {
            //        Sql_MyDataSet = (DataSet)Session["Fi_Acc_MTCDSlab_Dataset"];


            //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows.Count;

            //        int varDeletedTCDID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows[pvarDataSet_RowCounter]["TCDID"]; ;

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_Account.FI_ACC_MTCDSlabDetail_Delete(varDeletedTCDID);

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["Fi_Acc_MTCDSlab_Dataset"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

            //                        Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
            //                        //  cmbNumberingType.Enabled = true;
            //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                    }
            //                }

            //            }
            //            //$$$ If delete from database is not successful
            //            else
            //            {
            //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
            //                }
            //                else
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //                }
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //        }
            //    }
            //    catch
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //    }
            //    finally
            //    {
            //        objWS_Account = null;
            //        Sql_MyDataSet = null;

            //    }
            //}
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control(true);
            Set_Operation_Button();
        }


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["SlabScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();

                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Fi_Acc_MTCDSlab_Dataset_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Fi_Acc_MTCDSlab_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet((Session["Fi_Acc_MTCDSlab_Dataset"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Fi_Acc_MTCDSlab].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                }
                finally
                {
                    Sql_MyDataSet = null;

                    SQL_MyDataAdapter = null;
                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
        }


        //Grid New MinimumQuantity
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdTCDSlabDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdTCDSlabDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTCDSlabDetail, (Session["Fi_Acc_TCDSlab_Detail"] as DataSet).Tables[pconstDataSet_Table_Fi_Acc_MTCDSlabDetail], pconst_grdTCDSlabDetail_Edit, pconst_grdTCDSlabDetail_Delete, i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }
        }

        //Grid New MinimumQuantity
        protected void grdTCDSlabDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTCDSlabDetail.DataSource = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
            }
        }

        //Grid New MinimumQuantity
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdTCDSlabDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdTCDSlabDetail_ColIndex_MinimumQuantity].HeaderStyle.Width;
                (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdTCDSlabDetail_ColIndex_MaximumQuantity].HeaderStyle.Width;
                (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdTCDSlabDetail_ColIndex_MinimumValue].HeaderStyle.Width;
                (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdTCDSlabDetail_ColIndex_MaximumValue].HeaderStyle.Width;
                (item[pconst_grdTCDSlabDetail_TCDValue].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdTCDSlabDetail_ColIndex_TCDValue].HeaderStyle.Width;

                if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalQuantity)
                {
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as RadNumericTextBox).ReadOnly = true;

                }
                else if (Convert.ToInt32(cmbSlabBasis.SelectedValue) == (int)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue)
                {
                    (item[pconst_grdTCDSlabDetail_MinimumQuantity].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MaximumQuantity].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdTCDSlabDetail_MinimumValue].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdTCDSlabDetail_MaximumValue].Controls[0] as RadNumericTextBox).ReadOnly = false;

                }

            }
        }

        //Grid New MinimumQuantity
        //$$$ binds dropdown columns combo with event.
        protected void grdTCDSlabDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

            }
        }

        protected void grdTCDSlabDetail_ItemCommand(object source, GridCommandEventArgs e)
        {

            // to check whether value in slab basis combo is selected or not-----
            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                if (cmbSlabBasis.SelectedValue == "" || cmbSlabBasis.SelectedValue == 0.ToString())
                {
                    ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    e.Canceled = true;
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
                Session["Fi_Acc_TCDSlab_Detail"] = null;
                Session["Fi_Acc_TCDSlab_Detail"] = (Session["Fi_Acc_TCDSlab_Detail_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdTCDSlabDetail.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New MinimumQuantity
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdTCDSlabDetail_TCDValue)
                {
                    ajxmngr.Alert((Session["Fi_Acc_MTCDSlab_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        //Grid New MinimumQuantity
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdTCDSlabDetail_Delete] = false;
                                DataSet_Row[pconst_grdTCDSlabDetail_TCDSlabDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdTCDSlabDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdTCDSlabDetail_Edit] = true;
                                Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Fi_Acc_TCDSlab_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdTCDSlabDetail_Delete].ToString()));
                    Session["Fi_Acc_TCDSlab_Detail"] = SQL_MyDataSet_Detail_Information;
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

        protected void txtUOMCode_TextChanged(object sender, EventArgs e)
        {
            if (txtUOMCode.Text != "")
            {
                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtUOMCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //hdfUOMID.Value = My_DataRow["ID"].ToString();
                //txtUOMCode.Text = My_DataRow["Code"].ToString();
                //txtUOMdescription.Text = My_DataRow["Description"].ToString();

            }
            else
            {
                hdfUOMID.Value = "";
                txtUOMCode.Text = "";
                txtUOMdescription.Text = "";

            }
        }



    }
}

