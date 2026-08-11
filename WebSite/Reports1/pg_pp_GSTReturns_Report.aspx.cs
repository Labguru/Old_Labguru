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
using System.Windows.Forms;
using OfficeOpenXml;
using Excel = Microsoft.Office.Interop.Excel;
using Ionic.Zip;
using System.Reflection;
using System.Net;
using Telerik.Web.UI.Upload;
using System.Threading;
using ClosedXML.Excel;



namespace DentaSoft.Reports
{
    public partial class pg_pp_GSTReturns_Report : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;
        private static Microsoft.Office.Interop.Excel.Workbook mWorkBook;
        private static Microsoft.Office.Interop.Excel.Sheets mWorkSheets;
        private static Microsoft.Office.Interop.Excel.Worksheet mWSheet1;
        private static Microsoft.Office.Interop.Excel.Application oXL;
       

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {


            if (!Page.IsPostBack)
            {

                //CopyFile();
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                //ReadExistingExcel();
                //RadProgressArea1.Localization.UploadedFiles = "Completed Steps: ";
                //RadProgressArea1.Localization.CurrentFileName = "Step: ";
                //RadProgressArea1.Localization.TotalFiles = "Total Steps:";
                DateTime varStartDate, varEndDate;
                DateTime now = DateTime.UtcNow;
                varStartDate = new DateTime(now.Year, now.Month, 1);
                // varEndDate = varStartDate.AddMonths(1).AddDays(-1); enddate
                varEndDate = DateTime.UtcNow;
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;
                try
                {


                    Fill_Combo();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    //ViewState["TypeID"] = Convert.ToInt16(Request.QueryString["ReportTypeID"]);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);

                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }

        }
        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGSTReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_GSTReturns, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGSTSheetType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_GSTReturns_Sheets, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(cmbGSTReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGSTReportType.SelectedValue));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGSTName, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_GSTName, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginCompanyID,
                objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

        }

        protected void grdGSTReturnsReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdGSTReturnsReport.DataSource = (ViewState["GSTReturnsReport"] as DataTable);
            }
        }



        #region Clear_Page_Control
        protected void btnClear_Click(object sender, EventArgs e)
        {

            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.SelectedDate = null;
                //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                //    (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                //    0, objLogin_Information.LoginUserID, false, true);
                //}
                //else
                //{
                //    cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                //    cmbOrganizationUnit.Visible = false;
                //}


                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void grdGSTReturnsReport_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            //if (
            //e.Column.UniqueName == "Rate" ||
            //e.Column.UniqueName == "Amount" ||
            //e.Column.UniqueName == "Consumable Unit Rate" ||
            //e.Column.UniqueName == "Consumable Unit Amount" ||
            //e.Column.UniqueName == "Amount INR" ||
            //e.Column.UniqueName == "Exchange Rate" ||
            //e.Column.UniqueName == "TCDAmount" ||
            //e.Column.UniqueName == "Invoice TCD Amount" ||
            //e.Column.UniqueName == "External TCD Amount" ||
            //e.Column.UniqueName == "Consumable Unit Rate" ||
            //e.Column.UniqueName == "Consumable Unit Invoice TCD Amount" ||
            //e.Column.UniqueName == "Consumable Unit External TCD Amount" ||
            //e.Column.UniqueName == "Consumable Unit Amount (INR)" ||
            //e.Column.UniqueName == "TCD" ||
            //e.Column.UniqueName == "Amount (INR)" ||
            //e.Column.UniqueName == "T % C Amount" ||
            //e.Column.UniqueName == "Amount Consumed" ||
            //e.Column.UniqueName == "Discount" ||
            //e.Column.UniqueName == "Transfer Rate" ||
            //e.Column.UniqueName == "Transfer Amount"
            //    )
            //{
            //    GridBoundColumn boundColumn = e.Column as GridBoundColumn;
            //    boundColumn.DataFormatString = "{0:f2}";
            //}
            //if (e.Column.UniqueName == "Transaction Date" || e.Column.UniqueName == "PO Date" || e.Column.UniqueName == "Transaction date")
            //{
            //    GridBoundColumn boundColumn = e.Column as GridBoundColumn;
            //    boundColumn.DataFormatString = "{0:d}";
            //}
        }

        protected void grdGSTReturnsReport_ItemCommand(object sender, GridCommandEventArgs e)
        {

            grdGSTReturnsReport.ExportSettings.FileName = cmbGSTReportType.SelectedItem.Text + "_"+ cmbGSTSheetType.SelectedItem.Text;
        }

       
        protected void grdGSTReturnsReport_ItemCreated(object sender, GridItemEventArgs e)
        {
            //if (e.Item.ItemType == GridItemType.CommandItem)
            //{
            //    try
            //    {
            //        if (Convert.ToBoolean((ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
            //        {
            //            var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
            //            BtnExceltoExcel.Visible = false;
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        ajxmngr.Alert(ex.Message);
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGSTReturnsReport);

            //    }

            //}


        }

        protected void grdGSTReturnsReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdGSTReturnsReport.Rebind();
        }
        protected void cmbGSTReportType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGSTSheetType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_GSTReturns_Sheets, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbGSTReportType.SelectedValue);
        }


        #region Get Detail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            DataSet dsGetGSTReport;
            if (cmbGSTSheetType.SelectedValue == "")
            {
                ajxmngr.Alert("Please select Sheet Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGSTSheetType);
                return;
            }
            if (cmbGSTReportType.SelectedValue == "")
            {
                ajxmngr.Alert("Please select Report Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGSTReportType);
                return;
            }
            if (dtpStartingDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Date Range.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }
            if (dtpEndingDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Date Range.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                return;
            }

            int Result = DateTime.Compare(Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate));
            if (Result == 1)
            {
                ajxmngr.Alert("From date cannot be greather than To Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }

            if(cmbGSTSheetType.SelectedValue == "0")
            {
                ajxmngr.Alert("Cannot be select sheet name as ALL. Kindly select the particular sheet name to view the detail.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }

            try
            {
                GetGSTReturnData(out dsGetGSTReport);

                if (dsGetGSTReport == null)
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return;
                }
                else if (dsGetGSTReport.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return;
                }

                DataTable dtMergeAllSheet = new DataTable();
                int LastTableIndex = dsGetGSTReport.Tables.Count - 1;
                for (int i = 0; i < dsGetGSTReport.Tables.Count; i++)
                {

                    if (dsGetGSTReport.Tables[i].Columns.Contains("SheetID"))
                    {
                        dsGetGSTReport.Tables[i].Columns.Remove("SheetID");
                    }
                    if (LastTableIndex != i) //Exclude Last Table Sheet Name Sequence
                    {
                        dtMergeAllSheet.Merge(dsGetGSTReport.Tables[i]);
                    }


                }
                if (dtMergeAllSheet.Rows.Count > 0)
                {
                    DataTable dtOUGSTNoFilter = new DataTable();
                    int varOUGSTNo = Convert.ToInt32(cmbGSTName.SelectedValue);

                    if (varOUGSTNo != 0) //ALL
                    {

                        var rows1 = dtMergeAllSheet.AsEnumerable()
                                .Where(x => x.Field<string>("OUGSTNo") ==
                                cmbGSTName.SelectedItem.Text.Substring(cmbGSTName.SelectedItem.Text.LastIndexOf('-') + 1).Trim());



                        if (rows1.Any())
                        {
                            dtOUGSTNoFilter = rows1.CopyToDataTable();

                        }
                        else
                        {
                            ajxmngr.Alert("No Record Found !!!");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                            return;
                        }


                        ViewState["dtGSTReturnsReport"] = dtOUGSTNoFilter;
                        grdGSTReturnsReport.DataSource = dtOUGSTNoFilter;
                        grdGSTReturnsReport.VirtualItemCount = dtOUGSTNoFilter.Rows.Count;
                        grdGSTReturnsReport.CurrentPageIndex = 0;
                        grdGSTReturnsReport.Rebind();
                    }
                    else
                    {

                        ViewState["dtGSTReturnsReport"] = dtMergeAllSheet;
                        grdGSTReturnsReport.DataSource = dtMergeAllSheet;
                        grdGSTReturnsReport.VirtualItemCount = dtMergeAllSheet.Rows.Count;

                        grdGSTReturnsReport.CurrentPageIndex = 0;
                        grdGSTReturnsReport.Rebind();

                    }
                }
                else
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);

                    ViewState["dtGSTReturnsReport"] = null;
                    grdGSTReturnsReport.DataSource = null;
                    grdGSTReturnsReport.VirtualItemCount = 0;
                    grdGSTReturnsReport.CurrentPageIndex = 0;
                    grdGSTReturnsReport.Rebind();
                    return;
                }
                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }


        #endregion

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            DataSet dsGetGSTReport;
            try
            {
                if (cmbGSTSheetType.SelectedValue == "")
                {
                    ajxmngr.Alert("Please select Sheet Type.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGSTSheetType);
                    return;
                }
                if (cmbGSTReportType.SelectedValue == "")
                {
                    ajxmngr.Alert("Please select Report Type.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGSTReportType);
                    return;
                }
                if (dtpStartingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Date Range.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }
                if (dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Date Range.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                    return;
                }
                int Result = DateTime.Compare(Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate));
                if (Result == 1)
                {
                    ajxmngr.Alert("From date cannot be greather than To Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }

                GetGSTReturnData(out dsGetGSTReport);

                if (dsGetGSTReport == null)
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return;
                }
                else if (dsGetGSTReport.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return;
                }


                int r = 0;
                int LastTableIndex = dsGetGSTReport.Tables.Count - 1;
                foreach (string tablename in dsGetGSTReport.Tables[LastTableIndex].Rows[0][0].ToString().Split(','))
                {
                    dsGetGSTReport.Tables[r].TableName = tablename;
                    r++;
                }


                DataSet dsGSTReturns_Configuration = new DataSet();
                dsGSTReturns_Configuration = objWS_ProductionPlanning.PP_GSTReturns_Configuration(
                        Convert.ToInt16(cmbGSTReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGSTReportType.SelectedValue),
                        0);
                FileCopyAndWriteAndDownload(dsGSTReturns_Configuration, dsGetGSTReport);
                //RadProgressArea1.Visible = true;
                //   FileCopyAndWriteAndDownload(dsGSTReturns_Configuration, GSTReportDataTable, GSTReportDataSet);


            }
            catch (ThreadAbortException)
            {
            }
            catch (Exception ex)
            {
                //RadProgressArea1.Visible = false;
                ajxmngr.Alert(ex.Message);
                return;
            }

        }
        //public DataTable GSTReportData;
        //public DataSet GSTReportDataSet;

        private void GetGSTReturnData(out DataSet dsGetGSTReport)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

           
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            dsGetGSTReport = new DataSet();
            dsGetGSTReport = objWS_ProductionPlanning.PP_GSTReturnReport_Report(
                  Convert.ToInt16(cmbGSTReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGSTReportType.SelectedValue),
                  Convert.ToInt16(cmbGSTSheetType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGSTSheetType.SelectedValue),
                   objLogin_Information.LoginCompanyID,
                   objLogin_Information.LoginOrganizationUnitID,
                    Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), objLogin_Information.LoginUserID,
                    0);

        }
         
        private void FileCopyAndWriteAndDownload(DataSet dsGSTReturns_Configuration, DataSet dsGetGSTReport)
        {


            string ReportType = cmbGSTReportType.SelectedItem.Text;
            string FileName = ReportType;
            string FileType = "xlsx";
            //string FileType = "xls";


            int varOUGSTNo = Convert.ToInt16(cmbGSTName.SelectedValue);
            List<string> ListOUGSTNo = new List<string>();
            if (varOUGSTNo == 0) //ALL
            {
                for (int s = 0; s < cmbGSTName.Items.Count; s++)
                {
                    ListOUGSTNo.Add(cmbGSTName.Items[s].Text.Substring(cmbGSTName.Items[s].Text.LastIndexOf('-') + 1));
                }
                ListOUGSTNo.RemoveAt(0); //Remove All From List
            }
            else
            {
                ListOUGSTNo.Add(cmbGSTName.SelectedItem.Text.Substring(cmbGSTName.SelectedItem.Text.LastIndexOf('-') + 1));
            }

            var DistinctListOUGSTNo = ListOUGSTNo.Distinct().ToList();


            DataSet NewFileFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.GSTReturns);

            string PhysicalFilePath = NewFileFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
            string PhysicalFilePath_New = "";
            string CurrentMonth = DateTime.Now.ToString("HH:mm:ss:ffff");
            var Timestamp = GetTimestamp(DateTime.Now);

            string[] FilePathSheetList = new string[] { };

            //RadProgressContext context = RadProgressContext.Current;
            //context.SecondaryTotal = "100";

            //context.SecondaryValue = "Total " + Convert.ToString(DistinctListOUGSTNo.Count) + " files";



            for (int i = 0; i < DistinctListOUGSTNo.Count; i++)
            {

                string OldFolderPath = Server.MapPath("~/Import File/" + "GSTReturns" + "/" + ReportType + "." + "xlsx");
                // string OldFolderPath = Server.MapPath("~/Import File/" + "GSTReturns" + "/" + ReportType + "." + "xls");
                string OuGSTNo = DistinctListOUGSTNo[i].ToString();
                OuGSTNo = (OuGSTNo == "" ? "NA" : OuGSTNo);
                string OrginalOuGSTNo = DistinctListOUGSTNo[i].Trim().ToString();

                PhysicalFilePath_New = PhysicalFilePath + ReportType + "_" + OuGSTNo + "_" + Timestamp + "." + FileType;
                File.Copy(OldFolderPath, PhysicalFilePath_New);

                //context.SecondaryPercent = Convert.ToInt32(((i + 1) / Convert.ToDecimal((ListOUGSTNo.Count + 1))) * 100).ToString();
                //context.CurrentOperationText = "File writing in GST No: " + ListOUGSTNo[i].ToString();
                FileWrite(OrginalOuGSTNo,   PhysicalFilePath_New, dsGSTReturns_Configuration, dsGetGSTReport);
                //  FileWrite(OrginalOuGSTNo, dtGSTReturnsReport, PhysicalFilePath_New, dsGSTReturns_Configuration, Ds_AllSheetData);
                FilePathSheetList = new List<string>(FilePathSheetList) { PhysicalFilePath_New }.ToArray();

            }
            //context.CurrentOperationText = "Creating zip file";
            DownloadFilesZip(FilePathSheetList, ReportType);
            //context.CurrentOperationText = "File Downloaded.";

        }

       
        public void FileWrite(string OuGstNo,  string FilePath, DataSet dsGSTReturns_Configuration, DataSet dsGetGSTReport)
        {

            int varSheetID = Convert.ToInt16(cmbGSTSheetType.SelectedValue);
            List<string> SheetList = new List<string>();
            if (varSheetID == 0) //ALL
            {
                for (int s = 0; s < cmbGSTSheetType.Items.Count; s++)
                {
                    SheetList.Add(cmbGSTSheetType.Items[s].Text);
                }
                SheetList.RemoveAt(0); //To Rmove All From List

            }
            else
            {
                SheetList.Add(cmbGSTSheetType.SelectedItem.Text);
            }
            for (int i = 0; i < SheetList.Count; i++)
            {
                DataTable SheetConfigurationfiltertable = new DataTable();

                SheetConfigurationfiltertable = dsGSTReturns_Configuration.Tables[0]
                     .AsEnumerable()
                     .Where(myRow => myRow.Field<string>("SheetName").Trim() == SheetList[i].Trim())
                    .CopyToDataTable();


                 
                DataTable dtOUGSTAndSheetFilterData = new DataTable();

                if (dsGetGSTReport.Tables.Contains(SheetList[i]))
                {


                    var rows1 = dsGetGSTReport.Tables[SheetList[i]].AsEnumerable()
                     .Where(myRow => myRow.Field<string>("OUGSTNo").Trim() == OuGstNo &&
                      myRow.Field<string>("SheetName").Trim() == SheetList[i].Trim());

                    if (rows1.Any())
                        dtOUGSTAndSheetFilterData = rows1.CopyToDataTable();
 
                    if (dtOUGSTAndSheetFilterData.Rows.Count != 0)
                    {
                        

                        XLWorkbook workbook = new XLWorkbook(FilePath);
                      
                        IXLWorksheet mWSheet1 = workbook.Worksheet(SheetList[i]);

                        //Microsoft.Office.Interop.Excel.Range range = (Excel.Range)mWSheet1.CellsUsed();
                        //int colCount = range.Columns.Count;
                        //int rowCount = range.Rows.Count;



                        int rowCount = Convert.ToInt32(SheetConfigurationfiltertable.Rows[0]["SheetStartRowPositionNumber"]);


                        if (dtOUGSTAndSheetFilterData.Columns.Contains("OUGSTNo"))
                        {
                            dtOUGSTAndSheetFilterData.Columns.Remove("OUGSTNo");  //Remove Extra Columns
                        }
                        if (dtOUGSTAndSheetFilterData.Columns.Contains("SheetName"))
                        {
                            dtOUGSTAndSheetFilterData.Columns.Remove("SheetName");  //Remove Extra Columns
                        }
                        if (dtOUGSTAndSheetFilterData.Columns.Contains("SheetID"))
                        {
                            dtOUGSTAndSheetFilterData.Columns.Remove("SheetID");  //Remove Extra Columns
                        }


                        for (int index = 0; index < dtOUGSTAndSheetFilterData.Rows.Count; index++)
                        {
                            for (int j = 0; j < dtOUGSTAndSheetFilterData.Columns.Count; j++)
                            {
                                if (SheetList[i] == "Nil Rated")
                                {
                                    mWSheet1.Cell(rowCount + index, j + 2).Value = dtOUGSTAndSheetFilterData.Rows[index][j];
                                }
                                else
                                {
                                    mWSheet1.Cell(rowCount + index, j + 1).Value = dtOUGSTAndSheetFilterData.Rows[index][j];
                                }

                            }
                        }
                        workbook.Save();
                        mWSheet1 = null;
                        workbook = null;
                        // oXL.Quit();
                        //GC.WaitForPendingFinalizers();
                        //GC.Collect();
                        GC.WaitForPendingFinalizers();
                        GC.Collect();

                    }
                }
                // }

            }




        }
 

        public void DownloadFile(string FilePath)
        {
            FileInfo myfile = new FileInfo(FilePath);
            if (myfile.Exists)
            {
                Response.ClearContent();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", myfile.Name));
                // Add the file size into the response header
                Response.AddHeader("Content-Length", myfile.Length.ToString());
                // Set the ContentType
                Response.ContentType = ReturnExtension(myfile.Extension.ToLower());
                // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
                Response.TransmitFile(myfile.FullName);
            }
           
        }

        public void DownloadFilesZip(string [] FilePath,string varReportType)
        {
            using (ZipFile zip = new ZipFile())
            {
                zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                //zip.AddDirectoryByName("Files");

                //string filePath = (row.FindControl("lblFilePath") as Label).Text;


                for (int i = 0; i < FilePath.Length; i++)
                {

                    zip.AddFile(FilePath[i], "Files");
                }
               
              

                //Vikash added this code
                if (zip.Count > 0)
                {
                    string zipName = varReportType +".zip";



                    Response.Clear();
                    Response.BufferOutput = false;
                    Response.ContentType = "application/zip";
                    Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                    zip.Save(Response.OutputStream);
                    Response.End();
                     

                    //Response.Clear();
                    //Response.BufferOutput = false;
                    //Response.ContentType = "application/zip";
                    //Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                    //zip.Save(Response.OutputStream);
                    //RadProgressArea1.Visible = false;
                    //RadProgressManager1.Visible = false;
                    //RadProgressManager1.Attributes.Add("style", "display:none");
                    //RadProgressArea1.Attributes.Add("style", "display:none");
                    //RadProgressArea1.Attributes.Add("style", "visibility: hidden");
                    // ajxmngr.Alert("File Downloaded Successfully");
                    // HttpContext.Current.ApplicationInstance.CompleteRequest();
                    //HttpContext.Current.Response.End();
                    //Response.End();
                }


            }
        }
        
        private string ReturnExtension(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                case ".log":
                    return "text/HTML";
                case ".txt":
                    return "text/plain";
                case ".doc":
                    return "application/ms-word";
                case ".tiff":
                case ".tif":
                    return "image/tiff";
                case ".asf":
                    return "video/x-ms-asf";
                case ".avi":
                    return "video/avi";
                case ".zip":
                    return "application/zip";
                case ".xlsx":
                case ".csv":
                    return "application/vnd.ms-excel";
                case ".gif":
                    return "image/gif";
                case ".jpg":
                case "jpeg":
                    return "image/jpeg";
                case ".bmp":
                    return "image/bmp";
                case ".wav":
                    return "audio/wav";
                case ".mp3":
                    return "audio/mpeg3";
                case ".mpg":
                case "mpeg":
                    return "video/mpeg";
                case ".rtf":
                    return "application/rtf";
                case ".asp":
                    return "text/asp";
                case ".pdf":
                    return "application/pdf";
                case ".fdf":
                    return "application/vnd.fdf";
                case ".ppt":
                    return "application/mspowerpoint";
                case ".dwg":
                    return "image/vnd.dwg";
                case ".msg":
                    return "application/msoutlook";
                case ".xml":
                case ".sdxl":
                    return "application/xml";
                case ".xdp":
                    return "application/vnd.adobe.xdp+xml";
                default:
                    return "application/octet-stream";
            }
        }

        public static String GetTimestamp(DateTime value)
        {
            return value.ToString("yyyyMMddHHmmssffff");
        }

     

      
    }
}
