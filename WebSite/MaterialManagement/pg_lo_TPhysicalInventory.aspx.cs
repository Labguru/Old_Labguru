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


namespace DentaSoft.MaterialManagement
{
    public partial class pg_lo_TPhysicalInventory : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_LO_TPhysicalInventory = 0;
        const byte pconstDataSet_Table_LO_TPhysicalInventoryDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_MaterialManagement objWS_Logistic;
        int pvarDataSet_RowCounter;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                ////*** Screen wise changes
                rqfvStatus.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvPhysicalinvetoryplan.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCompany.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvValidfrom.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvShortclosereasontype.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvNumberingSystemAdjID.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvStockAdjustmentDate.ErrorMessage = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["LO_TPhysicalInventory_DataSet"] == null ? null : (Session["LO_TPhysicalInventory_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_TPhysicalInventory]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
             objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["LO_TPhysicalInventory_Detail"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information,(Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU), Convert.ToInt32(ViewState["PhysicalInventoryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PhysicalInventoryID"]), 0, (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] = SQL_MyDataSet_MultiLanguage_Information;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)                

                /*Autorize  Validation for Grid */
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                    {

                        int varReturnValue = 0;
                        varReturnValue = objWS_MaterialManagement.LO_TPhysicalInventoryPlan_SavingValidations(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_Common_Status.Authorize);

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location:
                            //    {
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location]["Description"].ToString());
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section:
                            //    {
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section]["Description"].ToString());
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }


                        //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                        //{
                        //    if (hdfOrganizationUnitID.Value != "" || hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //    {
                        //        if (hdfStoragelcoationID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //        {
                        //            ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        //        }
                        //    }
                        //}
                        //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                        //{
                        //    if (hdfWarehouseID.Value != "" || hdfWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //    {
                        //        if ((bool)ViewState["StockIsManagedInSubDivision"] == true)
                        //        {
                        //            if (hdfStorageSectionID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //            {
                        //                ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                        //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //            }
                        //        }
                        //    }
                        //}
                    }
                }
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed))))
                {
                    bool varValid = false;
                    int varOutputSituationID = 1;
                    string varOutItemCode = "";

                    objWS_MaterialManagement.Check_Account_LO_TPhysicalInventoryPlan(Convert.ToInt32(Convert.ToString(ViewState["PhysicalInventoryID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Convert.ToString(ViewState["PhysicalInventoryID"])),
                        Convert.ToInt32(Convert.ToString(ViewState["ReferenceID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Convert.ToString(ViewState["ReferenceID"])), objLogin_Information.ServerDate,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), out varValid, out varOutputSituationID, out varOutItemCode);

                    if (varValid == false)
                    {
                        ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + " " + varOutItemCode);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (varOutputSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + " " + varOutItemCode);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (varOutputSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString() + " " + varOutItemCode);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.LO_TPhysicalInventoryPlan_SavingValidations(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), (byte)BL_Common.Common.Enum_Common_Status.Closed);

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen:
                            {
                                ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                            {
                                ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                    }


                    //if (cmbNumberingSystemAdj.Items.Count == 0)
                    //{
                    //    if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                    //    {
                    //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemAdj, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    //    }
                    //    else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                    //    {
                    //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemAdj, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    //    }

                    //    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemAdj, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, 0, 0, true, true);


                    //}

                    //if (cmbNumberingSystemAdj.Items.Count == 0)
                    //{
                    //    ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (Convert.ToInt32(cmbNumberingSystemAdj.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemAdj.SelectedValue) == 0)
                    {
                        ajxmngr.Alert((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        Set_Credit_Note_Compulsory(false);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //pending
                    //else if (Convert.ToDateTime(txtStockAdjustmentDate.Text).Date != null && Convert.ToDateTime(txtStockAdjustmentDate.Text).Date < Convert.ToDateTime(.Text).Date)
                    //{
                    //    ajxmngr.Alert((Session["SD_TSaleReturn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                    //    Set_Credit_Note_Compulsory(false);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                }
                else
                {
                    rqfvStockAdjustmentDate.Enabled = false;
                    rqfvNumberingSystemAdjID.Enabled = false;
                    lblStockAdjustmentDate.Font.Bold = false;
                    lblNumSystemAdj.Font.Bold = false;
                    cmbNumberingSystemAdj.Enabled = false;
                    txtStockAdjustmentDate.Enabled = false;
                    txtStockAdjustmentDate.Text = "";
                    
                    if (cmbNumberingSystemAdj.Items.Count > 0)
                    {
                        cmbNumberingSystemAdj.Items.Clear();
                    }
                    txtNumberingSystemadj.Text = "";
                }



                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
                objWS_Finance = null;
                objWS_MaterialManagement = null;
            }
        }

        #endregion

        protected void Set_Credit_Note_Compulsory(bool varFromClear)
        {
            if (varFromClear == false)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (cmbNumberingSystemAdj.Items.Count > 0)
                {
                    txtNumberingSystemadj.Text = (cmbNumberingSystemAdj.Items[cmbNumberingSystemAdj.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystemAdj);
                }
                rqfvStockAdjustmentDate.Enabled = true;
                rqfvNumberingSystemAdjID.Enabled = true;
                lblStockAdjustmentDate.Font.Bold = true;
                lblNumSystemAdj.Font.Bold = true;
                txtStockAdjustmentDate.Enabled = true;
                cmbNumberingSystemAdj.Enabled = true;
                txtStockAdjustmentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
                //txtNumberingSystemadj.Text = ViewState["TotalCreditAmount"].ToString();
            }
            else
            {
                txtNumberingSystemadj.Text = "";
                rqfvStockAdjustmentDate.Enabled = false;
                rqfvNumberingSystemAdjID.Enabled = false;
                lblStockAdjustmentDate.Font.Bold = false;
                lblNumSystemAdj.Font.Bold = false;
                txtStockAdjustmentDate.Enabled = false;
                cmbNumberingSystemAdj.Enabled = false;
                
                txtStockAdjustmentDate.Text = "";

            }

        }



        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                {
                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Closed]["Hasprivilege"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode, txtShortclosereasontypecode.ID, imgbtnShortclosereasontype.ID, "", 0, "", BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_ShortClose_ReasonType);
            if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, txtPhysicalinvetoryplannocode, txtPhysicalinvetoryplannocode.ID, imgbtnPhysicalinventory.ID, "", 0, "");
            }
            else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, txtPhysicalinvetoryplannocode, txtPhysicalinvetoryplannocode.ID, imgbtnPhysicalinventory.ID, "", 0, "");
            }
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompanycode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, txtStoragelocationcode, txtStoragelocationcode.ID, imgbtnStoragelocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, txtStorageSectioncode, txtStorageSectioncode.ID, imgbtnStorageSection.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));

            if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystemadj, txtNumberingSystemadj.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU);
            }
            else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystemadj, txtNumberingSystemadj.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH);
            }
            
            

        }

        #endregion

        protected void Set_MultiLanguage_Attribute()
        {
            //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan) + ",'" + ViewState["PhysicalInventoryID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
            }
            //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH) + ",'" + ViewState["PhysicalInventoryID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
            //}
        }

        protected void enableAdjustmentInfo()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_replacementmode.Packslip))
            {
                cmbNumberingSystemAdj.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtStockAdjustmentDate.Text = "";

                cmbNumberingSystemAdj.Enabled = false;
                txtStockAdjustmentDate.Enabled = false;

            }
            else
            {
                cmbNumberingSystemAdj.Enabled = true;
                txtStockAdjustmentDate.Enabled = true;

            }
        }

        protected void cmbNumberingSystemAdj_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingSystemAdj.Items.Count > 0)
            {
                txtNumberingSystemadj.Text = (cmbNumberingSystemAdj.Items[cmbNumberingSystemAdj.SelectedIndex].FindControl("lblDescription") as Label).Text;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentDate);
            }
        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan) + ",'" + ViewState["PhysicalInventoryID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)", true);
        }

        protected void Set_Default_Value_In_Controls()
        {

            if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                lblScreenInformation_OU.Visible = true;
                lblOrganizationUnit.Visible = true;
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOU_WHCode, txtOU_WHCode.ID, imgbtnOU_WH.ID, "", 0, "");
                lblStoragelocationcode.Visible = true;
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, txtStoragelocationcode, txtStoragelocationcode.ID, imgbtnStoragelocation.ID, "", 0, "");
            }
            else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                lblScreenInformation_WH.Visible = true;
                lblWareHouse.Visible = true;
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtOU_WHCode, txtOU_WHCode.ID, imgbtnOU_WH.ID, "", 0, "");
                //lblStoragesectioncode.Visible = true;
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, txtStoragelocationcode, txtStoragelocationcode.ID, imgbtnStoragelocation.ID, "", 0, "");
            }
            //Set_Control_Value_Roletype();
        }


        protected void Set_Date_status_Values()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }

            else if (cmbNumberingSystem.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvPhysicalinvetoryplan.Enabled = true;
                lblPiplannumber.Font.Bold = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvPhysicalinvetoryplan.Enabled = false;
                lblPiplannumber.Font.Bold = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        protected void Set_Control_Value_AsPerLoginRoleType()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanycode.Text = objLogin_Information.LoginCompanyCode.ToString();
                txtCompany.Text = objLogin_Information.LoginCompany.ToString();
                txtCompanycode.ReadOnly = true;
                imgbtnCompanycode.Enabled = false;

                lblOrganizationUnit.Font.Bold = false;
                lblWareHouse.Font.Bold = false;
                rqfvOrganizationUnitCode.Enabled = true;

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU))
                {
                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH))
                {
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                }

                // SetGridColumn(false, false);

                //if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //    {
                //        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //        Set_Numbering_System_ViewState();
                //    }
                //    else
                //    {
                //        cmbNumberingSystem.Items.Clear();
                //        txtNumberingSystem.Text = "";
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                //    }

                //}
                //else
                //{
                //    cmbNumberingSystem.Items.Clear();
                //    txtNumberingSystem.Text = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                //}

            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanycode.Text = objLogin_Information.LoginCompanyCode.ToString();
                txtCompany.Text = objLogin_Information.LoginCompany.ToString();

                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();

                lblOrganizationUnit.Font.Bold = true;
                lblWareHouse.Font.Bold = false;
                txtCompanycode.ReadOnly = true;
                imgbtnCompanycode.Enabled = false;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                txtStorageSectioncode.ReadOnly = true;
                imgbtnStorageSection.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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

                //SetGridColumn(true, false);
                Set_Numbering_System_ViewState();

            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //hdfWarehouseID.Value = objLogin_Information.LoginWarehouseID.ToString();
                //txtWareHouseCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtWareHouse.Text = objLogin_Information.LoginWarehouse;
                //hdfStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();
                lblOrganizationUnit.Font.Bold = false;
                lblWareHouse.Font.Bold = true;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                rqfvOrganizationUnitCode.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                txtOrganizationUnitCode.Attributes.Remove("onkeydown");
                txtWareHouseCode.Attributes.Remove("onkeydown");
                txtCompanycode.ReadOnly = false;
                imgbtnCompanycode.Enabled = true;
                // SetGridColumn(false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                hdfCompanyID.Value = "";
                txtCompanycode.Text = "";
                txtCompany.Text = "";
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                txtStoragelocationcode.ReadOnly = true;
                imgbtnStoragelocation.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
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
                //SetGridColumn(true, false);
                Set_Numbering_System_ViewState();

            }
        }


        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes
                    ViewState["PhysicalInventoryID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["PhysicalInventoryPlanID"];
                    ViewState["ReferenceID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ReferenceID"];


                    hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                    txtCompanycode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                    txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                    txtCompanycode.ReadOnly = true;
                    imgbtnCompanycode.Enabled = false;
                    hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                    txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                    txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;

                    hdfWarehouseID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                    txtWareHouseCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString();
                    txtWareHouse.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString();
                    //hdfStockIsManagedInSubDivision.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockIsManagedInSubDivison"].ToString();

                    if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                    {
                        rqfvOrganizationUnitCode.Enabled = false;
                        lblOrganizationUnit.Font.Bold = false;
                        lblWareHouse.Font.Bold = true;
                        txtStoragelocationcode.ReadOnly = true;
                        imgbtnStoragelocation.Enabled = false;
                    }
                    else if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                    {
                        lblWareHouse.Font.Bold = false;
                        rqfvOrganizationUnitCode.Enabled = true;
                        lblOrganizationUnit.Font.Bold = true;
                        txtStorageSectioncode.ReadOnly = true;
                        imgbtnStorageSection.Enabled = false;
                    }
                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;

                    if (hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    }

                    cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                    txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                    cmbNumberingSystem.Enabled = false;
                    Set_Numbering_System_ViewState();

                    txtPhysicalinvetoryplannocode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                    txtPhysicalinventoryplandescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["PIDescription"].ToString();
                    cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                    ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                    hdfStoragelcoationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageLocationID"].ToString();
                    txtStoragelocationcode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageLocationCode"].ToString();
                    txtStoragelocation.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageLocation"].ToString();
                    hdfStorageSectionID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageSectionID"].ToString();
                    txtStorageSectioncode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageSectionCode"].ToString();
                    txtStorageSection.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageSection"].ToString();

                    txttoleranceperpositive.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ReorderTolerancePositive"].ToString());
                    txttolerancepernegative.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ReorderToleranceNegative"].ToString());
                    ActivateRelatedButtons();
                    if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.ShortClose)
                    {
                        txtShortclosereasontypecode.Enabled = true;
                        lblShortclosereasontype.Font.Bold = true;
                        rqfvShortclosereasontype.Enabled = true;
                    }
                    else
                    {
                        txtShortclosereasontypecode.Enabled = false;
                        lblShortclosereasontype.Font.Bold = false;
                        rqfvShortclosereasontype.Enabled = false;
                    }

                    hdfShortclosereasonTypeID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"]).ToString();
                    txtShortclosereasontypecode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"]).ToString();
                    txtShortclosereasontype.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"]).ToString();



                    // txtValidfrom.Text = Convert.ToDateTime((Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ValidFrom"]));
                    if (cmbStatus.SelectedValue == (Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose)).ToString())
                    {
                        lblShortclosereasontype.Font.Bold = true;
                        txtShortclosereasontypecode.Enabled = true;
                        imgbtnShortclosereasontype.Enabled = true;
                    }
                    else
                    {
                        lblShortclosereasontype.Font.Bold = false;
                        txtShortclosereasontypecode.Enabled = false;
                        imgbtnShortclosereasontype.Enabled = false;
                    }

                    if (hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemAdj, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
                    }
                    else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemAdj, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, false);
                    }
                    
                    //txtStockAdjustmentDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentTransactionDate"]);


                    if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed))))
                    {
                        hdfNumberingSystemadjID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentNumberingSystemID"]).ToString(); ;
                        cmbNumberingSystemAdj.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentNumberingSystemID"]).ToString();
                        txtNumberingSystemadj.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentNumberingSystem"]).ToString(); ;
                        Set_Credit_Note_Compulsory(false);
                    }
                    else
                    {
                        cmbNumberingSystemAdj.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        hdfNumberingSystemadjID.Value = "";
                        txtNumberingSystemadj.Text = "";
                        Set_Credit_Note_Compulsory(true);
                    }

                    if ((Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentTransactionDate"]) == DBNull.Value)
                    {
                        txtStockAdjustmentDate.Text = "";
                        Set_Calendar_Property(txtStockAdjustmentDate, objLogin_Information.ServerDate);
                    }
                    else
                    {
                        txtStockAdjustmentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentTransactionDate"]).ToShortDateString());
                        Set_Calendar_Property(txtStockAdjustmentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentTransactionDate"]));
                    }
                    ViewState["Set_Edit_Delete_Column"] = true;
                    //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                    {
                        Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] = null;
                    }
                    //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                    //{
                    //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH)] = null;
                    //}
                    
                    lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                    lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                    lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                    lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                    lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                    lblShortCloseBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                    lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows.Count.ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                    throw ex;
                }
            }
        }

        #endregion

        #region ShortClose_Record

        protected void ShortClose_Record()
        {
            //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose), 0, false, Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value), null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            //}
            //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose), 0, false, Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value), null) == 0)
            //    {
            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseSuccessfully]["Description"].ToString();
            //        ViewState["StatusID"] = cmbStatus.SelectedValue;
            //        Set_Operation_Button();
            //    }
            //}
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)Session["LO_TPhysicalInventory_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtPhysicalinvetoryplannocode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["PIDescription"] = txtPhysicalinventoryplandescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["CompanyID"] = hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanycode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["WarehouseID"] = hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["WarehouseCode"] = txtWareHouseCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["Warehouse"] = txtWareHouse.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageLocationID"] = hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageLocationCode"] = txtStoragelocationcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageLocation"] = txtStoragelocation.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageSectionID"] = hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageSectionCode"] = txtStorageSectioncode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StorageSection"] = txtStorageSection.Text.Trim();


                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ReorderTolerancePositive"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txttoleranceperpositive.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ReorderToleranceNegative"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txttolerancepernegative.Text);

                //Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ValidFrom"] = Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"] = hdfShortclosereasonTypeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"] = txtShortclosereasontypecode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"] = txtShortclosereasontype.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentNumberingSystemID"] = hdfNumberingSystemadjID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemadjID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentNumberingSystemID"] = cmbNumberingSystemAdj.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemAdj.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentNumberingSystem"] = txtNumberingSystem.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["StockAdjustmentTransactionDate"] = txtStockAdjustmentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text));


                Sql_MyDataSet.AcceptChanges();
                Session["LO_TPhysicalInventory_DataSet"] = Sql_MyDataSet;
            }
            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
                objLogin_Information = null;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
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
                ViewState["PhysicalInventoryID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                hdfStockIsManagedInSubDivision.Value = "";
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;
                lblPiplannumber.Font.Bold = true;
                lblPiplannumber.Font.Italic = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";
                cmbNumberingSystem.Enabled = true;

                hdfStorageSectionID.Value = "";
                txtStorageSectioncode.Text = "";
                txtStorageSection.Text = "";
                txtStorageSectioncode.ReadOnly = false;
                imgbtnStorageSection.Enabled = true;

                hdfStoragelcoationID.Value = "";
                txtStoragelocationcode.Text = "";
                txtStoragelocation.Text = "";
                txtStoragelocationcode.ReadOnly = false;
                imgbtnStoragelocation.Enabled = true;


                hdfShortclosereasonTypeID.Value = "";
                txtShortclosereasontypecode.Text = "";
                txtShortclosereasontype.Text = "";
                txtShortclosereasontypecode.Enabled = false;
                txtPhysicalinvetoryplannocode.Text = "";
                txtPhysicalinventoryplandescription.Text = "";

                hdfNumberingSystemadjID.Value = "";
                cmbNumberingSystemAdj.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystemadj.Text = "";
                txtStockAdjustmentDate.Text = "";
                lblNumSystemAdj.Font.Bold = false;
                lblStockAdjustmentDate.Font.Bold = false;
                rqfvNumberingSystemAdjID.Enabled = false;
                rqfvStockAdjustmentDate.Enabled = false;
                cmbNumberingSystemAdj.Enabled = false;
                txtStockAdjustmentDate.Enabled = false;
                //txtValidfrom.Text = null;
                hdfPhysicalInventoryPlanID.Value = "";

                Set_Calendar_Property(txtStockAdjustmentDate, objLogin_Information.ServerDate);
                txttoleranceperpositive.Text = "";
                txttolerancepernegative.Text = "";
                txtShortclosereasontypecode.Enabled = false;
                imgbtnShortclosereasontype.Enabled = false;
                lblShortclosereasontype.Font.Bold = false;
                rqfvShortclosereasontype.Enabled = false;
                ViewState["Search_From_TextChange"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;

                ViewState["DataSet_RowCounter"] = -1;
                ViewState["StatusID"] = 0;
                //Set_Control_Value_Roletype();
                Set_Control_Value_AsPerLoginRoleType();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Date_status_Values();
                    Set_Default_Value_In_Controls();
                    Set_Control_Value_AsPerLoginRoleType();
                }
                ActivateRelatedButtons();
                Set_Credit_Note_Compulsory(true);
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblShortCloseBy.Text = "";
                lblShortCloseDate.Text = "";

                txtRecord.Text = "";
                lblRecord.Text = "";
                //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                {
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] = null;
                }
                //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                //{
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH)] = null;
                //}
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session["LO_TPhysicalInventory_DataSet_DataAdapter"] = null;
                Session["LO_TPhysicalInventory_DataSet"] = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, objLogin_Information.LoginLanguageID, true);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPlanlevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, false);
            }
            else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, objLogin_Information.LoginLanguageID, true);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPlanlevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, objLogin_Information.LoginLanguageID, false);
            }
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["PhysicalInventoryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU);
                    }
                    else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH);
                    }
                    Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, hlnkHelp);
                   // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmPhysicalInventory);

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["PhysicalInventoryID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["ImageButtonClicked"] = false;
                    ViewState["StatusID"] = 0;
                    ActivateRelatedButtons();

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Date_status_Values();
                    Set_Default_Value_In_Controls();
                    Set_Control_Value_AsPerLoginRoleType();
                    Set_Credit_Note_Compulsory(true);
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtPhysicalinvetoryplannocode.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                finally
                {
                    objWS_MaterialManagement = null;

                }
            }
        }

        #region Authorize_Record

        protected void Authorize_Record()
        {
            //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }

        //}
            //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null) == 0)
            //    {
            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
            //        ViewState["StatusID"] = cmbStatus.SelectedValue;
            //        Set_Operation_Button();
            //    }
            //}

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varPhysicalInventoryPlanID = 0;
                    int varReferenceID = 0;
                    string varTransactionNumber = "";

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, false);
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
                                    varError_Number = Insert_Record(false, out varPhysicalInventoryPlanID, out varReferenceID, out varTransactionNumber);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true, false);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
                            {
                                ShortClose_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Closed:
                            {
                                Close_Record();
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
                    int varPhysicalInventoryPlanID = 0;
                    int varReferenceID = 0;
                    string varTransactionNumber = "";

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, false);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, out varPhysicalInventoryPlanID, out varReferenceID, out varTransactionNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varTransactionNumber;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Logistic = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Logistic.LO_TPhysicalInventoryPlan_Search(Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, txtPhysicalinvetoryplannocode.Text, "", Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, objLogin_Information.NullDate, 0, 0, objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                    //{
                    //    SearchResult = objWS_Logistic.LO_TPhysicalInventoryPlan_Search(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, txtPhysicalinvetoryplannocode.Text, "", Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, objLogin_Information.NullDate, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    //}
                    //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                    //{
                    //    SearchResult = objWS_Logistic.LO_TPhysicalInventoryPlan_Search(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, txtPhysicalinvetoryplannocode.Text, "", 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.NullDate, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    //}
                }
                else
                {
                    SearchResult = objWS_Logistic.LO_TPhysicalInventoryPlan_Search(Convert.ToInt16(Request.QueryString["SSCID"]), objLogin_Information.LoginCompanyID, 0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value), Convert.ToInt32(cmbNumberingSystemAdj.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemAdj.SelectedValue), Convert.ToDateTime(txtStockAdjustmentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text))), out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                    {
                        //SearchResult = objWS_Logistic.LO_TPhysicalInventoryPlan_Search(objLogin_Information.LoginCompanyID, 0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text), Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                    }
                    //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                    //{
                    //    SearchResult = objWS_Logistic.LO_TPhysicalInventoryPlan_Search(objLogin_Information.LoginCompanyID, 0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text), Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                    //}
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["LO_TPhysicalInventory_DataSet"] = Sql_MyDataSet;
                    Session["LO_TPhysicalInventory_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet((Session["LO_TPhysicalInventory_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_Logistic = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varPhysicalInventoryPlanID, out int varReferenceID, out string varTransactionnumberout)
        {
            objWS_Logistic = new WS_DentaSoft.WS_MaterialManagement();
            varTransactionnumberout = "";
            varPhysicalInventoryPlanID = 0;
            varReferenceID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                {
                    //varError_Number = objWS_Logistic.LO_TPhysicalInventoryPlan_Insert(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    //Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text), Convert.ToDecimal(txttoleranceperpositive.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txttoleranceperpositive.Text), Convert.ToDecimal(txttolerancepernegative.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txttolerancepernegative.Text),
                    //Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, out varTransactionnumberout,
                    //((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] as DataSet)));
                }
                //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                //{
                //    varError_Number = objWS_Logistic.LO_TPhysicalInventoryPlan_Insert(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                //    Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text), Convert.ToDecimal(txttoleranceperpositive.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txttoleranceperpositive.Text), Convert.ToDecimal(txttolerancepernegative.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txttolerancepernegative.Text),
                //    (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, out varTransactionnumberout,
                //    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH)] as DataSet)));
                //}
                varError_Number = objWS_Logistic.LO_TPhysicalInventoryPlan_Insert(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(objLogin_Information.ServerDate), Convert.ToDecimal(txttoleranceperpositive.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txttoleranceperpositive.Text)), Convert.ToDecimal(txttolerancepernegative.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txttolerancepernegative.Text)),
                    Convert.ToInt32(cmbNumberingSystemAdj.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemAdj.SelectedValue), Convert.ToDateTime(txtStockAdjustmentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text))),
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, out varTransactionnumberout,
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan)] as DataSet)));
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        // Update_Into_DataSet();
                    }


                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["PhysicalInventoryPlanNo"] = varTransactionnumberout;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized, bool varFromClosed)
        {
            objWS_Logistic = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["LO_TPhysicalInventory_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                {
                    //varError_Number = objWS_Logistic.LO_TPhysicalInventoryPlan_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["PhysicalInventoryPlanID"]),
                    // Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                    // txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    // Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    // Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text), Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text),
                    // Convert.ToDecimal(txttoleranceperpositive.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txttoleranceperpositive.Text), Convert.ToDecimal(txttolerancepernegative.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txttolerancepernegative.Text),
                    // (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
                    // ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU)] as DataSet)));
                }
                //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                //{
                //    varError_Number = objWS_Logistic.LO_TPhysicalInventoryPlan_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["PhysicalInventoryPlanID"]),
                //     Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                //     txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                //     Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                //     Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text), Convert.ToDateTime(txtValidfrom.Text == null ? objLogin_Information.NullDate : txtValidfrom.Text),
                //     Convert.ToDecimal(txttoleranceperpositive.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txttoleranceperpositive.Text), Convert.ToDecimal(txttolerancepernegative.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txttolerancepernegative.Text),
                //     (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
                //     ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH)] as DataSet)));
                //}

                varError_Number = objWS_Logistic.LO_TPhysicalInventoryPlan_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["PhysicalInventoryPlanID"]),
                    Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                    txtPhysicalinvetoryplannocode.Text.Trim(), txtPhysicalinventoryplandescription.Text.Trim(), Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToDateTime(objLogin_Information.ServerDate), Convert.ToDateTime(objLogin_Information.ServerDate),
                    Convert.ToDecimal(txttoleranceperpositive.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txttoleranceperpositive.Text)), Convert.ToDecimal(txttolerancepernegative.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txttolerancepernegative.Text)),
                    Convert.ToInt32(cmbNumberingSystemAdj.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemAdj.SelectedValue), Convert.ToDateTime(txtStockAdjustmentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text))),
                    (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU)] as DataSet)));
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    else if (varFromClosed)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
            }
            catch  
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["LO_TPhysicalInventory_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                Set_Operation_Button();
            }
            //}
            //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null) == 0)
            //    {
            //        ViewState["StatusID"] = cmbStatus.SelectedValue;
            //        if (Update_Into_DataSet())
            //        {
            //            Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
            //        }
            //        Set_Operation_Button();
            //    }
            //}
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }

        #endregion

        #region Cancel_Record

        protected void Close_Record()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["LO_TPhysicalInventory_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{

            Update_Record(false, true);
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                    lblMessage.Text = (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                }
                Set_Operation_Button();
            }
            //}
            //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, Convert.ToInt32(ViewState["PhysicalInventoryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null) == 0)
            //    {
            //        ViewState["StatusID"] = cmbStatus.SelectedValue;
            //        if (Update_Into_DataSet())
            //        {
            //            Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
            //        }
            //        Set_Operation_Button();
            //    }
            //}
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }

        #endregion

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet((Session["LO_TPhysicalInventory_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1);
                Set_Control_Value_From_DataSet((Session["LO_TPhysicalInventory_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["LO_TPhysicalInventory_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((Session["LO_TPhysicalInventory_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["LO_TPhysicalInventory_DataSet_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["LO_TPhysicalInventory_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[pconstDataSet_Table_LO_TPhysicalInventory].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((Session["LO_TPhysicalInventory_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();

                        //txtOpeningStockDate.Text = objLogin_Information.NullDate;
                        //txtEntryDate.Text = objLogin_Information.NullDate;

                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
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

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtCompanycode)
            {
                if (txtCompanycode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (txtWareHouseCode.Text == "" && txtWareHouseCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else if (txtStoragelocationcode.Text == "" && txtStoragelocationcode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                }
                else if (txtStorageSectioncode.Text == "" && txtStorageSectioncode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                }
                else if (txttoleranceperpositive.Text == "" || txttoleranceperpositive.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttoleranceperpositive);
                }
                else if (txttolerancepernegative.Text == "" || txttolerancepernegative.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttolerancepernegative);
                }
                else if (txtShortclosereasontypecode.Text == "" && txtShortclosereasontypecode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (txtWareHouseCode.Text == "" && txtWareHouseCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else if (txtStoragelocationcode.Text == "" && txtStoragelocationcode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                }
                else if (txtStorageSectioncode.Text == "" && txtStorageSectioncode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                }
                else if (txttoleranceperpositive.Text == "" || txttoleranceperpositive.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttoleranceperpositive);
                }
                else if (txttolerancepernegative.Text == "" || txttolerancepernegative.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttolerancepernegative);
                }
                else if (txtShortclosereasontypecode.Text == "" && txtShortclosereasontypecode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (txtWareHouseCode.Text == "" && txtWareHouseCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else if (txtStoragelocationcode.Text == "" && txtStoragelocationcode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                }
                else if (txtStorageSectioncode.Text == "" && txtStorageSectioncode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                }
                else if (txttoleranceperpositive.Text == "" || txttoleranceperpositive.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttoleranceperpositive);
                }
                else if (txttolerancepernegative.Text == "" || txttolerancepernegative.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttolerancepernegative);
                }
                else if (txtShortclosereasontypecode.Text == "" && txtShortclosereasontypecode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }

            else if (sender == txtWareHouseCode)
            {
                if (txtWareHouseCode.Text == "" && txtWareHouseCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else if (txtStoragelocationcode.Text == "" && txtStoragelocationcode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                }
                else if (txtStorageSectioncode.Text == "" && txtStorageSectioncode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                }
                else if (txttoleranceperpositive.Text == "" || txttoleranceperpositive.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttoleranceperpositive);
                }
                else if (txttolerancepernegative.Text == "" || txttolerancepernegative.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttolerancepernegative);
                }
                else if (txtShortclosereasontypecode.Text == "" && txtShortclosereasontypecode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtStoragelocationcode)
            {
                if (txtStoragelocationcode.Text == "" && txtStoragelocationcode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                }
                else if (txtStorageSectioncode.Text == "" && txtStorageSectioncode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                }
                else if (txttoleranceperpositive.Text == "" || txttoleranceperpositive.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttoleranceperpositive);
                }
                else if (txttolerancepernegative.Text == "" || txttolerancepernegative.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttolerancepernegative);
                }
                else if (txtShortclosereasontypecode.Text == "" && txtShortclosereasontypecode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtStorageSectioncode)
            {
                if (txtStorageSectioncode.Text == "" && txtStorageSectioncode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                }
                else if (txttoleranceperpositive.Text == "" || txttoleranceperpositive.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttoleranceperpositive);
                }
                else if (txttolerancepernegative.Text == "" || txttolerancepernegative.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttolerancepernegative);
                }
                else if (txtShortclosereasontypecode.Text == "" && txtShortclosereasontypecode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtShortclosereasontypecode)
            {
                if (txtShortclosereasontypecode.Text == "" && txtShortclosereasontypecode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }

        }

        protected void imgbtnOU_WH_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            //txtOU_WHCode_TextChanged(sender, e);
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow MyDataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out MyDataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtCompanycode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out MyDataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = MyDataRow["ID"].ToString();
            txtCompanycode.Text = MyDataRow["Code"].ToString();
            txtCompany.Text = MyDataRow["Description"].ToString();
            if (txtCompanycode.Text != "")
            {
                set_NumberingSystem();
                Set_Numbering_System_ViewState();
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOU_WHCode);
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.SelectedValue = "";
                txtNumberingSystem.Text = "";
                Set_Focus_To_Next_Control(txtCompanycode);
            }
        }

        protected void imgbtnimgbtnCompanycode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        //protected void txtOU_WHCode_TextChanged(object sender, EventArgs e)
        //{

        //    DataRow My_DataRow = null;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
        //    {
        //        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOU_WHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOU_WHCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOU_WHCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
        //        hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
        //        txtOU_WHCode.Text = My_DataRow["Code"].ToString();
        //        txtOU_WH.Text = My_DataRow["Description"].ToString();
        //        hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
        //        ViewState["ImageButtonClicked"] = false;
        //        if (My_DataRow["ID"].ToString() != "")
        //        {
        //            //Commented as Number system will fill only on the basis of company
        //            //set_NumberingSystem();
        //            //Set_Numbering_System_ViewState();
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //            //cmbNumberingSystem.Items.Clear();
        //            //cmbNumberingSystem.SelectedValue = "";
        //            //txtNumberingSystem.Text = "";
        //        }

        //    }
        //    else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
        //    {
        //        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtOU_WHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOU_WHCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, txtOU_WHCode.Text.Trim(), 0, false, true, true, true, BL_Common.Common.Enum_SituationID.None);

        //        hdfWarehouseID.Value = My_DataRow["ID"].ToString();
        //        txtOU_WHCode.Text = My_DataRow["Code"].ToString();
        //        txtOU_WH.Text = My_DataRow["Description"].ToString();
        //        hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();
        //        ViewState["StockIsManagedInSubDivision"] = Convert.ToBoolean(My_DataRow["StockIsManagedInSubDivison"].ToString() == "" ? "false" : My_DataRow["StockIsManagedInSubDivison"].ToString());
        //        ViewState["ImageButtonClicked"] = false;

        //        if (My_DataRow["ID"].ToString() != "")
        //        {
        //            //Commented as Number system will fill only on the basis of company
        //            //set_WH_NumberingSystem();
        //            //Set_Numbering_System_ViewState();
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //            //cmbNumberingSystem.Items.Clear();
        //            //cmbNumberingSystem.SelectedValue = "";
        //            //txtNumberingSystem.Text = "";
        //        }

        //    }
        //    ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
        //    ViewState["OrganizationUnitCode"] = txtOU_WHCode.Text;
        //    ViewState["OrganizationUnit"] = txtOU_WH.Text;
        //    ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;
        //    ViewState["WarehouseID"] = hdfWarehouseID.Value;
        //    ViewState["WarehouseCode"] = txtOU_WHCode.Text;
        //    ViewState["Warehouse"] = txtOU_WH.Text;
        //    ViewState["WHCalendarStartingDate"] = hdfWarehouseCalendarStartingDate.Value;
        //}

        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnit_TextChanged(sender, e);
        }
        protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWareHouseCode_TextChanged(sender, e);
        }
        protected void imgbtnStorageLocationCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStorageLocationCode_TextChanged(sender, e);
        }

        protected void imgbtnStorageSectionCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStorageSectionCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            ViewState["OrgUnitID"] = My_DataRow["ID"].ToString();
            ViewState["OrgUnitCode"] = My_DataRow["Code"].ToString();
            ViewState["OrgUnit"] = My_DataRow["Description"].ToString();

            OU_Change();
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            ViewState["ImageButtonClicked"] = false;

        }

        private void OU_Change()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                lblWareHouse.Font.Bold = false;

                lblOrganizationUnit.Font.Bold = true;

                hdfStorageSectionID.Value = "";
                txtStorageSectioncode.Text = "";
                txtStorageSection.Text = "";
                txtStorageSectioncode.ReadOnly = true;
                imgbtnStorageSection.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                }

            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                hdfStorageSectionID.Value = "";
                txtStorageSectioncode.Text = "";
                txtStorageSection.Text = "";
                txtStorageSectioncode.ReadOnly = false;
                imgbtnStorageSection.Enabled = true;

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                {
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = false;
                }
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;
            }
        }

        protected void txtWareHouseCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWareHouseCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtWareHouseCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWareHouseCode.Text = My_DataRow["Code"].ToString();
            txtWareHouse.Text = My_DataRow["Description"].ToString();
            hdfStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();

            WH_Change();
            Set_Focus_To_Next_Control(txtWareHouseCode);
            ViewState["ImageButtonClicked"] = false;
        }

        private void WH_Change()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                lblWareHouse.Font.Bold = true;
                lblOrganizationUnit.Font.Bold = false;
                rqfvOrganizationUnitCode.Enabled = false;

                hdfStoragelcoationID.Value = "";
                txtStoragelocationcode.Text = "";
                txtStoragelocation.Text = "";
                txtStoragelocationcode.ReadOnly = true;
                imgbtnStoragelocation.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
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
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                }

                // SetGridColumn(false, true);
                //   BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                {
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = false;
                }
                rqfvOrganizationUnitCode.Enabled = true;
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;

                hdfStoragelcoationID.Value = "";
                txtStoragelocationcode.Text = "";
                txtStoragelocation.Text = "";
                txtStoragelocationcode.ReadOnly = false;
                imgbtnStoragelocation.Enabled = true;

                // SetGridColumn(false, false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
            }
        }

        protected void txtStorageLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, txtStoragelocationcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStoragelocationcode.ID, out My_DataRow,
                0, txtStoragelocationcode.Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

            hdfStoragelcoationID.Value = My_DataRow["ID"].ToString();
            txtStoragelocationcode.Text = My_DataRow["Code"].ToString();
            txtStoragelocation.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(txtStoragelocationcode);
        }

        protected void txtStorageSectionCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, txtStorageSectioncode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStorageSectioncode.ID, out My_DataRow, 0, txtStorageSectioncode.Text.Trim(), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), false, true, false, false, BL_Common.Common.Enum_SituationID.None);


            hdfStorageSectionID.Value = My_DataRow["ID"].ToString();
            txtStorageSectioncode.Text = My_DataRow["Code"].ToString();
            txtStorageSection.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(txtStorageSectioncode);
        }


        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingSystem.Items.Count > 0)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
        }

        public void set_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
            }
            //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            //}
            cmbNumberingSystem.Enabled = true;
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                txtNumberingSystem.Text = "";
            }
        }

        public void set_WH_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
            }
            //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
            //}
            cmbNumberingSystem.Enabled = true;
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }

            else
            {
                txtNumberingSystem.Text = "";
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);

            if (varFromOU == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
            }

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);
                        }
                        else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["LO_TPhysicalInventory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtPhysicalinvetoryplannocode.Text = ViewState["PhysicalInventoryPlanNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["PhysicalInventoryPlanNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["PhysicalInventoryPlanNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["PhysicalInventoryPlanNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["PhysicalInventoryPlanNo"];
                                }
                            }
                            ViewState["PhysicalInventoryPlanNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU_WH"]) == true)
                        //{
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        hdfOrganizationUnitID.Value = "";
                        //        txtOU_WHCode.Text = "";
                        //        txtOU_WH.Text = "";
                        //        hdfWarehouseID.Value = "";
                        //        txtOU_WHCode.Text = "";
                        //        txtOU_WH.Text = "";
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOU_WHCode);

                        //    }
                        //    else
                        //    {

                        //        hdfOrganizationUnitID.Value = ViewState["OrganizationUnitID"].ToString();
                        //        txtOU_WHCode.Text = ViewState["OrganizationUnitCode"].ToString();
                        //        txtOU_WH.Text = ViewState["OrganizationUnit"].ToString();
                        //        hdfOUCalendarStartingDate.Value = ViewState["OUCalendarStartingDate"].ToString();
                        //        hdfWarehouseID.Value = ViewState["WarehouseID"].ToString();
                        //        txtOU_WHCode.Text = ViewState["WarehouseCode"].ToString();
                        //        txtOU_WH.Text = ViewState["Warehouse"].ToString();
                        //        hdfWarehouseCalendarStartingDate.Value = ViewState["WHCalendarStartingDate"].ToString();
                        //        Set_Focus_To_Next_Control(txtOU_WHCode);
                        //    }

                        //    ViewState["ConfirmationPostBack_OU_WH"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOU_WHCode.ID.ToString(), false);
                        //}
                    }
                    break;


                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(Request.QueryString["SSCID"]));
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan):
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH):
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU):
                                    {
                                        if (varSearchComponent[2].ToString() == txtPhysicalinvetoryplannocode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPhysicalInventoryPlanID);
                                            varControlArrayList.Add(txtPhysicalinvetoryplannocode);
                                            varControlArrayList.Add(txtPhysicalinventoryplandescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfPhysicalInventoryPlanID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtShortclosereasontypecode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShortclosereasonTypeID);
                                            varControlArrayList.Add(txtShortclosereasontypecode);
                                            varControlArrayList.Add(txtShortclosereasontype);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfShortclosereasonTypeID.Value != "")
                                            {
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtValidfrom);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortclosereasontypecode);
                                            }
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
                                            varControlArrayList.Add(hdfStockIsManagedInSubDivision);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                            WH_Change();

                                            ViewState["WareHouseCode"] = txtWareHouseCode.Text;
                                            Set_Focus_To_Next_Control(txtWareHouseCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            OU_Change();

                                            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanycode);
                                            varControlArrayList.Add(txtCompany);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtCompanycode.Text != "")
                                            {
                                                //New Code
                                                set_NumberingSystem();
                                                Set_Numbering_System_ViewState();
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOU_WHCode);
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                cmbNumberingSystem.SelectedValue = "";
                                                txtNumberingSystem.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {
                                        if (varSearchComponent[2].ToString() == txtStoragelocationcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfStoragelcoationID);
                                            varControlArrayList.Add(txtStoragelocationcode);
                                            varControlArrayList.Add(txtStoragelocation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtStoragelocationcode);
                                        }

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                    {

                                        if (varSearchComponent[2].ToString() == txtStorageSectioncode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfStorageSectionID);
                                            varControlArrayList.Add(txtStorageSectioncode);
                                            varControlArrayList.Add(txtStorageSection);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtStorageSectioncode);
                                        }


                                    }
                                    break;



                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void txtPhysicalinvetoryplannocode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow = null;
                //if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtPhysicalinvetoryplannocode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.One);
                }
                //else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                //{
                //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, txtPhysicalinvetoryplannocode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, 0, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.One);
                //}
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtPhysicalinvetoryplannocode.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
            }
        }



        protected void imgbtnPhysicalinventory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPhysicalinvetoryplannocode_TextChanged(sender, e);
        }



        protected void txtShortclosereasontypecode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShortclosereasontypecode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_ShortClose_ReasonType, txtShortclosereasontypecode.Text, false, false, BL_Common.Common.Enum_SituationID.None);
            hdfShortclosereasonTypeID.Value = My_DataRow["ID"].ToString();
            txtShortclosereasontypecode.Text = My_DataRow["Code"].ToString();
            txtShortclosereasontype.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtShortclosereasontypecode);
        }

        protected void imgbtnShortclosereasontype_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShortclosereasontypecode_TextChanged(sender, e);
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                rqfvShortclosereasontype.Enabled = true;
                lblShortclosereasontype.Font.Bold = true;
                txtShortclosereasontypecode.Enabled = true;
                imgbtnShortclosereasontype.Enabled = true;

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, true, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode.Text.Trim(), false, true, txtShortclosereasontypecode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_ShortClose_ReasonType, txtShortclosereasontypecode.Text.Trim(), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                hdfShortclosereasonTypeID.Value = My_DataRow["ID"].ToString();
                txtShortclosereasontypecode.Text = My_DataRow["Code"].ToString();
                txtShortclosereasontype.Text = My_DataRow["Description"].ToString();
                Set_Credit_Note_Compulsory(true);

            }
            else if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed))
            {
                if (cmbNumberingSystemAdj.Items.Count == 0)
                {
                    if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemAdj, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, false);
                    }
                    else if (((short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH == Convert.ToInt16(Request.QueryString["SSCID"])))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemAdj, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, false);
                    }

                }
                Set_Credit_Note_Compulsory(false);
                
                rqfvShortclosereasontype.Enabled = false;
                lblShortclosereasontype.Font.Bold = false;
                txtShortclosereasontypecode.Enabled = false;
                imgbtnShortclosereasontype.Enabled = false;
                txtShortclosereasontypecode.Text = "";
                txtShortclosereasontype.Text = "";

            }
            else
            {
                rqfvShortclosereasontype.Enabled = false;
                lblShortclosereasontype.Font.Bold = false;
                txtShortclosereasontypecode.Enabled = false;
                imgbtnShortclosereasontype.Enabled = false;
                txtShortclosereasontypecode.Text = "";
                txtShortclosereasontype.Text = "";
            }
            Set_Focus_To_Next_Control(txtShortclosereasontypecode);
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Focus_To_Next_Control(sender as TextBox);
                    Set_Calendar_Property(txtStockAdjustmentDate, varSelectedDate);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtStockAdjustmentDate.ID)
            {
                calStockAdjustmentDate.VisibleDate = varDate;
                calStockAdjustmentDate.SelectedDate = varDate;
            }
        }

        protected void calStockAdjustmentDate_SelectionChanged(object sender, EventArgs e)
        {
            pceStockAdjustmentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calStockAdjustmentDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtStockAdjustmentDate);
        }
    }
}
