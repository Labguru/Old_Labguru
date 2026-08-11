using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Aligners
{
    public partial class pg_SA_TCaseStageDetail : System.Web.UI.Page
    {

        const int pconst_grdGLDetail_ColIndex_CaseStageDetailID = 0;
        const int pconst_grdGLDetail_ColIndex_JobEntryID = 1;
        const int pconst_grdGLDetail_ColIndex_JobEntryReferenceID = 2;
        const int pconst_grdGLDetail_ColIndex_JobEntryDetailID = 3;
        const int pconst_grdGLDetail_ColIndex_ImpNo = 4;
        const int pconst_grdGLDetail_ColIndex_ProductID = 5;
        const int pconst_grdGLDetail_ColIndex_ProductCode = 6;
        const int pconst_grdGLDetail_ColIndex_Product = 7;
        const int pconst_grdGLDetail_ColIndex_JobDesignID = 8;
        const int pconst_grdGLDetail_ColIndex_JobDesignCode = 9;
        const int pconst_grdGLDetail_ColIndex_JobDesign = 10;
        const int pconst_grdGLDetail_ColIndex_StageID = 11;
        const int pconst_grdGLDetail_ColIndex_Stage = 12;
        const int pconst_grdGLDetail_ColIndex_StatusID = 13;
        const int pconst_grdGLDetail_ColIndex_Status = 14;
        const int pconst_grdGLDetail_ColIndex_CasePossibleOrNoteID = 15;
        const int pconst_grdGLDetail_ColIndex_UpperRange = 16;
        const int pconst_grdGLDetail_ColIndex_LowerRange = 17;
        const int pconst_grdGLDetail_ColIndex_UpperAligner = 18;
        const int pconst_grdGLDetail_ColIndex_LowerAligner = 19;
        const int pconst_grdGLDetail_ColIndex_UpperATCH = 20;
        const int pconst_grdGLDetail_ColIndex_LowerATCH = 21;
        const int pconst_grdGLDetail_ColIndex_UpperIPR = 22;
        const int pconst_grdGLDetail_ColIndex_LowerIPR = 23;
        const int pconst_grdGLDetail_ColIndex_Comment = 24;
        const int pconst_grdGLDetail_ColIndex_Createdby = 25;
        const int pconst_grdGLDetail_ColIndex_CreationDate = 26;
        const int pconst_grdGLDetail_ColIndex_ModifyBy = 27;
        const int pconst_grdGLDetail_ColIndex_ModificationDate = 28;


        WS_DentaSoft.WS_Aligners objWS_Aligners;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {


                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TCaseStageDetail, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_SA_TCaseStageDetail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["SSCID"] = 0;
                    ViewState["SSCID"] = Convert.ToInt16(Request.QueryString["SSCID"]);

                    var varSSCID = BL_Common.Common.Enum_SoftwareSubComponent.SA_TCaseStageDetail;
                    if (Convert.ToInt32(ViewState["SSCID"].ToString() == "" ? "0" : ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SA_TCaseStageDetail)
                    {
                        varSSCID = BL_Common.Common.Enum_SoftwareSubComponent.SA_TCaseStageDetail;
                        lblScreenInformation.Text = "REVIEW DETAIL";
                        //grdGLDetail.Columns[pconst_grdGLDetail_ColIndex_UpperAligner].Visible = false;
                        //grdGLDetail.Columns[pconst_grdGLDetail_ColIndex_LowerAligner].Visible = false;
                        //grdGLDetail.Columns[pconst_grdGLDetail_ColIndex_UpperATCH].Visible = false;
                        //grdGLDetail.Columns[pconst_grdGLDetail_ColIndex_LowerATCH].Visible = false;
                        //grdGLDetail.Columns[pconst_grdGLDetail_ColIndex_UpperIPR].Visible = false;
                        //grdGLDetail.Columns[pconst_grdGLDetail_ColIndex_LowerIPR].Visible = false;
                    }
                    else
                    {
                        varSSCID = BL_Common.Common.Enum_SoftwareSubComponent.SA_TVirtualSetup;
                        lblScreenInformation.Text = "VIRTUAL SETUP DETAIL";
                        //grdGLDetail.Columns[pconst_grdGLDetail_ColIndex_UpperRange].Visible = false;
                        //grdGLDetail.Columns[pconst_grdGLDetail_ColIndex_LowerRange].Visible = false;
                    }

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Aligners, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode, txtPatientEntryCode.ID, imgPatientEntry.ID, "", 0, "");
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGLDetail);
                    ViewState["CaseStageDetail"] = SQL_MyDataSet_Detail_Information;
                    grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
                    grdGLDetail.DataBind();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                }
                finally
                {

                }
            }
        }

        protected void SearchDetails()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (txtPatientEntryCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }

            DataSet ds = new DataSet();

            objWS_Aligners = new WS_DentaSoft.WS_Aligners();

            //*** Screen wise changes for parameter

            ds = objWS_Aligners.Get_Patient_EntryDetail(txtPatientEntryCode.Text.Trim(), Convert.ToInt32(ViewState["SSCID"]));

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                //for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                //{
                //    DataRow dr = (ViewState["CaseStageDetail"] as DataSet).Tables[0].NewRow();

                //    dr["CaseStageDetailID"] = ds.Tables[0].Rows[i]["CaseStageDetailID"].ToString();
                //    dr["JobEntryID"] = ds.Tables[0].Rows[i]["JobEntryID"].ToString();
                //    dr["JobEntryReferenceID"] = ds.Tables[0].Rows[i]["JobEntryReferenceID"].ToString();
                //    dr["JobEntryDetailID"] = ds.Tables[0].Rows[i]["JobEntryDetailID"].ToString();
                //    dr["ProductCode"] = ds.Tables[0].Rows[i]["ProductCode"].ToString();
                //    dr["Product"] = ds.Tables[0].Rows[i]["Product"].ToString();
                //    dr["JobDesignCode"] = ds.Tables[0].Rows[i]["JobDesignCode"].ToString();
                //    dr["JobDesign"] = ds.Tables[0].Rows[i]["JobDesign"].ToString();
                //    dr["UpperRange"] = ds.Tables[0].Rows[i]["UpperRange"].ToString();
                //    // dr["RecoDate"] = (ds.Tables[0].Rows[i]["RecoDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ds.Tables[0].Rows[i]["RecoDate"]));
                //    dr["UpperAligner"] = ds.Tables[0].Rows[i]["UpperAligner"].ToString();
                //    dr["LowerAligner"] = ds.Tables[0].Rows[i]["LowerAligner"].ToString();
                //    dr["UpperATCH"] = ds.Tables[0].Rows[i]["UpperATCH"].ToString();
                //    dr["LowerATCH"] = ds.Tables[0].Rows[i]["LowerATCH"].ToString();
                //    dr["UpperIPR"] = ds.Tables[0].Rows[i]["UpperIPR"].ToString();
                //    dr["LowerIPR"] = ds.Tables[0].Rows[i]["LowerIPR"].ToString();
                //    dr["Comment"] = ds.Tables[0].Rows[i]["Comment"].ToString();
                //    dr["Createdby"] = ds.Tables[0].Rows[i]["Createdby"].ToString();
                //    dr["ModifyBy"] = ds.Tables[0].Rows[i]["ModifyBy"].ToString();
                //    dr["CreationDate"] = (ds.Tables[0].Rows[i]["CreationDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ds.Tables[0].Rows[i]["CreationDate"]));
                //    dr["ModificationDate"] = (ds.Tables[0].Rows[i]["ModificationDate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ds.Tables[0].Rows[i]["ModificationDate"]));

                //    (ViewState["CaseStageDetail"] as DataSet).Tables[0].Rows.Add(dr);

                //}

                grdGLDetail.DataSource = ds;
                ViewState["CaseStageDetail"] = ds;
                grdGLDetail.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                ViewState["InvoiceInformation_Edit_Row"] = true;
            }
            else
            {
                ajxmngr.Alert("No Record(s) Found !!!");
                //txtPatientEntryCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);

            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(ViewState["SSCID"]));
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPatientEntryCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPatientEntryID);
                                                varControlArrayList.Add(hdfPatientReferenceID);
                                                varControlArrayList.Add(txtPatientEntryCode);
                                                varControlArrayList.Add(txtPatient);
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(hdfBranchID);
                                                varControlArrayList.Add(hdfDoctorID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);



                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfPatientEntryID.Value != "")
                                                {
                                                    hdfReferenceCustomerID.Value = hdfCustomerID.Value;

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGLDetail);
                                                    SearchDetails();
                                                }
                                                else
                                                {
                                                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                                                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGLDetail);
                                                    ViewState["CaseStageDetail"] = SQL_MyDataSet_Detail_Information;
                                                    grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
                                                    grdGLDetail.DataBind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                    }
                    break;
            }
        }

        protected void grdGLDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //grdGLDetail.DataSource = (ViewState["CaseStageDetail"] as DataSet).Tables[0];
            }
        }

        protected void grdGLDetail_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdGLDetail.Items.Count; i++)
            {
                grdGLDetail.Items[i].Edit = true;
            }
            grdGLDetail.Rebind();
        }

        protected void grdGLDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdGLDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdGLDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)["Comment"].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                ((e.Item as GridEditableItem)["Comment"].Controls[0] as TextBox).Rows = 3;

                (item["ProductCode"].Controls[0] as TextBox).ReadOnly = true;
                (item["ProductCode"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item["Product"].Controls[0] as TextBox).ReadOnly = true;
                (item["Product"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item["JobDesignCode"].Controls[0] as TextBox).ReadOnly = true;
                (item["JobDesignCode"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item["JobDesign"].Controls[0] as TextBox).ReadOnly = true;
                (item["JobDesign"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item["ImpNo"].Controls[0] as TextBox).ReadOnly = true;
                (item["ImpNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item["Stage"].Controls[0] as TextBox).ReadOnly = true;
                (item["Stage"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item["Status"].Controls[0] as TextBox).ReadOnly = true;
                (item["Status"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["Createdby"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["Createdby"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["CreationDate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["CreationDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["ModifyBy"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["ModifyBy"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["ModificationDate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["ModificationDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item["UpperAligner"].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item["UpperAligner"].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                (item["LowerAligner"].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item["LowerAligner"].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;

                if (((e.Item as GridEditableItem)["StageID"].Controls[0] as RadNumericTextBox).Text == ((int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Review).ToString()) //Review
                {
                    ((e.Item as GridEditableItem)["CasePossibleOrNoteID"].Controls[0] as RadComboBox).Enabled = true;
                }
                else
                {
                    ((e.Item as GridEditableItem)["CasePossibleOrNoteID"].Controls[0] as RadComboBox).Enabled = false;
                }

                if (
                    (((e.Item as GridEditableItem)["StatusID"].Controls[0] as RadNumericTextBox).Text != "4" &&
                    ((e.Item as GridEditableItem)["StatusID"].Controls[0] as RadNumericTextBox).Text != "5" &&
                    ((e.Item as GridEditableItem)["StatusID"].Controls[0] as RadNumericTextBox).Text != "6")
                || (Convert.ToBoolean((Session["pg_SA_TCaseStageDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == true)
                )

                {

                    //if ((Convert.ToBoolean((Session["pg_SA_TCaseStageDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == true))
                    {
                        ((e.Item as GridEditableItem)["CaseActionID"].Controls[0] as RadComboBox).Enabled = true;
                        (item["Update"].FindControl("lnkbtnUpdate") as LinkButton).Enabled = true;
                    }
                    //else
                    //{
                    //    ((e.Item as GridEditableItem)["CaseActionID"].Controls[0] as RadComboBox).Enabled = false;
                    //    (item["Update"].FindControl("lnkbtnUpdate") as LinkButton).Enabled = false;
                    //}


                    if (((e.Item as GridEditableItem)["StageID"].Controls[0] as RadNumericTextBox).Text == ((int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Review).ToString()) //Review
                    {
                        if (((e.Item as GridEditableItem)["JobDesignID"].Controls[0] as RadNumericTextBox).Text == "5") //Upper
                        {
                            ((e.Item as GridEditableItem)["LowerRange"].Controls[0] as TextBox).Enabled = false;
                            ((e.Item as GridEditableItem)["LowerRange"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        }
                        else if (((e.Item as GridEditableItem)["JobDesignID"].Controls[0] as RadNumericTextBox).Text == "6") //Lower
                        {
                            ((e.Item as GridEditableItem)["UpperRange"].Controls[0] as TextBox).Enabled = false;
                            ((e.Item as GridEditableItem)["UpperRange"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        }

                        ((e.Item as GridEditableItem)["UpperAligner"].Controls[0] as RadNumericTextBox).Enabled = false;
                        ((e.Item as GridEditableItem)["UpperAligner"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                        ((e.Item as GridEditableItem)["LowerAligner"].Controls[0] as RadNumericTextBox).Enabled = false;
                        ((e.Item as GridEditableItem)["LowerAligner"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                        ((e.Item as GridEditableItem)["UpperATCH"].Controls[0] as CheckBox).Enabled = false;
                        ((e.Item as GridEditableItem)["UpperATCH"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

                        ((e.Item as GridEditableItem)["LowerATCH"].Controls[0] as CheckBox).Enabled = false;
                        ((e.Item as GridEditableItem)["LowerATCH"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

                        ((e.Item as GridEditableItem)["UpperIPR"].Controls[0] as CheckBox).Enabled = false;
                        ((e.Item as GridEditableItem)["UpperIPR"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

                        ((e.Item as GridEditableItem)["LowerIPR"].Controls[0] as CheckBox).Enabled = false;
                        ((e.Item as GridEditableItem)["LowerIPR"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;
                    }
                    else if (((e.Item as GridEditableItem)["StageID"].Controls[0] as RadNumericTextBox).Text == ((int)BL_Common.Common.Enum_SA_CaseEntry_Stage.VS).ToString()) //Virtual Setup
                    {
                        if (((e.Item as GridEditableItem)["JobDesignID"].Controls[0] as RadNumericTextBox).Text == "5") //Upper
                        {

                            ((e.Item as GridEditableItem)["LowerAligner"].Controls[0] as RadNumericTextBox).Enabled = false;
                            ((e.Item as GridEditableItem)["LowerATCH"].Controls[0] as CheckBox).Enabled = false;
                            ((e.Item as GridEditableItem)["LowerIPR"].Controls[0] as CheckBox).Enabled = false;

                            ((e.Item as GridEditableItem)["LowerAligner"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                            ((e.Item as GridEditableItem)["LowerATCH"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;
                            ((e.Item as GridEditableItem)["LowerIPR"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;
                        }
                        else if (((e.Item as GridEditableItem)["JobDesignID"].Controls[0] as RadNumericTextBox).Text == "6") //Lower
                        {
                            ((e.Item as GridEditableItem)["UpperAligner"].Controls[0] as RadNumericTextBox).Enabled = false;
                            ((e.Item as GridEditableItem)["UpperATCH"].Controls[0] as CheckBox).Enabled = false;
                            ((e.Item as GridEditableItem)["UpperIPR"].Controls[0] as CheckBox).Enabled = false;

                            ((e.Item as GridEditableItem)["UpperAligner"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                            ((e.Item as GridEditableItem)["UpperATCH"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;
                            ((e.Item as GridEditableItem)["UpperIPR"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;
                        }
                        ((e.Item as GridEditableItem)["UpperRange"].Controls[0] as TextBox).Enabled = false;
                        ((e.Item as GridEditableItem)["UpperRange"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                        ((e.Item as GridEditableItem)["LowerRange"].Controls[0] as TextBox).Enabled = false;
                        ((e.Item as GridEditableItem)["LowerRange"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    }
                }
                else
                {
                    ((e.Item as GridEditableItem)["UpperRange"].Controls[0] as TextBox).Enabled = false;
                    ((e.Item as GridEditableItem)["UpperRange"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    ((e.Item as GridEditableItem)["LowerRange"].Controls[0] as TextBox).Enabled = false;
                    ((e.Item as GridEditableItem)["LowerRange"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    ((e.Item as GridEditableItem)["UpperAligner"].Controls[0] as RadNumericTextBox).Enabled = false;
                    ((e.Item as GridEditableItem)["UpperAligner"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                    ((e.Item as GridEditableItem)["LowerAligner"].Controls[0] as RadNumericTextBox).Enabled = false;
                    ((e.Item as GridEditableItem)["LowerAligner"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                    ((e.Item as GridEditableItem)["UpperATCH"].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)["UpperATCH"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

                    ((e.Item as GridEditableItem)["LowerATCH"].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)["LowerATCH"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

                    ((e.Item as GridEditableItem)["UpperIPR"].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)["UpperIPR"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

                    ((e.Item as GridEditableItem)["LowerIPR"].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)["LowerIPR"].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;


                    ((e.Item as GridEditableItem)["CaseActionID"].Controls[0] as RadComboBox).Enabled = false;
                    (item["Update"].FindControl("lnkbtnUpdate") as LinkButton).Enabled = false;

                    ((e.Item as GridEditableItem)["CasePossibleOrNoteID"].Controls[0] as RadComboBox).Enabled = false;

                    (item["Comment"].Controls[0] as TextBox).ReadOnly = true;
                    (item["Comment"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Aligners = new WS_DentaSoft.WS_Aligners();

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["CaseStageDetail"] as DataSet != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        int varID = 0;

                        DataSet Sql_MyDataSet = new DataSet();
                        try
                        {
                            varID = objWS_Aligners.Save_Detail((ViewState["CaseStageDetail"] as DataSet), objLogin_Information.LoginUserID);
                            if (varID == 0)
                            {
                                // btnGetDetails_Click(null, null);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                Clear_Grid();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                                Clear_Grid();
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                            Clear_Grid();
                        }
                        finally
                        {
                            objWS_Aligners = null;
                        }
                        //$$$ If Screen is in edit mode then update record
                    }
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["CaseStageDetail"] as DataSet);
                for (int i = 0; i < grdGLDetail.Items.Count; i++)
                {
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["bankDate"] = (grdGLDetail.Items[i]["bankDate"].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdGLDetail.Items[i]["bankDate"].Controls[0] as RadDatePicker).SelectedDate;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["Comment"] = Convert.ToString((grdGLDetail.Items[i]["Comment"].Controls[0] as TextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["UpperRange"] = Convert.ToString((grdGLDetail.Items[i]["UpperRange"].Controls[0] as TextBox).Text == "" ? "" : (grdGLDetail.Items[i]["UpperRange"].Controls[0] as TextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["LowerRange"] = Convert.ToString((grdGLDetail.Items[i]["LowerRange"].Controls[0] as TextBox).Text == "" ? "" : (grdGLDetail.Items[i]["LowerRange"].Controls[0] as TextBox).Text);

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["UpperAligner"] = Convert.ToInt32((grdGLDetail.Items[i]["UpperAligner"].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdGLDetail.Items[i]["UpperAligner"].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["LowerAligner"] = Convert.ToInt32((grdGLDetail.Items[i]["LowerAligner"].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdGLDetail.Items[i]["LowerAligner"].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["LowerATCH"] = Convert.ToBoolean((grdGLDetail.Items[i]["LowerATCH"].Controls[0] as CheckBox).Checked);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["UpperATCH"] = Convert.ToBoolean((grdGLDetail.Items[i]["UpperATCH"].Controls[0] as CheckBox).Checked);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["UpperIPR"] = Convert.ToBoolean((grdGLDetail.Items[i]["UpperIPR"].Controls[0] as CheckBox).Checked);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["LowerIPR"] = Convert.ToBoolean((grdGLDetail.Items[i]["LowerIPR"].Controls[0] as CheckBox).Checked);

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdGLDetail.PageSize * grdGLDetail.CurrentPageIndex) + i]["CasePossibleOrNoteID"] = Convert.ToInt32((grdGLDetail.Items[i]["CasePossibleOrNoteID"].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (grdGLDetail.Items[i]["CasePossibleOrNoteID"].Controls[0] as RadComboBox).SelectedValue);

                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["CaseStageDetail"] = SQL_MyDataSet_Detail_Information;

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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                // Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }
        private void Clear_Page_Control()
        {
            try
            {
                txtPatientEntryCode.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Clear_Grid();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }

        private void Clear_Grid()
        {
            hdfPatientEntryID.Value = "";
            hdfPatientReferenceID.Value = "";
            txtPatientEntryCode.Text = "";
            txtPatient.Text = "";
            hdfCustomerID.Value = "";
            hdfReferenceCustomerID.Value = "";
            hdfDoctorID.Value = "";
            hdfBranchID.Value = "";
            hdfReferenceCustomerID.Value = "";

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //BL_Common.Grid_Common_Function.Clear_Grid(grdGLDetail);

            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGLDetail);
            ViewState["CaseStageDetail"] = SQL_MyDataSet_Detail_Information.Copy();
            grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
            grdGLDetail.DataBind();
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CaseStageDetail"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (txtPatientEntryCode.Text == "")
                {
                    ajxmngr.Alert("Please Provide Imp no.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (grdGLDetail.Items.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdGLDetail.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    try
                    {
                        if (Convert.ToInt64(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"]) != 4
                            && Convert.ToInt64(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"]) != 5
                                && Convert.ToInt64(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"]) != 6)
                        {
                            if (Convert.ToInt64(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StageID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StageID"]) == ((int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Review))
                            {
                                if (Convert.ToInt64(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CasePossibleOrNoteID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CasePossibleOrNoteID"]) == 0)
                                {
                                    ajxmngr.Alert("Please Select Case Review Status .. !");
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdGLDetail, i, "CasePossibleOrNoteID");
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        protected void imgPatientEntry_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPatientEntryCode_TextChanged(sender, e);
        }

        protected void txtPatientEntryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Aligners, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode.Text.Trim(),
                false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPatientEntryCode.ID, out My_DataRow, 0, objLogin_Information.LoginReferenceID, txtPatientEntryCode.Text.Trim(),
                objLogin_Information.NullDate, 1, objLogin_Information.LoginOrganizationUnitID);


            hdfPatientEntryID.Value = My_DataRow["ID"].ToString();
            hdfPatientReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtPatientEntryCode.Text = My_DataRow["TransactionNumber"].ToString();
            txtPatient.Text = My_DataRow["Patient"].ToString();
            hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
            hdfReferenceCustomerID.Value = My_DataRow["CustomerID"].ToString();

            hdfDoctorID.Value = My_DataRow["DoctorID"].ToString();
            hdfBranchID.Value = My_DataRow["BranchID"].ToString();

            hdfReferenceCustomerID.Value = hdfCustomerID.Value;

            ViewState["ImageButtonClicked"] = false;


            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGLDetail);
                SearchDetails();
            }
            else
            {
                (ViewState["CaseStageDetail"] as DataSet).Tables[0].Rows.Clear();
                grdGLDetail.DataSource = (ViewState["CaseStageDetail"] as DataSet);
                grdGLDetail.DataBind();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
        }

        protected void dsCaseStatusID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCaseStatusID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_CasePossibleOrNote, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsCaseActionID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCaseActionID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Tjobentry_Casestatus, objLogin_Information.LoginLanguageID, false, true);
            //BL_Common.Form_Common_Method.Combo_Fill           (Session, cmbCaseAction,  BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Tjobentry_Casestatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void lnkbtnUpdate_Click(object sender, EventArgs e)
        {
            int varError_Number = 0;
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

                GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
                HiddenField varJobEntryID = (HiddenField)item.FindControl("JobEntryID");
                HiddenField varJobEntryReferenceID = (HiddenField)item.FindControl("JobEntryReferenceID");

                RadComboBox varCaseReview = (item["CaseActionID"].Controls[0] as RadComboBox);

                objWS_Aligners = new WS_DentaSoft.WS_Aligners();
                varError_Number = objWS_Aligners.Update_Case_Review(Convert.ToInt32(varJobEntryID.Value), Convert.ToInt32(varJobEntryReferenceID.Value), Convert.ToInt32(varCaseReview.SelectedValue == "" ? "0" : varCaseReview.SelectedValue), 0);
                if (varError_Number == 0)
                {
                    ajxmngr.Alert("Record Updated Successfully...");
                }
            }
            catch (Exception aa)
            {
                ajxmngr.Alert(aa.Message);
            }
        }
    }
}