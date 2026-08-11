using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MDownLoad : System.Web.UI.Page
    {


        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MDownloadInformationDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
       
        const string pconst_grdFilesInformation_Edit = "Edit";
        const string pconst_grdFilesInformation_Delete = "Delete";
        const string pconst_grdFilesInformation_FileName = "FileName#";
        const string pconst_grdFilesInformation_FileSize = "FileSize";
        const string pconst_grdFilesInformation_ScanImage = "ScanImage";
        const string pconst_grdFilesInformation_View = "View";

        const int pconst_grdFilesInformation_ColIndex_Edit = 0;
        const int pconst_grdFilesInformation_ColIndex_Delete = 1;
        const int pconst_grdFilesInformation_ColIndex_FileName = 2;
        const int pconst_grdFilesInformation_ColIndex_FileSize = 3;
        const int pconst_grdFilesInformation_ColIndex_ScanImage = 4;
        const int pconst_grdFilesInformation_ColIndex_View = 5;

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MDownload_Search(objLogin_Information.LoginCustomerID);
                Session["PP_MDownload_Detail"] = SQL_MyDataSet_Detail_Information;
                Session["PP_MDownload_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        private void Set_Grid_Value_From_DataSet()
        {
            try
            {
                if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdDownload.DataSource = (DataSet)Session["PP_MDownload_Detail"];
                    grdDownload.VirtualItemCount = (Session["PP_MDownload_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdDownload.CurrentPageIndex = 0;
                    grdDownload.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownload, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MDownload_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownload, hlnkHelp);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet();

                    if ((Session["PP_MDownload_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert((ViewState["PP_MDownload_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }


        #region Grid Related code

        protected void grdDownload_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                //SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownload_Detail"];

                for (int i = 0; i < grdDownload.Items.Count; i++)
                {
                    grdDownload.Items[i].Edit = true;
                    //BL_Common.Form_Common_Method.Set_Edit_Delete_Column(grdDownload, (Session["PP_MDownload_Detail"] as DataSet).Tables[0], pconst_grdFilesInformation_Edit, pconst_grdFilesInformation_Delete, i);
                }
            }
            ViewState["Set_Edit_Delete_Column"] = false;
            grdDownload.Rebind();
        }

        protected void grdDownload_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDownload.DataSource = (DataSet)Session["PP_MDownload_Detail"];
            }
        }

        protected void grdDownload_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDownload, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDownload, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdDownload);
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_MDownload_Detail"] as DataSet;
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varRowIndex = item.ItemIndex;

            if (varRowIndex != -1 && SQL_MyDataSet_Detail_Information != null)
            {
                byte[] ImageArray = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[varRowIndex][pconst_grdFilesInformation_ScanImage] as byte[];
                string FileName = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[varRowIndex][pconst_grdFilesInformation_ColIndex_FileName].ToString();
                Session["ImageArray"] = ImageArray;
                Response.Redirect("../General/pg_General_UDownloadSupport.aspx?image=" + ImageArray + "&filename=" + FileName + "");
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_MDownload_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
            }
        }



        protected void grdDownload_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                //  Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName) //  Not Possible
            {
                Session["PP_MDownload_Detail"] = null;
                Session["PP_MDownload_Detail"] = (Session["PP_MDownload_Detail_Original"] as DataSet).Copy();
            }

            if (e.CommandName == RadGrid.EditCommandName)
            {
                Session["ScanImage"] = (Session["PP_MDownload_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[e.Item.ItemIndex][pconst_grdFilesInformation_ScanImage] as byte[];
                Session["ImageName"] = (Session["PP_MDownload_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[e.Item.ItemIndex][pconst_grdFilesInformation_ColIndex_FileName];

            }

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                Session["ScanImage"] = null;
                Session["ImageName"] = null;
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownload_Detail"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdDownload.EditItems.Count != 0) || (grdDownload.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownload_Detail"];

                    ViewState["IsInitInsertMode"] = true;
                }
            }
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }
    }
}
