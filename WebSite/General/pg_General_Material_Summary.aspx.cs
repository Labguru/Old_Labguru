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
using System.Collections;

namespace DentaSoft.General
{
    public partial class pg_General_Material_Summary : System.Web.UI.Page
    {
        WS_DentaSoft.WS_General objWS_General;

        #region Fill_Combo
        private void Fill_Combo()
        {
            //            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtTransactionnumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionnumber.ID, out My_DataRow);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Report, BL_Common.Common.Enum_SoftwareSubComponent.General_Material_Summary, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Report, BL_Common.Common.Enum_SoftwareSubComponent.General_Material_Summary, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), ViewState["ImpressionNumber"].ToString(), false);//change by ashok
        }

        #endregion
        #region  Fill Customer Info
        protected void Fill_CustomerInfo()
        {
            ViewState["LogIn_ReferenceID"] = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text;
            hdfCustomerCode.Value = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text;
            txtCustomerCode.Text = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerCode") as Label).Text;
            txtCustomerDescription.Text = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerDesc") as Label).Text;
        }
        #endregion

        #region Page_PreLoad

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["General_Material_Summary_Screen_Initial_Information_Session"] = null;
                Session["General_Material_Summary_DataSet"] = null;
                Session["General_Material_Summary_DataSet_Adaptor"] = null;
                Session["General_Material_Info_Detail_DataSet_Original"] = null;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_General = new WS_DentaSoft.WS_General();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_General.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["General_Material_Info_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, hlnkHelp);
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                  
                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    ViewState["ModuleReferenceID"] = Request.QueryString["ModuleReferenceID"];
                    ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["ModuleSoftwareSubComponentID"];
                    ViewState["ImpressionNumber"] = Request.QueryString["ImpressionNumber"];
                    ViewState["MaterialInformationID"] = 0; 

//                  ViewState["OrganizationUnitID"] = Request.QueryString["OrganizationUnitID"];
                    ViewState["JobEntryID"] = 0;
                    ViewState["JobEntryReferenceID"] = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Fill_Combo();
                    Fill_CustomerInfo();
                    
                    //if (cmbImpressionNo.SelectedIndex != -1)
                    //{
                    //    cmbImpressionNo.SelectedValue = ViewState["ModuleID"].ToString();
                    //    Fill_CustomerInfo();
                    //}
                    Set_Grid_Value_From_DataSet_grdCustomerMaterialSummeryInfo(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["JobEntryReferenceID"]), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerMaterialSummeryInfo, null);

//                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);

                }
                finally
                {
                    objWS_General = null;
                }
            }
        }
        #region Set_Grid_Value_From_DataSet_grdCustomerMaterialSummeryInfo//Grid New Code

        private void Set_Grid_Value_From_DataSet_grdCustomerMaterialSummeryInfo(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information_CustomerMaterialSummeryInfo(varJobInquiryID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCustomerMaterialSummeryInfo.DataSource = (DataSet)Session["Customer_Material_Summery_Info"];
                    grdCustomerMaterialSummeryInfo.VirtualItemCount = (Session["Customer_Material_Summery_Info"] as DataSet).Tables[0].Rows.Count;
                    grdCustomerMaterialSummeryInfo.CurrentPageIndex = 0;
                    grdCustomerMaterialSummeryInfo.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
            }
        }

        #endregion
        #region Search_Detail_Information_CustomerMaterialSummeryInfo //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_CustomerMaterialSummeryInfo(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerMaterialSummeryInfo);
                    Session["Customer_Material_Summery_Info"] = SQL_MyDataSet_Detail_Information;
                    Session["Customer_Material_Summery_Info_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion
                //code for cmbImpression 
        protected void cmbImpressionNo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbImpressionNo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Fill_CustomerInfo();
            }
            else 
            {
                txtCustomerCode.Text = "";
                hdfCustomerCode.Value = "";
                txtCustomerDescription.Text = "";
            }
        }

        protected void rdTabCustomerMaterialSummery_TabClick(object sender, EventArgs e)
        {
            if (Session["Customer_Material_Info"] as DataSet != null)
            {
                if (rdTabCustomerMaterialSummery.SelectedIndex == 0)
                {
                    grdCustomerMaterialSummeryInfo.DataSource = (Session["Customer_Material_Info"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material));
                    grdCustomerMaterialSummeryInfo.VirtualItemCount = (Session["Customer_Material_Info"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Lab_Material)).Length;
                    grdCustomerMaterialSummeryInfo.CurrentPageIndex = 0;
                    grdCustomerMaterialSummeryInfo.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);


                }
                else if (rdTabCustomerMaterialSummery.SelectedIndex == 1)
                {
                    grdCustomerMaterialSummeryInfo.DataSource = (Session["Customer_Material_Info"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material));
                    grdCustomerMaterialSummeryInfo.VirtualItemCount = (Session["Customer_Material_Info"] as DataSet).Tables[0].Select("MaterialTypeID = " + Convert.ToByte(BL_Common.Common.Enum_Auto_Common_MaterialType.Customer_Material)).Length;
                    grdCustomerMaterialSummeryInfo.CurrentPageIndex = 0;
                    grdCustomerMaterialSummeryInfo.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                }
            }

        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            objWS_General = new WS_DentaSoft.WS_General();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = objWS_General.Material_Info_Search_Customer_Material_Summary(BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["OrganizationUnitID"]), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbImpressionNo.SelectedValue), Convert.ToInt32(ViewState["LogIn_ReferenceID"]), 0, 0, Convert.ToInt32(hdfCustomerCode.Value), chkIncludeAllImpression.Checked, false);
                Session["Customer_Material_Info"] = Sql_MyDataSet;
                rdTabCustomerMaterialSummery_TabClick(sender, e);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
            }
            finally
            {
                objWS_General = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }


        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        #region Clear_Page_Control....
        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                cmbImpressionNo.SelectedIndex = 0;
                chkIncludeAllImpression.Checked = false;
                Set_Grid_Value_From_DataSet_grdCustomerMaterialSummeryInfo(Convert.ToInt32(ViewState["JobEntryID"]), Convert.ToInt32(ViewState["JobEntryReferenceID"]), false);
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerCode.Value = "";
                //lblRecord.Text = "";
                //txtRecord.Text = "";
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                //ViewState["DataSet_RowCounter"] = -1;
                //Session[BL_Common.Common.Const_JobEntry_MultipleShade_Session] = null;
                //Session["PP_TJobInquiry_DataAdapter"] = null;
                //Session["PP_TJobInquiry_DataSet"] = null;

                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
            }
        }
    }
}
