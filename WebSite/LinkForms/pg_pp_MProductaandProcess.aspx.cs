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
using BL_Common;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_pp_MProductaandProcess : System.Web.UI.Page
    {
        //*** Replace PP_MProductBrand With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MProductBrand = 0;

        const string pconst_grdProductProcess_Select = "Select";
        const string pconst_grdProductProcess_ProductID = "ProductID";
        const string pconst_grdProductProcess_Product = "Product";
        const string pconst_grdProductProcess_ProcessID = "ProcessID";
        const string pconst_grdProductProcess_Process = "Process";
        const string pconst_grdProductProcess_JobEntryID = "JobEntryID";
        const string pconst_grdProductProcess_JobEntryReferenceID = "JobEntryReferenceID";

        const int pconst_grdProductProcess_ColIndex_Select = 0;
        const int pconst_grdProductProcess_ColIndex_ProductID = 1;
        const int pconst_grdProductProcess_ColIndex_Product = 2;
        const int pconst_grdProductProcess_ColIndex_ProcessID = 3;
        const int pconst_grdProductProcess_ColIndex_Process = 4;
        const int pconst_grdProductProcess_ColIndex_JobEntryID = 5;
        const int pconst_grdProductProcess_ColIndex_JobEntryReferenceID = 6;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
        int pvarDataSet_RowCounter;

        #endregion




        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                int varcount = Convert.ToInt32((ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0].Rows[0]["TotalCount"]);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0], pconst_grdProductProcess_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductProcess);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (varcount != (Session["RestrictProcessDTO"] as List<RestrictProcessDTO>).Count)
                {
                    ajxmngr.Alert("Please select all Product and Process for the selected Impression no");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductProcess);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_MultiLanguage_Attribute()
        {
            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductType) + ",'" + ViewState["ProductTypeID"].ToString() + "',0,0,true)");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    ViewState["ImpressionNo"] = Request.QueryString["ImpressionNo"].ToString();
                    //ViewState["TicketRegisterID"] = Request.QueryString["TicketRegisterID"].ToString(); 
                    txtCode.Text = Convert.ToString(ViewState["ImpressionNo"]);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ProductTypeID"] = 0;
                    ViewState["ProductID"] = 0;
                    ViewState["DepartmentDetail_Edit_Row"] = true;
                    ViewState["DepartmentSelected"] = false;
                    Set_MultiLanguage_Attribute();
                    //if (Convert.ToInt32(ViewState["TicketRegisterID"]) != 0)
                    //{
                    //    Search_Detail_Information_RestrictedProcess(Convert.ToInt32(ViewState["TicketRegisterID"]));
                    //}
                    Set_Grid_Value_From_DataSet(Convert.ToString(ViewState["ImpressionNo"]));
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(string varImpressionNo)
        {
            try
            {
                if (Search_Detail_Information(varImpressionNo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProductProcess.DataSource = (DataSet)ViewState["HR_MEmployee_Detail"];
                    grdProductProcess.VirtualItemCount = (ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdProductProcess.DataBind();
                    ViewState["DepartmentDetail_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion
        #region Search_Detail_Information  //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(string varImpressionNo)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //*** Screen wise changes for parameter
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.jobentryNo_Search(varImpressionNo);
                ViewState["HR_MEmployee_Detail"] = SQL_MyDataSet_Detail_Information;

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


        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                for (int i = 0; i < grdProductProcess.Items.Count; i++)
                {
                    (ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdProductProcess_Select] = (grdProductProcess.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                ViewState["HR_MEmployee_Detail"] = (ViewState["HR_MEmployee_Detail"] as DataSet);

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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["HR_MEmployee_Detail"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Page page = HttpContext.Current.CurrentHandler as Page;
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TProductType_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductType, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), "", false, false, true, false, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TProductType_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductType, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), "", false, false, true, false, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MProductBrand_DataSet"] = Sql_MyDataSet;
                    Session["PP_MProductBrand_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;



                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProductBrand].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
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
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MProductBrand_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProductBrand].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MProductBrand_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProductBrand].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProductBrand].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                else
                {


                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        protected void grdProductProcess_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProductProcess.DataSource = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet);
            }
        }

        protected void grdProductProcess_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DepartmentDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdProductProcess.Items.Count; i++)
                {
                    grdProductProcess.Items[i].Edit = true;
                }

                grdProductProcess.Rebind();
                SetSelectColumnForAttributes();
                ViewState["DepartmentDetail_Edit_Row"] = false;
            }
        }
        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["HR_MEmployee_Detail"] as DataSet;
            List<RestrictProcessDTO> db = new List<RestrictProcessDTO>();
            for (int i = 0; i < grdProductProcess.Items.Count; i++)
            {
                if ((Session["RestrictProcessDTO"] as List<RestrictProcessDTO>) != null)
                {
                    db = Session["RestrictProcessDTO"] as List<RestrictProcessDTO>;
                    var item = db.SingleOrDefault(x => x.JobEntryID == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProductProcess_JobEntryID])
                    && x.JobEntryReferenceID == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProductProcess_JobEntryReferenceID])
                    && x.ProductID == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProductProcess_ProductID])
                    && x.ProcessID == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProductProcess_ProcessID]));
                    if (item == null)
                    {
                        (grdProductProcess.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                    else
                    {
                        (grdProductProcess.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = true;
                    }
                }
                else
                {
                    (grdProductProcess.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProductProcess_Select]);
                }
            }
        }
        protected void grdProductProcess_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProductProcess, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProductProcess, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdProductProcess);

        }
        protected void grdProductProcess_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdProductProcess.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdProductProcess.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }
        protected void grdProductProcess_ToggleRowSelection(object sender, EventArgs e)
        {
            List<RestrictProcessDTO> db = new List<RestrictProcessDTO>();
            int JobEntryID = 0, JobEntryReferenceID = 0, ProductID = 0, ProcessID = 0;

            if (grdProductProcess.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ProductID = Convert.ToInt32((grdProductProcess.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdProductProcess_ProductID].Controls[0] as RadNumericTextBox).Text);
                JobEntryID = Convert.ToInt32((grdProductProcess.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdProductProcess_JobEntryID].Controls[0] as RadNumericTextBox).Text);
                JobEntryReferenceID = Convert.ToInt32((grdProductProcess.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdProductProcess_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text);
                ProcessID = Convert.ToInt32((grdProductProcess.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdProductProcess_ProcessID].Controls[0] as RadNumericTextBox).Text);

                if (Session["RestrictProcessDTO"] == null && (sender as CheckBox).Checked == true)
                {
                    db = (ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0].AsEnumerable().Select(
                          dataRow => new RestrictProcessDTO
                          {
                              ProductID = dataRow.Field<int>("ProductID"),
                              JobEntryID = dataRow.Field<int>("JobEntryID"),
                              JobEntryReferenceID = dataRow.Field<int>("JobEntryReferenceID"),
                              ProcessID = dataRow.Field<int>("ProcessID")
                          }).Where(x => x.JobEntryID == JobEntryID &&
                          x.JobEntryReferenceID == JobEntryReferenceID &&
                          x.ProductID == ProductID &&
                          x.ProcessID == ProcessID).ToList();
                }
                else
                {
                    db = Session["RestrictProcessDTO"] as List<RestrictProcessDTO>;

                    if ((sender as CheckBox).Checked == true)
                    {
                        var item = db.SingleOrDefault(x => x.JobEntryID == JobEntryID && x.JobEntryReferenceID == JobEntryReferenceID && x.ProductID == ProductID);
                        if (item == null)
                        {
                            db.Add(new RestrictProcessDTO { JobEntryID = JobEntryID, JobEntryReferenceID = JobEntryReferenceID, ProcessID = ProcessID, ProductID = ProductID, TotalCount = 0 });
                        }
                        else
                        {
                            var item1 = db.SingleOrDefault(x => x.JobEntryID == JobEntryID && x.JobEntryReferenceID == JobEntryReferenceID && x.ProductID == ProductID);
                            if (item1 != null)
                            {
                                db.Remove(item1);
                                (sender as CheckBox).Checked = false;
                            }
                            db.Add(new RestrictProcessDTO { JobEntryID = JobEntryID, JobEntryReferenceID = JobEntryReferenceID, ProcessID = ProcessID, ProductID = ProductID, TotalCount = 0 });
                        }
                    }
                    else
                    {
                        var item = db.SingleOrDefault(x => x.JobEntryID == JobEntryID && x.JobEntryReferenceID == JobEntryReferenceID && x.ProductID == ProductID);
                        if (item != null)
                        {
                            db.Remove(item);
                            (sender as CheckBox).Checked = false;
                        }
                    }
                }
                Session["RestrictProcessDTO"] = db;
            }
            else
            {
                ViewState["ProductID"] = grdProductProcess.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdProductProcess_ProductID].Text;
            }
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["DepartmentSelected"] = (sender as CheckBox).Checked;
        }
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductType);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
