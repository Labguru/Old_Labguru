using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MStockRequirement : System.Web.UI.Page
    {
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        DataTable SQL_MyDataSet_Stock_Details = new DataTable();
  
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                bool InStock = false;
                bool OutOfStock = false;
                bool CompletedStock = false;
                int SituationId = 0;


                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStockRequirement);
                    ViewState["MM_TStockRequirement_DASHBOARD"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    var transactionNo = "";

                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    GetDetails(transactionNo, InStock,OutOfStock, CompletedStock, SituationId);

                    bool Status = false;
                    Status = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
                    if (Status == false)
                    {
                        //lnkbtnTransactionNo.Enabled = true;
                        grdStockRequirementDetails.Columns[0].Visible = true;
                    }
                    else
                    {
                        //lnkbtnTransactionNo.Enabled = false;
                        grdStockRequirementDetails.Columns[0].Visible = false;
                    }

                    txtShippingOU.Text = objLogin_Information.LoginOrganizationUnit.ToString();                    
                    txtShippingOUCode.Text = objLogin_Information.LoginOrganizationUnitCode.ToString();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    //hdfCompanyID.Value = objLogin_Information.LoginOrganizationID.ToString();
                    if (objLogin_Information.ServerDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStockRequirement), Convert.ToInt32(objLogin_Information.LoginUserID), objLogin_Information.ServerDate, objLogin_Information.FinancialYearClose) == true)
                    {
                        //btnRefresh.Enabled = false;
                        ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                        return;
                    }
                    else
                    {
                        if (objLogin_Information.FinancialYearClose == false)
                        {
                            //btnRefresh.Enabled = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert("Error on Page Load");
                    throw ex;
                }
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
                     
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingOUCode, txtShippingOUCode.ID, imgbtnShippingOUCode.ID, "", 0, "");
           
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        private void GetDetails(string TransactionNo,bool InStock,bool OutOfStock, bool CompletedStock, int SituationId)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet ds = new DataSet();
            if (objLogin_Information.LoginOrganizationUnitID == 0)
            {
                int OrganisationUnitId = 0;
                if (hdfShippingOUID.Value == "")
                {
                    OrganisationUnitId = 0;
                }
                else
                {
                    OrganisationUnitId = Convert.ToInt32(hdfShippingOUID.Value);
                }
                ds = objWS_MaterialManagement.GetListStockRequested(TransactionNo, OrganisationUnitId,InStock,OutOfStock, CompletedStock,SituationId, objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
                ViewState["StockDetails_DataSet"] = ds;
                //SQL_MyDataSet_Stock_Details = (DataSet)ViewState["StockDetails_DataSet"]
            }
            else
            {
                ds = objWS_MaterialManagement.GetListStockRequested(TransactionNo, objLogin_Information.LoginOrganizationUnitID,InStock,OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
                ViewState["StockDetails_DataSet"] = ds;
                //SQL_MyDataSet_Stock_Details = ds;
            }
            
            //SQL_MyDataSet_Stock_Details = ds.Tables[1];
            //ViewState["Stockdetails"] = ds;
            //Session["StockDetails1"] = ds;
            grdStockRequirementDetails.DataSource = ds;
            grdStockRequirementDetails.DataBind();

            ViewState["OrganizationMapping_Edit_Row"] = true;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdStockRequirementDetails);
        }      

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            bool InStock = false;
            bool OutOfStock = false;
            bool CompletedStock = false;
            int SituationId = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet ds = new DataSet();
            grdStockRequirementDetails.DataSource = null;
            grdStockRequirementDetails.DataBind();
            var TransactionNo = txtTransactionNo.Text;
            GetDetails(TransactionNo,InStock,OutOfStock, CompletedStock, SituationId);
        }

        protected void lnkbtnTransactionNo_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID) == 0)
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                var transacionNo = item["Trans"].Text;
                int SSID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer);

                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Stock_DetailWindow('" + SSID + "','" + transacionNo + "')", true);
            }
            else
            {
                ajxmngr.Alert("Please login with Company User");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            
        }
        protected void imgbtnShippingOUCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShippingOUCode_TextChanged(sender, e);
        }

        private void Set_ShippingControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfShippingOUID.Value != "" && hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;
                }
                lblShippingOUCode.Font.Bold = true;
            }            
            else
            {
                
                lblShippingOUCode.Font.Bold = false;
                hdfShippingOUID.Value = "";
                txtShippingOUCode.Text = "";
                txtShippingOU.Text = "";
                txtShippingOUCode.ReadOnly = false;
                imgbtnShippingOUCode.Enabled = true;
            }
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (sender == txtShippingOUCode || sender == imgbtnShippingOUCode) //imgBtnShippingNew imgbtnShippingOUCode
            {
                //if ((Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == 0) && (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0))
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                //}
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
            }
            
        }

        protected void txtShippingOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtShippingOUCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtShippingOUCode.Text.Trim());

                ViewState["ImageButtonClicked"] = false;
                hdfShippingOUID.Value = My_DataRow["ID"].ToString();
                txtShippingOUCode.Text = My_DataRow["Code"].ToString();
                txtShippingOU.Text = My_DataRow["Description"].ToString();

                Set_ShippingControls();
                Set_Focus_To_Next_Control(sender as Control);

                //hdfSoftwareSubComponentID.Value = "1,5227,txtShippingOUCode";
            
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main);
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
                        if (varSearchComponent.Length > 1)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtShippingOUCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShippingOUID);
                                            varControlArrayList.Add(txtShippingOUCode);
                                            varControlArrayList.Add(txtShippingOU);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_ShippingControls();
                                            Set_Focus_To_Next_Control(txtShippingOUCode);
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

        protected void lnkbtnNoOfCodeOrder_Click(object sender, EventArgs e)
        {
            bool InStock = false;
            bool OutOfStock = false;
            bool CompletedStock = false;
            int SituationId = 0;

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet dataset = new DataSet();
            var TransactionNo = item["Trans"].Text;
            
            //bool NoOfCode = true;
            SituationId = 1;
            if (objLogin_Information.LoginOrganizationUnitID == 0)
            {
                int OrganisationUnitId = 0;
                if (hdfShippingOUID.Value == "")
                {
                    OrganisationUnitId = 0;
                }
                else
                {
                    OrganisationUnitId = Convert.ToInt32(hdfShippingOUID.Value);
                }
                dataset = objWS_MaterialManagement.GetListStockRequested(TransactionNo, OrganisationUnitId, InStock, OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
            }
            else
            {
                dataset = objWS_MaterialManagement.GetListStockRequested(TransactionNo, objLogin_Information.LoginOrganizationUnitID, InStock, OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
            }
            tltpStockDetails.Show();
            grdStockDetails.DataSource = dataset;
            grdStockDetails.DataBind();
            grdStockDetails.MasterTableView.Columns[0].Visible = true;
            grdStockDetails.MasterTableView.Columns[1].Visible = true;
            grdStockDetails.MasterTableView.Columns[2].Visible = true;
            grdStockDetails.MasterTableView.Columns[3].Visible = true;
            grdStockDetails.MasterTableView.Columns[4].Visible = true;
            grdStockDetails.MasterTableView.Columns[5].Visible = true;
            tltpAddRemrk.Text = item["Trans"].Text + " " + item["RequestedOU"].Text;
            //tltpStockDetails.Show();
            //RadToolTip1.Show();

        }

        protected void lnkbtnInstock_Click(object sender, EventArgs e)
        {
            bool InStock = false;
            bool OutOfStock = false;
            bool CompletedStock = false;
            int SituationId = 0;

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet dataset = new DataSet();
            dataset = (Session["StockDetails1"] as DataSet);
            var TransactionNo = item["Trans"].Text;
            InStock = true;
            SituationId = 1;
            if (objLogin_Information.LoginOrganizationUnitID == 0)
            {
                int OrganisationUnitId = 0;
                if (hdfShippingOUID.Value == "")
                {
                    OrganisationUnitId = 0;
                }
                else
                {
                    OrganisationUnitId = Convert.ToInt32(hdfShippingOUID.Value);
                }
                dataset = objWS_MaterialManagement.GetListStockRequested(TransactionNo, OrganisationUnitId, InStock, OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
            }
            else
            {
                dataset = objWS_MaterialManagement.GetListStockRequested(TransactionNo, objLogin_Information.LoginOrganizationUnitID, InStock, OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
            }
            tltpStockDetails.Show();
            grdStockDetails.MasterTableView.Columns[0].Visible = true;
            grdStockDetails.MasterTableView.Columns[1].Visible = true;
            grdStockDetails.MasterTableView.Columns[2].Visible = true;
            grdStockDetails.MasterTableView.Columns[3].Visible = true;
            grdStockDetails.MasterTableView.Columns[4].Visible = false;
            grdStockDetails.MasterTableView.Columns[5].Visible = false;
            grdStockDetails.DataSource = dataset;
            grdStockDetails.DataBind();
            tltpStockDetails.Show();
            tltpAddRemrk.Text = item["Trans"].Text + " " + item["RequestedOU"].Text;
            //RadToolTip1.Show();
        }

        protected void lnkbtnOutOfStock_Click(object sender, EventArgs e)
        {
            bool InStock = false;
            bool OutOfStock = false;
            bool CompletedStock = false;
            int SituationId = 0;

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            DataSet dataset = new DataSet();
            dataset = (Session["StockDetails1"] as DataSet);
            var TransactionNo = item["Trans"].Text;
            OutOfStock = true;
            SituationId = 1;
            if (objLogin_Information.LoginOrganizationUnitID == 0)
            {
                int OrganisationUnitId = 0;
                if (hdfShippingOUID.Value == "")
                {
                    OrganisationUnitId = 0;
                }
                else
                {
                    OrganisationUnitId = Convert.ToInt32(hdfShippingOUID.Value);
                }
                dataset = objWS_MaterialManagement.GetListStockRequested(TransactionNo, OrganisationUnitId, InStock, OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
            }
            else
            {
                dataset = objWS_MaterialManagement.GetListStockRequested(TransactionNo, objLogin_Information.LoginOrganizationUnitID, InStock, OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
            }
            //string strExpr;
            //strExpr = "transacationNumber LIKE '%" + TransactionNo + "%'";
            //grdStockDetails.DataSource = dataset.Tables[1].Select(strExpr);
            tltpStockDetails.Show();
            grdStockDetails.MasterTableView.Columns[0].Visible = true;
            grdStockDetails.MasterTableView.Columns[1].Visible = true;
            grdStockDetails.MasterTableView.Columns[2].Visible = true;
            grdStockDetails.MasterTableView.Columns[3].Visible = false;
            grdStockDetails.MasterTableView.Columns[4].Visible = true;
            grdStockDetails.MasterTableView.Columns[5].Visible = false;
            grdStockDetails.DataSource = dataset;
            grdStockDetails.DataBind();
            tltpAddRemrk.Text = item["Trans"].Text + " " + item["RequestedOU"].Text;
            //RadToolTip1.Show();
        }

        //protected void btnPrint_Click(object sender, EventArgs e)
        //{
        //    objWS_Report = new WS_DentaSoft.WS_Reports();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    ReportDocument myReportDocument = new ReportDocument();
        //    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_MStockRequirement.rpt"));
        //    LinkButton imgbtnview = sender as LinkButton;
        //    GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
        //    //var TransactionNo = "STRGD-2122-7";
        //    var TransactionNo = item["Trans"].Text;

        //    if (objWS_Report.Stock_Picklist(Session,this,myReportDocument, TransactionNo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
        //        return;
        //    }           


        //}

        protected void lblPrintTransaction_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            DataSet dataset = new DataSet();
            dataset = (Session["StockDetails1"] as DataSet);
            var TransactionNo = item["Trans"].Text;

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_MStockRequirement.rpt"));
            //var TransactionNo = "STRGD-2122-7";

            if (objWS_Report.Stock_Picklist(Session, this, myReportDocument, TransactionNo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, );
                return;
            }
        }
        
 
        protected void lnkbtnCompletedStock_Click(object sender, EventArgs e)
        {
            bool InStock = false;
            bool OutOfStock = false;
            bool CompletedStock = false;
            int SituationId = 0;

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            DataSet dataset = new DataSet();
            dataset = (Session["StockDetails1"] as DataSet);
            var TransactionNo = item["Trans"].Text;

            CompletedStock = true;
            SituationId = 1;
            if (objLogin_Information.LoginOrganizationUnitID == 0)
            {
                int OrganisationUnitId = 0;
                if (hdfShippingOUID.Value == "")
                {
                    OrganisationUnitId = 0;
                }
                else
                {
                    OrganisationUnitId = Convert.ToInt32(hdfShippingOUID.Value);
                }
                dataset = objWS_MaterialManagement.GetListStockRequested(TransactionNo, OrganisationUnitId, InStock, OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
            }
            else
            {
                dataset = objWS_MaterialManagement.GetListStockRequested(TransactionNo, objLogin_Information.LoginOrganizationUnitID, InStock, OutOfStock, CompletedStock, SituationId, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleID);
            }
            //string strExpr;
            //strExpr = "transacationNumber LIKE '%" + TransactionNo + "%'";
            //grdStockDetails.DataSource = dataset.Tables[1].Select(strExpr);
            tltpStockDetails.Show();
            grdStockDetails.MasterTableView.Columns[0].Visible = true;
            grdStockDetails.MasterTableView.Columns[1].Visible = true;
            grdStockDetails.MasterTableView.Columns[2].Visible = true;
            grdStockDetails.MasterTableView.Columns[3].Visible = false;
            grdStockDetails.MasterTableView.Columns[4].Visible = false;
            grdStockDetails.MasterTableView.Columns[5].Visible = true;
            grdStockDetails.DataSource = dataset;
            grdStockDetails.DataBind();
            tltpAddRemrk.Text = item["Trans"].Text + " " + item["RequestedOU"].Text;
        }
            
        protected void grdStockRequirementDetails_PreRender(object sender, EventArgs e)
        {
            for (int i = 0; i < grdStockRequirementDetails.Items.Count; i++)
            {
                if (grdStockRequirementDetails.Items[i]["UserHasAccess"].Text == "False") 
                {
                    grdStockRequirementDetails.Items[i]["Transactionnumber"].Enabled = false;

                }
                else
                {
                    grdStockRequirementDetails.Items[i]["Transactionnumber"].Enabled = true;
                }
            }
        }
    }
}