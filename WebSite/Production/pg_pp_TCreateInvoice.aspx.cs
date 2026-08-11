using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TCreateInvoice : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdCreateInvoice_Select = "Select";
        const string pconst_grdCreateInvoice_JobEntryID = "JobEntryID";
        const string pconst_grdCreateInvoice_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdCreateInvoice_CustomerID = "CustomerID";
        const string pconst_grdCreateInvoice_CustomerCode = "CustomerCode";
        const string pconst_grdCreateInvoice_Customer = "Customer";
        const string pconst_grdCreateInvoice_DeliveryModeID = "DeliveryModeID";
        const string pconst_grdCreateInvoice_DeliveryMode = "DeliveryMode";
        const string pconst_grdCreateInvoice_DeliveryBoyEmployeeID = "DeliveryBoyEmployeeID";
        const string pconst_grdCreateInvoice_DeliveryBoyEmployeeCode = "DeliveryBoyEmployeeCode";
        const string pconst_grdCreateInvoice_DeliveryBoyEmployee = "DeliveryBoyEmployee";
        const string pconst_grdCreateInvoice_ProductID = "ProductID";
        const string pconst_grdCreateInvoice_ProductCode = "ProductCode";
        const string pconst_grdCreateInvoice_Product = "Product";
        const string pconst_grdCreateInvoice_JobDesignID = "JobDesignID";
        const string pconst_grdCreateInvoice_JobDesignCode = "JobDesignCode@";
        const string pconst_grdCreateInvoice_JobDesign = "JobDesign$";
        const string pconst_grdCreateInvoice_CourierID = "CourierID";
        const string pconst_grdCreateInvoice_CourierCode = "CourierCode";
        const string pconst_grdCreateInvoice_Courier = "Courier";
        const string pconst_grdCreateInvoice_TrackingNo = "TrackingNo";
        const string pconst_grdCreateInvoice_MobileNumber = "MobileNumber";
        const string pconst_grdCreateInvoice_Remark = "Remark";
        const string pconst_grdCreateInvoice_Remark1 = "Remark1";



        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, true, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataSet_Detail_Adapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varCustomerCode = "";
            try
            {
                ViewState["CustomerCode"] = "";
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCreateInvoice);

                    Session["CreateInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["CreateInvoice_Detail_Original"] = (Session["CreateInvoice_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.CreateInvoice_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToDateTime(objLogin_Information.NullDate));

                    Session["CreateInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["CreateInvoice_Detail_Original"] = (Session["CreateInvoice_Detail"] as DataSet).Copy();
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BlockDelivery"]) == true)
                            {
                                if (varCustomerCode == "")
                                {
                                    varCustomerCode += (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerCode"]).ToString();
                                }
                                else
                                {
                                    if (varCustomerCode.IndexOf((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerCode"]).ToString()) == -1)
                                    {
                                        varCustomerCode += "," + (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerCode"]).ToString();
                                    }
                                }
                            }
                        }
                    }

                    //string str = varCustomerCode;
                    //List<string> uniques = str.Split(',').Reverse().Distinct().ToList();
                    //string newStr = string.Join(",", uniques);

                    if (varCustomerCode != "")
                    {
                        //ajxmngr.Alert(varCustomerCode + "\n This Customer is blocked for delivery kindly contact admin ");
                        ajxmngr.Alert("Following Customer(s) have been blocked for delivery.System will not generate invoice.kindly contact admin.\n" + varCustomerCode);
                        //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        ViewState["CustomerCode"] = varCustomerCode;
                    }
                    DataTable dt;
                    string[] arr = new string[1];
                    arr[0] = "CustomerCode";
                    string[] excludeStatus = varCustomerCode.Split(',');
                    dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);
                    if (dt.Rows.Count == excludeStatus.Length && varCustomerCode != "")
                    {
                        btnProcess.Enabled = false;
                    }
                    else
                    {
                        btnProcess.Enabled = true;
                    }
                    if ((Session["CreateInvoice_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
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

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {

                if (Search_Detail_Information(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCreateInvoice.VirtualItemCount = (Session["CreateInvoice_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdCreateInvoice.DataSource = (DataSet)Session["CreateInvoice_Detail"];
                    grdCreateInvoice.DataBind();
                    ViewState["CreateInvoice_Edit_Row"] = true;


                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvdtpTransactiondate.ErrorMessage = (ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqftxtnumber.ErrorMessage = (ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfOrg.ErrorMessage = (ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvcmbDeliverymode.ErrorMessage = (ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliverBoyCode, txtDeliverBoyCode.ID, imgbtnDeliveryboyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtDefaultcourierCode, txtDefaultcourierCode.ID, imgbtnDefaultcourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch, hlnkHelp);
        }

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliverymode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Savingvalidation

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)(Session["CreateInvoice_Detail"]);
            try
            {


                if (Convert.ToDateTime(dtpTransactiondate.SelectedDate) > (objLogin_Information.ServerDate.Date))
                {
                    ajxmngr.Alert((ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactiondate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["CreateInvoice_Detail"] as DataSet).Tables[0], pconst_grdCreateInvoice_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCreateInvoice);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_Select]) == true)
                    {
                        if (((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_CourierID]).ToString() == "" || (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_CourierID]).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) || ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeID]).ToString() == "" || (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeID]).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                        {
                            if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryModeID]).ToString() == "" || (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryModeID]).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                ajxmngr.Alert((ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreateInvoice, i, pconst_grdCreateInvoice_CourierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }


                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryModeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.Courier))
                        {
                            if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_CourierID]).ToString() == "" || (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_CourierID]).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                ajxmngr.Alert((ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreateInvoice, i, pconst_grdCreateInvoice_CourierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryModeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.DeliveryBoy))
                        {
                            if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeID]).ToString() == "" || (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeID]).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                ajxmngr.Alert((ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreateInvoice, i, pconst_grdCreateInvoice_DeliveryBoyEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }


        #endregion

        #region Grid TextChange

        //protected void txtProductcode_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow;
        //    string[] varItemIndex = hdfSearchComponent.Value.Split(',');
        //    if (hdfSearchComponent.Value != "")
        //    {
        //        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCreateInvoice_ProductCode.ToString()), out My_DataRow);
        //        ViewState["SearchComponentButtonClicked"] = false;

        //        (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //        (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //        (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    }
        //}

        //protected void txtJobDesignCode_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow;
        //    string[] varItemIndex = hdfSearchComponent.Value.Split(',');
        //    if (hdfSearchComponent.Value != "")
        //    {
        //        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCreateInvoice_JobDesignCode.ToString()), out My_DataRow);
        //        ViewState["SearchComponentButtonClicked"] = false;
        //        (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //        (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //        (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_JobDesign].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    }
        //}
        protected void txtDeliverBoyCodeGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCreateInvoice_DeliveryBoyEmployeeCode.ToString()), out My_DataRow
                     , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                ViewState["SearchComponentButtonClicked"] = false;
                (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
        }
        protected void txtDefaultcourierCodeGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, (sender as TextBox).Text.Trim(), true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCreateInvoice_CourierCode.ToString()), out My_DataRow);
                ViewState["SearchComponentButtonClicked"] = false;
                (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdCreateInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
        }



        #endregion

        #region Component Search

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode__TextChanged(sender, e);
        }

        protected void imgbtnDeliveryboy_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliverBoyCode_TextChanged(sender, e);
        }
        protected void imgbtnDefaultcourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDefaultcourierCode_TextChanged(sender, e);
        }
        #endregion

        #region Text Change

        protected void txtDefaultcourierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtDefaultcourierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultcourierCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDefaultcourier.Value = My_DataRow["ID"].ToString();
            txtDefaultcourierCode.Text = My_DataRow["Code"].ToString();
            txtDefaultcourierdiscription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultcourierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtdefaulttrack);
            }
        }

        protected void txtDeliverBoyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliverBoyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliverBoyCode.ID, out My_DataRow
                 , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            ViewState["ImageButtonClicked"] = false;
            hdfdeliveryboyID.Value = My_DataRow["ID"].ToString();
            txtDeliverBoyCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryboy.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtdefaulttrack);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void txtOrganizationUnitCode__TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (txtOrganizationUnitCode.Text != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                  objLogin_Information.LoginOrganizationUnitID, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtTransactionnumber.Text = BL_Common.Form_Common_Method.Get_LastTransactionNumber(Session, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch)).ToString();

                }
                else
                {

                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryprifx);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Auto_Fill

        protected void Auto_Fill(int Rowindex, bool varselect)
        {
            if ((grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked == true)
            {
                if (Convert.ToByte(cmbDeliverymode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.Courier) && (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked == true && (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).Text == "" && (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = hdfDefaultcourier.Value;
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).Text = txtDefaultcourierCode.Text;
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).Text = txtDefaultcourierdiscription.Text;
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_TrackingNo].Controls[0] as TextBox).Text = txtdefaulttrack.Text;
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.Courier).ToString();
                }
                else if (Convert.ToByte(cmbDeliverymode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.DeliveryBoy) && (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked == true && (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text == "" && (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = hdfdeliveryboyID.Value;
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = txtDeliverBoyCode.Text;
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = txtDeliveryboy.Text;
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_TrackingNo].Controls[0] as TextBox).Text = txtdefaulttrack.Text;
                    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.DeliveryBoy).ToString();
                }
                //else 
                //{
                //    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = "";
                //    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).Text = "";
                //    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).Text = "";
                //    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                //    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
                //    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = "";
                //    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_TrackingNo].Controls[0] as TextBox).Text = "";
                //    (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = "";

                //}
            }
            else
            {
                (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = "";
                (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_TrackingNo].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[Rowindex][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = "";
            }
        }

        #endregion

        private void SetSelectColumn1()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["CreateInvoice_Detail"] as DataSet;
            for (int i = 0; i < grdCreateInvoice.MasterTableView.Items.Count; i++)
            {
                (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_Select]);
            }

        }

        protected void grdCreateInvoice_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CreateInvoice_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdCreateInvoice.Items.Count; i++)
                {
                    if (i < grdCreateInvoice.Items.Count)
                    {
                        grdCreateInvoice.Items[i].Edit = true;
                    }
                }
                grdCreateInvoice.Rebind();
                SetSelectColumn1();
                ViewState["CreateInvoice_Edit_Row"] = false;
            }
        }

        protected void Set_login_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            dtpTransactiondate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                   objLogin_Information.LoginOrganizationUnitID, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtTransactionnumber.Text = BL_Common.Form_Common_Method.Get_LastTransactionNumber(Session, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch)).ToString();

                }
                else
                {

                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
            }

        }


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
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        ajxmngr.Alert("Create Invoice Batch is available only for 'Organization Unit' Login");
                        lblMessage.Text = "Create Invoice Batch is available only for 'Organization Unit' Login";
                        btnGetDetail.Visible = false;
                        return;
                    }

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    //foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
                    //{
                    //   // System.Windows.Forms.MessageBox.Show(printer);
                    //    RadComboBoxItem itm = new RadComboBoxItem();
                    //    itm.Text = printer;
                    //    itm.Value = printer;
                    //    cmbPrinter.Items.Add(itm);
                    //}
                    ViewState["CustomerCode"] = "";
                    Set_login_Control();
                    Set_Validator_Error_Message();
                    ViewState["CreateInvoice_Edit_Row"] = true;
                    Set_Grid_Value_From_DataSet(true);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                    //French Language - 24/10/2017               


                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmBulkdelivery);

                    // BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmBulkdelivery, 3118, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryprifx);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void cmbDeliverymode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbDeliverymode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.Courier))
            {
                txtDefaultcourierCode.ReadOnly = false;
                imgbtnDefaultcourier.Enabled = true;
                txtDeliverBoyCode.ReadOnly = true;
                txtdefaulttrack.ReadOnly = false;
                imgbtnDeliveryboyCode.Enabled = false;
                SearchDefaultCourier();
                if (txtDeliverBoyCode.Text != "")
                {
                    txtDeliverBoyCode.Text = "";
                    txtDeliveryboy.Text = "";
                    txtTransNo.Text = "";
                    txtdefaulttrack.Text = "";
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultcourierCode);
            }
            else if (Convert.ToByte(cmbDeliverymode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.DeliveryBoy))
            {
                txtDefaultcourierCode.ReadOnly = true;
                imgbtnDefaultcourier.Enabled = false;
                txtDeliverBoyCode.ReadOnly = false;
                imgbtnDeliveryboyCode.Enabled = true;
                txtdefaulttrack.ReadOnly = true;
                if (txtDefaultcourierCode.Text != "")
                {
                    txtDefaultcourierCode.Text = "";
                    txtDefaultcourierdiscription.Text = "";
                    txtdefaulttrack.Text = "";
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliverBoyCode);
            }
            else
            {
                txtDefaultcourierCode.ReadOnly = true;
                imgbtnDefaultcourier.Enabled = false;
                txtdefaulttrack.ReadOnly = true;
                txtDeliverBoyCode.ReadOnly = true;
                imgbtnDeliveryboyCode.Enabled = false;
                if (txtDefaultcourierCode.Text != "")
                {
                    txtDefaultcourierCode.Text = "";
                    txtDefaultcourierdiscription.Text = "";
                    txtdefaulttrack.Text = "";
                }
                if (txtDeliverBoyCode.Text != "")
                {
                    txtDeliverBoyCode.Text = "";
                    txtDeliveryboy.Text = "";
                    txtTransNo.Text = "";
                    txtdefaulttrack.Text = "";

                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverymode);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToString(hdfOrganizationUnitID.Value) != "" && hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Grid_Value_From_DataSet(false);
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_CreateInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        //private Hashtable groupHeadersText;
        private Hashtable GroupHeadersText
        {
            get
            {
                if (ViewState["groups"] == null)
                {
                    ViewState["groups"] = new Hashtable();
                }
                return (Hashtable)ViewState["groups"];
            }
            set
            {
                ViewState["groups"] = value;
            }
        }

        private void CreateHeaderControls(GridItemEventArgs e)
        {
            if (e.Item is GridGroupHeaderItem)
            {
                GridGroupHeaderItem item = e.Item as GridGroupHeaderItem;

                GridGroupByExpression gbx = new GridGroupByExpression();
                CheckBox check = new CheckBox();
                Label lbl = new Label();
                Label lbl1 = new Label();
                check.ID = "CheckAll";
                lbl.ID = "lbltest";
                lbl1.ID = "lblDataValue";
                TextBox txtEmployee = new TextBox();
                if (item.DataCell.Text != "&nbsp;")
                {
                    if (GroupHeadersText.ContainsKey(item.GroupIndex))
                    {
                        GroupHeadersText[item.GroupIndex] = item.DataCell.Text;
                    }
                    else
                    {
                        GroupHeadersText.Add(item.GroupIndex, item.DataCell.Text);
                    }
                }
                if (GroupHeadersText.ContainsKey(item.GroupIndex))
                {
                    check.Text = "";
                    lbl1.Text = " " + GroupHeadersText[item.GroupIndex].ToString();

                }
                check.AutoPostBack = true;
                check.CheckedChanged += new EventHandler(check_CheckedChanged);
                item.DataCell.Controls.Add(check);
                item.DataCell.Controls.Add(lbl);
                item.DataCell.Controls.Add(lbl1);
                // item.DataCell.Controls.Add(txtEmployee);
            }
        }

        private void check_CheckedChanged(object sender, EventArgs e)
        {
            GridGroupHeaderItem item = (sender as CheckBox).NamingContainer as GridGroupHeaderItem;

            GridItem[] dataItems = item.GetChildItems();
            CheckBox check = item.FindControl("CheckAll") as CheckBox;
            for (int i = 0; i < dataItems.Length; i++)
            {
                if (check.Checked == true)
                {
                    (grdCreateInvoice.Items[dataItems[i].ItemIndex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked = check.Checked;
                    if (check.Checked == true || (grdCreateInvoice.Items[dataItems[i].ItemIndex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked == true)
                    {
                        Auto_Fill(dataItems[i].ItemIndex, check.Checked);
                    }
                }

                else
                {

                    (grdCreateInvoice.Items[dataItems[i].ItemIndex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked = check.Checked;
                    Auto_Fill(dataItems[i].ItemIndex, check.Checked);

                }
            }

            //}
        }

        protected void grdCreateInvoice_ToggleRowSelection(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked == false)
            {
                GridItem[] groupHeaders = grdCreateInvoice.MasterTableView.GetItems(GridItemType.GroupHeader);
                foreach (GridGroupHeaderItem item in groupHeaders)
                {
                    GridItem[] dataItems = item.GetChildItems();
                    CheckBox check = item.FindControl("CheckAll") as CheckBox;

                    for (int i = 0; i < dataItems.Length; i++)
                    {
                        if ((grdCreateInvoice.Items[dataItems[i].ItemIndex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked == false)
                        {
                            check.Checked = false;
                            Auto_Fill(dataItems[i].ItemIndex, (sender as CheckBox).Checked);
                        }
                    }

                }
            }
            else
            {
                GridItem[] groupHeaders = grdCreateInvoice.MasterTableView.GetItems(GridItemType.GroupHeader);
                foreach (GridGroupHeaderItem item in groupHeaders)
                {
                    GridItem[] dataItems = item.GetChildItems();
                    CheckBox check = item.FindControl("CheckAll") as CheckBox;

                    for (int i = 0; i < dataItems.Length; i++)
                    {
                        if ((grdCreateInvoice.Items[dataItems[i].ItemIndex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked == true)
                        {
                            Auto_Fill(dataItems[i].ItemIndex, (sender as CheckBox).Checked);
                        }
                    }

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

            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                if (txtOrganizationUnitCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverymode);
                }
            }
        }

        protected void Clear_Page_Control()
        {
            cmbDeliverymode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            hdfDefaultcourier.Value = "";
            txtDefaultcourierCode.Text = "";
            txtDefaultcourierdiscription.Text = "";
            txtdefaulttrack.Text = "";
            txtDeliverBoyCode.Text = "";
            txtTransNo.Text = "";
            hdfdeliveryboyID.Value = "";
            txtDeliveryboy.Text = "";
            txtTransactionnumber.Text = BL_Common.Form_Common_Method.Get_LastTransactionNumber(Session, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch)).ToString();
            ViewState["CustomerCode"] = "";
            btnProcess.Enabled = true;
            //Set_login_Control();
            Set_Grid_Value_From_DataSet(true);
            if (txtOrganizationUnitCode.Enabled == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverymode);
            }
        }

        #region Update_Into_Detail_DataSet
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["CreateInvoice_Detail"];

                for (int i = 0; i < grdCreateInvoice.Items.Count; i++)
                {
                    for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                    {
                        if (
                            // (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked == true
                            //&& 
                            (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_CustomerID].Controls[0] as RadNumericTextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdCreateInvoice_CustomerID].ToString()
                            && (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_JobEntryID].Controls[0] as RadNumericTextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdCreateInvoice_JobEntryID].ToString()
                        // && (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_ProductID].Controls[0] as RadNumericTextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdCreateInvoice_ProductID].ToString()
                        )
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_Select] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeID] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryBoyEmployee] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_CourierID] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox).Text;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_CourierCode] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_CustomerCode].Controls[0] as TextBox).Text;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_Courier] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).Text;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_DeliveryModeID] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_Remark] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_Remark].Controls[0] as TextBox).Text;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCreateInvoice_TrackingNo] = (grdCreateInvoice.Items[i][pconst_grdCreateInvoice_TrackingNo].Controls[0] as TextBox).Text;
                        }
                    }
                }
                Session["CreateInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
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

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            GridItem[] groupHeaders = grdCreateInvoice.MasterTableView.GetItems(GridItemType.GroupHeader);
            foreach (GridGroupHeaderItem item in groupHeaders)
            {
                GridItem[] dataItems = item.GetChildItems();
                CheckBox check = item.FindControl("CheckAll") as CheckBox;
                check.Checked = true;
                for (int i = 0; i < dataItems.Length; i++)
                {
                    (grdCreateInvoice.Items[dataItems[i].ItemIndex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked = true;
                    Auto_Fill(dataItems[i].ItemIndex, true);
                }
            }
        }
        static DataTable ConvertListToDataTable(List<string[]> list)
        {
            // New table.
            DataTable table = new DataTable();

            // Get max columns.
            int columns = 0;
            foreach (var array in list)
            {
                if (array.Length > columns)
                {
                    columns = array.Length;
                }
            }

            // Add columns.
            for (int i = 0; i < columns; i++)
            {
                table.Columns.Add();
            }

            // Add rows.
            foreach (var array in list)
            {
                table.Rows.Add(array);
            }

            return table;
        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if ((Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        int varError_Number = 0;
                        try
                        {
                            string CustomerCode = string.Empty;
                            CustomerCode = ViewState["CustomerCode"].ToString();

                            string[] excludeStatus = CustomerCode.Split(',');


                            var filteredRows = (Session["CreateInvoice_Detail"] as DataSet).Tables[0].AsEnumerable()
                                .Where(row => !excludeStatus.Contains(row.Field<string>("CustomerCode"))).CopyToDataTable();
                            DataSet ds = new DataSet("table");
                            ds.Tables.Add(filteredRows);
                            //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.CreateInvoice_Insert(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtDeliveryprifx.Text.Trim(), txtDeliverysfix.Text.Trim(), 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactiondate.SelectedDate), Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToString(((DataSet)Session["CreateInvoice_Detail"]).DataSetName), Convert.ToString(((DataSet)Session["CreateInvoice_Detail"]).Tables[0].TableName), ((DataSet)Session["CreateInvoice_Detail"]), out varError_Number);
                            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.CreateInvoice_Insert(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtDeliveryprifx.Text.Trim(), txtDeliverysfix.Text.Trim(), 0, Convert.ToDateTime(dtpTransactiondate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactiondate.SelectedDate), Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToString(ds.DataSetName), Convert.ToString(ds.Tables[0].TableName), ds, out varError_Number);
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Set_Operation_Button();
                                try
                                {
                                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                                    ReportDocument myReportDocument = new ReportDocument();
                                    // myReportDocument.PrintOptions.PrinterName = cmbPrinter.SelectedItem.Text;
                                    string varTableName = "";
                                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables.Count; i++)
                                    {
                                        if (SQL_MyDataSet_Detail_Information.Tables[i].Columns.Contains("CustomerServiceInvoiceID"))
                                        {
                                            varTableName = SQL_MyDataSet_Detail_Information.Tables[i].TableName;
                                        }
                                    }
                                    string vaOUCode =txtOrganizationUnitCode.Text.Trim(), FolderPath = "";
                                    FolderPath = "/OULogo/";
                                    myReportDocument.Load(Server.MapPath("~/Reports/rpt_pp_CreateInvoice.rpt"));

                                    myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";

                                    if (objWS_ProductionPlanning.Show_RPT_PP_CreateInvoice1(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, objLogin_Information.LoginCompanyID, 0, Convert.ToString(SQL_MyDataSet_Detail_Information.DataSetName),
                                        Convert.ToString(varTableName),
                                        SQL_MyDataSet_Detail_Information, 6, 0, 0, Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository")) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                        return;
                                    }
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                }
                                catch (Exception ex)

                                {
                                    ajxmngr.Alert(ex.Message);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransNo);
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransNo);
                                }
                            }
                        }
                        catch (Exception ex)

                        {
                            ajxmngr.Alert(ex.Message);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransNo);
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                }
                else
                {


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryprifx);
                }

            }

        }

        protected void dsDeliveryMode_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, objLogin_Information.LoginLanguageID, true);
        }

        protected void grdCreateInvoice_GroupsChanging(object sender, GridGroupsChangingEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "err_msg", "alert('" + "in" + "');", true);
        }

        protected void grdCreateInvoice_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCreateInvoice, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            // BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCreateInvoice, e);
            CreateHeaderControls(e);
        }
        protected void grdCreateInvoice_ItemCreated(object sender, GridItemEventArgs e)
        {
            CreateHeaderControls(e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).CheckedChanged += new EventHandler(grdCreateInvoice_ToggleRowSelection);
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["ItemInformationCommon"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDefaultcourierCodeGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_CourierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliverBoyCodeGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_DeliveryBoyEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);
                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).TextChanged += new EventHandler(txtDefaultcourierCodeGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_Courier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_CourierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliverBoyCodeGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_DeliveryBoyEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(DeliveryModeID_SelectedIndexChanged);

            }




        }
        protected void DeliveryModeID_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (Convert.ToByte((grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.Courier))
            {
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).ReadOnly = false;
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).ReadOnly = false;

                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = "";

                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

            }
            else if (Convert.ToByte((grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.DeliveryBoy))
            //&& (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_Select].Controls[0] as CheckBox).Checked == true)
            {
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = false;
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = false;

                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).ReadOnly = true;
            }
            else
            {
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;
                (grdCreateInvoice.Items[varGridEditableItem.ItemIndex][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).ReadOnly = true;
            }

        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString();
                btnGetDetail.Visible = false;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                        if (varSearchComponent[2].ToString() == txtDeliverBoyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfdeliveryboyID);
                                            varControlArrayList.Add(txtDeliverBoyCode);
                                            varControlArrayList.Add(txtDeliveryboy);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length); //Result_Pattern_1

                                            if (txtDeliverBoyCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliverBoyCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtdefaulttrack);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == pconst_grdCreateInvoice_DeliveryBoyEmployeeCode)
                                        {
                                            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox);
                                            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox);
                                            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            hdfSearchComponent.Value = "";
                                            if (((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_Remark].Controls[0] as TextBox));
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtTransactionnumber.Text = BL_Common.Form_Common_Method.Get_LastTransactionNumber(Session, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreateInvoiceBatch)).ToString();

                                                }
                                                else
                                                {

                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryprifx);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                    {
                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                        if (varSearchComponent[2].ToString() == txtDefaultcourierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDefaultcourier);
                                            varControlArrayList.Add(txtDefaultcourierCode);
                                            varControlArrayList.Add(txtDefaultcourierdiscription);
                                            hdfSearchComponent.Value = "";
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfDefaultcourier.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultcourierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtdefaulttrack);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == pconst_grdCreateInvoice_CourierCode)
                                        {
                                            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_CourierID].Controls[0] as RadNumericTextBox);
                                            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox);
                                            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_Courier].Controls[0] as TextBox);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            hdfSearchComponent.Value = "";
                                            if (((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_Remark].Controls[0] as TextBox));
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                                            }
                                        }
                                    }
                                    break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                                    //    {
                                    //        GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                    //        if (varSearchComponent[2].ToString() == pconst_grdCreateInvoice_JobDesignCode)
                                    //        {
                                    //            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_JobDesignID].Controls[0] as RadNumericTextBox);
                                    //            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox);
                                    //            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_JobDesign].Controls[0] as TextBox);
                                    //            hdfSearchComponent.Value = "";
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                    //        }
                                    //    }
                                    //    break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    //    {
                                    //        GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                    //        if (varSearchComponent[2].ToString() == pconst_grdCreateInvoice_ProductCode)
                                    //        {
                                    //            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_ProductID].Controls[0] as RadNumericTextBox);
                                    //            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox);
                                    //            varControlArrayList.Add(grdCreateInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCreateInvoice_Product].Controls[0] as TextBox);
                                    //            hdfSearchComponent.Value = "";
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                    //        }

                                    //    }
                                    //    break;
                            }
                        }
                    }
                    break;

            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        //#region Grid   Commented kept for safere side


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];

                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                //{
                //    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdCreateInvoice_ProductCode))
                //    {
                //        if (objLogin_Information.MultiLanguageSupported == true)
                //        {
                //            txtProductcode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox), e);
                //        }
                //        else
                //        {
                //            txtProductcode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_Product].Controls[0] as TextBox), e);
                //        }
                //    }
                //}
                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign))
                //{
                //    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdCreateInvoice_JobDesignCode))
                //    {
                //        if (objLogin_Information.MultiLanguageSupported == true)
                //        {
                //            txtJobDesignCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox), e);
                //        }
                //        else
                //        {
                //            txtJobDesignCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_JobDesign].Controls[0] as TextBox), e);
                //        }
                //    }
                //}
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier))
                {
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdCreateInvoice_CourierCode))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtDefaultcourierCodeGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtDefaultcourierCodeGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_Courier].Controls[0] as TextBox), e);
                        }
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdCreateInvoice_DeliveryBoyEmployeeCode))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtDeliverBoyCodeGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtDeliverBoyCodeGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        //protected void grdCreateInvoice_ItemDataBound(object sender, GridItemEventArgs e)
        //{
        //    //    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCreateInvoice, e);
        //}

        //protected void grdCreateInvoice_ItemCreated(object sender, GridItemEventArgs e)
        //{
        //    //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        //    //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    //{
        //    //    GridEditableItem item = (GridEditableItem)e.Item;
        //    //    Session["ItemInformationCommon"] = e;
        //    //    if (objLogin_Information.MultiLanguageSupported == true)
        //    //    {
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductcode_TextChanged);
        //    //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);

        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesignCode_TextChanged);
        //    //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);

        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).AutoPostBack = true;
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDefaultcourierCodeGrid_TextChanged);
        //    //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_CourierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_CourierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);

        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliverBoyCodeGrid_TextChanged);
        //    //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_DeliveryBoyEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);
        //    //    }
        //    //    else
        //    //    {
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductcode_TextChanged);
        //    //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);

        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesignCode_TextChanged);
        //    //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);

        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).AutoPostBack = true;
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_Courier].Controls[0] as TextBox).TextChanged += new EventHandler(txtDefaultcourierCodeGrid_TextChanged);
        //    //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_Courier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_Courier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);

        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).AutoPostBack = true;
        //    //        ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliverBoyCodeGrid_TextChanged);
        //    //        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCreateInvoice_DeliveryBoyEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreateInvoice_DeliveryBoyEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreateInvoice.ID);
        //    //    }
        //    //}
        //}

        //protected void grdCreateInvoice_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //    Auto_Fill(((sender as CheckBox).Parent.Parent as GridItem).RowIndex, (sender as CheckBox).Checked);
        //}
        //protected void grdCreateInvoice_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        foreach (GridDataItem dataItem in grdCreateInvoice.MasterTableView.Items)
        //        {
        //            if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
        //            {
        //                (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
        //                dataItem.Selected = true;
        //                Auto_Fill(dataItem.RowIndex,true);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        foreach (GridDataItem dataItem in grdCreateInvoice.MasterTableView.Items)
        //        {
        //            if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
        //            {
        //                (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
        //                dataItem.Selected = false;
        //                Auto_Fill(dataItem.RowIndex,false);
        //            }
        //        }
        //    }
        //}

        //#endregion


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        private void SearchDefaultCourier()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SearchResult = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfDefaultcourier.Value = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                txtDefaultcourierCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtDefaultcourierdiscription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
            }
        }

    }
}
