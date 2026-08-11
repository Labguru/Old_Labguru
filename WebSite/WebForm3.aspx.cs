using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Telerik.Web.UI;
using System.IO;

namespace DentaSoft
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Set_Grid_Value_From_DataSet(true);
                string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton1, "") + "};";
                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true); 
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdScanDocumentInformation);
                    Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MUploadScanDocumentDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MUploadScanDocument_Search_Detail_Information(objLogin_Information.OrganizationLanguageID,
                    //    objLogin_Information.LoginLanguageID,
                    //    objLogin_Information.LoginRoleTypeID,
                    //    objLogin_Information.LoginReferenceID,
                    //    varScanDocumentSettingID,
                    //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    //    Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                    //    Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                    //    varGetDetailInfo,
                    //    ViewState["DBCode"].ToString()
                    //    );
                    //Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //Session["PP_MUploadScanDocumentDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    //ViewState["Set_Edit_Delete_Column"] = true;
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

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdScanDocumentInformation.DataSource = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet);
                    grdScanDocumentInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        protected void grdScanDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {

                grdScanDocumentInformation.DataSource = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet);

            }
        }

        protected void grdScanDocumentInformation_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem item in grdScanDocumentInformation.Items)
                for (int i = 0; i <= 0; i++)
                {
                    item.Edit = true;
                }
            grdScanDocumentInformation.Rebind();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            SetImageAvailableNew();
        }
        private void SetImageAvailableNew()
        {
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository"));
            FileInfo[] args = dinfo.GetFiles();

            if (args.Length == 0)
            {
                ajxmngr.Alert("Please Select File To Upload.");
                return;
            }

            //DataRow[] dr;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                string varFileName, varFileType;
                string varFileNameWithoutExtension;
                long varFileLength;
                for (int j = 0; j < args.Length; j++)
                {
                    varFileName = args[j].Name;
                    varFileLength = args[j].Length;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                    varFileType = varFileName.Substring(varFileName.LastIndexOf('.')+1);
                    string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository");
                    BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                    byte[] varImageArray = new byte[varFileLength];
                    int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);

                    DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    dr_NewRow["FileName"] = varFileNameWithoutExtension;
                    dr_NewRow["FileType"] = varFileType;
                    dr_NewRow["FileSize"] = varFileLength;
                    dr_NewRow["UploadedFile"] = varImageArray;

                    binReader.Close();
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                }


                for (int j = 0; j < args.Length; j++)
                {
                    args[j].Delete();
                }                 
            }

            Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
            grdScanDocumentInformation.DataSource = SQL_MyDataSet_Detail_Information;
            grdScanDocumentInformation.DataBind();
        }
        protected void imgbtnRemove_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];

            try
            {
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.RemoveAt(item.ItemIndex);
                    SQL_MyDataSet_Detail_Information.AcceptChanges();
                    Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdScanDocumentInformation.DataSource = SQL_MyDataSet_Detail_Information;
                    grdScanDocumentInformation.DataBind();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
    
    }
}
