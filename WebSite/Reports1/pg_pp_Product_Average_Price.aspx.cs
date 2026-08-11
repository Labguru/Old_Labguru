using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_pp_Product_Average_Price : System.Web.UI.Page
    {
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion



        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                txtProductGroupCode.Text = "";
                txtProductGroup.Text = "";
                hdfProductGroupID.Value = "";
                txtProductCategoryCode.Text = "";
                txtProductCategory.Text = "";
                hdfProductCategoryID.Value = "";
                txtProductCode.Text = "";
                hdfProductID.Value = "";
                txtProduct.Text = "";
                if (ViewState["PP_TJobsEntry_Detail_DataSet"] != null)
                {
                    //(ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    //grdJobCartInformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0];
                    //grdJobCartInformation.DataBind();

                    grdJobCartInformation.DataSource = "";
                    grdJobCartInformation.DataBind();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, txtProductGroupCode, txtProductGroupCode.ID, imgbtnProductGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, txtProductCategoryCode, txtProductCategoryCode.ID, imgbtnProductCategoryCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProductCode.ID, "", 0, "");
        }
        #endregion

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

                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_ProductAveragePrice, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategory);
            }
        }

        protected void txtProductGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, txtProductGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtProductGroupCode.Text.Trim(), 0, false, true, false, true, 0);
            ViewState["ImageButtonClicked"] = false;
            hdfProductGroupID.Value = My_DataRow["ID"].ToString();
            txtProductGroupCode.Text = My_DataRow["Code"].ToString();
            txtProductGroup.Text = My_DataRow["Description"].ToString();

            if (hdfProductGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
            }
        }
        protected void imgbtnProductGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductGroupCode_TextChanged(sender, e);
        }
        protected void imgbtnProductCategoryCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCategoryCode_TextChanged(sender, e);
        }
        protected void txtProductCategoryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, txtProductCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCategoryCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfProductCategoryID.Value = My_DataRow["ID"].ToString();
            txtProductCategoryCode.Text = My_DataRow["Code"].ToString();
            txtProductCategory.Text = My_DataRow["Description"].ToString();

            if (hdfProductCategoryID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
            }
        }

        protected void imgbtnProductCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCode_TextChanged(sender, e);
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct,
                txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value), txtProductCode.Text.Trim(), "", Convert.ToInt32(hdfProductGroupID.Value == "" ? "0" : hdfProductGroupID.Value),
                Convert.ToInt32(hdfProductCategoryID.Value == "" ? "0" : hdfProductCategoryID.Value), false, 0, true);

            hdfProductID.Value = My_DataRow["ID"].ToString();
            txtProductCode.Text = My_DataRow["Code"].ToString();
            txtProduct.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
            else
            {

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
            }
        }
        
        protected void grdJobCartInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdJobCartInformation.Items.Count; i++)
                {
                    grdJobCartInformation.Items[i].Edit = true;
                }
                grdJobCartInformation.Rebind();
               // grdJobCartInformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet);
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
     
        protected void grdJobCartInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobCartInformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet);
            }
        }

        protected void grdAddressInformation_New_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation_New.DataSource = (ViewState["SQL_MyDataSet_Detail_Information1"] as DataSet);
            }
        }
        protected void grdJobCartInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {            
            ViewState["Set_Edit_Delete_Column"] = true;
            grdJobCartInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobCartInformation);
        }

        protected void grdAddressInformation_New_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {            
            grdAddressInformation_New.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAddressInformation_New);
        }
                 
        protected void lnkbtnAvrgPrice_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if ( Convert.ToDecimal((sender as LinkButton).Text) == 0)
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobCartInformation);
                return;
            }
            DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
            SQL_MyDataSet_Detail_Information1 = new BL_Common.Form_Common_Method().Product_Average_Get_Price(objLogin_Information.LoginOrganizationUnitID, 0, 0, Convert.ToInt32((item["ProductID"].Controls[0] as RadNumericTextBox).Text),
            Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), 1, Convert.ToDecimal((item["Ratio"].Controls[0] as  RadNumericTextBox).Text));

            Label2.Text = "ITEM COSUMPTION DETAIL FOR PRODUCT: " + (item["Description"].Controls[0] as TextBox).Text.ToUpper();
            tltpDataOffice1.Visible = true;
            tltpDataOffice1.Show();

            grdAddressInformation_New.DataSource = SQL_MyDataSet_Detail_Information1;
            ViewState["SQL_MyDataSet_Detail_Information1"] = SQL_MyDataSet_Detail_Information1;
            grdAddressInformation_New.VirtualItemCount = (ViewState["SQL_MyDataSet_Detail_Information1"] as DataSet).Tables[0].Rows.Count;
            grdAddressInformation_New.Rebind();
        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (dtpStartingDate.SelectedDate == null || dtpEndingDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Date Range");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }
            try
            {
                
                //BL_Common.Grid_Common_Function.Clear_Grid(grdJobCartInformation);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Product_Average_Get_Price(objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(hdfProductGroupID.Value == "" ? "0" : hdfProductGroupID.Value),
                Convert.ToInt32(hdfProductCategoryID.Value == "" ? "0" : hdfProductCategoryID.Value),
                Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value),
                Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), 0,0);
                ViewState["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                grdJobCartInformation.DataSource = SQL_MyDataSet_Detail_Information;
                grdJobCartInformation.VirtualItemCount = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                grdJobCartInformation.Rebind();
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobCartInformation);
                // ViewState["Set_Edit_Delete_Column"] = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerReceipt);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {

                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtProductGroupCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfProductGroupID);
                                                varControlArrayList.Add(txtProductGroupCode);
                                                varControlArrayList.Add(txtProductGroup);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfProductGroupID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory:
                                        {
                                            if (varSearchComponent[2].ToString() == txtProductCategoryCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfProductCategoryID);
                                                varControlArrayList.Add(txtProductCategoryCode);
                                                varControlArrayList.Add(txtProductCategory);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfProductCategoryID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                        {
                                            if (varSearchComponent[2].ToString() == txtProductCode.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfProductID);
                                                varControlArrayList.Add(txtProductCode);
                                                varControlArrayList.Add(txtProduct);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfProductID.Value != "")
                                                {
                                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDesignCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                                }


                                            }
                                        }
                                        break;
                                }

                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }
        
        protected void gridBtnExcel_click(object sender, EventArgs e)
        {
            ExportToExcel((ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet));
        }
        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();

            dt = MyDataset.Tables[0].Copy();

            string FileName = "Item Cosumption";

            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();


        }


    }
}
