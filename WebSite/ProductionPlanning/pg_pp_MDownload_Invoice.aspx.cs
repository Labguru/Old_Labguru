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
using Ionic.Zip;

namespace DentaSoft.Reports
{
    public partial class pg_pp_MDownload_Invoice : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownload_Invoice, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MDownloadInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    dtpFromDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    dtpToDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    hlnkHelp.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);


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
       
        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgCustomerCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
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
                               
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                            }
                                        }
                                    }
                                    break;
                               

                               
                            }
                        }
                    }
                    break;
            }
        }

     
        #region Download
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (txtCustomerCode.Text == "")
            {
                ajxmngr.Alert("Please Provide Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (dtpToDate.SelectedDate==null)
            {
                ajxmngr.Alert("Please Provide To Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }else
            if(dtpFromDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide To From Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }

            DateTime fromdate = Convert.ToDateTime(dtpFromDate.SelectedDate);
            DateTime todate1 = Convert.ToDateTime(dtpToDate.SelectedDate);
            if (fromdate > todate1)
            {
                ajxmngr.Alert("From Date Must be Less Than To Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }
           
            DateTime Todate = Convert.ToDateTime(dtpToDate.SelectedDate);
            DateTime Fromdate = Convert.ToDateTime(dtpFromDate.SelectedDate);

            TimeSpan differenceindays = Todate - Fromdate;
            if(differenceindays.Days >31)
            {
                ajxmngr.Alert("Allow To Download Invoice For One month Only");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().Download_Invoice(
                     Convert.ToInt32(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue),
                     Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                     Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                     Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate)
                    );
                if (ds == null || ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Invoice Found For Download !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDownload);
                    return;
                }
                else
                {
                    using (ZipFile zip = new ZipFile())
                    {
                        string AzurePath = "";
                        DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

                        if (dsServerPath != null)
                        {
                            AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
                        }

                        for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                        {
                            string downloadImagepath = @"C:\MyImages";
                            string finalFileName = string.Empty;
                            string path = ds.Tables[0].Rows[j]["FilePath"].ToString();
                            string FileName = ds.Tables[0].Rows[j]["Transactionnumber"].ToString();
                            string FileType = "PDF";

                            if (!path.Contains(AzurePath))
                            {
                                System.IO.FileInfo file = new System.IO.FileInfo(path);
                                if (file.Exists)
                                {
                                    zip.AddFile(path, cmbType.SelectedItem.Text);

                                }
                            }

                            else if (new BL_Common.AzureStorage().downloadFile_New(path))
                            {
                                string file = System.IO.Path.GetFileName(path);
                                finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                                zip.AddFile(finalFileName, "Files").FileName = FileName + "." + FileType;
                            }
                            if (j == (ds.Tables[0].Rows.Count - 1))
                            { 
                                Response.ContentType = "application/zip";
                                Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(cmbType.SelectedItem.Text) + ".zip"));
                                zip.Save(Response.OutputStream);

                                DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                                FileInfo[] args = dinfo.GetFiles();

                                for (int k = 0; k < args.Length; k++)
                                {
                                    args[k].Delete();
                                }

                                Response.End();
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDownload);
            }
        }
        #endregion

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
            }
        }

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                dtpFromDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                dtpToDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

      
       

      

       

  

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
        }

        protected void imgCustomerCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

     

       

  

       
    

       

       
     

      



   

    
    }
}
