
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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_PP_SendWhatsappMessage_Bulk : System.Web.UI.Page
    {
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMsgType, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_SendWhatsappMessage_Bulk, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 3,0,"");
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMsgType);
                }
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMsgType);
                    ajxmngr.Alert(ex.Message);
                }
            }

        }
        protected void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                //string[] x = txtBulkMobileNo.Text.Split(',');
                DataSet ds = new DataSet();
                string result = "";
                ds = new BL_Common.Form_Common_Method().Get_Whatsapp_Message_Log(0, 0, false, "");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    long Mobileno = 0;
                    string Message = "";
                    string API = "";
                    int ID = 0;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        ID = Convert.ToInt32(ds.Tables[0].Rows[i]["ID"]); 
                        Mobileno = Convert.ToInt64(ds.Tables[0].Rows[i]["MobileNo"]);
                        Message = Convert.ToString(ds.Tables[0].Rows[i]["Message"]);
                        API = Convert.ToString(ds.Tables[0].Rows[i]["API"]);
                        result = new BL_Common.Form_Common_Method().Send_Message_on_Whatsapp(ID, Convert.ToInt64(Mobileno), Message, API);

                    }
                }
                lblMessage.Text = result;
                //ajxmngr.Alert(ok);
                // txtMessage.Text = "";
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMsgType);
                ajxmngr.Alert(ex.Message);
            }
        }

        
        protected void grdWhatsAppmsgBulk_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdWhatsAppmsgBulk.DataSource = (ViewState["WhatsAppmsgBulk"] as DataSet).Tables[0];
            }
        }

        private void SetGrid()
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_Whatsapp_Message_Log(0, 4, false, Convert.ToString(cmbMsgType.SelectedValue));

            ViewState["WhatsAppmsgBulk"] = SQL_MyDataSet_Detail_Information;
            //ViewState["WhatsAppmsgBulk"] = SQL_MyDataSet_Detail_Information.Copy();
            grdWhatsAppmsgBulk.DataSource = (DataSet)ViewState["WhatsAppmsgBulk"];
            grdWhatsAppmsgBulk.VirtualItemCount = (ViewState["WhatsAppmsgBulk"] as DataSet).Tables[0].Rows.Count;
            grdWhatsAppmsgBulk.DataBind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMsgType);

            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count <= 0)
            {
                ajxmngr.Alert("No Record found");
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMsgType);
            }
           
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMsgType.SelectedValue =="")
                {
                    ajxmngr.Alert("Please Select Message Type.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMsgType);
                }
                else
                {
                    SetGrid();
                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

      
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        
          
        }

        protected void grdWhatsAppmsgBulk_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdWhatsAppmsgBulk.Rebind();
        }
    }
}