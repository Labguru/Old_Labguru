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

namespace DentaSoft.Admin
{
    public partial class pg_Admin_MClassAttribute : System.Web.UI.Page
    {
        //*** Replace Admin_MClassAttribute With the your table name
        //*** Replace WS_Admin With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_AttributeDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdAttributeInformation_Edit = "Edit";
        const string pconst_grdAttributeInformation_Delete = "Delete";
        const string pconst_grdAttributeInformation_SerialNo = "SerialNo";
        const string pconst_grdAttributeInformation_Code = "Code#";
        const string pconst_grdAttributeInformation_Description = "Description#";
        const string pconst_grdAttributeInformation_Description1 = "Description1#";
        const string pconst_grdAttributeInformation_MultiSite = "MultiSite";
        const string pconst_grdAttributeInformation_Multipage = "Multipage";
        const string pconst_grdAttributeInformation_ConsiderRecordInfo = "ConsiderRecordInfo";
        const string pconst_grdAttributeInformation_AttributeFormatTypeID = "AttributeFormatTypeID#";
        const string pconst_grdAttributeInformation_AttributeFormatID = "AttributeFormatTypeID";
        const string pconst_grdAttributeInformation_ValidRange = "ValidRange";
        const string pconst_grdAttributeInformation_AttributeID = "AttributeID";
        const string pconst_grdAttributeInformation_InfoTypeID = "InfoTypeID";
        const string pconst_grdAttributeInformation_AttributeFormatTypeID1 = "AttributeFormatID";

        //*** Changes required grid column index constants
        const int pconst_grdAttributeInformation_ColIndex_Edit = 0;
        const int pconst_grdAttributeInformation_ColIndex_Delete = 1;
        const int pconst_grdAttributeInformation_ColIndex_SerialNo = 2;
        const int pconst_grdAttributeInformation_ColIndex_Code = 3;
        const int pconst_grdAttributeInformation_ColIndex_Description = 4;
        const int pconst_grdAttributeInformation_ColIndex_Description1 = 5;
        const int pconst_grdAttributeInformation_ColIndex_MultiSite = 6;
        const int pconst_grdAttributeInformation_ColIndex_Multipage = 7;
        const int pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo = 8;
        const int pconst_grdAttributeInformation_ColIndex_AttributeFormatTypeID = 9;
        const int pconst_grdAttributeInformation_ColIndex_ValidRange = 10;
        const int pconst_grdAttributeInformation_ColIndex_AttributeID = 11;
        const int pconst_grdAttributeInformation_ColIndex_InfoTypeID = 12;

        const string pconst_grdValidRangeInformation_Edit = "Edit";
        const string pconst_grdValidRangeInformation_Delete = "Delete";
        const string pconst_grdValidRangeInformation_Value = "Value";
        const string pconst_grdValidRangeInformation_Value1 = "Value1";
        const string pconst_grdValidRangeInformation_CharValue = "CharValue";
        const string pconst_grdValidRangeInformation_CharValue1 = "CharValue1";
        const string pconst_grdValidRangeInformation_DateValue = "DateValue";
        const string pconst_grdValidRangeInformation_NumberValue = "NumberValue";
        const string pconst_grdValidRangeInformation_BitValue = "BitValue";
        const string pconst_grdValidRangeInformation_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grdValidRangeInformation_AttributeID = "AttributeID";
        const string pconst_grdValidRangeInformation_AttributeSerialNo = "AttributeSerialNo";

        const int pconst_grdValidRangeInformation_ColIndex_Edit = 0;
        const int pconst_grdValidRangeInformation_ColIndex_Delete = 1;
        const int pconst_grdValidRangeInformation_ColIndex_AttributeValidRangeID = 2;
        const int pconst_grdValidRangeInformation_ColIndex_AttributeID = 3;
        const int pconst_grdValidRangeInformation_ColIndex_CharValue = 4;
        const int pconst_grdValidRangeInformation_ColIndex_DateValue = 5;
        const int pconst_grdValidRangeInformation_ColIndex_NumberValue = 6;
        const int pconst_grdValidRangeInformation_ColIndex_BitValue = 7;
        const int pconst_grdValidRangeInformation_ColIndex_AttributeSerialNo = 8;
        const int pconst_grdValidRangeInformation_ColIndex_Value1 = 5;
        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvInfoType.ErrorMessage = (ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton_Top, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["Admin_MClassAttribute_Detail"]  as DataSet);
            int varAttribeSerialNo, varAttributeID;
            DataTable SQL_MyDataTableValidRange = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Copy();
            try
            {
                if ((grdAttributeInformation.EditItems.Count != 0) || (grdAttributeInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdAttributeInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Admin_MClassAttribute_Detail"] as DataSet).Tables[pconstDataSet_Table_AttributeDetail], pconst_grdAttributeInformation_ColIndex_Delete, pconst_grdAttributeInformation_ColIndex_Delete, true, pconst_grdAttributeInformation_ColIndex_Code, pconst_grdAttributeInformation_ColIndex_Description) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((grdValidRangeInformation.EditItems.Count != 0) || (grdValidRangeInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows.Count; i++)
                {
                    // checking for attribute mapped
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_Delete]) == true)
                    {
                        if (objWS_Admin.Check_For_ClassAttribute_Mapping(0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_AttributeID]), 0))
                        {
                            ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_Code.Trim('#')]);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_Delete]) == false && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_ValidRange]) == true)
                    {
                        DataRow[] dr;

                        DataRow[] SQL_MyDataRowValidRange;
                        varAttributeID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_AttributeID]);
                        varAttribeSerialNo = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_SerialNo]);
                        dr = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Select("AttributeID=" + varAttributeID + " and  AttributeSerialNo = " + varAttribeSerialNo + " and Delete = " + false);
                        if (dr.Length == 0)
                        {
                            ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_Code.Trim('#')]);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else
                        {
                            SQL_MyDataTableValidRange.TableName = "Attribute_ValidRange";
                            SQL_MyDataTableValidRange.Rows.Clear();
                            SQL_MyDataRowValidRange = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Select("AttributeID=" + varAttributeID + " and  AttributeSerialNo = " + varAttribeSerialNo + " and Delete = " + false);

                            for (int j = 0; j < dr.Length; j++)
                            {
                                SQL_MyDataRowValidRange[j] = SQL_MyDataTableValidRange.NewRow();
                                for (int k = 0; k < dr[j].ItemArray.Length; k++)
                                {
                                    SQL_MyDataRowValidRange[j][k] = dr[j].ItemArray[k];
                                }
                                SQL_MyDataTableValidRange.Rows.Add(SQL_MyDataRowValidRange[j]);
                            }

                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_AttributeFormatID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                            {
                                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdValidRangeInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], SQL_MyDataTableValidRange, pconst_grdValidRangeInformation_ColIndex_Delete, pconst_grdValidRangeInformation_ColIndex_Delete, true, pconst_grdValidRangeInformation_ColIndex_CharValue) == false)
                                {
                                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_AttributeFormatID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                            {
                                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdValidRangeInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], SQL_MyDataTableValidRange, pconst_grdValidRangeInformation_ColIndex_Delete, pconst_grdValidRangeInformation_ColIndex_Delete, true, pconst_grdValidRangeInformation_ColIndex_NumberValue) == false)
                                {
                                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_AttributeFormatID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                            {
                                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdAttributeInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], SQL_MyDataTableValidRange, pconst_grdValidRangeInformation_ColIndex_Delete, pconst_grdValidRangeInformation_ColIndex_Delete, true, pconst_grdValidRangeInformation_ColIndex_DateValue) == false)
                                {
                                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }


                //>>
                // SAVING VALIDATION FOR VALID RANGE
                if (Convert.ToByte(cmbInfoType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Item))
                {
                    DataRow[] drCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Select(pconst_grdAttributeInformation_Delete + "=" + false);
                    if (drCount.Length > BL_Common.Common.Const_Max_Attributes_For_InfoType_Item)
                    {
                        ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInfoType);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information_ValidRange //Grid New Code

        private void Search_Detail_Information_ValidRange_FirstTime(bool varFromPageLoad)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            DataSet SQL_MyDataSet_ValidRange_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdValidRangeInformation);
                    ViewState["Admin_MClassAttribute_ValidRange"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Admin_MClassAttribute_ValidRange_Original_Empty"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdValidRangeInformation.DataSource = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet);
                    grdValidRangeInformation.VirtualItemCount = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[pconstDataSet_Table_AttributeDetail].Rows.Count;
                }

            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Search_Detail_Information_ValidRange //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ValidRange(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            DataSet SQL_MyDataSet_ValidRange_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdValidRangeInformation);
                    ViewState["Admin_MClassAttribute_ValidRange"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Admin_MClassAttribute_ValidRange_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_ValidRange_Detail_Information = objWS_Admin.Admin_MClassAttribute_Search_ValidRange_Information(Convert.ToByte(cmbInfoType.SelectedValue), 0, objLogin_Information.LoginLanguageID);
                    ViewState["Admin_MClassAttribute_ValidRange"] = SQL_MyDataSet_ValidRange_Detail_Information;
                    ViewState["Admin_MClassAttribute_ValidRange_Original"] = SQL_MyDataSet_ValidRange_Detail_Information.Copy();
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

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_ValidRange_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttributeInformation);
                    ViewState["Admin_MClassAttribute_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Admin_MClassAttribute_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MClassAttribute_Search_Detail_Information(objLogin_Information.LoginLanguageID, Convert.ToByte(cmbInfoType.SelectedValue));
                    ViewState["Admin_MClassAttribute_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Admin_MClassAttribute_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet_ValidRange//Grid New Code

        private void Set_Grid_Value_From_DataSet_ValidRange(bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdValidRangeInformation);
                if (Search_Detail_Information_ValidRange(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdValidRangeInformation.DataSource = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
                    grdValidRangeInformation.VirtualItemCount = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[pconstDataSet_Table_AttributeDetail].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString())).Length;
                    // grdValidRangeInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdAttributeInformation);
                if (Search_Detail_Information(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAttributeInformation.DataSource = (DataSet)ViewState["Admin_MClassAttribute_Detail"];
                    grdAttributeInformation.VirtualItemCount = (ViewState["Admin_MClassAttribute_Detail"] as DataSet).Tables[pconstDataSet_Table_AttributeDetail].Rows.Count;
                    grdAttributeInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInfoType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_Infotype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, hlnkHelp);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    //Grid New Code
                    ViewState["Set_Edit_Delete_Column_Attributes"] = true;
                    ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
                    ViewState["InfoTypeID"] = 0;
                    ViewState["Attribute_SerialNo"] = 0;

                    ViewState["AttributeID"] = 0;
                    Set_Grid_Value_From_DataSet(true);
                    ViewState["Attribute_Edit_Flag"] = false;

                    Search_Detail_Information_ValidRange_FirstTime(true);
                    ViewState["InfotypeSelected"] = false;
                    //Grid New Code
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInfoType);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAttributeInformation, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdValidRangeInformation, null);

                    if (objLogin_Information.MultiLanguageSupported == false && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Description1].Visible = false;
                        grdValidRangeInformation.Columns[pconst_grdValidRangeInformation_ColIndex_Value1].Visible = false;
                    }
                    else
                    {
                        grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Description1].Visible = true;
                        grdValidRangeInformation.Columns[pconst_grdValidRangeInformation_ColIndex_Value1].Visible = true;
                    }

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_Admin = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in insert mode then inseert record
                        //*** Screen wise changes for parameters
                        objWS_Admin = new WS_DentaSoft.WS_Admin();
                        int varError_Number = 0;
                        varError_Number = objWS_Admin.Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, Convert.ToInt32(cmbInfoType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInfoType.SelectedValue), objLogin_Information.LoginUserID, ViewState["Admin_MClassAttribute_Detail"] as DataSet, ViewState["Admin_MClassAttribute_ValidRange"] as DataSet);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(false);
                            Set_Grid_Value_From_DataSet_ValidRange(false);

                            //Search_Detail_Information_ValidRange_FirstTime(true);
                            ViewState["Attribute_Deleted"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString());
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
                            
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInfoType);
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in insert mode
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInfoType);
                    }
                    finally
                    {
                        objWS_Admin = null;
                    }
                }
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdAttributeInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Attributes"] == true)
            {
                for (int i = 0; i < grdAttributeInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttributeInformation, (ViewState["Admin_MClassAttribute_Detail"] as DataSet).Tables[pconstDataSet_Table_AttributeDetail], pconst_grdAttributeInformation_Edit, pconst_grdAttributeInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Attributes"] = false;
            }

        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdValidRangeInformation_PreRender(object source, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MClassAttribute_ValidRange"];
            DataRow[] MyDataRow_FilteredRows;
            DataRow[] SQL_MyDataRowValidRange;

            MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[0].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));

            if (MyDataRow_FilteredRows.Length > 0)
            {
                DataTable SQL_MyDataTableValidRange = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Copy();
                SQL_MyDataTableValidRange.TableName = "Attribute_ValidRange";
                SQL_MyDataTableValidRange.Rows.Clear();
                SQL_MyDataRowValidRange = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Select("AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));

                for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                {
                    SQL_MyDataRowValidRange[i] = SQL_MyDataTableValidRange.NewRow();
                    for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                    {
                        SQL_MyDataRowValidRange[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];
                    }
                    SQL_MyDataTableValidRange.Rows.Add(SQL_MyDataRowValidRange[i]);
                }
                for (int i = 0; i < grdValidRangeInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdValidRangeInformation, SQL_MyDataTableValidRange, pconst_grdValidRangeInformation_Edit, pconst_grdValidRangeInformation_Delete, i);
                }

                Set_ValidRange_Grid_Control_Value_From_DataSet();
            }
            else if (grdValidRangeInformation.Items.Count > 0 && MyDataRow_FilteredRows.Length == 0)
            {
                grdValidRangeInformation.Rebind();
            }

            ViewState["Set_Edit_Delete_Column_ValidRange"] = false;

        }

        //Grid New Code
        protected void grdAttributeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttributeInformation.DataSource = (DataSet)ViewState["Admin_MClassAttribute_Detail"];
            }
        }

        //Grid New Code
        protected void grdValidRangeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                DataRow[] dr;
                dr = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
                if (dr.Length == 0)
                {
                    grdValidRangeInformation.DataSource = (ViewState["Admin_MClassAttribute_ValidRange_Original_Empty"] as DataSet).Tables[0];

                }
                else
                {
                    grdValidRangeInformation.DataSource = dr;
                }
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAttributeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbInfoType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Document).ToString())
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFormattype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_Class_AttributeFormatType, Convert.ToByte(cmbInfoType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInfoType.SelectedValue), objLogin_Information.LoginLanguageID, false);
            }
            else
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFormattype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_Class_AttributeFormatType, Convert.ToByte(cmbInfoType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInfoType.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttributeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);

            int varModuleDetailID;
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttributeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdAttributeInformation_Code].Controls[0] as TextBox), (item[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox));

                ViewState["Attribute_SerialNo"] = grdAttributeInformation.Items.Count + 1;
                varModuleDetailID = Convert.ToInt32((item[pconst_grdAttributeInformation_AttributeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdValidRangeInformation_AttributeID].Controls[0] as RadNumericTextBox).Text);
                ViewState["ValidRange"] = (item[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Checked;

                if ((item[pconst_grdAttributeInformation_SerialNo].Controls[0] as RadNumericTextBox).Text != "")
                {
                    ViewState["Attribute_SerialNo"] = (item[pconst_grdAttributeInformation_SerialNo].Controls[0] as RadNumericTextBox).Text;
                }

                if (varModuleDetailID == 0)
                {
                    (item[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Enabled = false;

                }
                if ((item[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Checked == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
            //    hdfItemCommandLabelName.Value = pconst_grdAttributeInformation_Code + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style prope rty as per requirement.
        protected void grdValidRangeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdValidRangeInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdValidRangeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                
                byte varAttributeFormatTypeID = Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString());
                if (varAttributeFormatTypeID != 0)
                {
                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                    {
                        (e.Item.FindControl("txtCharValue") as RadTextBox).Visible = true;
                        (e.Item.FindControl("txtCharValue") as RadTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (e.Item.FindControl("txtCharValue1") as RadTextBox).Visible = true;
                            (e.Item.FindControl("txtCharValue1") as RadTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                            BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdValidRangeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (e.Item.FindControl("txtCharValue") as RadTextBox), (e.Item.FindControl("txtCharValue1") as RadTextBox));
                        }
                        else
                        {
                            (e.Item.FindControl("txtCharValue1") as RadTextBox).Visible = false;
                            BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdValidRangeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (e.Item.FindControl("txtCharValue") as RadTextBox), (e.Item.FindControl("txtCharValue") as RadTextBox));
                        }
                    }
                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                    {
                        (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Visible = true;
                        (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdValidRangeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (e.Item.FindControl("txtNumberValue") as RadNumericTextBox), (e.Item.FindControl("txtNumberValue") as RadNumericTextBox));
                    }

                    if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                    {
                        (e.Item.FindControl("dtpDateTimeValue") as RadDatePicker).Visible = true;
                        (e.Item.FindControl("dtpDateTimeValue") as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdValidRangeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (e.Item.FindControl("dtpDateTimeValue") as RadDatePicker), (e.Item.FindControl("dtpDateTimeValue") as RadDatePicker));
                    }
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
            //    hdfItemCommandLabelName.Value = pconst_grdValidRangeInformation_Value + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        //Grid New Code
        private void updateNewAttributeFormate()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MClassAttribute_Detail"];
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows.Count; i++)
            {
                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_AttributeFormatTypeID1] = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_AttributeFormatID];
            }
            ViewState["Admin_MClassAttribute_Detail"] = SQL_MyDataSet_Detail_Information;
            grdAttributeInformation.Rebind();
        }

        protected void grdAttributeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (Convert.ToBoolean(ViewState["InfotypeSelected"]) == false)
            {
                ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInfoType);
                e.Canceled = true;
                return;
            }

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                ViewState["Set_Edit_Delete_Column_Attributes"] = true;
                ViewState["Set_Edit_Delete_Column_ValidRange"] = true;

                if ((e.CommandName == RadGrid.UpdateCommandName) || (e.CommandName == RadGrid.PerformInsertCommandName))
                {
                    DataRow[] dr;
                    dr = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Select("Delete = false and AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
                    if ((dr.Length == 0) && (Convert.ToBoolean(ViewState["ValidRange"])))
                    {
                        ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }
                    ViewState["AttributeID"] = 0;
                    ViewState["Attribute_SerialNo"] = 0;
                    ViewState["AttributeFormatTypeID"] = 0;
                    pnlDateRange.Visible = false;
                    pnlNumberRange.Visible = false;
                    ViewState["Attribute_Edit_Flag"] = false;
                    ViewState["ValidRange"] = false;
                    grdValidRangeInformation.Rebind();
                }
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["AttributeID"] = grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeID].Text;
                    ViewState["Attribute_SerialNo"] = grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_SerialNo].Text;
                    ViewState["AttributeFormatTypeID"] = grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeFormatTypeID1].Text;
                    MarkUnmarkDeleteForGrids();
                    grdValidRangeInformation.Rebind();
                }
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
                ViewState["Set_Edit_Delete_Column_Attributes"] = true;
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                        return;
                    }
                    ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
                    ViewState["Attribute_SerialNo"] = (grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_SerialNo]).Text;
                    ViewState["AttributeFormatTypeID"] = (e.Item.IsInEditMode == true ? (grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeFormatTypeID1].Controls[0] as RadNumericTextBox).Text : grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeFormatTypeID1].Text);
                    ViewState["ValidRange"] = (grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Checked;
                    ViewState["AttributeID"] = (grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeID]).Text;
                    ViewState["Attribute_Edit_Flag"] = true;

                    if (
                        Convert.ToByte(ViewState["AttributeFormatTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                        && Convert.ToInt32(ViewState["Attribute_SerialNo"]) != 0 && Convert.ToBoolean(ViewState["ValidRange"]) == true
                        )
                    {
                        pnlDateRange.Visible = true;
                        pnlNumberRange.Visible = false;

                    }
                    else if (
                        Convert.ToByte(ViewState["AttributeFormatTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                        && Convert.ToInt32(ViewState["Attribute_SerialNo"]) != 0 && Convert.ToBoolean(ViewState["ValidRange"]) == true
                        )
                    {
                        pnlDateRange.Visible = false;
                        pnlNumberRange.Visible = true;
                    }
                    else
                    {
                        pnlDateRange.Visible = false;
                        pnlNumberRange.Visible = false;
                    }
                    grdValidRangeInformation.Rebind();
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdAttributeInformation.EditItems.Count != 0) || (grdAttributeInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                        return;
                    }
                    ViewState["AttributeID"] = 0;
                    ViewState["Attribute_SerialNo"] = grdValidRangeInformation.Items.Count;
                    ViewState["AttributeFormatTypeID"] = 0;
                    pnlDateRange.Visible = false;
                    pnlNumberRange.Visible = false;
                    ViewState["Attribute_Edit_Flag"] = true;
                    ViewState["ValidRange"] = false;
                    ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
                    grdValidRangeInformation.Rebind();
                }

                if ((e.CommandName == RadGrid.CancelCommandName))
                {
                    DataRow[] dr;
                    dr = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Select("Delete = false and AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
                    if (e.Item.ItemIndex == -1)
                    {
                        if ((dr.Length != 0) && (Convert.ToBoolean(ViewState["ValidRange"])))
                        {
                            ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                            e.Canceled = true;
                            BL_Common.Grid_Common_Function.Clear_Grid(grdValidRangeInformation);
                            grdValidRangeInformation.Rebind();
                            return;
                        }
                    }
                    else
                    {
                        if ((dr.Length == 0) && (Convert.ToBoolean(ViewState["ValidRange"])))
                        {
                            BL_Common.Grid_Common_Function.Clear_Grid(grdValidRangeInformation);
                            MarkUnmarkDeleteForGrids();
                        }
                    }
                    ViewState["AttributeID"] = 0;
                    ViewState["Attribute_SerialNo"] = 0;
                    ViewState["AttributeFormatTypeID"] = 0;
                    pnlDateRange.Visible = false;
                    pnlNumberRange.Visible = false;
                    ViewState["Attribute_Edit_Flag"] = false;
                    ViewState["ValidRange"] = false;
                    grdValidRangeInformation.Rebind();
                }
            }

            if (e.CommandName == "RowClick")
            {
                if ((grdAttributeInformation.EditItems.Count != 0) || (grdAttributeInformation.MasterTableView.IsItemInserted == true))
                {
                    e.Canceled = true;
                    return;
                }
                if (e.Item.IsInEditMode == false)
                {
                    ViewState["Attribute_SerialNo"] = grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_SerialNo].Text;
                    ViewState["AttributeID"] = (grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeID]).Text;
                    ViewState["AttributeFormatTypeID"] = (e.Item.IsInEditMode == true ? (grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeFormatTypeID1].Controls[0] as RadNumericTextBox).Text : grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_AttributeFormatTypeID1].Text);
                    ViewState["ValidRange"] = (grdAttributeInformation.Items[e.Item.ItemIndex][pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Checked;
                    grdValidRangeInformation.Rebind();
                }
            }
        }

        //Grid New Code
        protected void grdValidRangeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (Convert.ToBoolean(ViewState["InfotypeSelected"]) == false)
            {
                ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInfoType);
                e.Canceled = true;
                return;
            }
            else if ((grdAttributeInformation.EditItems.Count == 0) && (grdAttributeInformation.MasterTableView.IsItemInserted == false))
            {
                ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                e.Canceled = true;
                return;
            }
            else if (
                        ((grdAttributeInformation.EditItems.Count == 0) && (grdAttributeInformation.MasterTableView.IsItemInserted == false))
                        || ((grdAttributeInformation.MasterTableView.IsItemInserted == true) && (Convert.ToBoolean(ViewState["ValidRange"]) == false))
                        || ((grdAttributeInformation.EditItems.Count != 0) && (Convert.ToBoolean(ViewState["ValidRange"]) == false))
                    )
            {
                ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttributeInformation);
                e.Canceled = true;
                return;
            }
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Into_Detail_DataSet(e);
                ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
                grdValidRangeInformation.Rebind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
                grdValidRangeInformation.Rebind();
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
                ViewState["Set_Edit_Delete_Column_Attributes"] = true;                            
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdValidRangeInformation.EditItems.Count != 0) || (grdValidRangeInformation.MasterTableView.IsItemInserted == true) || (bool)ViewState["Attribute_Edit_Flag"] == false || ((bool)ViewState["ValidRange"] == false))
                    {
                        e.Canceled = true;
                    }
                }
                if ((bool)ViewState["Attribute_Edit_Flag"] == false || (Convert.ToBoolean(ViewState["Attribute_Deleted"] == null ? "false" : ViewState["Attribute_Deleted"])) == true)
                {
                    e.Canceled = true;
                }
                ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);
            }
        }

        //Grid New Code
        protected void dsFormattype_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFormattype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_Class_AttributeFormatType, Convert.ToByte(cmbInfoType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInfoType.SelectedValue), objLogin_Information.LoginLanguageID, true);
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MClassAttribute_Detail"];
                    DataRow SQL_New_Updated_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        SQL_New_Updated_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].NewRow();
                    }
                    else
                    {
                        SQL_New_Updated_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, SQL_New_Updated_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }

                    else
                    {
                        //if (Convert.ToBoolean(SQL_New_Updated_Row[pconst_grdAttributeInformation_ValidRange]) == true && Convert.ToByte(cmbInfoType.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Item))
                        //{
                        //    DataSet SQL_MyDataSet_Detail_Information_ValidRange = new DataSet();
                        //    SQL_MyDataSet_Detail_Information_ValidRange = (DataSet)ViewState["Admin_MClassAttribute_ValidRange"];
                        //    DataRow[] MyDataRow_FilteredRows;
                        //    bool varAllDeleted=true;
                        //    MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
                        //    for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                        //    {
                        //        if (Convert.ToBoolean(MyDataRow_FilteredRows[i][pconst_grdValidRangeInformation_Delete]) == false)
                        //        {
                        //            varAllDeleted = false;
                        //        }
                        //        if (varAllDeleted == false)
                        //        {
                        //            ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString() + SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[i][pconst_grdAttributeInformation_Code1]);
                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidRangeInformation);
                        //            e.Canceled = true;
                        //        }
                        //    }
                        //}                        

                        if (Convert.ToByte(cmbInfoType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Item))
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (Convert.ToBoolean(SQL_New_Updated_Row[pconst_grdAttributeInformation_ValidRange]) == false)
                                {
                                    Display_Message_For_Compulsary_Column(pconst_grdAttributeInformation_ValidRange, e.Item.ItemIndex);
                                    e.Canceled = true;
                                }
                            }
                            else
                            {
                                if (Convert.ToBoolean(SQL_New_Updated_Row[pconst_grdAttributeInformation_ValidRange]) == false && Convert.ToBoolean(SQL_New_Updated_Row[pconst_grdAttributeInformation_Delete]) == false)
                                {
                                    Display_Message_For_Compulsary_Column(pconst_grdAttributeInformation_ValidRange, e.Item.ItemIndex);
                                    e.Canceled = true;
                                }
                            }
                        }

                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                SQL_New_Updated_Row[pconst_grdAttributeInformation_Delete] = false;
                                SQL_New_Updated_Row[pconst_grdAttributeInformation_AttributeID] = 0;
                                SQL_New_Updated_Row[pconst_grdAttributeInformation_SerialNo] = grdAttributeInformation.Items.Count;
                                ViewState["Attribute_SerialNo"] = grdAttributeInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows.Add(SQL_New_Updated_Row);

                                ViewState["Admin_MClassAttribute_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdAttributeInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows.Count;
                            }
                            else
                            {
                                SQL_New_Updated_Row[pconst_grdAttributeInformation_Edit] = true;
                                ViewState["Admin_MClassAttribute_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAttributeInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MClassAttribute_Detail"];
                    ViewState["Attribute_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[e.Item.ItemIndex][pconst_grdAttributeInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[e.Item.ItemIndex][pconst_grdAttributeInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_AttributeDetail].Rows[e.Item.ItemIndex][pconst_grdAttributeInformation_Delete]);
                    ViewState["Admin_MClassAttribute_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdAttributeInformation_Code)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttributeInformation, varItemIndex, pconst_grdAttributeInformation_Code); 
                }
                if (varColumnUniqueName == pconst_grdAttributeInformation_Description)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttributeInformation, varItemIndex, pconst_grdAttributeInformation_Description);
                }
                if (varColumnUniqueName == pconst_grdAttributeInformation_AttributeFormatTypeID)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttributeInformation, varItemIndex, pconst_grdAttributeInformation_AttributeFormatTypeID);
                }
                if (varColumnUniqueName == pconst_grdAttributeInformation_ValidRange)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAttributeInformation, varItemIndex, pconst_grdAttributeInformation_ValidRange);
                }
                if (varColumnUniqueName == pconst_grdValidRangeInformation_CharValue)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdValidRangeInformation, varItemIndex, pconst_grdValidRangeInformation_Value);
                }
                if (varColumnUniqueName == pconst_grdValidRangeInformation_CharValue1)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdValidRangeInformation, varItemIndex, pconst_grdValidRangeInformation_Value);
                }
                if (varColumnUniqueName == pconst_grdValidRangeInformation_DateValue)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdValidRangeInformation, varItemIndex, pconst_grdValidRangeInformation_Value);
                }
                if (varColumnUniqueName == pconst_grdValidRangeInformation_NumberValue)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdValidRangeInformation, varItemIndex, pconst_grdValidRangeInformation_Value);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void cmbInfoType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Convert.ToByte(cmbInfoType.SelectedValue) != 0)
            {
                //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFormattype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_class_attributeformattype, Convert.ToByte(cmbInfoType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInfoType.SelectedValue), objLogin_Information.LoginLanguageID, true);
                ViewState["Attribute_SerialNo"] = 0;
                ViewState["InfotypeSelected"] = true;
                (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Rows.Clear();
                grdValidRangeInformation.DataSource = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet);
                grdValidRangeInformation.DataBind();

                Set_Grid_Value_From_DataSet(false);
                Set_Grid_Value_From_DataSet_ValidRange(false);

                if (cmbInfoType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Document).ToString())
                {
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_MultiSite]).Visible = true;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Multipage]).Visible = true;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo]).Visible = true;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_AttributeFormatTypeID]).Visible = false;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ValidRange]).Visible = false;
                }
                else
                {
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_AttributeFormatTypeID]).Visible = true;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ValidRange]).Visible = true;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_MultiSite]).Visible = false;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_Multipage]).Visible = false;
                    (grdAttributeInformation.Columns[pconst_grdAttributeInformation_ColIndex_ConsiderRecordInfo]).Visible = false;
                }

                //Grid New Code
                ViewState["Set_Edit_Delete_Column_Attributes"] = true;
                ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
                ViewState["AttributeFormatTypeID"] = "";
                ViewState["Attribute_Edit_Flag"] = false;
                ViewState["ValidRange"] = false;
                txtFromNumber.Text = "";
                txtToNumber.Text = "";
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                pnlDateRange.Visible = false;
                pnlNumberRange.Visible = false;

            }
            else
            {
                ViewState["Set_Edit_Delete_Column_Attributes"] = false;
                ViewState["Set_Edit_Delete_Column_ValidRange"] = false;
                ViewState["ValidRange"] = false;
                ViewState["AttributeFormatTypeID"] = "";
                ViewState["Attribute_Edit_Flag"] = false;
                ViewState["Attribute_SerialNo"] = 0;
                ViewState["InfotypeSelected"] = false;
                (ViewState["Admin_MClassAttribute_Detail"] as DataSet).Tables[0].Rows.Clear();
                ViewState["Admin_MClassAttribute_Detail_Original"] = (ViewState["Admin_MClassAttribute_Detail"] as DataSet).Copy();

                (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Rows.Clear();
                ViewState["Admin_MClassAttribute_ValidRange_Original"] = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Copy();
                grdAttributeInformation.DataSource = (ViewState["Admin_MClassAttribute_Detail"] as DataSet);
                grdAttributeInformation.VirtualItemCount = (ViewState["Admin_MClassAttribute_Detail"] as DataSet).Tables[0].Rows.Count;
                grdValidRangeInformation.DataSource = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet);
                grdAttributeInformation.DataBind();
                grdValidRangeInformation.DataBind();
            }
            ViewState["Attribute_Deleted"] = false;
            BL_Common.Grid_Common_Function.Clear_Grid(grdAttributeInformation);
            BL_Common.Grid_Common_Function.Clear_Grid(grdValidRangeInformation);
        }

        //Grid New Code
        protected void chkValidRange_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem editedItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            ViewState["ValidRange"] = (sender as CheckBox).Checked;
            if ((sender as CheckBox).Checked)
            {
                ViewState["AttributeID"] = (editedItem[pconst_grdAttributeInformation_AttributeID].Controls[0] as RadNumericTextBox).Text;
                if (editedItem.ItemIndex == -1)
                {
                    ViewState["Attribute_SerialNo"] = grdAttributeInformation.Items.Count;
                }
                else
                {
                    ViewState["Attribute_SerialNo"] = (editedItem[pconst_grdAttributeInformation_SerialNo].Controls[0] as RadNumericTextBox).Text;
                }
                //ViewState["AttributeFormatTypeID"] = (editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID1].Controls[0] as RadComboBox).SelectedValue; 
                //ViewState["Attribute_Edit_Flag"] = true;
            }
            else
            {
                DataRow[] dr;
                dr = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Select("Delete = false and AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
                if (dr.Length != 0)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    (sender as CheckBox).Checked = true;
                    ViewState["ValidRange"] = true;
                    //grdValidRangeInformation.Rebind();
                    return;
                }
            }
            if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number) && Convert.ToBoolean(ViewState["ValidRange"]) == true)
            {
                pnlDateRange.Visible = false;
                pnlNumberRange.Visible = true;
            }

            else if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date) && Convert.ToBoolean(ViewState["ValidRange"]) == true)
            {
                pnlDateRange.Visible = true;
                pnlNumberRange.Visible = false;
            }
            else
            {
                pnlDateRange.Visible = false;
                pnlNumberRange.Visible = false;
            }
            ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
            grdValidRangeInformation.Rebind();
        }

        protected void grdAttributeInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbAttributeFormatType_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkValidRange_CheckedChanged);
            }
        }

        //Grid New Code
        private void cmbAttributeFormatType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            GridEditableItem editedItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            if (ViewState["AttributeFormatTypeID"].ToString() != (editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue)
            {
                DataRow[] dr;
                dr = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
                if (dr.Length != 0)
                {
                    ajxmngr.Alert((ViewState["Admin_MClassAttribute_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    (editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue = ViewState["AttributeFormatTypeID"].ToString();
                    //grdValidRangeInformation.Rebind();
                    return;
                }
            }
            if (Convert.ToByte((editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                ViewState["AttributeFormatTypeID"] = (editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue;

                if (Convert.ToByte((editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Boolean))
                {
                    (editedItem[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Enabled = false;
                    (editedItem[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Checked = false;
                }
                else
                {
                    (editedItem[pconst_grdAttributeInformation_ValidRange].Controls[0] as CheckBox).Enabled = true;
                }

                (editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID1].Controls[0] as RadNumericTextBox).Text = (editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue;
            }
            else
            {
                editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID1].Text = (editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue;
            }


            if (Convert.ToByte((editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number) && Convert.ToBoolean(ViewState["ValidRange"]) == true)
            {
                pnlDateRange.Visible = false;
                pnlNumberRange.Visible = true;
            }

            else if (Convert.ToByte((editedItem[pconst_grdAttributeInformation_AttributeFormatTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date) && Convert.ToBoolean(ViewState["ValidRange"]) == true)
            {
                pnlDateRange.Visible = true;
                pnlNumberRange.Visible = false;
            }
            else
            {
                pnlDateRange.Visible = false;
                pnlNumberRange.Visible = false;
            }
        }

        private void Set_ValidRange_Grid_Control_Value_From_DataSet()
        {
            byte varAttributeFormatTypeID;

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MClassAttribute_ValidRange"];

            DataRow[] SQL_Filtered_Rows;
            SQL_Filtered_Rows = SQL_MyDataSet_Detail_Information.Tables[0].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < grdValidRangeInformation.Items.Count; i++)
                {
                    varAttributeFormatTypeID = Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString());
                    if (grdValidRangeInformation.Items[i].IsInEditMode == true)
                    {
                        if (varAttributeFormatTypeID != 0)
                        {
                            if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                            {
                                (grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_Value].FindControl("txtCharValue") as RadTextBox).Text = SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_CharValue].ToString();
                                (grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_Value].FindControl("txtCharValue1") as RadTextBox).Text = SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_CharValue1].ToString();
                            }
                            if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                            {
                                (grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_Value].FindControl("txtNumberValue") as RadNumericTextBox).Text = SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_NumberValue].ToString();
                            }
                            if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                            {
                                (grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_Value].FindControl("dtpDateTimeValue") as RadDatePicker).SelectedDate = (SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_DateValue].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_DateValue].ToString()));
                            }
                        }
                    }
                    else
                    {
                        if (varAttributeFormatTypeID != 0)
                        {
                            if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character))
                            {
                                grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_Value].Text = SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_CharValue].ToString();
                                grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_Value1].Text = SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_CharValue1].ToString();
                            }
                            if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number))
                            {
                                grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_Value].Text = SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_NumberValue].ToString();
                            }
                            if (varAttributeFormatTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date))
                            {
                                grdValidRangeInformation.Items[i][pconst_grdValidRangeInformation_Value].Text = SQL_Filtered_Rows[i][pconst_grdValidRangeInformation_DateValue].ToString();
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
        }

        #region Update_Into_Detail_DataSet
        //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet(GridCommandEventArgs e)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MClassAttribute_ValidRange"];

            DataRow[] SQL_Filtered_Rows;
            SQL_Filtered_Rows = SQL_MyDataSet_Detail_Information.Tables[0].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow SQL_New_Updated_Row;
            if (e.CommandName == RadGrid.DeleteCommandName)
            {
                SQL_Filtered_Rows[e.Item.ItemIndex][pconst_grdValidRangeInformation_Delete] = !Convert.ToBoolean(SQL_Filtered_Rows[e.Item.ItemIndex][pconst_grdValidRangeInformation_Delete]);
            }
            if ((e.CommandName == RadGrid.PerformInsertCommandName) || (e.CommandName == RadGrid.UpdateCommandName))
            {
                try
                {
                    if (e.CommandName == RadGrid.PerformInsertCommandName)
                    {
                        SQL_New_Updated_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        SQL_New_Updated_Row = SQL_Filtered_Rows[e.Item.ItemIndex];
                        SQL_New_Updated_Row[pconst_grdValidRangeInformation_Edit] = true;
                    }

                    if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                    {
                        if ((e.Item.FindControl("txtCharValue") as RadTextBox).Text == "")
                        {
                            Display_Message_For_Compulsary_Column(pconst_grdValidRangeInformation_CharValue, e.Item.ItemIndex);
                            e.Canceled = true;
                        }
                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            if ((e.Item.FindControl("txtCharValue1") as RadTextBox).Text == "")
                            {
                                Display_Message_For_Compulsary_Column(pconst_grdValidRangeInformation_CharValue1, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                        }
                        if (e.Canceled == false)
                        {
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_CharValue] = (e.Item.FindControl("txtCharValue") as RadTextBox).Text;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_CharValue1] = (e.Item.FindControl("txtCharValue1") as RadTextBox).Text;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_DateValue] = objLogin_Information.NullDate;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_NumberValue] = 0;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_BitValue] = false;
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdValidRangeInformation.Items.Count + " );", true);
                        }
                        
                    }
                    else if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                    {
                        if ((e.Item.FindControl("dtpDateTimeValue") as RadDatePicker).SelectedDate == null)
                        {
                            Display_Message_For_Compulsary_Column(pconst_grdValidRangeInformation_DateValue, e.Item.ItemIndex);
                            e.Canceled = true;
                        }

                        if (e.Canceled == false)
                        {
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_DateValue] = Convert.ToDateTime((e.Item.FindControl("dtpDateTimeValue") as RadDatePicker).SelectedDate);
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_CharValue] = "";
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_CharValue1] = "";
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_NumberValue] = 0;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_BitValue] = false;
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdValidRangeInformation.Items.Count + " );", true);
                        }

                    }
                    else if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                    {
                        if ((e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Text == "" || (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            Display_Message_For_Compulsary_Column(pconst_grdValidRangeInformation_DateValue, e.Item.ItemIndex);
                            e.Canceled = true;
                        }

                        if (e.Canceled == false)
                        {
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_NumberValue] = (e.Item.FindControl("txtNumberValue") as RadNumericTextBox).Text;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_CharValue] = "";
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_CharValue1] = "";
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_DateValue] = objLogin_Information.NullDate;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_BitValue] = false;
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdValidRangeInformation.Items.Count + " );", true);
                        }
                    }
                    if (e.CommandName == RadGrid.PerformInsertCommandName)
                    {
                        if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Character)
                        {
                            if (SQL_New_Updated_Row[pconst_grdValidRangeInformation_CharValue].ToString() == "")
                            {
                                Display_Message_For_Compulsary_Column(pconst_grdValidRangeInformation_CharValue, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                            {
                                if (SQL_New_Updated_Row[pconst_grdValidRangeInformation_CharValue1].ToString() == "")
                                {
                                    Display_Message_For_Compulsary_Column(pconst_grdValidRangeInformation_CharValue1, e.Item.ItemIndex);
                                    e.Canceled = true;
                                }
                            }
                        }
                        if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                        {
                            if (SQL_New_Updated_Row[pconst_grdValidRangeInformation_NumberValue].ToString() == "" || SQL_New_Updated_Row[pconst_grdValidRangeInformation_NumberValue].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                Display_Message_For_Compulsary_Column(pconst_grdValidRangeInformation_NumberValue, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                        }
                        if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                        {
                            if (SQL_New_Updated_Row[pconst_grdValidRangeInformation_DateValue] == DBNull.Value)
                            {
                                Display_Message_For_Compulsary_Column(pconst_grdValidRangeInformation_DateValue, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                        }
                        if (e.Canceled == false)
                        {
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_AttributeID] = 0;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_AttributeValidRangeID] = 0;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(SQL_New_Updated_Row);
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_Edit] = false;
                            SQL_New_Updated_Row[pconst_grdValidRangeInformation_Delete] = false;
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdValidRangeInformation.Items.Count + " );", true);
                        }
                    }
                    SQL_New_Updated_Row[pconst_grdValidRangeInformation_AttributeSerialNo] = Convert.ToInt32(ViewState["Attribute_SerialNo"]);
                    SQL_New_Updated_Row[pconst_grdValidRangeInformation_AttributeID] = Convert.ToInt32(ViewState["AttributeID"]);
                    ViewState["Admin_MClassAttribute_ValidRange"] = SQL_MyDataSet_Detail_Information;
                    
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
            }
            return returnVal;
        }

        #endregion

        protected void btnAddValidRange_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((grdValidRangeInformation.EditItems.Count != 0) || (grdValidRangeInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                return;
            }
            DataRow SQL_New_Row;
            DataSet SQL_MyDataSet_Detail_Information;

            SQL_MyDataSet_Detail_Information = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet);
            if ((txtFromNumber.Text != "" && txtToNumber.Text != "") || (dtpFromDate.SelectedDate != null && dtpToDate.SelectedDate != null))
            {
                if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Date)
                {
                    for (DateTime i = Convert.ToDateTime(dtpFromDate.SelectedDate); i <= Convert.ToDateTime(dtpToDate.SelectedDate); )
                    {
                        SQL_New_Row = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].NewRow();

                        SQL_New_Row[pconst_grdValidRangeInformation_DateValue] = Convert.ToDateTime(i.Date);
                        SQL_New_Row[pconst_grdValidRangeInformation_CharValue] = "";
                        SQL_New_Row[pconst_grdValidRangeInformation_CharValue1] = "";
                        SQL_New_Row[pconst_grdValidRangeInformation_NumberValue] = 0;
                        SQL_New_Row[pconst_grdValidRangeInformation_BitValue] = false;
                        SQL_New_Row[pconst_grdValidRangeInformation_AttributeSerialNo] = Convert.ToInt32(ViewState["Attribute_SerialNo"]);
                        SQL_New_Row[pconst_grdValidRangeInformation_AttributeID] = Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString());
                        SQL_New_Row[pconst_grdValidRangeInformation_AttributeValidRangeID] = 0;
                        SQL_New_Row[pconst_grdValidRangeInformation_Delete] = false;
                        SQL_New_Row[pconst_grdValidRangeInformation_Edit] = false;
                        i = i.AddDays(1);
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(SQL_New_Row);
                    }
                }
                else if (Convert.ToByte(ViewState["AttributeFormatTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeFormatTypeID"].ToString()) == (byte)BL_Common.Common.Enum_Auto_Admin_Class_AttributeFormatType.DT_Number)
                {
                    for (int i = Convert.ToInt32(txtFromNumber.Text); i <= Convert.ToInt32(txtToNumber.Text); i++)
                    {
                        SQL_New_Row = (ViewState["Admin_MClassAttribute_ValidRange"] as DataSet).Tables[0].NewRow();

                        SQL_New_Row[pconst_grdValidRangeInformation_DateValue] = objLogin_Information.NullDate;
                        SQL_New_Row[pconst_grdValidRangeInformation_CharValue] = "";
                        SQL_New_Row[pconst_grdValidRangeInformation_CharValue1] = "";
                        SQL_New_Row[pconst_grdValidRangeInformation_NumberValue] = i;
                        SQL_New_Row[pconst_grdValidRangeInformation_BitValue] = false;
                        SQL_New_Row[pconst_grdValidRangeInformation_AttributeSerialNo] = Convert.ToInt32(ViewState["Attribute_SerialNo"]);
                        SQL_New_Row[pconst_grdValidRangeInformation_AttributeID] = Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"]);
                        SQL_New_Row[pconst_grdValidRangeInformation_AttributeValidRangeID] = 0;
                        SQL_New_Row[pconst_grdValidRangeInformation_Delete] = false;
                        SQL_New_Row[pconst_grdValidRangeInformation_Edit] = false;
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(SQL_New_Row);
                    }
                }
                //(ViewState["Admin_MClassAttribute_Detail"] as DataSet).Tables[0].Rows[Convert.ToInt32(ViewState["AttributeRowIndex"])][pconst_grdAttributeInformation_Edit] = true;
            }
            ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
            ViewState["Admin_MClassAttribute_ValidRange"] = SQL_MyDataSet_Detail_Information;
            grdValidRangeInformation.Rebind();
        }

        private void MarkUnmarkDeleteForGrids()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_MClassAttribute_ValidRange"];
                DataRow[] dr;
                dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("AttributeID=" + Convert.ToInt32(ViewState["AttributeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AttributeID"].ToString()) + " and  AttributeSerialNo = " + Convert.ToInt32(ViewState["Attribute_SerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Attribute_SerialNo"].ToString()));
                for (int i = 0; i < dr.Length; i++)
                {
                    dr[i][pconst_grdValidRangeInformation_Delete] = Convert.ToBoolean(ViewState["Attribute_Deleted"]);
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["Admin_MClassAttribute_ValidRange"] = SQL_MyDataSet_Detail_Information;
                ViewState["Set_Edit_Delete_Column_ValidRange"] = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }

        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
