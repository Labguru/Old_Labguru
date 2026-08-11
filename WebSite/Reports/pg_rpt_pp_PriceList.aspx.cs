using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using System.Data;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_PriceList : System.Web.UI.Page
    {
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvAsOnDate.ErrorMessage = (Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPricelisttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PriceListType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrderBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Orderby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CollectionJob_Reg, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                txtPricelistcode.Text = "";
                txtPricelist.Text = "";
                hdfPriceListID.Value = "";

                txtProductcategorycode.Text = "";
                txtProductcategory.Text = "";
                hdfProductCategoryID.Value = "";

                txtProductcode.Text = "";
                txtProduct.Text = "";
                hdfProductID.Value = "";

                dtpasondate.SelectedDate = null;
                cmbPricelisttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpasondate);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if ((cmbOrderBy.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (cmbGroupBy.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //{
                //    ajxmngr.Alert((Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderBy);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Common_Report.Report_Selection_Date_Validation(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0],
                //     Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPricelistcode, txtPricelistcode.ID, imgbtnPricelist.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, txtProductcategorycode, txtProductcategorycode.ID, imgbtnProductcategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductcode, txtProductcode.ID, imgbtnProduct.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_PriceList_Register, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();


                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    cmbPricelisttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_PriceList_Register, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PriceListType);
                    dtpasondate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    // rpt y
                    //qry Y

                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath("rpt_pp_PriceList_Register.rpt"));
                    if (objWS_ProductionPlanning.Show_RPT_PP_PriceList_Register(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_PriceList_Register, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                        Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value), Convert.ToInt32(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToInt32(cmbPricelisttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPricelisttype.SelectedValue), Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                        Convert.ToInt32(hdfProductCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductCategoryID.Value),
                        Convert.ToDateTime(dtpasondate.SelectedDate == null ? objLogin_Information.NullDate : dtpasondate.SelectedDate),
                        txtPricelist.Text.Trim(), txtProduct.Text.Trim(), txtProductcategory.Text) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
                        return;
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
            }
        }

        protected void txtPricelistcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPricelistcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPricelistcode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), Convert.ToByte(cmbPricelisttype.SelectedValue), txtPricelistcode.Text.Trim(), "", 0, Convert.ToByte(cmbCurrency.SelectedValue), objLogin_Information.NullDate, objLogin_Information.NullDate, true, false);
            ViewState["ImageButtonClicked"] = false;
            hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
            txtPricelistcode.Text = My_DataRow["Code"].ToString();
            txtPricelist.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
        }

        protected void txtProductcategorycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, txtProductcategorycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductcategorycode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfProductCategoryID.Value = My_DataRow["ID"].ToString();
            txtProductcategorycode.Text = My_DataRow["Code"].ToString();
            txtProductcategory.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcategorycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
            }

            hdfProductID.Value = "";
            txtProductcode.Text = "";
            txtProduct.Text = "";
        }

        protected void txtProductcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductcode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtProductcode.Text.Trim(), "", 0, Convert.ToInt32(hdfProductCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductCategoryID.Value), false, 0, false);
            ViewState["ImageButtonClicked"] = false;
            hdfProductID.Value = My_DataRow["ID"].ToString();
            txtProductcode.Text = My_DataRow["Code"].ToString();
            txtProduct.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
            }
        }

        protected void dtpasondate_SelectedDateChanged(object sender, EventArgs e)
        {
            hdfPriceListID.Value = "";
            txtPricelistcode.Text = "";
            txtPricelist.Text = "";

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPricelisttype);
        }

        protected void cmbPricelisttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfPriceListID.Value = "";
            txtPricelistcode.Text = "";
            txtPricelist.Text = "";

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfPriceListID.Value = "";
            txtPricelistcode.Text = "";
            txtPricelist.Text = "";

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcategorycode);
        }

        protected void imgbtnPricelist_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPricelistcode_TextChanged(sender, e);
        }

        protected void imgbtnProductcategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductcategorycode_TextChanged(sender, e);
        }

        protected void imgbtnProduct_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductcode_TextChanged(sender, e);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                                    {

                                        if (varSearchComponent[2].ToString() == txtPricelistcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPriceListID);
                                            varControlArrayList.Add(txtPricelistcode);
                                            varControlArrayList.Add(txtPricelist);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfPriceListID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory:
                                    {

                                        if (varSearchComponent[2].ToString() == txtProductcategorycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProductCategoryID);
                                            varControlArrayList.Add(txtProductcategorycode);
                                            varControlArrayList.Add(txtProductcategory);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfProductCategoryID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcategorycode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    {

                                        if (varSearchComponent[2].ToString() == txtProductcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProductID);
                                            varControlArrayList.Add(txtProductcode);
                                            varControlArrayList.Add(txtProduct);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfProductID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductcode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelistcode);
                                            }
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
