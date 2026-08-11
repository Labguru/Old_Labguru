using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TDepartment_INOUT2 : System.Web.UI.Page
    {
        const string pconst_Is_Dept_Fixed = "Is_Dept_Fixed";
        const string pconst_DeptID = "DeptID";
        const string pconst_DeptCode = "DeptCode";
        const string pconst_Dept = "Dept";
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    const string pconst_LOC = "LOC";
                    HttpCookie LOC = Request.Cookies[pconst_LOC];
                    string varLocation = LOC == null ? "" : LOC[pconst_LOC];
                    const string pconst_LOCID = "LocationID";
                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    int varLocationID = 0;
                    if (LOCID != null)
                    {
                        varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                    }
                    if (varLocation == "" && objLogin_Information.LoginUserID != 1)
                    {
                        ajxmngr.Alert("Alert : Please ask Admin to set Process Location for this system!");
                        lblMessage.Text = "Alert : Please ask Admin to set Process Location for this system!";
                        return;
                    }
                    else
                    {
                        lblScreenInformation.Text = "DEPARTMENT IN/OUT MOVEMENT FOR LOCATION :" + varLocation.ToUpper();

                    }
                    ViewState["SetReadOnlyColumn"] = true;
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_USystemConfiguration_SDConfig, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_DepartmentTypeID.Production);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    HttpCookie Is_Dept_Fixed = Request.Cookies[pconst_Is_Dept_Fixed];
                    bool ChkIsDeptFix;
                    ChkIsDeptFix = (Is_Dept_Fixed == null ? false : Convert.ToBoolean(Is_Dept_Fixed[pconst_Is_Dept_Fixed]));

                    HttpCookie DeptID = Request.Cookies[pconst_DeptID];
                    cmbDepartment.SelectedValue = (DeptID == null ? "" : DeptID[pconst_DeptID].ToString());

                    if (ChkIsDeptFix == true)
                    {
                        cmbDepartment.Enabled = false;
                    }
                    int fontsize = 15;
                    lblDepartment.Font.Size = fontsize;
                    lblImpNo.Font.Size = fontsize;
                    txtImpressionNo.Font.Size = fontsize;
                    Label1.Font.Size = fontsize;
                    txtDoneBy.Font.Size = fontsize;
                    //txtDoneBy.Width = 200;
                    Label2.Font.Size = fontsize;
                    txtGivenBy.Font.Size = fontsize;
                    //txtGivenBy.Width = 200;
                    btnSave.Font.Size = fontsize;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDept);
                    ViewState["grdDept"] = SQL_MyDataSet_Detail_Information;
                    grdDept.DataSource = (DataSet)ViewState["grdDept"];
                    grdDept.Rebind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }

                ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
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
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBackSave"]) == true)
                            {
                                (ViewState["grdDept"] as DataSet).Tables[0].Rows.Clear();
                                (ViewState["grdDept"] as DataSet).AcceptChanges();
                                grdDept.DataSource = (ViewState["grdDept"] as DataSet);
                                grdDept.Rebind();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                            }

                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }
        protected void btnRedoCorrection_Click(object sender, EventArgs e)
        {

            lblMessage.Text = "";
            if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm("" + varMessage + "", btnRedoCorrection.ID, hdfSoftwareSubComponentID.ID);
                ViewState["oldImpressionNo_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == true)
            {
                ViewState["oldImpressionNo_Confirmation"] = false;

                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }
                GirdFor_redoAnd_correction();
            }
            hdfSoftwareSubComponentID.Value = "";
        }
        string varMessage = "";
        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
            lblMessage.Text = "";
            try
            {

                if (grdDept.Items.Count == 15)
                {
                    ajxmngr.Alert("Alert : Max 15 Impression Nos are allowed at a time");
                    lblMessage.Text = "Alert : Max 15 Impression Nos are allowed at a time";
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                const string pconst_LOCID = "LocationID";
                HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                int varLocationID = 0;
                if (LOCID != null)
                {
                    varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                }
                varMessage = "";

                if (cmbDepartment.SelectedValue != "0")
                {
                    if (txtImpressionNo.Text != "")
                    {
                        new BL_Common.Form_Common_Method().Validate_TDepartment_INOUT(
                             1,
                             Convert.ToInt32(cmbDepartment.SelectedValue),
                             txtImpressionNo.Text,
                             objLogin_Information.LoginUserID,
                             out varMessage, varLocationID, 0, 0, true, objLogin_Information.LoginOrganizationUnitID);

                        if (varMessage == "This is a Redo case." || varMessage == "This is a Correction case.")
                        {
                            btnRedoCorrection_Click(null, null);
                            return;
                        }

                        if (varMessage != "" && Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) != true)
                        {
                            ajxmngr.Alert(varMessage);
                            lblMessage.Text = varMessage;
                            txtImpressionNo.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                        }
                        else
                        {
                            //if (varMessage == "Redo Job Process." || varMessage == "Correction Job Process.")
                            //{
                            //    ajxmngr.Alert(varMessage);
                            //}

                            DataRow[] drExisting = (ViewState["grdDept"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "' and Delete = False");
                            if (drExisting.Length > 0)
                            {
                                txtImpressionNo.Text = "";
                                ajxmngr.Alert("Alert : Provided Impression no. already exists.");
                                lblMessage.Text = "Alert : Provided Impression no. already exists.";
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                return;
                            }

                            DataRow dr = (ViewState["grdDept"] as DataSet).Tables[0].NewRow();

                            dr["Count"] = grdDept.Items.Count + 1;
                            dr["Edit"] = true;
                            dr["Delete"] = false;
                            dr["TypeID"] = "1";
                            dr["DepartmentID"] = Convert.ToInt32(cmbDepartment.SelectedValue);
                            dr["JobEntryNo"] = txtImpressionNo.Text.Trim().ToUpper();
                            dr["UserID"] = objLogin_Information.LoginUserID;
                            dr["LocationID"] = varLocationID;


                            ViewState["SetReadOnlyColumn"] = true;
                            (ViewState["grdDept"] as DataSet).Tables[0].Rows.Add(dr);
                            grdDept.DataSource = (ViewState["grdDept"] as DataSet);
                            grdDept.DataBind();
                            txtImpressionNo.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                        }

                    }
                    else
                    {
                        ajxmngr.Alert("Alert : Please provide Impression No.");
                        lblMessage.Text = "Alert : Please provide Impression No.";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    }
                }
                else
                {
                    txtImpressionNo.Text = "";
                    ajxmngr.Alert("Alert : Please provide Department.");
                    lblMessage.Text = "Alert : Please provide Department.";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                }


            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert(ex.Message);
                lblMessage.Text = ex.Message;
            }

        }
        protected void GirdFor_redoAnd_correction()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            const string pconst_LOCID = "LocationID";
            HttpCookie LOCID = Request.Cookies[pconst_LOCID];
            int varLocationID = 0;
            if (LOCID != null)
            {
                varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
            }
            DataRow[] drExisting = (ViewState["grdDept"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "' and Delete = False");
            if (drExisting.Length > 0)
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Alert : Provided Impression no. already exists.");
                lblMessage.Text = "Alert : Provided Impression no. already exists.";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            DataRow dr = (ViewState["grdDept"] as DataSet).Tables[0].NewRow();
            dr["Count"] = grdDept.Items.Count + 1;
            dr["Edit"] = true;
            dr["Delete"] = false;
            dr["TypeID"] = "1";
            dr["DepartmentID"] = Convert.ToInt32(cmbDepartment.SelectedValue);
            dr["JobEntryNo"] = txtImpressionNo.Text.Trim().ToUpper();
            dr["UserID"] = objLogin_Information.LoginUserID;
            dr["LocationID"] = varLocationID;
            ViewState["SetReadOnlyColumn"] = true;
            (ViewState["grdDept"] as DataSet).Tables[0].Rows.Add(dr);
            grdDept.DataSource = (ViewState["grdDept"] as DataSet);
            grdDept.DataBind();
            txtImpressionNo.Text = "";
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
        }
        protected void grdDept_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdDept.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDept, (ViewState["grdDept"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }

        }
        protected void grdDept_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDept.DataSource = (DataSet)ViewState["grdDept"];
            }
        }
        protected void grdDept_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = (ViewState["grdDept"] as DataSet);
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                ViewState["grdDept"] = SQL_MyDataSet_Detail_Information;
                ViewState["SetReadOnlyColumn"] = true;
                grdDept.Rebind();
            }
        }
        protected void txtDoneBy_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
                lblMessage.Text = "";

                if (cmbDepartment.SelectedValue == "0")
                {
                    txtDoneBy.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                    ajxmngr.Alert("Alert : Please Select Department");
                    lblMessage.Text = "Alert : Please Select Department";
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDoneBy.Text.Trim(), true, false, txtDoneBy.ID, out My_DataRow,
           (byte)BL_Common.Common.Enum_SituationID.Fifteen, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfDoneBYID.Value = My_DataRow["ID"].ToString();
                    txtDoneBy.Text = My_DataRow["Code"].ToString() + " - " + My_DataRow["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                }
                else
                {
                    hdfDoneBYID.Value = "";
                    txtDoneBy.Text = "";
                    ajxmngr.Alert("Alert : Invalid Employee");
                    lblMessage.Text = "Alert : Invalid Employee";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoneBy);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }

        }
        protected void txtGivenBy_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
                lblMessage.Text = "";
                if (cmbDepartment.SelectedValue == "0")
                {
                    txtGivenBy.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                    ajxmngr.Alert("Alert : Please Select Department");
                    lblMessage.Text = "Alert : Please Select Department";
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtGivenBy.Text.Trim(), true, false, txtGivenBy.ID, out My_DataRow, (byte)BL_Common.Common.Enum_SituationID.Fifteen, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfGivenByID.Value = My_DataRow["ID"].ToString();
                    txtGivenBy.Text = My_DataRow["Code"].ToString() + " - " + My_DataRow["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    hdfGivenByID.Value = "";
                    txtGivenBy.Text = "";
                    ajxmngr.Alert("Alert : Invalid Employee");
                    lblMessage.Text = "Alert : Invalid Employee";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
            lblMessage.Text = "";
            if (cmbDepartment.SelectedValue == "0")
            {
                txtGivenBy.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                ajxmngr.Alert("Alert : Please Select Department");
                lblMessage.Text = "Alert : Please Select Department";
                return;
            }
            else if ((ViewState["grdDept"] as DataSet) != null && (ViewState["grdDept"] as DataSet).Tables[0].Rows.Count == 0)
            {

                ajxmngr.Alert("Alert : Nothing to Save");
                lblMessage.Text = "Alert : Nothing to Save";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            else if (Convert.ToInt32(hdfDoneBYID.Value == "" ? "0" : hdfDoneBYID.Value) == 0)
            {

                ajxmngr.Alert("Alert : Please Scan Done by Employee's Barcode");
                lblMessage.Text = "Alert : Please Scan Done by Employee's Barcode";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoneBy);
                return;
            }
            else if (Convert.ToInt32(hdfGivenByID.Value == "" ? "0" : hdfGivenByID.Value) == 0)
            {

                ajxmngr.Alert("Alert : Please Scan Given by Employee's Barcode");
                lblMessage.Text = "Alert : Please Scan Given by Employee's Barcode";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                return;
            }
            else if (Convert.ToInt32(hdfDoneBYID.Value == "" ? "0" : hdfDoneBYID.Value) == Convert.ToInt32(hdfGivenByID.Value == "" ? "0" : hdfGivenByID.Value))
            {

                ajxmngr.Alert("Alert : Done by Employee & Given by Employee Cannot be Same");
                lblMessage.Text = "Alert : Done by Employee & Given by Employee Cannot be Same";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                return;
            }

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return;
                }
                string varOut = "";
                for (int i = 0; i < (ViewState["grdDept"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                    {
                        new BL_Common.Form_Common_Method().Validate_TDepartment_INOUT(
                                                Convert.ToByte((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["TypeID"]),
                                                Convert.ToInt32((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["DepartmentID"]),
                                                Convert.ToString((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["JobEntryNo"]),
                                                objLogin_Information.LoginUserID,
                                                out varOut, Convert.ToInt32((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["LocationID"]),
                                                Convert.ToInt32(hdfDoneBYID.Value == "" ? "0" : hdfDoneBYID.Value),
                                                Convert.ToInt32(hdfGivenByID.Value == "" ? "0" : hdfGivenByID.Value),
                                                false, objLogin_Information.LoginOrganizationUnitID);
                    }
                }

                txtImpressionNo.Text = "";
                hdfDoneBYID.Value = "";
                hdfGivenByID.Value = "";
                txtDoneBy.Text = "";
                txtGivenBy.Text = "";
                ajxmngr.Alert("Alert : Department IN Successfull.");
                lblMessage.Text = "Alert : Department IN Successfull.";

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDept);
                ViewState["grdDept"] = SQL_MyDataSet_Detail_Information;
                grdDept.DataSource = (ViewState["grdDept"] as DataSet);
                grdDept.Rebind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

            }

            catch (Exception ex)
            {
                txtImpressionNo.Text = ex.Message;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }

        }
    }
}