using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Utility
{
    public partial class pg_BulkUpload : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdSalesZoneMapping_Edit = "Edit";
        const string pconst_grdSalesZoneMapping_Delete = "Delete";
        const string pconst_grdSalesZoneMapping_SalesZoneDetailID = "SalesZoneDetailID";
        const string pconst_grdSalesZoneMapping_SalesZoneID = "SalesZoneID";
        const string pconst_grdSalesZoneMapping_EmployeeID = "EmployeeID";
        const string pconst_grdSalesZoneMapping_EmployeeCode = "EmployeeCode#";
        const string pconst_grdSalesZoneMapping_Employee = "Employee";
        const string pconst_grdSalesZoneMapping_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdSalesZoneMapping_EffectiveTo = "EffectiveTo";
        const string pconst_grdSalesZoneMapping_NewEffectiveFrom = "NewEffectiveFrom";
        const string pconst_grdSalesZoneMapping_Remark = "Remark";
        const string pconst_grdSalesZoneMapping_Createdby = "Createdby";
        const string pconst_grdSalesZoneMapping_CreationDate = "CreationDate";
        const string pconst_grdSalesZoneMapping_ModifyBy = "ModifyBy";
        const string pconst_grdSalesZoneMapping_ModificationDate = "ModificationDate";




        const int pconst_grdSalesZoneMapping_ColIndex_Edit = 0;
        const int pconst_grdSalesZoneMapping_ColIndex_Delete = 1;
        const int pconst_grdSalesZoneMapping_ColIndex_SalesZoneDetailID = 2;
        const int pconst_grdSalesZoneMapping_ColIndex_SalesZoneID = 3;
        const int pconst_grdSalesZoneMapping_ColIndex_EmployeeID = 4;
        const int pconst_grdSalesZoneMapping_ColIndex_EmployeeCode = 5;
        const int pconst_grdSalesZoneMapping_ColIndex_Employee = 6;
        const int pconst_grdSalesZoneMapping_ColIndex_EffectiveFrom = 7;
        const int pconst_grdSalesZoneMapping_ColIndex_EffectiveTo = 8;
        const int pconst_grdSalesZoneMapping_ColIndex_NewEffectiveFrom = 9;
        const int pconst_grdSalesZoneMapping_ColIndex_Remark = 10;
        const int pconst_grdSalesZoneMapping_ColIndex_CreatedBy = 8;
        const int pconst_grdSalesZoneMapping_ColIndex_CreationDate = 9;
        const int pconst_grdSalesZoneMapping_ColIndex_ModifyBy = 10;
        const int pconst_grdSalesZoneMapping_ColIndex_ModificationDate = 11;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    //lnkbtnDownloadFileFormat.Visible = false;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.pg_BulkUpload, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.pg_BulkUpload), objLogin_Information.LoginRoleID, 0);
                    lnkbtnDownloadFileFormat.NavigateUrl = "~/Import File/" + cmbReportType.SelectedItem.Text.Replace(" ", string.Empty) + ".xlsx";


                    lnkbtnViewErrorDetails.Visible = false;
                    grdExcelData.Visible = false;
                    btnSave.Enabled = false;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }

                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_PayRoll_Masters), objLogin_Information.LoginRoleID, 0);
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet ds_result = new DataSet();
            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != cmbReportType.SelectedItem.Text.Replace(" ", string.Empty))
                    {
                        ajxmngr.Alert("File name is not same as dowloaded file name.");
                        return;
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx"; //".xls";//
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 5) + ".xlsx";     //".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }

                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;


                    ds_result = new BL_Common.Form_Common_Method().BulkUpload_Utility((ViewState["strFileType"].ToString()), (ViewState["strNewPath"].ToString()), Session, Convert.ToInt32(cmbReportType.SelectedValue));



                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["Bulk_Upload_Detail"] = ds_result;
                            ViewState["Bulk_Upload_Detail_Original"] = ds_result.Copy();
                            grdExcelData.Visible = true;
                            BL_Common.Grid_Common_Function.Clear_Grid(grdExcelData);
                            grdExcelData.DataSource = (DataSet)ViewState["Bulk_Upload_Detail"];
                            grdExcelData.DataBind();
                            btnSave.Enabled = true;
                            ViewState["Bulk_Upload_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["Bulk_Upload_UploadErrorDetails"] = ds_result;
                            ViewState["Bulk_Upload_Detail_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdUploadErrorDetails);
                            grdExcelData.DataSource = (DataSet)ViewState["Bulk_Upload_Detail"];
                            grdExcelData.DataBind();

                            ViewState["Bulk_Upload_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            grdExcelData.Visible = false;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["Bulk_Upload_Detail"] = ds_result;
                        ViewState["Bulk_Upload_Detail_Original"] = ds_result.Copy();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdExcelData);
                        grdExcelData.DataSource = (DataSet)ViewState["Bulk_Upload_Detail"];
                        grdExcelData.DataBind();
                        
                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["Bulk_Upload_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            grdExcelData.Visible = false;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["Bulk_Upload_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            grdExcelData.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
        }

        protected void cmbReportType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbReportType.SelectedValue != "")
            {
                string strReport = cmbReportType.SelectedItem.Text.Replace(" ", string.Empty);
                lnkbtnDownloadFileFormat.NavigateUrl = "~/Import File/" + cmbReportType.SelectedItem.Text.Replace(" ", string.Empty) + ".xlsx";
            }
        }
        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["Bulk_Upload_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    int varError_Number = 0;
                    varError_Number = new BL_Common.Form_Common_Method().BulkUploadInsertDelete(Convert.ToInt32(cmbReportType.SelectedValue), (ViewState["Bulk_Upload_Detail"] as DataSet), Session);
                    if (varError_Number == 0)
                    {
                        ajxmngr.Alert("Excel Uploaded Successfully.");
                        BL_Common.Grid_Common_Function.Clear_Grid(grdExcelData);
                        grdExcelData.Visible = false;
                        ViewState["Bulk_Upload_Detail"] = null;
                        btnSave.Visible = false;
                        //cmbReportType.SelectedValue = "0";
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                
            }
        }
    }
}