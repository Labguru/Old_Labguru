using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Ionic.Zip;
using System.Globalization;


namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_pp_MBasePoint_Setup : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_grdBasePointSetup_BasePointID = "BasePointID";
        const string pconst_grdBasePointSetup_Point = "Point";
        const string pconst_grdBasePointSetup_Description = "Description";
        const string pconst_grdBasePointSetup_Remark = "Remark";

        const int pconst_grdBasePointSetup_ColIndex_BasePointID = 0;
        const int pconst_grdBasePointSetup_ColIndex_Point = 1;
        const int pconst_grdBasePointSetup_ColIndex_Description = 2;
        const int pconst_grdBasePointSetup_ColIndex_In_Remark = 3;

        protected void grdBasePointSetup_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {

                grdBasePointSetup.DataSource = (ViewState["BasePointSetup"] as DataSet);
            }
        }

        protected void grdBasePointSetup_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdBasePointSetup.Items.Count; i++)
                {
                    grdBasePointSetup.Items[i].Edit = true;

                }
                grdBasePointSetup.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;

            }
        }

        protected void grdBasePointSetup_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdBasePointSetup, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdBasePointSetup);

        }
      
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
               
                try
                {
                    btnGetDetail_Click(sender, e);              
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

      

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["BasePointSetup"] as DataSet);
                for (int i = 0; i < grdBasePointSetup.Items.Count; i++)
                {

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBasePointSetup_Point] = Convert.ToDecimal((grdBasePointSetup.Items[i][pconst_grdBasePointSetup_Point].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdBasePointSetup.Items[i]["Point"].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBasePointSetup_Remark] = Convert.ToString((grdBasePointSetup.Items[i][pconst_grdBasePointSetup_Remark].Controls[0] as TextBox).Text);
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["BasePointSetup"] = SQL_MyDataSet_Detail_Information;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        
        protected void btnSave_Click(object sender, EventArgs e)
        {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["BasePointSetup"] as DataSet != null))
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    try
                    {
                        varError_Number = objWS_ProductionPlanning.PP_MBasePoint_Setup_save(1, 0, 0, (ViewState["BasePointSetup"] as DataSet));
                        if (varError_Number == 0)
                        {
                        btnGetDetail_Click(sender, e);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;

                    }
                }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["Set_Edit_Delete_Column"] = true;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Select_PP_MBasePoint_Setup(0, 0,Convert.ToInt16(cmbType.SelectedValue));
                ViewState["BasePointSetup"] = SQL_MyDataSet_Detail_Information;
                grdBasePointSetup.DataSource = (DataSet)ViewState["BasePointSetup"];
                grdBasePointSetup.DataBind();
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record(s) Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBasePointSetup);
                }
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
}








