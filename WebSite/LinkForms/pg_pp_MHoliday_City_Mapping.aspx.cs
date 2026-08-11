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
    public partial class pg_pp_MHoliday_City_Mapping : System.Web.UI.Page
    {
        //*** Replace PP_MProductBrand With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MProductBrand = 0;

        const string pconst_grdHolidayCityMapped_Select = "Select";
        const string pconst_grdHolidayCityMapped_HolidayID = "HolidayListID";
        const string pconst_grdHolidayCityMapped_HolidayListMappingID = "HolidayListMappingID";
        const string pconst_grdHolidayCityMapped_CityID = "CityID";
        const string pconst_grdHolidayCityMapped_City_Name = "City_Name";
        const string pconst_grdHolidayCityMapped_StateID = "StateID";
        const string pconst_grdHolidayCityMapped_StateCode = "StateCode";
        const string pconst_grdHolidayCityMapped_State = "State";
        const string pconst_grdHolidayCityMapped_CreatedBy = "CreatedBy";
        const string pconst_grdHolidayCityMapped_CreationDate = "CreationDate";
        const string pconst_grdHolidayCityMapped_ModifyBy = "ModifyBy";
        const string pconst_grdHolidayCityMapped_ModificationDate = "ModificationDate";


        const int pconst_grdHolidayCityMapped_ColIndex_Select = 0;
        const int pconst_grdHolidayCityMapped_ColIndex_HolidayID = 1;
        const int pconst_grdHolidayCityMapped_ColIndex_HolidayListMappingID = 2;
        const int pconst_grdHolidayCityMapped_ColIndex_CityID = 3;
        const int pconst_grdHolidayCityMapped_ColIndex_City_Name = 4;
        const int pconst_grdHolidayCityMapped_ColIndex_StateID = 5;
        const int pconst_grdHolidayCityMapped_ColIndex_State = 6;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        #endregion




        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0], pconst_grdHolidayCityMapped_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdHolidayCityMapped);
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


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    ViewState["HolidayListID"] = Request.QueryString["HolidayListID"];
                    ViewState["Date"] = Request.QueryString["Date"];
                    ViewState["IsSalaryProcess"] = Request.QueryString["IsSalaryProcess"];
                    if ((Convert.ToBoolean(ViewState["IsSalaryProcess"])) == true && Convert.ToInt32(ViewState["HolidayListID"]) != 0)
                    {
                        btnSave.Enabled = false;
                    }
                    else
                    {
                        btnSave.Enabled = true;
                    }
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["CityID"] = 0;
                    ViewState["DepartmentDetail_Edit_Row"] = true;
                    ViewState["DepartmentSelected"] = false;
                    int varSituationID = 0;
                    if (Convert.ToInt32(ViewState["HolidayListID"]) == 0)
                    {
                        varSituationID = 0;
                    }
                    else
                    {
                        varSituationID = 1;
                    }


                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["HolidayListID"]), varSituationID);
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

        private void Set_Grid_Value_From_DataSet(int varID, int varDate)
        {
            try
            {
                if (Search_Detail_Information(varID, varDate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdHolidayCityMapped.DataSource = (DataSet)ViewState["HR_MEmployee_Detail"];
                    grdHolidayCityMapped.VirtualItemCount = (ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdHolidayCityMapped.DataBind();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varID, int varDate)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                SQL_MyDataSet_Detail_Information = objWS_HR.HolidayCityMapping_Search(varID, varDate);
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
                for (int i = 0; i < grdHolidayCityMapped.Items.Count; i++)
                {
                    (ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdHolidayCityMapped_Select] = (grdHolidayCityMapped.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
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
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        int varError_Number = 0; objWS_HR = new WS_MetaCube.WS_HR();
                        //Page page = HttpContext.Current.CurrentHandler as Page;
                        //ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
                        varError_Number = objWS_HR.HR_MHolidayCityMapping_New_Insert((ViewState["HR_MEmployee_Detail"] as DataSet), objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["HolidayListID"]));
                        if (varError_Number == 0)
                        {
                            lblMessage.Text = ("Record Save Successfully");
                            ajxmngr.Alert("Record Save Successfully");
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["HolidayListID"]), 1);
                        }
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
        protected void grdHolidayCityMapped_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdHolidayCityMapped.DataSource = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet);
            }
        }

        protected void grdHolidayCityMapped_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DepartmentDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdHolidayCityMapped.Items.Count; i++)
                {
                    grdHolidayCityMapped.Items[i].Edit = true;
                }

                grdHolidayCityMapped.Rebind();
                //SetSelectColumnForAttributes();
                ViewState["DepartmentDetail_Edit_Row"] = false;
            }
        }

        protected void grdHolidayCityMapped_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdHolidayCityMapped, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdHolidayCityMapped, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdHolidayCityMapped);

        }
        protected void grdHolidayCityMapped_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdHolidayCityMapped.MasterTableView.Items)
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
                foreach (GridDataItem dataItem in grdHolidayCityMapped.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        //protected void grdHolidayCityMapped_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    if (grdHolidayCityMapped.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
        //    {
        //        ViewState["HolidayListMappingID"] = (grdHolidayCityMapped.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdHolidayCityMapped_HolidayListMappingID].Controls[0] as RadNumericTextBox).Text;
        //    }
        //    else
        //    {
        //        ViewState["HolidayListMappingID"] = grdHolidayCityMapped.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdHolidayCityMapped_HolidayListMappingID].Text;
        //    }
        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //    ViewState["DepartmentSelected"] = (sender as CheckBox).Checked;
        //}


        protected void grdHolidayCityMapped_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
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
