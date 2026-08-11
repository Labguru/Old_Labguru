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
using System.Threading;
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_TExploreVoucherStatus : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;


        const string pconst_grdExploreVoucherStatusDetail_InvoiceDate = "InvoiceDate";
        const string pconst_grdExploreVoucherStatusDetail_InvoiceEntryDate = "InvoiceEntryDate";
        const string pconst_grdExploreVoucherStatusDetail_InvoiceAmount = "InvoiceAmount";

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege],
                    (Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem],
                    (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    (bool)ViewState["ScreenInEditMode"],
                    false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varGetDetailInfo, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            RadTreeView treeViewBusinessProcess = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdExploreVoucherStatusDetail);
                    Session["Admin_TExploreVoucherStatusDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_TExploreVoucherStatusDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    if (objWS_Admin.Admin_TExploreVoucherStatus_Search_Detail_Information(
                        Convert.ToInt16(treeViewBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : treeViewBusinessProcess.SelectedValue),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value),
                        Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                        Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        txtFromNo.Text.Trim(),
                        txtToNo.Text.Trim(),
                        Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpFromDate.SelectedDate)),
                        Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpToDate.SelectedDate)),
                        out SQL_MyDataSet_Detail_Information,
                        out SQL_MyDataAdapter
                        ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["Admin_TExploreVoucherStatusDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        Session["Admin_TExploreVoucherStatusDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        Session["Admin_TExploreVoucherStatusDetail_DataAdapter"] = SQL_MyDataAdapter;
                        ViewState["ScreenInEditMode"] = true;

                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                        grdExploreVoucherStatusDetail.Rebind();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                    Set_Operation_Button();
                    ViewState["Set_Edit_Delete_Column"] = true;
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

        private void Set_Grid_Value_From_DataSet(bool varGetDetailInfo, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varGetDetailInfo, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdExploreVoucherStatusDetail.DataSource = (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet);
                    grdExploreVoucherStatusDetail.VirtualItemCount = (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdExploreVoucherStatusDetail.CurrentPageIndex = 0;
                    grdExploreVoucherStatusDetail.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrgCode, txtPurchasingOrgCode.ID, imgbtnPurchasingOrg.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompany.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrgUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrgUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode, txtSaleOrganizationCode.ID, imgbtnSaleOrganizationanization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
        }

        //Search_Component
        protected void Set_Atribute_For_Search_Component_FromTo(byte varSoftwareComponent, short varSoftwareSubComponent)
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, (BL_Common.Common.Enum_SoftwareComponent)varSoftwareComponent, (BL_Common.Common.Enum_SoftwareSubComponent)varSoftwareSubComponent, txtFromNo, txtFromNo.ID, imgbtnFromNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, (BL_Common.Common.Enum_SoftwareComponent)varSoftwareComponent, (BL_Common.Common.Enum_SoftwareSubComponent)varSoftwareSubComponent, txtToNo, txtToNo.ID, imgbtnToNo.ID, "", 0, "");
        }


        #region Set_LoginCompany_Information

        protected void Set_LoginCompany_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompanyDescription.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);
            }
            dtpFromDate.SelectedDate = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-30).ToShortDateString());
            dtpToDate.SelectedDate = Convert.ToDateTime(objLogin_Information.ServerDate.ToShortDateString());
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(false, true);
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTExploreVoucherStatus); 


                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdExploreVoucherStatusDetail, null);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Set_Operation_Button();
                    Set_LoginCompany_Information();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBusinessProcess);
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_Admin = null;
                }
            }
        }

        protected void OnNodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            RadTreeNodeCollection nextNode = e.Node.Nodes;
            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");

            txtOrganizationUnitCode.Text = "";
            txtOrganizationUnitDescription.Text = "";
            hdfOrganizationUnitID.Value = "";

            txtWarehouseCode.Text = "";
            txtWarehouseDescription.Text = "";
            hdfWarehouseID.Value = "";

            txtPurchasingOrgCode.Text = "";
            txtPurchasingOrgDescription.Text = "";
            hdfPurchasingOrgID.Value = "";

            txtSaleOrganizationCode.Text = "";
            txtSaleOrganization.Text = "";
            hdfSaleOrganizationID.Value = "";

            txtDistributionChannelCode.Text = "";
            txtDistributionChannel.Text = "";
            hdfDistributionChannelID.Value = "";

            txtOrganizationUnitCode.ReadOnly = true;
            imgbtnOrgUnit.Enabled = false;

            txtPurchasingOrgCode.ReadOnly = true;
            imgbtnPurchasingOrg.Enabled = false;
            txtWarehouseCode.ReadOnly = true;
            imgbtnWarehouse.Enabled = false;

            txtSaleOrganizationCode.ReadOnly = true;
            imgbtnSaleOrganizationanization.Enabled = false;

            txtDistributionChannelCode.ReadOnly = true;
            imgbtnDistributionChannel.Enabled = false;

            txtFromNo.Text = "";
            txtToNo.Text = "";

            hdfScopeLevelID.Value = "";
            hdfSoftwareComponentID.Value = "";

            if (nextNode.Count == 0)
            {
                Set_Grid_Value_From_DataSet(false, true);
                lblMessage.Text = "";
                cmbBusinessProcess.SelectedItem.Text = e.Node.Text;
                Set_Scope_Level_Wise_Control();
                Fill_Combo(Convert.ToInt16(hdfParentSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentSSCID.Value), Convert.ToInt16(treeViewNumberingSystem.SelectedValue));
                (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdExploreVoucherStatusDetail.DataSource = (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet);
                grdExploreVoucherStatusDetail.DataBind();

            }
            else
            {
                hdfUrl.Value = "";
                lblMessage.Text = "";
                cmbBusinessProcess.SelectedItem.Text = "";
                cmbStatus.Items.Clear();

            }
        }

        protected void Fill_Combo(short varParentSoftwareSubComponentID, short varSoftwareSubComponentID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varSoftwareSubComponentID, objLogin_Information.LoginLanguageID, true);

            string varUrl = "";
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID, ref varUrl);

            if (varUrl != "")
            {
                hdfUrl.Value = varUrl;
            }

        }

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvBusinessProcess.ErrorMessage = (Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCompany.ErrorMessage = (Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvFromDate.ErrorMessage = (Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvToDate.ErrorMessage = (Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                hdfConfirmMSG.Value = (Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Convert.ToDateTime(dtpToDate.SelectedDate) - Convert.ToDateTime(dtpFromDate.SelectedDate)).TotalDays < 0)
                {
                    ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                    return;
                }
                if ((Convert.ToDateTime(dtpToDate.SelectedDate) - Convert.ToDateTime(dtpFromDate.SelectedDate)).TotalDays > 30)
                {
                    ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                    return;
                }

                Set_Grid_Value_From_DataSet(true, false);
            }

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>  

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompanyDescription);
                                           
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                            else
                                            {
                                                hdfOrganizationUnitID.Value = "";
                                                txtOrganizationUnitCode.Text = "";
                                                txtOrganizationUnitDescription.Text = "";

                                                txtFromNo.Text = "";
                                                txtToNo.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnitDescription);
                                            
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
                                            }
                                            else
                                            {
                                                hdfOrganizationUnitID.Value = "";
                                                txtOrganizationUnitCode.Text = "";
                                                txtOrganizationUnitDescription.Text = "";

                                                txtFromNo.Text = "";
                                                txtToNo.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                txtWarehouseCode.ReadOnly = false;
                                                imgbtnWarehouse.Enabled = true;
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWarehouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWarehouseCode);
                                            varControlArrayList.Add(txtWarehouseDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfWarehouseID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
                                            }
                                            else
                                            {
                                                txtFromNo.Text = "";
                                                txtToNo.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                    {

                                        if (varSearchComponent[2].ToString() == txtPurchasingOrgCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchasingOrgID);
                                            varControlArrayList.Add(txtPurchasingOrgCode);
                                            varControlArrayList.Add(txtPurchasingOrgDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfPurchasingOrgID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
                                            }
                                            else
                                            {
                                                txtFromNo.Text = "";
                                                txtToNo.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus:
                                    {
                                        if (varSearchComponent[2].ToString() == txtFromNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtFromNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtFromNo.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtToNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtToNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtToNo.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToNo);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSaleOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSaleOrganizationID);
                                            varControlArrayList.Add(txtSaleOrganizationCode);
                                            varControlArrayList.Add(txtSaleOrganization);
                                            varControlArrayList.Add(hdfDistributionChannelID);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if (hdfSaleOrganizationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                            }
                                            ViewState["DistributionChannelCode"] = txtDistributionChannelCode.Text;
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDistributionChannelCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDistributionChannelID);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfDistributionChannelID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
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

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            RadTreeView treeViewBusinessProcess = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");

            //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_Admin_ExploreVoucherStatus.rpt"));
            //if (objWS_Report.Admin_ExploreVoucherType(Session, this, myReportDocument,
            //    Convert.ToInt16(treeViewBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : treeViewBusinessProcess.SelectedValue),
            //    treeViewBusinessProcess.SelectedNode.Text.Trim(),
            //    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
            //    txtCompanyCode.Text.Trim(), txtCompanyDescription.Text.Trim(),
            //    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
            //    txtWarehouseCode.Text.Trim(), txtWarehouseDescription.Text.Trim(),
            //    Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
            //    txtSaleOrganizationCode.Text.Trim(), txtSaleOrganization.Text.Trim(),
            //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            //    txtOrganizationUnitCode.Text.Trim(), txtOrganizationUnitDescription.Text.Trim(),
            //    Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value),
            //    txtPurchasingOrgCode.Text.Trim(), txtPurchasingOrgDescription.Text.Trim(),
            //    Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
            //    txtDistributionChannelCode.Text.Trim(), txtDistributionChannel.Text.Trim(),
            //    txtFromNo.Text.Trim(), txtToNo.Text.Trim(),
            //    Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpFromDate.SelectedDate)),
            //    Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpToDate.SelectedDate)),
            //    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
            //    cmbStatus.SelectedItem.Text.Trim(),
            //    (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //    return;
            //}
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Admin_TExploreVoucherStatusDetail_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[0].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Admin_TExploreVoucherStatusDetail_DataSet"] = Sql_MyDataSet;
                        grdExploreVoucherStatusDetail.Rebind();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnitDescription.Text = "";
                hdfOrganizationUnitID.Value = "";

                txtCompanyCode.Text = "";
                txtCompanyDescription.Text = "";
                hdfCompanyID.Value = "";

                txtWarehouseCode.Text = "";
                txtWarehouseDescription.Text = "";
                hdfWarehouseID.Value = "";

                txtPurchasingOrgCode.Text = "";
                txtPurchasingOrgDescription.Text = "";
                hdfPurchasingOrgID.Value = "";

                txtSaleOrganizationCode.Text = "";
                txtSaleOrganization.Text = "";
                hdfSaleOrganizationID.Value = "";

                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                hdfDistributionChannelID.Value = "";
                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganizationanization.Enabled = false;

                txtDistributionChannelCode.ReadOnly = true;
                imgbtnDistributionChannel.Enabled = false;

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrgUnit.Enabled = false;
                txtPurchasingOrgCode.ReadOnly = true;
                imgbtnPurchasingOrg.Enabled = false;
                txtWarehouseCode.ReadOnly = true;
                imgbtnWarehouse.Enabled = false;


                lblMessage.Text = "";
                cmbBusinessProcess.SelectedItem.Text = "";
                txtFromNo.Text = "";
                txtToNo.Text = "";
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                //Set_Calendar_Property(dtpFromDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtToDate, objLogin_Information.ServerDate);
                //*** Screen wise changes
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdExploreVoucherStatusDetail.DataSource = (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet);
                grdExploreVoucherStatusDetail.DataBind();
                cmbStatus.Items.Clear();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session["Admin_TExploreVoucherStatusDetail_DataAdapter"] = null;

                Set_Operation_Button();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_LoginCompany_Information();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBusinessProcess);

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
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_TExploreVoucherStatusDetail_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$ Check Grid For Sufficient Row
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdExploreVoucherStatusDetail_Select) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExploreVoucherStatusDetail);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                //int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                RadTreeView treeViewBusinessProcess = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");
                try
                {
                    if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            //varError_Number = objWS_Admin.Admin_TExploreVoucherStatus_Insert(Convert.ToInt16(treeViewBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : treeViewBusinessProcess.SelectedValue),
                            //    Convert.ToInt32(cmbDocument.SelectedValue),
                            //    Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet);
                            //if (varError_Number == 0)
                            //{
                            //    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanDocumentSettingID"]), true, false);
                            //    grdExploreVoucherStatusDetail.CurrentPageIndex = 0;
                            //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            //}
                            //else
                            //{
                            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            //}
                        }

                    }

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                }
                finally
                {
                }
            }
        }

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                //SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_TExploreVoucherStatusDetail_DataSet"];
                //DataRow[] dr;
                //dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ImageAvailableNew =" + true + " OR ImageAvailable =" + true);

                ////for (int i = 0; i < grdExploreVoucherStatusDetail.Items.Count; i++)
                ////{
                ////    dr[(grdExploreVoucherStatusDetail.PageSize * grdExploreVoucherStatusDetail.CurrentPageIndex) + i][pconst_grdExploreVoucherStatusDetail_Select] = (grdExploreVoucherStatusDetail.Items[i][pconst_grdExploreVoucherStatusDetail_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                ////    //if ((grdExploreVoucherStatusDetail.Items[i]["ImageAvailableNew"].Controls[0] as CheckBox).Checked == true)
                ////    //{
                ////    //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdExploreVoucherStatusDetail.PageSize * grdExploreVoucherStatusDetail.CurrentPageIndex) + i][pconst_grdExploreVoucherStatusDetail_Select] = (grdExploreVoucherStatusDetail.Items[i][pconst_grdExploreVoucherStatusDetail_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                ////    //}

                ////}
                //Session["Admin_TExploreVoucherStatusDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void grdExploreVoucherStatusDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            ViewState["Set_Edit_Delete_Column"] = true;
            Update_Into_Detail_DataSet();
            grdExploreVoucherStatusDetail.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExploreVoucherStatusDetail);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void grdExploreVoucherStatusDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdExploreVoucherStatusDetail.DataSource = (Session["Admin_TExploreVoucherStatusDetail_DataSet"] as DataSet);
            }
        }

        protected void grdExploreVoucherStatusDetail_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdExploreVoucherStatusDetail.Items.Count; i++)
                {
                    if (i < grdExploreVoucherStatusDetail.Items.Count)
                    {
                        grdExploreVoucherStatusDetail.Items[i].Edit = true;
                    }
                }
                grdExploreVoucherStatusDetail.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdExploreVoucherStatusDetail,
            pconst_grdExploreVoucherStatusDetail_InvoiceAmount,
            pconst_grdExploreVoucherStatusDetail_InvoiceDate,
            pconst_grdExploreVoucherStatusDetail_InvoiceEntryDate);
        }

        protected void grdExploreVoucherStatusDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdExploreVoucherStatusDetail, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdExploreVoucherStatusDetail, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdExploreVoucherStatusDetail_InvoiceAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdExploreVoucherStatusDetail_InvoiceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdExploreVoucherStatusDetail_InvoiceDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdExploreVoucherStatusDetail_InvoiceDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdExploreVoucherStatusDetail_InvoiceEntryDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdExploreVoucherStatusDetail_InvoiceEntryDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, item, grdExploreVoucherStatusDetail,
                pconst_grdExploreVoucherStatusDetail_InvoiceAmount,
                pconst_grdExploreVoucherStatusDetail_InvoiceDate,
                pconst_grdExploreVoucherStatusDetail_InvoiceEntryDate);
            }
        }

        protected void imgbtnOrgUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnit_TextChanged(sender, e);
        }

        protected void imgbtnWarehouse_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }

        protected void imgbtnCompany_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompany_TextChanged(sender, e);
        }

        protected void imgbtnPurchasingOrg_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchasingOrgCode_TextChanged(sender, e);
        }

        protected void imgbtnFromNo_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtFromNo_TextChanged(sender, e);
        }

        protected void imgbtnToNo_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtToNo_TextChanged(sender, e);
        }

        protected void imgbtnSaleOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleOrganization_TextChanged(sender, e);
        }

        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannel_TextChanged(sender, e);
        }

        protected void dsMainMenu_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMainMenu, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.ExploreVoucher_Transactions_List),1,1);
        }

        protected void Set_Scope_Level_Wise_Control()
        {
            RadTreeView treeViewBusinessProcess = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");
            if (treeViewBusinessProcess.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SearchResult = objWS_Admin.Admin_NumberingSystem_Search_Scope(0, Convert.ToInt16(treeViewBusinessProcess.SelectedValue), out Sql_MyDataSet);
                byte varScopeLevelID, varSoftwareComponentID;
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfScopeLevelID.Value = Sql_MyDataSet.Tables[0].Rows[0]["ScopeLevelID"].ToString();
                    hdfSoftwareComponentID.Value = Sql_MyDataSet.Tables[0].Rows[0]["SoftwareComponentID"].ToString();
                    hdfParentSSCID.Value = Sql_MyDataSet.Tables[0].Rows[0]["ParentSoftwareSubComponentID"].ToString();
                    varScopeLevelID = Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value);
                    varSoftwareComponentID = Convert.ToByte(hdfSoftwareComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoftwareComponentID.Value);
                    switch (varScopeLevelID)
                    {
                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Level:
                            {
                                Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));


                                hdfOrganizationUnitID.Value = "";
                                txtOrganizationUnitCode.Text = "";
                                txtOrganizationUnitDescription.Text = "";

                                txtOrganizationUnitCode.ReadOnly = true;
                                imgbtnOrgUnit.Enabled = false;

                                hdfWarehouseID.Value = "";
                                txtWarehouseCode.Text = "";
                                txtWarehouseDescription.Text = "";

                                txtWarehouseCode.ReadOnly = true;
                                imgbtnWarehouse.Enabled = false;

                                hdfPurchasingOrgID.Value = "";
                                txtPurchasingOrgDescription.Text = "";
                                txtPurchasingOrgCode.Text = "";

                                txtPurchasingOrgCode.ReadOnly = true;
                                imgbtnPurchasingOrg.Enabled = false;

                                txtSaleOrganizationCode.ReadOnly = true;
                                imgbtnSaleOrganizationanization.Enabled = false;

                                txtDistributionChannelCode.ReadOnly = true;
                                imgbtnDistributionChannel.Enabled = false;
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Level:
                            {
                                Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));


                                hdfOrganizationUnitID.Value = "";
                                txtOrganizationUnitCode.Text = "";
                                txtOrganizationUnitDescription.Text = "";

                                txtOrganizationUnitCode.ReadOnly = true;
                                imgbtnOrgUnit.Enabled = false;

                                hdfWarehouseID.Value = "";
                                txtWarehouseCode.Text = "";
                                txtWarehouseDescription.Text = "";

                                txtWarehouseCode.ReadOnly = true;
                                imgbtnWarehouse.Enabled = false;

                                hdfPurchasingOrgID.Value = "";
                                txtPurchasingOrgDescription.Text = "";
                                txtPurchasingOrgCode.Text = "";

                                txtPurchasingOrgCode.ReadOnly = true;
                                imgbtnPurchasingOrg.Enabled = false;


                                txtSaleOrganizationCode.ReadOnly = true;
                                imgbtnSaleOrganizationanization.Enabled = false;

                                txtDistributionChannelCode.ReadOnly = true;
                                imgbtnDistributionChannel.Enabled = false;



                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level:
                            {
                                Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));


                                hdfOrganizationUnitID.Value = "";
                                txtOrganizationUnitCode.Text = "";
                                txtOrganizationUnitDescription.Text = "";

                                txtOrganizationUnitCode.ReadOnly = true;
                                imgbtnOrgUnit.Enabled = false;

                                hdfWarehouseID.Value = "";
                                txtWarehouseCode.Text = "";
                                txtWarehouseDescription.Text = "";

                                txtWarehouseCode.ReadOnly = true;
                                imgbtnWarehouse.Enabled = false;

                                hdfPurchasingOrgID.Value = "";
                                txtPurchasingOrgDescription.Text = "";
                                txtPurchasingOrgCode.Text = "";

                                txtPurchasingOrgCode.ReadOnly = true;
                                imgbtnPurchasingOrg.Enabled = false;

                                txtSaleOrganizationCode.ReadOnly = true;
                                imgbtnSaleOrganizationanization.Enabled = false;

                                txtDistributionChannelCode.ReadOnly = true;
                                imgbtnDistributionChannel.Enabled = false;

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Unit_Level:
                            {
                                Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));

                                hdfOrganizationUnitID.Value = "";
                                txtOrganizationUnitCode.Text = "";
                                txtOrganizationUnitDescription.Text = "";

                                txtOrganizationUnitCode.ReadOnly = false;
                                imgbtnOrgUnit.Enabled = true;

                                hdfWarehouseID.Value = "";
                                txtWarehouseCode.Text = "";
                                txtWarehouseDescription.Text = "";

                                txtWarehouseCode.ReadOnly = true;
                                imgbtnWarehouse.Enabled = false;

                                hdfPurchasingOrgID.Value = "";
                                txtPurchasingOrgDescription.Text = "";
                                txtPurchasingOrgCode.Text = "";

                                txtPurchasingOrgCode.ReadOnly = true;
                                imgbtnPurchasingOrg.Enabled = false;

                                txtSaleOrganizationCode.ReadOnly = true;
                                imgbtnSaleOrganizationanization.Enabled = false;

                                txtDistributionChannelCode.ReadOnly = true;
                                imgbtnDistributionChannel.Enabled = false;

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level:
                            {
                                Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));

                                hdfOrganizationUnitID.Value = "";
                                txtOrganizationUnitCode.Text = "";
                                txtOrganizationUnitDescription.Text = "";

                                txtOrganizationUnitCode.ReadOnly = false;
                                imgbtnOrgUnit.Enabled = true;

                                hdfWarehouseID.Value = "";
                                txtWarehouseCode.Text = "";
                                txtWarehouseDescription.Text = "";

                                txtWarehouseCode.ReadOnly = true;
                                imgbtnWarehouse.Enabled = false;

                                hdfPurchasingOrgID.Value = "";
                                txtPurchasingOrgDescription.Text = "";
                                txtPurchasingOrgCode.Text = "";

                                txtPurchasingOrgCode.ReadOnly = true;
                                imgbtnPurchasingOrg.Enabled = false;

                                txtSaleOrganizationCode.ReadOnly = true;
                                imgbtnSaleOrganizationanization.Enabled = false;

                                txtDistributionChannelCode.ReadOnly = true;
                                imgbtnDistributionChannel.Enabled = false;

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Purchasing_Organization_Financial_Year_Level:
                            {
                                Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));

                                hdfOrganizationUnitID.Value = "";
                                txtOrganizationUnitCode.Text = "";
                                txtOrganizationUnitDescription.Text = "";

                                txtOrganizationUnitCode.ReadOnly = true;
                                imgbtnOrgUnit.Enabled = false;

                                hdfWarehouseID.Value = "";
                                txtWarehouseCode.Text = "";
                                txtWarehouseDescription.Text = "";

                                txtWarehouseCode.ReadOnly = true;
                                imgbtnWarehouse.Enabled = false;

                                hdfPurchasingOrgID.Value = "";
                                txtPurchasingOrgDescription.Text = "";
                                txtPurchasingOrgCode.Text = "";

                                txtPurchasingOrgCode.ReadOnly = false;
                                imgbtnPurchasingOrg.Enabled = true;

                                txtSaleOrganizationCode.ReadOnly = true;
                                imgbtnSaleOrganizationanization.Enabled = false;

                                txtDistributionChannelCode.ReadOnly = true;
                                imgbtnDistributionChannel.Enabled = false;

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                            }
                            break;

                        //case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Warehouse_Level:
                        //    {
                        //        Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));

                        //        hdfOrganizationUnitID.Value = "";
                        //        txtOrganizationUnitCode.Text = "";
                        //        txtOrganizationUnitDescription.Text = "";

                        //        txtOrganizationUnitCode.ReadOnly = true;
                        //        imgbtnOrgUnit.Enabled = false;

                        //        txtWarehouseCode.Text = "";
                        //        txtWarehouseDescription.Text = "";
                        //        hdfWarehouseID.Value = "";

                        //        txtWarehouseCode.ReadOnly = false;
                        //        imgbtnWarehouse.Enabled = true;

                        //        hdfPurchasingOrgID.Value = "";
                        //        txtPurchasingOrgDescription.Text = "";
                        //        txtPurchasingOrgCode.Text = "";

                        //        txtPurchasingOrgCode.ReadOnly = true;
                        //        imgbtnPurchasingOrg.Enabled = false;

                        //        txtSaleOrganizationCode.ReadOnly = true;
                        //        imgbtnSaleOrganizationanization.Enabled = false;

                        //        txtDistributionChannelCode.ReadOnly = true;
                        //        imgbtnDistributionChannel.Enabled = false;

                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                        //    }
                        //    break;

                        //case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.WareHouse_Financial_Year_Level:
                        //    {
                        //        Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));

                        //        hdfOrganizationUnitID.Value = "";
                        //        txtOrganizationUnitCode.Text = "";
                        //        txtOrganizationUnitDescription.Text = "";

                        //        txtOrganizationUnitCode.ReadOnly = true;
                        //        imgbtnOrgUnit.Enabled = false;

                        //        txtWarehouseCode.Text = "";
                        //        txtWarehouseDescription.Text = "";
                        //        hdfWarehouseID.Value = "";

                        //        txtWarehouseCode.ReadOnly = false;
                        //        imgbtnWarehouse.Enabled = true;

                        //        hdfPurchasingOrgID.Value = "";
                        //        txtPurchasingOrgDescription.Text = "";
                        //        txtPurchasingOrgCode.Text = "";

                        //        txtPurchasingOrgCode.ReadOnly = true;
                        //        imgbtnPurchasingOrg.Enabled = false;

                        //        txtSaleOrganizationCode.ReadOnly = true;
                        //        imgbtnSaleOrganizationanization.Enabled = false;

                        //        txtDistributionChannelCode.ReadOnly = true;
                        //        imgbtnDistributionChannel.Enabled = false;

                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.WareHouse_Company_Financial_Year_Level:
                        //    {
                        //        Set_Atribute_For_Search_Component_FromTo(varSoftwareComponentID, Convert.ToInt16(treeViewBusinessProcess.SelectedValue));

                        //        hdfOrganizationUnitID.Value = "";
                        //        txtOrganizationUnitCode.Text = "";
                        //        txtOrganizationUnitDescription.Text = "";

                        //        txtOrganizationUnitCode.ReadOnly = true;
                        //        imgbtnOrgUnit.Enabled = false;

                        //        hdfWarehouseID.Value = "";
                        //        txtWarehouseCode.Text = "";
                        //        txtWarehouseDescription.Text = "";

                        //        txtWarehouseCode.ReadOnly = false;
                        //        imgbtnWarehouse.Enabled = true;

                        //        hdfPurchasingOrgID.Value = "";
                        //        txtPurchasingOrgDescription.Text = "";
                        //        txtPurchasingOrgCode.Text = "";

                        //        txtPurchasingOrgCode.ReadOnly = true;
                        //        imgbtnPurchasingOrg.Enabled = false;

                        //        txtSaleOrganizationCode.ReadOnly = true;
                        //        imgbtnSaleOrganizationanization.Enabled = false;

                        //        txtDistributionChannelCode.ReadOnly = true;
                        //        imgbtnDistributionChannel.Enabled = false;

                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                        //    }
                        //    break;
                    }

                    switch (Convert.ToInt16(treeViewBusinessProcess.SelectedValue))
                    {
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt:

                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn:

                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSale:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn:
                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSaleReturn:
                            {
                                txtSaleOrganizationCode.ReadOnly = false;
                                imgbtnSaleOrganizationanization.Enabled = true;

                                txtDistributionChannelCode.ReadOnly = false;
                                imgbtnDistributionChannel.Enabled = true;

                            }
                            break;
                    }

                }
            }
        }

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow,
            //0, 0, txtCompanyCode.Text.Trim(), false, true, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow);

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompanyDescription.Text = My_DataRow["Description"].ToString();

            hdfOrganizationUnitID.Value = "";
            txtOrganizationUnitCode.Text = "";
            txtOrganizationUnitDescription.Text = "";

            txtFromNo.Text = "";
            txtToNo.Text = "";

            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfCompanyID.Value != "")
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow,
                //    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtOrganizationUnitCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 
                    txtOrganizationUnitCode.Text.Trim());

                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnitDescription.Text = My_DataRow["Description"].ToString();
                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
                }
                else
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnitDescription.Text = "";

                    txtFromNo.Text = "";
                    txtToNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnitDescription.Text = "";

                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompanyDescription.Text = "";

                txtFromNo.Text = "";
                txtToNo.Text = "";

                ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWarehouseCode.ID, out My_DataRow,
            0, 0, txtWarehouseCode.Text.Trim(), 0, false, true, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWarehouseCode.Text = My_DataRow["Code"].ToString();
            txtWarehouseDescription.Text = My_DataRow["Description"].ToString();
            hdfWHCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();
            if (hdfWarehouseID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
            }
            else
            {
                txtFromNo.Text = "";
                txtToNo.Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);

            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtPurchasingOrgCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfCompanyID.Value == "")
            {
                txtPurchasingOrgCode.Text = "";
                ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                return;
            }
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrgCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchasingOrgCode.ID, out My_DataRow,
                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, txtPurchasingOrgCode.Text.Trim(), false, true, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            hdfPurchasingOrgID.Value = My_DataRow["ID"].ToString();
            txtPurchasingOrgCode.Text = My_DataRow["Code"].ToString();
            txtPurchasingOrgDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfPurchasingOrgID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
            }
            else
            {
                txtFromNo.Text = "";
                txtToNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
            }
        }

        protected void txtSaleOrganization_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                if (hdfSaleOrganizationID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }

                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                txtSaleOrganizationCode.Text = "";
                ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtDistributionChannel_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();

                if (hdfDistributionChannelID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
            }
            else
            {
                txtDistributionChannelCode.Text = "";
                ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }



        protected void txtFromNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (TextChange_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                byte varScopeLevelID, varSoftwareComponentID;
                int varSoftwareSubComponentID;

                RadTreeView treeViewBusinessProcess = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");
                if (treeViewBusinessProcess.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    varScopeLevelID = Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value);
                    varSoftwareComponentID = Convert.ToByte(hdfSoftwareComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoftwareComponentID.Value);
                    varSoftwareSubComponentID = Convert.ToInt16(treeViewBusinessProcess.SelectedValue);

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus, txtFromNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtFromNo.ID, out My_DataRow,
                    varSoftwareSubComponentID,
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value),
                    Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                    Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    txtFromNo.Text.Trim());

                    txtFromNo.Text = My_DataRow["Transactionnumber"].ToString();
                }
            }

            if (txtFromNo.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromNo);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtToNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (TextChange_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                byte varScopeLevelID, varSoftwareComponentID;
                int varSoftwareSubComponentID;

                RadTreeView treeViewBusinessProcess = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");
                if (treeViewBusinessProcess.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    varScopeLevelID = Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value);
                    varSoftwareComponentID = Convert.ToByte(hdfSoftwareComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoftwareComponentID.Value);
                    varSoftwareSubComponentID = Convert.ToInt16(treeViewBusinessProcess.SelectedValue);

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus, txtToNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtToNo.ID, out My_DataRow,
                    varSoftwareSubComponentID,
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    Convert.ToInt32(hdfPurchasingOrgID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrgID.Value),
                    Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                    Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    txtToNo.Text.Trim());

                    txtToNo.Text = My_DataRow["Transactionnumber"].ToString();

                    if (txtToNo.Text != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToNo);
                    }

                }

            }

            ViewState["ImageButtonClicked"] = false;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful TextChange_Validation()
        {
            byte varScopeLevelID;

            RadTreeView treeViewBusinessProcess = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");

            if (treeViewBusinessProcess.SelectedValue == "" || treeViewBusinessProcess.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBusinessProcess);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (treeViewBusinessProcess.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                varScopeLevelID = Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value);

                switch (varScopeLevelID)
                {
                    case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Level:
                    case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level:
                        {
                            //company
                            if (hdfCompanyID.Value == "")
                            {
                                ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        break;
                    //case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Unit_Level:
                    //case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level:
                    //    {
                    //        //company and ou
                    //        if ((hdfCompanyID.Value == "") && (hdfOrganizationUnitID.Value == ""))
                    //        {
                    //            ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //        else if (hdfCompanyID.Value == "")
                    //        {
                    //            ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //        else if (hdfOrganizationUnitID.Value == "")
                    //        {
                    //            ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }

                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Warehouse_Level:
                    //case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.WareHouse_Financial_Year_Level:
                    //    {
                    //        //warehouse
                    //        if (hdfWarehouseID.Value == "")
                    //        {
                    //            ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //    }
                    //    break;
                    //case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Purchasing_Organization_Financial_Year_Level:
                    //    {
                    //        //purchasing organization
                    //        if (hdfPurchasingOrgID.Value == "")
                    //        {
                    //            ajxmngr.Alert((Session["Admin_TExploreVoucherStatus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrgCode);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //    }
                    //    break;
                }


            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }



        #region Select All // Deselect All
        protected void grdExploreVoucherStatusDetail_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }
        protected void grdExploreVoucherStatusDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdExploreVoucherStatusDetail.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdExploreVoucherStatusDetail.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }

        }
        #endregion

        //protected void calFromDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceFromDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calFromDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToDate);
        //}
        //protected void calToDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceToDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calToDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
        //}
        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            //Set_Calendar_Property(sender, varSelectedDate);
        //            if ((sender as TextBox).ID == dtpFromDate.ID)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToDate);
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}
        //private void //Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpFromDate.ID)
        //    {
        //        calFromDate.VisibleDate = varDate;
        //        calFromDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtToDate.ID)
        //    {
        //        calToDate.VisibleDate = varDate;
        //        calToDate.SelectedDate = varDate;
        //    }
        //}

    }
}
