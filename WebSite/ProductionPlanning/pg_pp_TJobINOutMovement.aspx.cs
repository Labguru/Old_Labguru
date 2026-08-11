using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
using CrystalDecisions.Shared;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TJobINOutMovement : System.Web.UI.Page
    {
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        //*** Changes required if module is different
        const byte pconstDataSet_Table_PP_TJobInOutMovement = 0;
        public const string Const_Zero_Value_In_String_DataType = "0";
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //const string pconst_grdProgressDetail_ProductID = "ProductID";


        const string pconst_grdJobInOutMovement_JobInOutType = "JobInOutType";
        const string pconst_grdJobInOutMovement_JobInOutNo = "JobInOutNo";
        const string pconst_grdJobInOutMovement_JobInOutDate = "JobInOutDate";
        const string pconst_grdJobInOutMovement_DelevaryMode = "DelevaryMode";
        const string pconst_grdJobInOutMovement_ProductCode = "ProductCode";
        const string pconst_grdJobInOutMovement_Product = "Product";
       // const string pconst_grdJobInOutMovement_JobInOutType = "JobDesignID";
        const string pconst_grdJobInOutMovement_JobDesignCode = "JobDesignCode";
        const string pconst_grdJobInOutMovement_JobDesign = "JobDesign";
        const string pconst_grdJobInOutMovement_CourierCode = "CourierCode";
        const string pconst_grdJobInOutMovement_Courier = "Courier";
        const string pconst_grdJobInOutMovement_TrackingURL = "TrackingURL";
        const string pconst_grdJobInOutMovement_DeliveryBoyEmployeeCode = "DeliveryBoyEmployeeCode";
        const string pconst_grdJobInOutMovement_DeliveryBoyEmployee = "DeliveryBoyEmployee";
        //const string pconst_grdJobInOutMovement_JobInOutType = "GivenTime#";
        //const string pconst_grdJobInOutMovement_JobInOutType = "ReciveTime";
        //const string pconst_grdJobInOutMovement_JobInOutType = "Rework1GivenTime";
        //const string pconst_grdJobInOutMovement_JobInOutType = "Rework1ReciveTime";
        //const string pconst_grdJobInOutMovement_JobInOutType = "Rework2GivenTime";
        //const string pconst_grdJobInOutMovement_JobInOutType = "Rework2ReciveTime";
        //const string pconst_grdJobInOutMovement_JobInOutType = "Rework3GivenTime";
        //const string pconst_grdJobInOutMovement_JobInOutType = "Rework3ReciveTime";
        //const string pconst_grdProgressDetail_Rework4GivenTime = "Rework4GivenTime";
        //const string pconst_grdProgressDetail_Rework4ReciveTime = "Rework4ReciveTime";
        //const string pconst_grdProgressDetail_ProcessPlanID = "ProcessPlanID";
        //const string pconst_grdProgressDetail_ProcessPlanCode = "ProcessPlanCode@";
        //const string pconst_grdProgressDetail_ProcessPlan = "ProcessPlan";
        //const string pconst_grdProgressDetail_IssuedReceievedTypeID = "IssuedReceivedTypeID";
        //const string pconst_grdProgressDetail_ProcessTimeID = "ProcessTimeID";
        //const string pconst_grdProgressDetail_RequiredDesignWise = "RequiredDesignWise";
        //const string pconst_grdProgressDetail_IsRecordToBeSaved = "IsRecordToBeSaved";
        //const string pconst_grdProgressDetail_Comments = "Comments";
        //const string pconst_grdProgressDetail_Comments1 = "Comments1";
        //const string pconst_grdProgressDetail_Createdby = "Createdby";
        //const string pconst_grdProgressDetail_CreationDate = "CreationDate";
        //const string pconst_grdProgressDetail_ModifyBy = "ModifyBy";
        //const string pconst_grdProgressDetail_ModificationDate = "ModificationDate";



        const int pconst_grdJobInOutMovement_ColIndex_JobInOutType = 0;
        const int pconst_grdJobInOutMovement_ColIndex_JobInOutNo = 1;
        const int pconst_grdJobInOutMovement_ColIndex_JobInOutDate = 2;
        const int pconst_grdJobInOutMovement_ColIndex_DelevaryMode = 3;
        const int pconst_grdJobInOutMovement_ColIndex_ProductCode = 4;
        const int pconst_grdJobInOutMovement_ColIndex_Product = 5;
        const int pconst_grdJobInOutMovement_ColIndex_JobDesignCode = 6;
        const int pconst_grdJobInOutMovement_ColIndex_JobDesign = 7;
        const int pconst_grdJobInOutMovement_ColIndex_CourierCode = 8;
        const int pconst_grdJobInOutMovement_ColIndex_Courier = 9;
        const int pconst_grdJobInOutMovement_ColIndex_TrackingURL = 10;
        const int pconst_grdJobInOutMovement_ColIndex_DeliveryBoyEmployeeCode = 11;
        const int pconst_grdJobInOutMovement_ColIndex_DeliveryBoyEmployee = 12;
        //const int pconst_grdJobInOutMovement_ColIndex_JobInOutType = 13;
        //const int pconst_grdJobInOutMovement_ColIndex_JobInOutType = 14;
        //const int pconst_grdProgressDetail_ColIndex_JobDesignCode = 15;
        //const int pconst_grdProgressDetail_ColIndex_JobDesign = 16;
        //const int pconst_grdProgressDetail_ColIndex_DepartmentID = 17;
        //const int pconst_grdProgressDetail_ColIndex_DepartmentCode = 18;
        //const int pconst_grdProgressDetail_ColIndex_Department = 19;
        //const int pconst_grdProgressDetail_ColIndex_Unit = 20;
        //const int pconst_grdProgressDetail_ColIndex_IsLast = 21;
        //const int pconst_grdProgressDetail_ColIndex_Rework1GivenTime = 22;
        //const int pconst_grdProgressDetail_ColIndex_Rework1ReciveTime = 23;
        //const int pconst_grdProgressDetail_ColIndex_Rework2GivenTime = 24;
        //const int pconst_grdProgressDetail_ColIndex_Rework2ReciveTime = 25;
        //const int pconst_grdProgressDetail_ColIndex_Rework3GivenTime = 26;
        //const int pconst_grdProgressDetail_ColIndex_Rework3ReciveTime = 27;
        //const int pconst_grdProgressDetail_ColIndex_Rework4GivenTime = 28;
        //const int pconst_grdProgressDetail_ColIndex_Rework4ReciveTime = 29;
        //const int pconst_grdProgressDetail_ColIndex_ProcessPlanID = 30;
        //const int pconst_grdProgressDetail_ColIndex_ProcessPlanCode = 31;
        //const int pconst_grdProgressDetail_ColIndex_ProcessPlan = 32;
        //const int pconst_grdProgressDetail_ColIndex_IssuedReceievedTypeID = 33;
        //const int pconst_grdProgressDetail_ColIndex_ProcessTimeID = 34;
        //const int pconst_grdProgressDetail_ColIndex_RequiredDesignWise = 35;
        //const int pconst_grdProgressDetail_ColIndex_IsRecordToBeSaved = 36;
        //const int pconst_grdProgressDetail_ColIndex_Comments = 37;
        //const int pconst_grdProgressDetail_ColIndex_Comments1 = 38;
        //const int pconst_grdProgressDetail_ColIndex_Createdby = 39;
        //const int pconst_grdProgressDetail_ColIndex_CreationDate = 40;
        //const int pconst_grdProgressDetail_ColIndex_ModifyBy = 41;
        //const int pconst_grdProgressDetail_ColIndex_ModificationDate = 42;

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdJobInOutMovement);
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobInOutMovement);
                    ViewState["PP_TJobInOutMovement_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["PP_TJobInOutMovement_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    int varJobEntryReferenceID = Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text);
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_JobInOutMovement_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["ModuleID"]),Convert.ToInt32(ViewState["ModuleReferenceID"]));
                    ViewState["PP_TJobInOutMovement_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobInOutMovement_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        #region Fill_Combo
        private void Fill_Combo()
        {
              BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), ViewState["ImpressionNumber"].ToString(), false);
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJobInOutMovement.DataSource = (DataSet)ViewState["PP_TJobInOutMovement_Detail"];
                    grdJobInOutMovement.VirtualItemCount = (ViewState["PP_TJobInOutMovement_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdJobInOutMovement.CurrentPageIndex = 0;
                    grdJobInOutMovement.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.pp_TJobInOutMovement);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                                    {
                                        //if (varSearchComponent[2].ToString() == txtImpressionno.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfjobentry);
                                        //    varControlArrayList.Add(hdfrefid);
                                        //    varControlArrayList.Add(txtImpressionno);
                                        //    varControlArrayList.Add(txtRefereceentryno);
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                        //    ViewState["Search_From_TextChange"] = true;
                                        //    ViewState["JobEntryID"] = hdfjobentry.Value;
                                        //    ViewState["JobEntryReferenceID"] = hdfrefid.Value;
                                        //    Set_Grid_Value_From_DataSet(false);
                                        //    Set_Grid_Value_From_DataSet_DetailDetail(false);
                                        //    // btnSearch_Click(sender, e);
                                        //    txtImpressionno.Focus();
                                        //}
                                        //else
                                        //{
                                        //    txtRefereceentryno.Focus();
                                        //}
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;

            }
        }


        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionno, txtImpressionno.ID, imgbtnSearchCode.ID, "", 0, "");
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.pp_TJobInOutMovement, (byte)objLogin_Information.LoginLanguageID, (int)objLogin_Information.LoginUserID, (byte)objLogin_Information.LoginRoleTypeID);
                    ViewState[" pp_TJobInOutMovement_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.pp_TJobInOutMovement, hlnkHelp);

                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    ViewState["ModuleReferenceID"] = Request.QueryString["ModuleReferenceID"];
                    ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["ModuleSoftwareSubComponentID"];
                    ViewState["ImpressionNumber"] = Request.QueryString["ImpressionNumber"];
                    Fill_Combo();
                    Fill_CustomerInfo();

                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(false);

                    if (ViewState["ImpressionNumber"] != null)
                    {
                        //txtImpressionno.Text = ViewState["ImpressionNumber"].ToString();
                        //txtImpressionno_TextChanged(sender, e);
                    }

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                    //    grdJobInOutMovement.Columns[pconst_grdProgressDetail_ColIndex_Comments1].Visible = true;
                    }
                    else
                    {
                    ///    grdJobInOutMovement.Columns[pconst_grdProgressDetail_ColIndex_Comments1].Visible = false;
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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
      
        #region  Fill Customer Info
        protected void Fill_CustomerInfo()
        {
            ViewState["LogIn_ReferenceID"] = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text;
        }
        #endregion

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            //ReportDocument myReportDocument = new ReportDocument();
            //Page page;

            //myReportDocument.Load(Server.MapPath("~/Reports/rpt_pp_ProgressDetail.rpt"));
            //myReportDocument.SetDataSource((ViewState["PP_TJobInOutMovement_Detail"] as DataSet).Tables[0]);
            //myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);
            //Session["Report"] = myReportDocument;
            //page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.pp_TProgressDetail + ");", true);
        }


        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            //txtImpressionno_TextChanged(sender, e);
        }
        protected void cmbImpressionNo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbImpressionNo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Fill_CustomerInfo();
                Set_Grid_Value_From_DataSet(true);
            }
            else
            {
                //txtCustomerCode.Text = "";
                //hdfCustomerCode.Value = "";
                //txtCustomerDescription.Text = "";
            }
        }

       #region Grid Related code

        protected void grdProgressDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobInOutMovement.DataSource = (DataSet)ViewState["PP_TJobInOutMovement_Detail"];
            }
        }

        protected void grdJobInOutMovement_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobInOutMovement, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobInOutMovement, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdJobInOutMovement);
        }

        #endregion


    }
}