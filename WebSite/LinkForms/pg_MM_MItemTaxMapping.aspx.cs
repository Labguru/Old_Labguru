using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.LinkForms
{
    public partial class pg_MM_MItemTaxMapping : System.Web.UI.Page
    {
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtIGSTSaleType, txtIGSTSaleType.ID, imgbtnIGSTSearchCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtCGSTSaleType, txtCGSTSaleType.ID, imgbtnCGSTSearchCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtSGSTSaleType, txtSGSTSaleType.ID, imgbtnSGSTSearchCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType, txtIGSTSaleType.ID, imgbtnIGSTSearchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtCGSTSaleType, txtCGSTSaleType.ID, imgbtnCGSTSearchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtSGSTSaleType, txtSGSTSaleType.ID, imgbtnSGSTSearchCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtIGSTLocalPurchaseType, txtIGSTLocalPurchaseType.ID, imgbtnIGSTLocalPurchaseType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtCGSTLocalPurchaseType, txtCGSTLocalPurchaseType.ID, imgbtnCGSTLocalPurchaseType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtSGSTLocalPurchaseType, txtSGSTLocalPurchaseType.ID, imgbtnSGSTLocalPurchaseType.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtIGSTImportPurchaseType, txtIGSTImportPurchaseType.ID, imgbtnIGSTImportPurchaseType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtCGSTImportPurchaseType, txtCGSTImportPurchaseType.ID, imgbtnCGSTImportPurchaseType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtSGSTImportPurchaseType, txtSGSTImportPurchaseType.ID, imgbtnSGSTImportPurchaseType.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTExportSaleType, txtIGSTExportSaleType.ID, imgbtnIGSTExportSaleType.ID, "", 0, "");
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    ViewState["SSCID"] = Request.QueryString["SSCID"].ToString();
                    ViewState["ModuleID"] = Request.QueryString["ModuleID"].ToString();
                    ViewState["Code"] = Request.QueryString["Code"].ToString();
                    ViewState["Description"] = Request.QueryString["Description"].ToString();

                    if(Convert.ToInt32(ViewState["SSCID"])== Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                    {
                        lblScreenInformation.Text = "PRODUCT TAX MAPPING FOR " + Convert.ToString(ViewState["Code"]) + " - " + Convert.ToString(ViewState["Description"]);
                    }
                    else
                    {
                        lblScreenInformation.Text = "ITEM TAX MAPPING FOR " + Convert.ToString(ViewState["Code"]) + " - " + Convert.ToString(ViewState["Description"]);
                    }
                    
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Search_Detail_Information_Grid(Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["SSCID"]));

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    // txtCGSTPercentage.Enabled = false;
                    // txtSGSTPercentage.Enabled = false;

                    // txtCGSTPurchasePercentage.Enabled = false;
                    // txtSGSTPurchasePercentage.Enabled = false;

                    imgbtnIGSTSearchCode.Style.Add("display", "none");
                    imgbtnCGSTSearchCode.Style.Add("display", "none");
                    imgbtnSGSTSearchCode.Style.Add("display", "none");

                    imgbtnIGSTLocalPurchaseType.Style.Add("display", "none");
                    imgbtnCGSTLocalPurchaseType.Style.Add("display", "none");
                    imgbtnSGSTLocalPurchaseType.Style.Add("display", "none");

                    imgbtnIGSTImportPurchaseType.Style.Add("display", "none");
                    imgbtnCGSTImportPurchaseType.Style.Add("display", "none");
                    imgbtnSGSTImportPurchaseType.Style.Add("display", "none");

                    imgbtnIGSTExportSaleType.Style.Add("display", "none");
                    imgbtnCGSTExportSaleType.Style.Add("display", "none");
                    imgbtnSGSTExportSaleType.Style.Add("display", "none");

                    EnableDisableControls(Convert.ToInt32(ViewState["SSCID"]));

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGST);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        private void EnableDisableControls(int varSSCID)
        {
            if (varSSCID == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
            {
                lblSaleType.Text = "Sale Type";
                lblLocalPurchase.Text = "Purchase Type(Local)";
                lblImportPurchase.Text = "Purchase Type(Import)";
                lblExportSale.Text = "Sale Type(Export)";
                lblPercentage.Text = "Sale %";
                lblPurchasePercentage.Text = "Local Purchase %";
                EnableControl_FormType(1);
                txtIGSTPurchasePercentage.Enabled = false;
                txtIGSTPercentage.Enabled = false;


            }

            if (varSSCID == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))  //Add by rupesh
            {
                lblSaleType.Text = "Sale Type";
                //lblLocalPurchase.Text = "Purchase Type(Local)";
                //lblImportPurchase.Text = "Purchase Type(Import)";
                lblExportSale.Text = "Sale Type(Export)";
                lblPercentage.Text = "Sale %";
                //lblPurchasePercentage.Text = "Local Purchase %";
                EnableControl_FormType(4);
                DisableControl_FormType(4);
                txtIGSTPurchasePercentage.Enabled = false;
                txtIGSTPercentage.Enabled = false;


            }

            if (varSSCID == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination))
            {
                lblSaleType.Text = "GL TCDType";
                lblLocalPurchase.Text = "GL Local TCDType";
                lblImportPurchase.Text = "GL Import TCDType";
                lblPercentage.Text = "GL TCD %";
                lblPurchasePercentage.Text = "GL TCD Local Purchase %";

                EnableControl_FormType(2);
                DisableControl_FormType(3);
                txtIGSTPurchasePercentage.Enabled = true;
                txtIGSTPercentage.Enabled = true;
            }
            if (varSSCID == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination))
            {
                lblSaleType.Text = "GL TCDType";
                lblLocalPurchase.Text = "GL Local TCDType";
                lblImportPurchase.Text = "GL Import TCDType";
                lblPercentage.Text = "GL TCD %";
                lblPurchasePercentage.Text = "GL TCD Local Purchase %";
                EnableControl_FormType(3);
                DisableControl_FormType(2);
                txtIGSTPurchasePercentage.Enabled = true;
                txtIGSTPercentage.Enabled = true;
            }
        }
        private void EnableControl_FormType(int typeID)
        {
            //1 - Item
            //2 - Purchase
            //3 - Sale
            // 4 -Product
            if (typeID == 1)
            {
                lblSaleType.Style.Add("display", "");
                txtIGSTSaleType.Style.Add("display", "");
                txtCGSTSaleType.Style.Add("display", "");
                txtSGSTSaleType.Style.Add("display", "");

                lblPercentage.Style.Add("display", "");
                txtIGSTPercentage.Style.Add("display", "");
                txtCGSTPercentage.Style.Add("display", "");
                txtSGSTPercentage.Style.Add("display", "");

                lblLocalPurchase.Style.Add("display", "");
                txtIGSTLocalPurchaseType.Style.Add("display", "");
                txtCGSTLocalPurchaseType.Style.Add("display", "");
                txtSGSTLocalPurchaseType.Style.Add("display", "");


                lblImportPurchase.Style.Add("display", "");
                txtIGSTImportPurchaseType.Style.Add("display", "");
                txtCGSTImportPurchaseType.Style.Add("display", "");
                txtSGSTImportPurchaseType.Style.Add("display", "");

                lblPurchasePercentage.Style.Add("display", "");
                txtIGSTPurchasePercentage.Style.Add("display", "");
                txtCGSTPurchasePercentage.Style.Add("display", "");
                txtSGSTPurchasePercentage.Style.Add("display", "");

                lblExportSale.Style.Add("display", "");
                txtIGSTExportSaleType.Style.Add("display", "");
                txtCGSTExportSaleType.Style.Add("display", "");
                txtSGSTExportSaleType.Style.Add("display", "");

            }
            if (typeID == 2)
            {
                lblLocalPurchase.Style.Add("display", "");
                txtIGSTLocalPurchaseType.Style.Add("display", "");
                txtCGSTLocalPurchaseType.Style.Add("display", "");
                txtSGSTLocalPurchaseType.Style.Add("display", "");


                lblImportPurchase.Style.Add("display", "");
                txtIGSTImportPurchaseType.Style.Add("display", "");
                txtCGSTImportPurchaseType.Style.Add("display", "");
                txtSGSTImportPurchaseType.Style.Add("display", "");

                lblPurchasePercentage.Style.Add("display", "");
                txtIGSTPurchasePercentage.Style.Add("display", "");
                txtCGSTPurchasePercentage.Style.Add("display", "");
                txtSGSTPurchasePercentage.Style.Add("display", "");

            }
            if (typeID == 3)
            {
                lblSaleType.Style.Add("display", "");
                txtIGSTSaleType.Style.Add("display", "");
                txtCGSTSaleType.Style.Add("display", "");
                txtSGSTSaleType.Style.Add("display", "");

                lblPercentage.Style.Add("display", "");
                txtIGSTPercentage.Style.Add("display", "");
                txtCGSTPercentage.Style.Add("display", "");
                txtSGSTPercentage.Style.Add("display", "");
            }
            if(typeID == 4)  
            {
                lblSaleType.Style.Add("display", "");
                txtIGSTSaleType.Style.Add("display", "");
                txtCGSTSaleType.Style.Add("display", "");
                txtSGSTSaleType.Style.Add("display", "");
                lblExportSale.Style.Add("display", "");
                lblPercentage.Style.Add("display", "");
                txtIGSTPercentage.Style.Add("display", "");
                txtCGSTPercentage.Style.Add("display", "");
                txtSGSTPercentage.Style.Add("display", "");
                txtIGSTExportSaleType.Style.Add("display", "");
                //txtIGSTPercentage.Style.Add("display", "");
                //txtCGSTPercentage.Style.Add("display", "");
                //txtSGSTPercentage.Style.Add("display", "");

                //lblLocalPurchase.Style.Add("display", "");
                //txtIGSTLocalPurchaseType.Style.Add("display", "");
                //txtCGSTLocalPurchaseType.Style.Add("display", "");
                //txtSGSTLocalPurchaseType.Style.Add("display", "");


                //lblImportPurchase.Style.Add("display", "");
                //txtIGSTImportPurchaseType.Style.Add("display", "");
                //txtCGSTImportPurchaseType.Style.Add("display", "");
                //txtSGSTImportPurchaseType.Style.Add("display", "");

                //lblPurchasePercentage.Style.Add("display", "");
                //txtIGSTPurchasePercentage.Style.Add("display", "");
                //txtCGSTPurchasePercentage.Style.Add("display", "");
                //txtSGSTPurchasePercentage.Style.Add("display", "");


                //txtIGSTExportSaleType.Style.Add("display", "");
                //txtCGSTExportSaleType.Style.Add("display", "");
                //txtSGSTExportSaleType.Style.Add("display", "");
            }

        }

        private void DisableControl_FormType(int typeID)
        {
            //2 - Purchase
            //3 - Sale
            //4 - Product
            if (typeID == 2)
            {
                lblLocalPurchase.Style.Add("display", "none");
                txtIGSTLocalPurchaseType.Style.Add("display", "none");
                txtCGSTLocalPurchaseType.Style.Add("display", "none");
                txtSGSTLocalPurchaseType.Style.Add("display", "none");


                lblImportPurchase.Style.Add("display", "none");
                txtIGSTImportPurchaseType.Style.Add("display", "none");
                txtCGSTImportPurchaseType.Style.Add("display", "none");
                txtSGSTImportPurchaseType.Style.Add("display", "none");

                lblPurchasePercentage.Style.Add("display", "none");
                txtIGSTPurchasePercentage.Style.Add("display", "none");
                txtCGSTPurchasePercentage.Style.Add("display", "none");
                txtSGSTPurchasePercentage.Style.Add("display", "none");

                lblExportSale.Style.Add("display", "none");
                txtIGSTExportSaleType.Style.Add("display", "none");
                txtCGSTExportSaleType.Style.Add("display", "none");
                txtSGSTExportSaleType.Style.Add("display", "none");
            }
            if (typeID == 3)
            {
                lblSaleType.Style.Add("display", "none");
                txtIGSTSaleType.Style.Add("display", "none");
                txtCGSTSaleType.Style.Add("display", "none");
                txtSGSTSaleType.Style.Add("display", "none");


                lblPercentage.Style.Add("display", "none");
                txtIGSTPercentage.Style.Add("display", "none");
                txtCGSTPercentage.Style.Add("display", "none");
                txtSGSTPercentage.Style.Add("display", "none");

                lblExportSale.Style.Add("display", "none");
                txtIGSTExportSaleType.Style.Add("display", "none");
                txtCGSTExportSaleType.Style.Add("display", "none");
                txtSGSTExportSaleType.Style.Add("display", "none");

            }

            if (typeID == 4)
                {

              
                lblLocalPurchase.Style.Add("display", "none");
                txtIGSTLocalPurchaseType.Style.Add("display", "none");
                txtCGSTLocalPurchaseType.Style.Add("display", "none");
                txtSGSTLocalPurchaseType.Style.Add("display", "none");


                lblImportPurchase.Style.Add("display", "none");
                txtIGSTImportPurchaseType.Style.Add("display", "none");
                txtCGSTImportPurchaseType.Style.Add("display", "none");
                txtSGSTImportPurchaseType.Style.Add("display", "none");

                lblPurchasePercentage.Style.Add("display", "none");
                txtIGSTPurchasePercentage.Style.Add("display", "none");
                txtCGSTPurchasePercentage.Style.Add("display", "none");
                txtSGSTPurchasePercentage.Style.Add("display", "none");


               
                txtCGSTExportSaleType.Style.Add("display", "none");
                txtSGSTExportSaleType.Style.Add("display", "none");

            }

        }

        private void Search_Detail_Information_Grid(int varModuleID, int varSSCID)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                string varErrorMsg = "";
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.GetItemTaxMapping_SearchDetail(varModuleID, varSSCID, out varErrorMsg);

                if (varErrorMsg == "")
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[1] != null && SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count > 0)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count; i++)
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["TCDCode"].ToString() == "IGST")
                            {
                                txtIGSTSaleType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SaleType"].ToString();
                                hdfIGSTSaleTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SaleTypeID"].ToString();

                                txtIGST.Text = "IGST";
                                ViewState["IGST_ParentTCDID"] = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ParentTCDID"].ToString();

                                txtIGSTPercentage.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SalePercentage"].ToString();
                                txtIGSTPurchasePercentage.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["PurchasePercentage"].ToString();

                                txtIGSTLocalPurchaseType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["LocalPurchaseType"].ToString();
                                hdfIGSTLocalPurchaseTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["LocalPurchaseTypeID"].ToString();

                                txtIGSTImportPurchaseType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ImportPurchaseType"].ToString();
                                hdfIGSTImportPurchaseTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ImportPurchaseTypeID"].ToString();

                                txtIGSTExportSaleType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ExportSaleType"].ToString();
                                hdfIGSTExportSaleTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ExportSaleTypeID"].ToString();
                            }

                            if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["TCDCode"].ToString() == "CGST")
                            {
                                txtCGSTSaleType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SaleType"].ToString();
                                hdfCGSTSaleTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SaleTypeID"].ToString();

                                txtCGST.Text = "CGST";
                                ViewState["CGST_ParentTCDID"] = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ParentTCDID"].ToString();

                                txtCGSTPercentage.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SalePercentage"].ToString();
                                txtCGSTPurchasePercentage.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["PurchasePercentage"].ToString();

                                txtCGSTLocalPurchaseType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["LocalPurchaseType"].ToString();
                                hdfCGSTLocalPurchaseTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["LocalPurchaseTypeID"].ToString();

                                txtCGSTImportPurchaseType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ImportPurchaseType"].ToString();
                                hdfCGSTImportPurchaseTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ImportPurchaseTypeID"].ToString();

                                txtCGSTExportSaleType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ExportSaleType"].ToString();
                                hdfCGSTExportSaleTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ExportSaleTypeID"].ToString();

                            }

                            if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["TCDCode"].ToString() == "SGST")
                            {
                                txtSGSTSaleType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SaleType"].ToString();
                                hdfSGSTSaleTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SaleTypeID"].ToString();

                                txtSGST.Text = "SGST";
                                ViewState["SGST_ParentTCDID"] = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ParentTCDID"].ToString();

                                txtSGSTPercentage.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SalePercentage"].ToString();
                                txtSGSTPurchasePercentage.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["PurchasePercentage"].ToString();

                                txtSGSTLocalPurchaseType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["LocalPurchaseType"].ToString();
                                hdfSGSTLocalPurchaseTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["LocalPurchaseTypeID"].ToString();

                                txtSGSTImportPurchaseType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ImportPurchaseType"].ToString();
                                hdfSGSTImportPurchaseTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ImportPurchaseTypeID"].ToString();

                                txtSGSTExportSaleType.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ExportSaleType"].ToString();
                                hdfSGSTExportSaleTypeID.Value = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ExportSaleTypeID"].ToString();
                            }


                            lblCreatedBy.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Createdby"].ToString();
                            lblModifyBy.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ModifyBy"].ToString();
                            lblCreationDate.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["CreationDate"].ToString();
                            lblModificationDate.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["ModificationDate"].ToString();

                        }

                    }
                    else if (SQL_MyDataSet_Detail_Information.Tables[0] != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"].ToString() == "IGST")
                            {
                                txtIGST.Text = "IGST";
                                ViewState["IGST_ParentTCDID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentTCDID"].ToString();
                            }
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"].ToString() == "CGST")
                            {
                                txtCGST.Text = "CGST";
                                ViewState["CGST_ParentTCDID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentTCDID"].ToString();
                            }
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"].ToString() == "SGST")
                            {
                                txtSGST.Text = "SGST";
                                ViewState["SGST_ParentTCDID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentTCDID"].ToString();
                            }

                        }

                    }


                }
                else
                {
                    ajxmngr.Alert("Error:" + varErrorMsg);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Error:" + ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    string varErrorMsg = "";
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                    try
                    {
                        varErrorMsg = objWS_MaterialManagement.Save_ItemTaxMapping(objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["SSCID"]), Convert.ToInt32(ViewState["ModuleID"]),

                            Convert.ToInt32(hdfIGSTSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIGSTSaleTypeID.Value),
                            Convert.ToInt32(hdfCGSTSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCGSTSaleTypeID.Value),
                            Convert.ToInt32(hdfSGSTSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSGSTSaleTypeID.Value),

                            Convert.ToInt32(ViewState["IGST_ParentTCDID"]), Convert.ToInt32(ViewState["CGST_ParentTCDID"]), Convert.ToInt32(ViewState["SGST_ParentTCDID"]),

                            Convert.ToDecimal(txtIGSTPercentage.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIGSTPercentage.Text),
                            Convert.ToDecimal(txtCGSTPercentage.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCGSTPercentage.Text),
                            Convert.ToDecimal(txtSGSTPercentage.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSGSTPercentage.Text),

                            Convert.ToInt32(hdfIGSTLocalPurchaseTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIGSTLocalPurchaseTypeID.Value),
                            Convert.ToInt32(hdfCGSTLocalPurchaseTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCGSTLocalPurchaseTypeID.Value),
                            Convert.ToInt32(hdfSGSTLocalPurchaseTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSGSTLocalPurchaseTypeID.Value),

                            Convert.ToInt32(hdfIGSTImportPurchaseTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIGSTImportPurchaseTypeID.Value),
                            Convert.ToInt32(hdfCGSTImportPurchaseTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCGSTImportPurchaseTypeID.Value),
                            Convert.ToInt32(hdfSGSTImportPurchaseTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSGSTImportPurchaseTypeID.Value),

                            Convert.ToDecimal(txtIGSTPurchasePercentage.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIGSTPurchasePercentage.Text),
                            Convert.ToDecimal(txtCGSTPurchasePercentage.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCGSTPurchasePercentage.Text),
                            Convert.ToDecimal(txtSGSTPurchasePercentage.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSGSTPurchasePercentage.Text),

                            Convert.ToInt32(hdfIGSTExportSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfIGSTExportSaleTypeID.Value),
                            Convert.ToInt32(hdfCGSTExportSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCGSTExportSaleTypeID.Value),
                            Convert.ToInt32(hdfSGSTExportSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSGSTExportSaleTypeID.Value));

                        if (varErrorMsg == "")
                        {
                            ajxmngr.Alert("Record Saved Successfully.");
                            lblMessage.Text = "Record Saved Successfully.";
                        }
                        else
                        {
                            ajxmngr.Alert("Error:" + varErrorMsg);
                            lblMessage.Text = "Error:" + varErrorMsg;
                        }
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {

                if (txtIGST.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGST);
                    ajxmngr.Alert("IGST TCD Type Not Found");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtCGST.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGST);
                    ajxmngr.Alert("CGST TCD Type Not Found");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtSGST.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGST);
                    ajxmngr.Alert("SGST TCD Type Not Found");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (Saving_ValidationFormType(Convert.ToInt32(ViewState["SSCID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }





            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_ValidationFormType(int varSSCID)
        {
            //  if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Illusion")
            if (varSSCID == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
            {
                //IGST
                if (hdfIGSTSaleTypeID.Value == "" || hdfIGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTSaleType);
                    ajxmngr.Alert("Please Provide IGST Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtIGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
                    ajxmngr.Alert("Please Provide in Sale Type Master for IGST %");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //else
                //{
                //    txtCGSTPercentage.Text = Math.Round((Convert.ToDecimal(txtIGSTPercentage.Text.ToString()) / 2), 2).ToString();
                //    txtSGSTPercentage.Text = Math.Round((Convert.ToDecimal(txtIGSTPercentage.Text.ToString()) / 2), 2).ToString();
                //}

                if (hdfIGSTLocalPurchaseTypeID.Value == "" || hdfIGSTLocalPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTLocalPurchaseType);
                    ajxmngr.Alert("Please Provide IGST Local Purchase Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (hdfIGSTImportPurchaseTypeID.Value == "" || hdfIGSTImportPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTImportPurchaseType);
                    ajxmngr.Alert("Please Provide IGST Import Purchase Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (txtIGSTPurchasePercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPurchasePercentage);
                    ajxmngr.Alert("Please Provide in Purchase Type Master for IGST");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                //else
                //{
                //    txtCGSTPurchasePercentage.Text = Math.Round((Convert.ToDecimal(txtIGSTPurchasePercentage.Text.ToString()) / 2), 2).ToString();
                //    txtSGSTPurchasePercentage.Text = Math.Round((Convert.ToDecimal(txtIGSTPurchasePercentage.Text.ToString()) / 2), 2).ToString();
                //}

                //Compare SaleIGST AND PurchaseIGST
                decimal purchaseIGST = Convert.ToDecimal(txtIGSTPurchasePercentage.Text);
                decimal SaleIGST = Convert.ToDecimal(txtIGSTPercentage.Text);

                //if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Illusion")
                {
                    if ((SaleIGST != purchaseIGST))
                    {
                        ajxmngr.Alert("IGST rate should be same for sale and purchase");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                //if ((purchaseIGST == 0 || SaleIGST == 0))
                //{
                //}
                //else
                //{
                //    if ((SaleIGST != purchaseIGST))
                //    {
                //        ajxmngr.Alert("IGST rate should be same for sale and purchase");
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}


                if (hdfIGSTExportSaleTypeID.Value == "" || hdfIGSTExportSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTExportSaleType);
                    ajxmngr.Alert("Please Provide IGST Export Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //CGST
                if (hdfCGSTSaleTypeID.Value == "" || hdfCGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTSaleType);
                    ajxmngr.Alert("Please Provide CGST Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtCGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPercentage);
                    ajxmngr.Alert("Please Provide in Sale Type Master for CGST");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (hdfCGSTLocalPurchaseTypeID.Value == "" || hdfCGSTLocalPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTLocalPurchaseType);
                    ajxmngr.Alert("Please Provide CGST Local Purchase Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                hdfCGSTImportPurchaseTypeID.Value = hdfIGSTImportPurchaseTypeID.Value;
                if (hdfCGSTImportPurchaseTypeID.Value == "" || hdfCGSTImportPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTImportPurchaseType);
                    ajxmngr.Alert("Please Provide CGST Import Purchase Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtCGSTPurchasePercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPurchasePercentage);
                    ajxmngr.Alert("Please Provide in Purchase Type Master for CGST%");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                hdfCGSTExportSaleTypeID.Value = hdfIGSTExportSaleTypeID.Value;
                if (hdfCGSTExportSaleTypeID.Value == "" || hdfCGSTExportSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTExportSaleType);
                    ajxmngr.Alert("Please Provide CGST Export Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //SGST

                if (hdfSGSTSaleTypeID.Value == "" || hdfSGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
                    ajxmngr.Alert("Please Provide SGST Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtSGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPercentage);
                    ajxmngr.Alert("Please Provide in Sale Type Master for SGST%");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (hdfSGSTLocalPurchaseTypeID.Value == "" || hdfSGSTLocalPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTLocalPurchaseType);
                    ajxmngr.Alert("Please Provide SGST Local Purchase Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                hdfSGSTImportPurchaseTypeID.Value = hdfIGSTImportPurchaseTypeID.Value;
                if (hdfSGSTImportPurchaseTypeID.Value == "" || hdfSGSTImportPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTImportPurchaseType);
                    ajxmngr.Alert("Please Provide SGST Import Purchase Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtSGSTPurchasePercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPurchasePercentage);
                    ajxmngr.Alert("Please Provide in Purchase Type Master for SGST%");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                hdfSGSTExportSaleTypeID.Value = hdfIGSTExportSaleTypeID.Value;
                if (hdfSGSTExportSaleTypeID.Value == "" || hdfSGSTExportSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTExportSaleType);
                    ajxmngr.Alert("Please Provide SGST Export Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //
                // if ((purchaseIGST != 0 || SaleIGST != 0))
                {
                    var varsaletypeIGST = Convert.ToDecimal(SaleIGST / 2);
                    if (Convert.ToDecimal(txtCGSTPercentage.Text) != varsaletypeIGST)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPercentage);
                        ajxmngr.Alert(" CGST SaleType%  should be Half of IGSTSaleType% in Sale Type Master");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    else if (Convert.ToDecimal(txtSGSTPercentage.Text) != varsaletypeIGST)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPercentage);
                        ajxmngr.Alert(" SGST SaleType% should be Half of IGSTSaleType% in Sale Type Master");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    var varpurchasetypeIGST = Convert.ToDecimal(purchaseIGST / 2);
                    if (Convert.ToDecimal(txtCGSTPurchasePercentage.Text) != varpurchasetypeIGST)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPurchasePercentage);
                        ajxmngr.Alert(" CGST PurchaseType% should be  Half of IGSTPurchaseType% in Purchase Type Master");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (Convert.ToDecimal(txtSGSTPurchasePercentage.Text) != varpurchasetypeIGST)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPurchasePercentage);
                        ajxmngr.Alert("SGST PurchaseType% should be half of IGSTPurchaseType% in Purchase Type Master.");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }




                }


            }
            ///////////////////////////////////////
            ///
            if (varSSCID == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
            {
                //IGST
                if (hdfIGSTSaleTypeID.Value == "" || hdfIGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTSaleType);
                    ajxmngr.Alert("Please Provide IGST Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtIGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
                    ajxmngr.Alert("Please Provide in Sale Type Master for IGST %");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                
                //Compare SaleIGST AND PurchaseIGST
                //decimal purchaseIGST = Convert.ToDecimal(txtIGSTPurchasePercentage.Text);
                decimal SaleIGST = Convert.ToDecimal(txtIGSTPercentage.Text);         

                if (hdfIGSTExportSaleTypeID.Value == "" || hdfIGSTExportSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTExportSaleType);
                    ajxmngr.Alert("Please Provide IGST Export Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //CGST
                if (hdfCGSTSaleTypeID.Value == "" || hdfCGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTSaleType);
                    ajxmngr.Alert("Please Provide CGST Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtCGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPercentage);
                    ajxmngr.Alert("Please Provide in Sale Type Master for CGST");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                hdfCGSTExportSaleTypeID.Value = hdfIGSTExportSaleTypeID.Value;
                if (hdfCGSTExportSaleTypeID.Value == "" || hdfCGSTExportSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTExportSaleType);
                    ajxmngr.Alert("Please Provide CGST Export Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //SGST

                if (hdfSGSTSaleTypeID.Value == "" || hdfSGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
                    ajxmngr.Alert("Please Provide SGST Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtSGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPercentage);
                    ajxmngr.Alert("Please Provide in Sale Type Master for SGST%");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }   

                hdfSGSTExportSaleTypeID.Value = hdfIGSTExportSaleTypeID.Value;
                if (hdfSGSTExportSaleTypeID.Value == "" || hdfSGSTExportSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTExportSaleType);
                    ajxmngr.Alert("Please Provide SGST Export Sale Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //
                // if ((purchaseIGST != 0 || SaleIGST != 0))
                {
                    var varsaletypeIGST = Convert.ToDecimal(SaleIGST / 2);
                    if (Convert.ToDecimal(txtCGSTPercentage.Text) != varsaletypeIGST)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPercentage);
                        ajxmngr.Alert(" CGST SaleType%  should be Half of IGSTSaleType% in Sale Type Master");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    else if (Convert.ToDecimal(txtSGSTPercentage.Text) != varsaletypeIGST)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPercentage);
                        ajxmngr.Alert(" SGST SaleType% should be Half of IGSTSaleType% in Sale Type Master");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }             
                }


            }
            if (varSSCID == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination))
            {

                //IGST
                if (hdfIGSTLocalPurchaseTypeID.Value == "" || hdfIGSTLocalPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTLocalPurchaseType);
                    ajxmngr.Alert("Please Provide IGST GL Local TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (hdfIGSTImportPurchaseTypeID.Value == "" || hdfIGSTImportPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTImportPurchaseType);
                    ajxmngr.Alert("Please Provide IGST GL Import TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtIGSTPurchasePercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPurchasePercentage);
                    ajxmngr.Alert("Please Provide GL Purchase IGST %");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else
                {
                    txtCGSTPurchasePercentage.Text = Math.Round((Convert.ToDecimal(txtIGSTPurchasePercentage.Text.ToString()) / 2), 2).ToString();
                    txtSGSTPurchasePercentage.Text = Math.Round((Convert.ToDecimal(txtIGSTPurchasePercentage.Text.ToString()) / 2), 2).ToString();
                }

                //CGST
                if (hdfCGSTLocalPurchaseTypeID.Value == "" || hdfCGSTLocalPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTLocalPurchaseType);
                    ajxmngr.Alert("Please Provide CGST GL Local TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                hdfCGSTImportPurchaseTypeID.Value = hdfIGSTImportPurchaseTypeID.Value;
                if (hdfCGSTImportPurchaseTypeID.Value == "" || hdfCGSTImportPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTImportPurchaseType);
                    ajxmngr.Alert("Please Provide CGST GL Import TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtCGSTPurchasePercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPurchasePercentage);
                    ajxmngr.Alert("Please Provide GL TCD Purchase CGST %");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //SGST

                if (hdfSGSTLocalPurchaseTypeID.Value == "" || hdfSGSTLocalPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTLocalPurchaseType);
                    ajxmngr.Alert("Please Provide SGST GL Local TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                hdfSGSTImportPurchaseTypeID.Value = hdfIGSTImportPurchaseTypeID.Value;
                if (hdfSGSTImportPurchaseTypeID.Value == "" || hdfSGSTImportPurchaseTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTImportPurchaseType);
                    ajxmngr.Alert("Please Provide SGST GL Import TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtSGSTPurchasePercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPurchasePercentage);
                    ajxmngr.Alert("Please Provide GL TCD Purchase SGST %");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            ///////////////////////////////////////
            if (varSSCID == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination))
            {
                //IGST
                if (hdfIGSTSaleTypeID.Value == "" || hdfIGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTSaleType);
                    ajxmngr.Alert("Please Provide IGST GL TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtIGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
                    ajxmngr.Alert("Please Provide GL TCD IGST %");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else
                {
                    txtCGSTPercentage.Text = Math.Round((Convert.ToDecimal(txtIGSTPercentage.Text.ToString()) / 2), 2).ToString();
                    txtSGSTPercentage.Text = Math.Round((Convert.ToDecimal(txtIGSTPercentage.Text.ToString()) / 2), 2).ToString();
                }

                //CGST
                if (hdfCGSTSaleTypeID.Value == "" || hdfCGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTSaleType);
                    ajxmngr.Alert("Please Provide CGST GL TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtCGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPercentage);
                    ajxmngr.Alert("Please Provide  GL TCD CGST %");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //SGST
                if (hdfSGSTSaleTypeID.Value == "" || hdfSGSTSaleTypeID.Value == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
                    ajxmngr.Alert("Please Provide SGST GL TCD Type");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtSGSTPercentage.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPercentage);
                    ajxmngr.Alert("Please Provide  GL TCD SGST %");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        //Sale Type
        protected void imgbtnIGSTSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            //txtIGSTSaleType_TextChanged(sender, e);
            txtIGSTSaleType_TextChanged1(sender, e);
        }
        protected void imgbtnCGSTSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCGSTSaleType_TextChanged(sender, e);
        }

        protected void imgbtnSGSTSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSGSTSaleType_TextChanged(sender, e);
        }

        protected void txtIGSTSaleType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
                Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtIGSTSaleType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, 1);
                txtIGSTPercentage_TextChanged(null, null);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, txtIGST.Text.Trim());
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)
                {
                    txtIGSTPercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct)
                {
                    txtIGSTPercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }

            }

            ViewState["ImageButtonClicked"] = false;

            hdfIGSTSaleTypeID.Value = My_DataRow["ID"].ToString();
            txtIGSTSaleType.Text = My_DataRow["Description"].ToString();

            ViewState["Search_From_TextChange"] = true;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
            // txtIGSTPercentage.ReadOnly = true;
            if (hdfIGSTSaleTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTSaleType);
            }
        }

        protected void txtCGSTSaleType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
              Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtCGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCGSTSaleType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtCGSTSaleType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, 1);
                txtIGSTPercentage_TextChanged(null, null);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtCGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCGSTSaleType.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, txtCGST.Text.Trim());
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)
                {

                    txtCGSTPercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();

                }
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct)
                {

                    txtCGSTPercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();

                }

            }
            ViewState["ImageButtonClicked"] = false;

            hdfCGSTSaleTypeID.Value = My_DataRow["ID"].ToString();
            txtCGSTSaleType.Text = My_DataRow["Description"].ToString();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
            ViewState["Search_From_TextChange"] = true;
            //txtCGSTPercentage.ReadOnly = true;
            if (hdfCGSTSaleTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTSaleType);
            }
        }

        protected void txtSGSTSaleType_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            DataRow My_DataRow;
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
                Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtSGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSGSTSaleType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtSGSTSaleType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, 1);
                txtIGSTPercentage_TextChanged(null, null);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtSGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSGSTSaleType.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, txtSGST.Text.Trim());
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)
                {
                    txtSGSTPercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct)
                {
                    txtSGSTPercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }

            }
            ViewState["ImageButtonClicked"] = false;


            hdfSGSTSaleTypeID.Value = My_DataRow["ID"].ToString();
            txtSGSTSaleType.Text = My_DataRow["Description"].ToString();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            ViewState["Search_From_TextChange"] = true;
            //txtSGSTPercentage.ReadOnly = true;

            if (hdfSGSTSaleTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTLocalPurchaseType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
            }
        }



        //Local Purchase Type

        protected void imgbtnIGSTLocalPurchaseType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIGSTLocalPurchaseType_TextChanged(sender, e);
        }
        protected void imgbtnCGSTLocalPurchaseType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCGSTLocalPurchaseType_TextChanged(sender, e);
        }

        protected void imgbtnSGSTLocalPurchaseType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSGSTLocalPurchaseType_TextChanged(sender, e);
        }


        protected void txtIGSTLocalPurchaseType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow);

            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
             Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtIGSTLocalPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTLocalPurchaseType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtIGSTLocalPurchaseType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, 1);
                txtIGSTPurchasePercentage_TextChanged(null, null);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtIGSTLocalPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTLocalPurchaseType.ID, out My_DataRow, 1, 1, objLogin_Information.LoginOrganizationUnitID, txtIGST.Text.Trim());
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)
                {
                    txtIGSTPurchasePercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct)
                {
                    txtIGSTPurchasePercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }

            }

            ViewState["ImageButtonClicked"] = false;

            hdfIGSTLocalPurchaseTypeID.Value = My_DataRow["ID"].ToString();
            txtIGSTLocalPurchaseType.Text = My_DataRow["Description"].ToString();

            ViewState["Search_From_TextChange"] = true;
            // txtIGSTPurchasePercentage.ReadOnly = true;
            if (hdfIGSTLocalPurchaseTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPurchasePercentage);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTLocalPurchaseType);
            }
        }

        protected void txtCGSTLocalPurchaseType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow);
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
             Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtCGSTLocalPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCGSTLocalPurchaseType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtCGSTLocalPurchaseType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, 1);
                txtIGSTPurchasePercentage_TextChanged(null, null);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtCGSTLocalPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCGSTLocalPurchaseType.ID, out My_DataRow, 1, 1, objLogin_Information.LoginOrganizationUnitID, txtCGST.Text.Trim());
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)
                {
                    txtCGSTPurchasePercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct)
                {
                    txtCGSTPurchasePercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }

            }

            ViewState["ImageButtonClicked"] = false;

            hdfCGSTLocalPurchaseTypeID.Value = My_DataRow["ID"].ToString();
            txtCGSTLocalPurchaseType.Text = My_DataRow["Description"].ToString();

            //txtCGSTPurchasePercentage.ReadOnly = true;
            ViewState["Search_From_TextChange"] = true;

            if (hdfCGSTLocalPurchaseTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTLocalPurchaseType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTLocalPurchaseType);
            }
        }

        protected void txtSGSTLocalPurchaseType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow);
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
             Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtSGSTLocalPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSGSTLocalPurchaseType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtSGSTLocalPurchaseType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, 1);
                txtIGSTPurchasePercentage_TextChanged(null, null);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtSGSTLocalPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSGSTLocalPurchaseType.ID, out My_DataRow, 1, 1, objLogin_Information.LoginOrganizationUnitID, txtSGST.Text.Trim());
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)
                {
                    txtSGSTPurchasePercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct)
                {
                    txtSGSTPurchasePercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }

            }

            ViewState["ImageButtonClicked"] = false;

            hdfSGSTLocalPurchaseTypeID.Value = My_DataRow["ID"].ToString();
            txtSGSTLocalPurchaseType.Text = My_DataRow["Description"].ToString();

            ViewState["Search_From_TextChange"] = true;
            //txtSGSTPurchasePercentage.ReadOnly = true;
            if (hdfSGSTLocalPurchaseTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTImportPurchaseType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTLocalPurchaseType);
            }
        }

        //Import Purchase Type

        protected void imgbtnIGSTImportPurchaseType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIGSTImportPurchaseType_TextChanged(sender, e);
        }
        protected void imgbtnCGSTImportPurchaseType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCGSTImportPurchaseType_TextChanged(sender, e);
        }

        protected void imgbtnSGSTImportPurchaseType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSGSTImportPurchaseType_TextChanged(sender, e);
        }

        protected void txtIGSTImportPurchaseType_TextChanged(object sender, EventArgs e)

        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow);
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
              Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtIGSTImportPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTImportPurchaseType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtIGSTImportPurchaseType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, 1);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtIGSTImportPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTImportPurchaseType.ID, out My_DataRow);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtIGSTImportPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTImportPurchaseType.ID, out My_DataRow,1,1,objLogin_Information.LoginOrganizationUnitID, txtIGST.Text.Trim());
            }
            ViewState["ImageButtonClicked"] = false;

            hdfIGSTImportPurchaseTypeID.Value = My_DataRow["ID"].ToString();
            txtIGSTImportPurchaseType.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;

            if (hdfIGSTImportPurchaseTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTImportPurchaseType);
            }
        }

        protected void txtCGSTImportPurchaseType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow);
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
             Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtCGSTImportPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCGSTImportPurchaseType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtCGSTImportPurchaseType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, 1);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtCGSTImportPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCGSTImportPurchaseType.ID, out My_DataRow);
            }

            ViewState["ImageButtonClicked"] = false;

            hdfCGSTImportPurchaseTypeID.Value = My_DataRow["ID"].ToString();
            txtCGSTImportPurchaseType.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;

            if (hdfCGSTImportPurchaseTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPurchasePercentage);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTImportPurchaseType);
            }
        }
        protected void txtSGSTImportPurchaseType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow);
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
             Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtSGSTImportPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSGSTImportPurchaseType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtSGSTImportPurchaseType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, 1);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtSGSTImportPurchaseType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSGSTImportPurchaseType.ID, out My_DataRow);
            }
            ViewState["ImageButtonClicked"] = false;

            hdfSGSTImportPurchaseTypeID.Value = My_DataRow["ID"].ToString();
            txtSGSTImportPurchaseType.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;

            if (hdfSGSTImportPurchaseTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPurchasePercentage);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTImportPurchaseType);
            }
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                //Exit
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtIGSTSaleType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfIGSTSaleTypeID);//hdf
                                            varControlArrayList.Add(null);//code
                                            varControlArrayList.Add(txtIGSTSaleType);
                                            varControlArrayList.Add(txtIGSTPercentage);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_43, varSearchComponent.Length);
                                            if (txtIGSTSaleType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
                                            }
                                            else
                                            {
                                                ViewState["IGST_SaleTypeID"] = 0;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTSaleType);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtCGSTSaleType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCGSTSaleTypeID);//hdf
                                            varControlArrayList.Add(null);//code
                                            varControlArrayList.Add(txtCGSTSaleType);
                                            varControlArrayList.Add(txtCGSTPercentage);


                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_43, varSearchComponent.Length);
                                            if (txtCGSTSaleType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
                                            }
                                            else
                                            {
                                                ViewState["CGST_SaleTypeID"] = 0;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTSaleType);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtSGSTSaleType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSGSTSaleTypeID);//hdf
                                            varControlArrayList.Add(null);//code
                                            varControlArrayList.Add(txtSGSTSaleType);
                                            varControlArrayList.Add(txtSGSTPercentage);


                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_43, varSearchComponent.Length);
                                            if (txtSGSTSaleType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTLocalPurchaseType);
                                            }
                                            else
                                            {
                                                ViewState["SGST_SaleTypeID"] = 0;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
                                            }
                                        }

                                        //Export
                                        if (varSearchComponent[2].ToString() == txtIGSTExportSaleType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfIGSTExportSaleTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtIGSTExportSaleType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_43, varSearchComponent.Length);
                                            if (txtIGSTExportSaleType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTExportSaleType);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtCGSTExportSaleType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCGSTExportSaleTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtCGSTExportSaleType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_43, varSearchComponent.Length);
                                            if (txtCGSTExportSaleType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTExportSaleType);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtSGSTExportSaleType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSGSTExportSaleTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtSGSTExportSaleType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_43, varSearchComponent.Length);
                                            if (txtSGSTExportSaleType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTExportSaleType);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory:
                                    {
                                        //Local
                                        if (varSearchComponent[2].ToString() == txtIGSTLocalPurchaseType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfIGSTLocalPurchaseTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtIGSTLocalPurchaseType);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtIGSTPurchasePercentage);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_19, varSearchComponent.Length);
                                            if (txtIGSTLocalPurchaseType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPurchasePercentage);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTLocalPurchaseType);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtCGSTLocalPurchaseType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCGSTLocalPurchaseTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtCGSTLocalPurchaseType);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtCGSTPurchasePercentage);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_19, varSearchComponent.Length);
                                            if (txtCGSTLocalPurchaseType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTImportPurchaseType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTLocalPurchaseType);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtSGSTLocalPurchaseType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSGSTLocalPurchaseTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtSGSTLocalPurchaseType);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtSGSTPurchasePercentage);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_19, varSearchComponent.Length);
                                            if (txtSGSTLocalPurchaseType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTImportPurchaseType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTLocalPurchaseType);
                                            }
                                        }


                                        //Import
                                        if (varSearchComponent[2].ToString() == txtIGSTImportPurchaseType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfIGSTImportPurchaseTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtIGSTImportPurchaseType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtIGSTImportPurchaseType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTImportPurchaseType);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtCGSTImportPurchaseType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCGSTImportPurchaseTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtCGSTImportPurchaseType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtCGSTImportPurchaseType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPurchasePercentage);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTImportPurchaseType);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtSGSTImportPurchaseType.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSGSTImportPurchaseTypeID);//hdf
                                            varControlArrayList.Add(null);//CODE
                                            varControlArrayList.Add(txtSGSTImportPurchaseType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtSGSTImportPurchaseType.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTImportPurchaseType);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch:
                                    {
                                        //Purchase Type A/c Definition
                                        if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
                                        {
                                            if (varSearchComponent[2].ToString() == txtIGSTSaleType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfIGSTSaleTypeID);//hdf
                                                varControlArrayList.Add(null);//code
                                                varControlArrayList.Add(txtIGSTSaleType);


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (txtIGSTSaleType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
                                                }
                                                else
                                                {
                                                    ViewState["IGST_SaleTypeID"] = 0;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTSaleType);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtCGSTSaleType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCGSTSaleTypeID);//hdf
                                                varControlArrayList.Add(null);//code
                                                varControlArrayList.Add(txtCGSTSaleType);


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (txtCGSTSaleType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPercentage);
                                                }
                                                else
                                                {
                                                    ViewState["CGST_SaleTypeID"] = 0;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTSaleType);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtSGSTSaleType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSGSTSaleTypeID);//hdf
                                                varControlArrayList.Add(null);//code
                                                varControlArrayList.Add(txtSGSTSaleType);


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (txtSGSTSaleType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTPercentage);
                                                }
                                                else
                                                {
                                                    ViewState["SGST_SaleTypeID"] = 0;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTSaleType);
                                                }
                                            }
                                        }
                                        //Expense Type A/c Definition
                                        if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination)
                                        {
                                            //Local
                                            if (varSearchComponent[2].ToString() == txtIGSTLocalPurchaseType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfIGSTLocalPurchaseTypeID);//hdf
                                                varControlArrayList.Add(null);//CODE
                                                varControlArrayList.Add(txtIGSTLocalPurchaseType);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtIGSTLocalPurchaseType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTImportPurchaseType);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTLocalPurchaseType);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtCGSTLocalPurchaseType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCGSTLocalPurchaseTypeID);//hdf
                                                varControlArrayList.Add(null);//CODE
                                                varControlArrayList.Add(txtCGSTLocalPurchaseType);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtCGSTLocalPurchaseType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTImportPurchaseType);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTLocalPurchaseType);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtSGSTLocalPurchaseType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSGSTLocalPurchaseTypeID);//hdf
                                                varControlArrayList.Add(null);//CODE
                                                varControlArrayList.Add(txtSGSTLocalPurchaseType);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtSGSTLocalPurchaseType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTImportPurchaseType);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTLocalPurchaseType);
                                                }
                                            }


                                            //Import
                                            if (varSearchComponent[2].ToString() == txtIGSTImportPurchaseType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfIGSTImportPurchaseTypeID);//hdf
                                                varControlArrayList.Add(null);//CODE
                                                varControlArrayList.Add(txtIGSTImportPurchaseType);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtIGSTImportPurchaseType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPurchasePercentage);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTImportPurchaseType);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtCGSTImportPurchaseType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCGSTImportPurchaseTypeID);//hdf
                                                varControlArrayList.Add(null);//CODE
                                                varControlArrayList.Add(txtCGSTImportPurchaseType);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtCGSTImportPurchaseType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTPurchasePercentage);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTImportPurchaseType);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtSGSTImportPurchaseType.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSGSTImportPurchaseTypeID);//hdf
                                                varControlArrayList.Add(null);//CODE
                                                varControlArrayList.Add(txtSGSTImportPurchaseType);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtSGSTImportPurchaseType.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTImportPurchaseType);
                                                }
                                            }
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

        protected void txtIGSTPercentage_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {

                decimal varIGSTSale = Convert.ToDecimal(txtIGSTPercentage.Text == "" ? "0" : txtIGSTPercentage.Text);
                if (varIGSTSale > Convert.ToDecimal(100))
                {
                    txtIGSTPercentage.Text = "0";
                    txtCGSTPercentage.Text = "0";
                    txtSGSTPercentage.Text = "0";
                    ajxmngr.Alert("Percentage should not be greater than 100.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
                    return;
                }

                txtCGSTPercentage.Text = Math.Round((varIGSTSale / 2), 2).ToString();
                txtSGSTPercentage.Text = Math.Round((varIGSTSale / 2), 2).ToString();
            }
        }

        protected void txtIGSTPurchasePercentage_TextChanged(object sender, EventArgs e)
        {

            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination)
            {
                decimal varIGSTPurchase = Convert.ToDecimal(txtIGSTPurchasePercentage.Text == "" ? "0" : txtIGSTPurchasePercentage.Text);

                if (varIGSTPurchase > Convert.ToDecimal(100))
                {
                    txtIGSTPurchasePercentage.Text = "0";
                    txtCGSTPurchasePercentage.Text = "0";
                    txtSGSTPurchasePercentage.Text = "0";
                    ajxmngr.Alert("Percentage should not be greater than 100.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPurchasePercentage);
                    return;
                }
                txtCGSTPurchasePercentage.Text = Math.Round((varIGSTPurchase / 2), 2).ToString();
                txtSGSTPurchasePercentage.Text = Math.Round((varIGSTPurchase / 2), 2).ToString();
            }

        }


        protected void imgbtnIGSTExportSaleType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIGSTExportSaleType_TextChanged(sender, e);

        }

        protected void txtIGSTExportSaleType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
                Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtIGSTExportSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTExportSaleType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtIGSTExportSaleType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, 1);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTExportSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTExportSaleType.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, "");//txtIGST.Text.Trim()
            }

            ViewState["ImageButtonClicked"] = false;

            hdfIGSTExportSaleTypeID.Value = My_DataRow["ID"].ToString();
            txtIGSTExportSaleType.Text = My_DataRow["Description"].ToString();

            ViewState["Search_From_TextChange"] = true;

            if (hdfIGSTExportSaleTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTExportSaleType);
            }
        }

        protected void imgbtnCGSTExportSaleType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCGSTExportSaleType_TextChanged(sender, e);

        }
        protected void txtCGSTExportSaleType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
                Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtCGSTExportSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCGSTExportSaleType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtCGSTExportSaleType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, 1);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtCGSTExportSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCGSTExportSaleType.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, "");//txtCGST.Text.Trim()
            }

            ViewState["ImageButtonClicked"] = false;

            hdfCGSTExportSaleTypeID.Value = My_DataRow["ID"].ToString();
            txtCGSTExportSaleType.Text = My_DataRow["Description"].ToString();

            ViewState["Search_From_TextChange"] = true;

            if (hdfCGSTExportSaleTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCGSTExportSaleType);
            }
        }

        protected void imgbtnSGSTExportSaleType_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSGSTExportSaleType_TextChanged(sender, e);

        }

        protected void txtSGSTExportSaleType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
                Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtSGSTExportSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSGSTExportSaleType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtSGSTExportSaleType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, 1);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtSGSTExportSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSGSTExportSaleType.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, "");//txtSGST.Text.Trim()
            }

            ViewState["ImageButtonClicked"] = false;

            hdfSGSTExportSaleTypeID.Value = My_DataRow["ID"].ToString();
            txtSGSTExportSaleType.Text = My_DataRow["Description"].ToString();

            ViewState["Search_From_TextChange"] = true;

            if (hdfSGSTExportSaleTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSGSTExportSaleType);
            }
        }

        protected void txtIGSTSaleType_TextChanged1(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination ||
                Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtIGSTSaleType.Text.Trim(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable, false, BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, 1);
                txtIGSTPercentage_TextChanged(null, null);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, txtIGSTSaleType.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIGSTSaleType.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, txtIGST.Text.Trim());
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem)
                {
                    txtIGSTPercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }
                if (Convert.ToInt32(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct)
                {
                    txtIGSTPercentage.Text = My_DataRow["ParentTCDIDPerc"].ToString();
                }

            }

            ViewState["ImageButtonClicked"] = false;

            hdfIGSTSaleTypeID.Value = My_DataRow["ID"].ToString();
            txtIGSTSaleType.Text = My_DataRow["Description"].ToString();

            ViewState["Search_From_TextChange"] = true;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
            // txtIGSTPercentage.ReadOnly = true;
            if (hdfIGSTSaleTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTPercentage);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIGSTSaleType);
            }
        }
    }
}