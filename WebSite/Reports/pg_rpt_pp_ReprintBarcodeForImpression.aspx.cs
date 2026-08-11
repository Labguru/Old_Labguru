using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing; 
using System.IO;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_ReprintBarcodeForImpression : System.Web.UI.Page
    {
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_PP_GenerateBarCode_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_PP_GenerateBarCode_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_ReceivedFinishJobRegister, objLogin_Information.LoginLanguageID, true);

        }

        #endregion

        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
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
                //cmbGroupBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                // cmbOrderBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;               

                Set_Duration_Information(true);
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    hdfOrganizationUnit.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    //  int varLastImpressionInvoiceNo;
                    //  BL_Common.Form_Common_Method.Get_CommonID(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression), objLogin_Information.LoginReferenceID,
                    //Convert.ToInt32(cmbNumberingType.SelectedValue), objLogin_Information.ServerDate.Date, out varLastImpressionInvoiceNo);
                    //  txtLastImpressionNo.Text = varLastImpressionInvoiceNo.ToString();
                    //  getLastTransactionNo();
                    //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoofImressions);
                }

                // txtNoofImressions.Text = "";
                txtFromCode.Text = "";
                txtToCode.Text = "";
                (Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0].Rows.Clear();
                (Session["ReprintBarcodeInformationDetails"] as DataSet).AcceptChanges();
                grdBarcodeInformation.DataSource = (DataSet)Session["ReprintBarcodeInformationDetails"];
                grdBarcodeInformation.Rebind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromCode);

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

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0], "Select") == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBarcodeInformation);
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

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_GenerateBarCode_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Default_Value_In_Controls();
                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();


                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBarcodeInformation);
                    Session["ReprintBarcodeInformationDetails"] = SQL_MyDataSet_Detail_Information;
                    grdBarcodeInformation.DataSource = (DataSet)Session["ReprintBarcodeInformationDetails"];
                    grdBarcodeInformation.VirtualItemCount = (Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0].Rows.Count;
                    grdBarcodeInformation.Rebind();
                    ViewState["grdBarcodeInformation_Edit_Row"] = true;

                    // cmbModule.Items.Add(new RadComboBoxItem("Select", "0"));
                    cmbModule.Items.Add(new RadComboBoxItem("BarCode For Impression", "4007"));
                    cmbModule.Items.Add(new RadComboBoxItem("BarCode For Employee", "4009"));
                    cmbModule.SelectedValue = "4007";





                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        //private void getLastTransactionNo()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

        //    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
        //    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.GenerateBarcodeForImpression_Search_Reprint(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression), objLogin_Information.LoginUserID,
        //        objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
        //                   Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), "", "", 0
        //                  );
        //    // txtLastImpressionInvoiceNo.Text = SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows[0]["TransactionNo"].ToString();
        //    if (SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows.Count > 0)
        //    {
        //        txtLastImpressionInvoiceNo.Text = SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows[0]["TransactionNo"].ToString();
        //    }
        //    else
        //    {
        //        txtLastImpressionInvoiceNo.Text = "";
        //    }
        //}
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SetLoginOrganizationUnitDetail();
        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromCode);
                //string var = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //int varLastImpressionInvoiceNo;
                    //var = BL_Common.Form_Common_Method.Get_CommonID(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression), objLogin_Information.LoginReferenceID,
                    //Convert.ToInt32(cmbNumberingType.SelectedValue), objLogin_Information.ServerDate.Date, out varLastImpressionInvoiceNo);
                    //txtLastImpressionNo.Text = varLastImpressionInvoiceNo.ToString();
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnit.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                //  txtLastImpressionNo.Text = "";
                imgbtnOrganizationUnit.Enabled = true;
            }
        }


        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["ReprintBarcodeInformationDetails"] as DataSet);
                for (int i = 0; i < grdBarcodeInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] = (grdBarcodeInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["ReprintBarcodeInformationDetails"] = SQL_MyDataSet_Detail_Information;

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


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if ((Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    try
                    {
                        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        int varError_Number = 0;
                        if (varError_Number == 0)
                        {
                            ReportDocument myReportDocument = new ReportDocument();
                            if (cmbModule.SelectedValue == "4007")//BarCode For Impression
                            {
                                //if (cmbNoofLabels.SelectedValue == "2")
                                //{
                                    myReportDocument.Load(Server.MapPath("rpt_pp_RePrintBarCode.rpt"));
                                //}
                                //else //4
                                //{
                                //    myReportDocument.Load(Server.MapPath("rpt_pp_RePrintBarCode_4.rpt"));
                                //}
                            }
                            else//4009 - BarCode For Employee
                            {
                                //if (cmbNoofLabels.SelectedValue == "2")
                                //{
                                    myReportDocument.Load(Server.MapPath("rpt_pp_PrintBarCode.rpt"));
                                //}
                                //else //4
                                //{
                                    //myReportDocument.Load(Server.MapPath("rpt_pp_PrintBarCode_4.rpt"));
                                //}
                            }

                            //Add the Barcode column to the DataSet
                            // (Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0].Columns.Add(new DataColumn("Barcode", typeof(byte[])));

                            //We'll use Code 128 Barcode Symbology
                            //  BaseBarcode b = BarcodeFactory.GetBarcode(Symbology.Code128);

                            //  b.NarrowBarWidth = 3;
                            //  b.Height = 300;
                            //  b.FontHeight = 0.3F;
                            //  //Now, generate and fill barcode images
                            // // DataSet abc = (Session["ReprintBarcodeInformationDetails"] as DataSet);
                            // // DataRow[] drRow;
                            ////  drRow = (Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0].Select("Select = true");

                            //  foreach (DataRow dr in (Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0].Rows)
                            //  {
                            //      //We'll encode the ID column
                            //      b.Number = (string)dr["TransactionNo"];

                            //      //Create bitmap and save it to BarcodeImage column
                            //      MemoryStream ms = new MemoryStream();
                            //      b.Save(ms, ImageType.Png, 300, 300);
                            //      dr["Barcode"] = ms.GetBuffer();
                            //  }


                            //  myReportDocument.SetDataSource(drRow);

                            //Create an instance of Linear Barcode
                            //Use DataMatrixCrystal for Data Matrix
                            //Use PDF417Crystal for PDF417
                            //Use QRCodeCrystal for QR Code


                            //LinearCrystal barcode = new LinearCrystal();
                            ////Barcode settings
                            //barcode.Type = BarcodeType.CODE128;
                            //barcode.BarHeight = 50; //50 pixel
                            //barcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;

                            //foreach (DataRow dr in (Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0].Rows)
                            //{
                            //    barcode.Data = dr["ImpressionNo"].ToString() + "";
                            //    byte[] imageData = barcode.drawBarcodeAsBytes();
                            //    dr["Barcode"] = imageData;
                            //}
                            //PrintOptions a = new PrintOptions();
                            // a.pr


                            if (objWS_ProductionPlanning.Show_RPT_PP_GenerateBarcode(Session, this, myReportDocument,
                                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression,
                                objLogin_Information.OrganizationLanguageID,
                                objLogin_Information.LoginLanguageID,
                                objLogin_Information.LoginRoleTypeID,
                                 objLogin_Information.LoginCompanyID,
                                Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginReferenceID,
                                true,
                               (Session["ReprintBarcodeInformationDetails"] as DataSet),
                                txtOrganizationUnit.Text, Convert.ToByte(cmbNoofLabels.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return;
                            }

                           // CreatePNRFile();
                        }
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                            }
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void cmbGroupBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmbGroupBy.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    cmbOrderBy.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Auto_Common_OrderBy.Ascending)).ToString();
            //}
            //else
            //{
            //    cmbOrderBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //}
        }

        #region Search Component

        protected void imgbtnOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationcode_TextChanged(sender, e);
        }

        protected void txtOrganizationcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnit.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //int varLastImpressionInvoiceNo;
                    //var = BL_Common.Form_Common_Method.Get_CommonID(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression), objLogin_Information.LoginReferenceID,
                    //Convert.ToInt32(cmbNumberingType.SelectedValue), objLogin_Information.ServerDate.Date, out varLastImpressionInvoiceNo);
                    //txtLastImpressionNo.Text = varLastImpressionInvoiceNo.ToString();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {

                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnit);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnit.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    //int varLastImpressionInvoiceNo;
                                                    //string var = "";
                                                    //var = BL_Common.Form_Common_Method.Get_CommonID(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression), objLogin_Information.LoginReferenceID,
                                                    //Convert.ToInt32(cmbNumberingType.SelectedValue), objLogin_Information.ServerDate.Date, out varLastImpressionInvoiceNo);
                                                    //txtLastImpressionNo.Text = varLastImpressionInvoiceNo.ToString();
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromCode);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

        protected void grdBarcodeInformation_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {

        }

        protected void grdBarcodeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdBarcodeInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdBarcodeInformation.Items.Count; i++)
                {
                    grdBarcodeInformation.Items[i].Edit = true;
                }
                grdBarcodeInformation.Rebind();
                SetSelectColumnForAttributes();
                ViewState["grdBarcodeInformation_Edit_Row"] = false;
            }


        }
        private void SetSelectColumnForAttributes()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["ReprintBarcodeInformationDetails"] as DataSet;
            for (int i = 0; i < grdBarcodeInformation.Items.Count; i++)
            {
                (grdBarcodeInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]);

                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryExist"]) == true)
                {
                    grdBarcodeInformation.Items[i]["JobEntryExist"].BackColor = Color.Blue;
                }
            }
        }

        protected void grdBarcodeInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdBarcodeInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdBarcodeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdBarcodeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }


        protected void grdBarcodeInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBarcodeInformation.DataSource = (Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0];
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

                grdBarcodeInformation.DataSource = (DataSet)Session["ReprintBarcodeInformationDetails"];
                grdBarcodeInformation.VirtualItemCount = (Session["ReprintBarcodeInformationDetails"] as DataSet).Tables[0].Rows.Count;
                grdBarcodeInformation.Rebind();
                ViewState["grdBarcodeInformation_Edit_Row"] = true;
            }
        }

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            try
            {
                //*** Screen wise changes for parameter                                                                                            
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.GenerateBarcodeForImpression_Search_Reprint(Convert.ToInt16(cmbModule.SelectedValue), objLogin_Information.LoginUserID,
                    objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                               Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), txtFromCode.Text.Trim(), txtToCode.Text.Trim(), 1
                              );

                Session["ReprintBarcodeInformationDetails"] = SQL_MyDataSet_Detail_Information;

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

        #region Create a pnr file//Grid New Code

        private void CreatePNRFile()
        {
            DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
            try
            {
                string fileLoc = "D:\\" + txtFromCode.Text + "-" + txtToCode.Text + ".txt";
                SQL_MyDataSet_Detail_Information1 = (Session["ReprintBarcodeInformationDetails"] as DataSet);
                if (SQL_MyDataSet_Detail_Information1.Tables.Count == 2)
                {
                    if (SQL_MyDataSet_Detail_Information1.Tables[1].Rows.Count > 0)
                    {
                        FileStream fs = null;
                        if (!File.Exists(fileLoc))
                        {
                            using (fs = File.Create(fileLoc))
                            {

                            }
                        }

                        using (StreamWriter sw = new StreamWriter(fileLoc))
                        {
                            string varMiddleTxt = "";
                            sw.Write(SQL_MyDataSet_Detail_Information1.Tables[1].Rows[0]["Prefix"]);
                            sw.Write(Environment.NewLine);
                            for (int i = 0; i < SQL_MyDataSet_Detail_Information1.Tables[0].Rows.Count; i++)
                            {
                                varMiddleTxt = "";
                                varMiddleTxt = varMiddleTxt +
                                SQL_MyDataSet_Detail_Information1.Tables[1].Rows[0]["Middle"] +
                                SQL_MyDataSet_Detail_Information1.Tables[0].Rows[i]["TransactionNo"].ToString();
                                sw.Write(varMiddleTxt);
                                sw.Write(Environment.NewLine);
                            }
                            sw.Write(SQL_MyDataSet_Detail_Information1.Tables[1].Rows[0]["Suffix"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Error in Creating txt File" + ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information1 = null;
            }
        }


        #endregion





    }
}
