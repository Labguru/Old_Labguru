using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;


namespace DentaSoft.HR1
{
    public partial class pg_HR_MGeneralLedgerAccount : System.Web.UI.Page
    {

        #region Varible_Declaration
        const string pconst_grdSalarySetup_Edit = "Edit";
        const string pconst_grdSalarySetup_Delete = "Delete";
        const string pconst_grdSalarySetup_GeneralLEdgerAccountID = "GeneralLEdgerAccountID";
        const string pconst_grdSalarySetup_GeneralLEdgerAccountCode = "GeneralLEdgerAccountCode#";
        const string pconst_grdSalarySetup_GeneralLEdgerDescription = "GeneralLEdgerAccountDescription";
        //const string pconst_grdSalarySetup_ChartOfAccountID = "ChartOfAccountID";
        //const string pconst_grdSalarySetup_ChartOfAccountDescription = "ChartOfAccount";
        const string pconst_grdSalarySetup_Remarks = "Remarks";

        const byte pconstDataSet_Table_hr_SalarySetup = 0;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalarySetup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_hr_SalarySetup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    btnRefresh_Click(null, null);
                    ViewState["Edit_Delete_Column"] = true;

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                if ((grdSalarySetup.EditItems.Count != 0) || (grdSalarySetup.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalarySetup);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_TEmployee_AccountRole_Definition_Detail"] as DataSet).Tables[0], pconst_grdAccountDefinationInformation_GeneralLedgerAccountID, pconst_grdAccountDefinationInformation_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                ////if ((bool)ViewState["ScreenInEditMode"] == false)
                ////{                
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdAccountDefinationInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["HR_TEmployee_AccountRole_Definition_Detail"] as DataSet).Tables[0], 0, 1, false, pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageTypeID, pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID, pconst_grdAccountDefinationInformation_ColIndex_CurrencyID, pconst_grdAccountDefinationInformation_ColIndex_ChartOfAccountID, pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                // }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Clear_Grid(grdSalarySetup);
            Set_Grid_Value_From_DataSet_SalarySetup(objLogin_Information.LoginCompanyChartOfAccountID);

            if ((ViewState["hr_SalarySetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_SalarySetup].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varID = 0;
                    WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                    try
                    {

                        varID = objWS_HR.Hr_MSalarySetup_Save_Information(Session, objLogin_Information.LoginUserID, (ViewState["hr_SalarySetup_DataSet"] as DataSet));

                        if (varID == 0)
                        {

                            Set_Grid_Value_From_DataSet_SalarySetup(objLogin_Information.LoginCompanyChartOfAccountID);
                            ajxmngr.Alert("Record Saved Successfully");

                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }

                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }

            }
        }
        private void Set_Grid_Value_From_DataSet_SalarySetup(int varChartOfAccountID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_SalarySetup(varChartOfAccountID);

                ViewState["hr_SalarySetup_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["hr_SalarySetup_DataSet_new"] = SQL_MyDataSet_Detail_Information.Copy();

                grdSalarySetup.DataSource = (DataSet)ViewState["hr_SalarySetup_DataSet"];
                grdSalarySetup.DataBind();

            }
            catch (Exception)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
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
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalarySetup);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalarySetup_Row"];
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent[2].ToString() == pconst_grdSalarySetup_GeneralLEdgerAccountCode.Replace("#", ""))
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalarySetup_Remarks].Controls[0] as TextBox));
                                                    }

                                                }                                                
                                            }
                                        }

                                        Session["grdSalarySetup_Row"] = null;
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                        {
                                            if (varSearchComponent_Grid[2] == grdSalarySetup.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalarySetup_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSalarySetup_GeneralLEdgerAccountCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerDescription].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalarySetup_Remarks].Controls[0] as TextBox));

                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdSalarySetup_Row"] = null;
                                            }
                                        }

                                        break;
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalarySetup_Row"];

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    txtgrdGeneralLEdgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }
        


        protected void txtgrdGeneralLEdgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), true, true, pconst_grdSalarySetup_GeneralLEdgerAccountCode, out My_DataRow);


            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalarySetup_GeneralLEdgerAccountCode.ToString()), out My_DataRow,
                      BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
                      objLogin_Information.OrganizationLanguageID,
                      objLogin_Information.LoginLanguageID,
                      objLogin_Information.LoginCompanyID,
                      (sender as TextBox).Text,
                      objLogin_Information.LoginCompanyChartOfAccountID,
                      BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others,
                      /*true,
                      Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DUT_AND_TAX),
                      Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.IND_INCOME),
                      Convert.ToInt32(BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.DI_INCOME)*/
                      false,
                      0,
                      0,
                      0
                      );

            (varGridEditableItem[pconst_grdSalarySetup_GeneralLEdgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSalarySetup_GeneralLEdgerDescription].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdSalarySetup_GeneralLEdgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalarySetup_Remarks].Controls[0] as TextBox));
            }
        }

        #region Grid Events
        protected void grdSalarySetup_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalarySetup.DataSource = (ViewState["hr_SalarySetup_DataSet"] as DataSet);
            }
        }

        protected void grdSalarySetup_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalarySetup, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdSalarySetup);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalarySetup, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox), (item[pconst_grdSalarySetup_Remarks].Controls[0] as TextBox));

                (item[pconst_grdSalarySetup_GeneralLEdgerDescription].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSalarySetup_GeneralLEdgerDescription].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            }

        }

        protected void grdSalarySetup_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalarySetup_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdGeneralLEdgerAccountCode_TextChanged);
                // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, ((e.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalarySetup_GeneralLEdgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalarySetup.ID);// ""
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdSalarySetup_GeneralLEdgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalarySetup_GeneralLEdgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalarySetup.ID);

            }
            
        }

        protected void grdSalarySetup_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSoftwareSubComponentID.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                ViewState["Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdSalarySetup.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_SalarySetup_DataSet"];

                }

            }
        }

        protected void grdSalarySetup_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSalarySetup.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSalarySetup, (ViewState["hr_SalarySetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_SalarySetup], pconst_grdSalarySetup_Edit, pconst_grdSalarySetup_Delete, i);

                }
                ViewState["Edit_Delete_Column"] = false;

            }
        }
        #endregion

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_SalarySetup_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerGridID == grdSalarySetup.ID)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_SalarySetup].Rows[e.Item.ItemIndex];
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    if (e.Canceled == false) ///New added @@@@@@@@
                    {
                        if (e.Item.OwnerGridID == grdSalarySetup.ID)
                        {
                            DataSet_Row[pconst_grdSalarySetup_Edit] = true;
                        }
                        ViewState["hr_SalarySetup_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }

                }


            }
            catch
            {
                e.Canceled = true;
                //lblMessage.Text = ex.Message;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {

                if (varColumnUniqueName == pconst_grdSalarySetup_GeneralLEdgerAccountCode)
                {
                    ajxmngr.Alert("Please provide General Ledger Account.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdSalarySetup, varItemIndex, pconst_grdSalarySetup_GeneralLEdgerAccountCode);
                }
                

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
    }
}