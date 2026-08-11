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

namespace DentaSoft.Admin
{
    public partial class pg_Admin_MLabguruUpdates : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Admin objWS_Admin;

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
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.pg_Admin_MLabguruUpdates, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbTo.SelectedValue == "" ? "0" : cmbTo.SelectedValue));
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCC, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.pg_Admin_MLabguruUpdates, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCC.SelectedValue);
                    cmbTo.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    cmbTo.SelectedValue = "0";
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTo);
                }
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTo);
                    ajxmngr.Alert(ex.Message);
                }
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbTo.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Email To.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTo);
                    return;
                }
                if (cmbTo.Items.FindItemByText(cmbTo.Text.Trim()) == null)
                {
                    ajxmngr.Alert("Please Select Email To.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTo);
                    return;
                }
                string varSelectedEmail = ""; int varSelectedListCount = 0;
                string[] varTo = Convert.ToString(cmbTo.Text == "" ? "0" : cmbTo.Text.Trim()).Split('-').ToArray();
                string tofinal = Convert.ToString(varTo[1]).Trim();
                for (int i = 0; i < cmbCC.Items.Count; i++)
                {
                    if ((cmbCC.Items[i].FindControl("chkEmployeeEmail") as CheckBox).Checked == true)
                    {
                        if (varSelectedEmail == "")
                        {
                            varSelectedEmail += (cmbCC.Items[i].FindControl("lblEmailID") as Label).Text;
                            varSelectedListCount++;
                        }
                        else
                        {
                            varSelectedEmail += varSelectedEmail + "," + (cmbCC.Items[i].FindControl("lblEmailID") as Label).Text;
                            varSelectedListCount++;
                        }
                    }
                }
                if (varSelectedEmail == "")
                {
                    ajxmngr.Alert("Please select at least one EmaiID for CC.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCC);
                    return;
                }
                if (txtMessage.Text == "")
                {
                    ajxmngr.Alert("Please Provide Message.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMessage);
                    return;
                }
                if (txtSubject.Text == "")
                {
                    ajxmngr.Alert("Please Provide Subject.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSubject);
                    return;
                }
                new BL_Common.Form_Common_Method().insert_Mail(tofinal, varSelectedEmail, txtMessage.Content.Trim(), txtSubject.Text.Trim());
                ajxmngr.Alert("Mail sent successfully .");
                txtSubject.Text = "";
                txtMessage.Content = "";
                cmbTo.SelectedValue = "0";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCC, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.pg_Admin_MLabguruUpdates, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCC.SelectedValue);
                ViewState["Set_Edit_Delete_Column"] = true;

                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTo);
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

        }
    }
}