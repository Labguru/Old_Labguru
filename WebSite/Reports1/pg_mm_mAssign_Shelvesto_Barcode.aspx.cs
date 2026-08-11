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
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_mm_mAssign_Shelvesto_Barcode : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        int Global_OrganizationUnitID = 0;
        const string pconst_grdItemConsumption_Delete = "Delete";
        const string pconst_grdItemConsumption_Select = "Select";
        const string pconst_grdItemConsumption_ItemID = "ItemID";
        const string pconst_grdItemConsumption_Itemcode = "Code";
        const string pconst_grdItemConsumption_Item = "Item";
        const string pconst_grdItemConsumption_HSN = "HSN";
        const string pconst_grdItemConsumption_BarcodeNo = "BarcodeNo";
        const string pconst_grdItemConsumption_TransactionNumber = "TransactionNumber";
        const string pconst_grdItemConsumption_TransactionDate = "TransactionDate";
        const string pconst_grdItemConsumption_Units = "Units";
        const string pconst_grdItemConsumption_ShelvesID = "ShelvesID";
        const string pconst_grdItemConsumption_ShelvesCode = "ShelvesCode";
        const string pconst_grdItemConsumption_Shelves = "Shelves";



        const int pconst_grdItemConsumption_ColIndex_Delete = 0;
        const int pconst_grdItemConsumption_ColIndex_Select = 1;
        const int pconst_grdItemConsumption_ColIndex_RowNum = 2;
        const int pconst_grdItemConsumption_ColIndex_RefDocID = 3;
        const int pconst_grdItemConsumption_ColIndex_RefDocReferenceID = 4;
        const int pconst_grdItemConsumption_ColIndex_RefDocSoftwareSubComponentID = 5;
        const int pconst_grdItemConsumption_ColIndex_OrganizationUnitID = 6;
        const int pconst_grdItemConsumption_ColIndex_BarcodeID = 7;
        const int pconst_grdItemConsumption_ColIndex_BarcodeDetailID = 8;
        const int pconst_grdItemConsumption_ColIndex_Source = 9;
        const int pconst_grdItemConsumption_ColIndex_BarcodeNo = 10;

        const int pconst_grdItemConsumption_ColIndex_ShelvesID = 11;
        const int pconst_grdItemConsumption_ColIndex_AssignMultiple = 12;

        const int pconst_grdItemConsumption_ColIndex_TransactionNumber = 13;
        const int pconst_grdItemConsumption_ColIndex_TransactionDate = 14;
        const int pconst_grdItemConsumption_ColIndex_ItemID = 15;
        const int pconst_grdItemConsumption_ColIndex_Code = 16;
        const int pconst_grdItemConsumption_ColIndex_Item = 17;
        const int pconst_grdItemConsumption_ColIndex_HSN = 18;
        const int pconst_grdItemConsumption_ColIndex_BarcodeActualUnits = 19;
        const int pconst_grdItemConsumption_ColIndex_BalanceUnits = 20;
        const int pconst_grdItemConsumption_ColIndex_Units = 21;
        const int pconst_grdItemConsumption_ColIndex_AssignedBalanceUnits = 22;
        const int pconst_grdItemConsumption_ColIndex_BarcodeshelvesID = 23;

        const int pconst_grdItemConsumption_ColIndex_Description = 24;
        const int pconst_grdItemConsumption_ColIndex_StorageLocation = 25;
        const int pconst_grdItemConsumption_ColIndex_ModifyBy = 26;
        const int pconst_grdItemConsumption_ColIndex_Modificationdate = 27;
        const int pconst_grdItemConsumption_ColIndex_AssignMultipleShelves = 28;
        const int pconst_grdItemConsumption_ColIndex_EditnotAllowed = 29;
        const int pconst_grdItemConsumption_ColIndex_Amount = 30;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                try
                {
                    //*** Screen wise changes for softwaresubcomponent

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    Set_Duration_Information(true);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    ou_Set();
                    Fill_Combo();
                    if (optDuration.Checked == true)
                    {
                        cmbDuration.Enabled = true;

                        if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                        }

                        DateTime varStartDate, varEndDate;
                        BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                        dtpStartingDate.SelectedDate = varStartDate;
                        dtpEndingDate.SelectedDate = varEndDate;

                        dtpStartingDate.Enabled = false;
                        dtpEndingDate.Enabled = false;

                        if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            dtpStartingDate.SelectedDate = null;
                            dtpEndingDate.SelectedDate = null;
                        }
                    }
                    lnkbtnViewErrorDetails.Visible = false;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemConsumption);
                    Session["AssignSelves"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdItemConsumption.DataSource = SQL_MyDataSet_Detail_Information;
                    grdItemConsumption.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                    grdItemConsumption.CurrentPageIndex = 0;
                    grdItemConsumption.Rebind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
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
        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShalves, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorageSection_New, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbOrganizationUnit.SelectedValue == "" ? "0" : cmbOrganizationUnit.SelectedValue);
        }

        #endregion
        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);

        }
        protected void ou_Set()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                0, objLogin_Information.LoginUserID, false, true);
                Global_OrganizationUnitID = 0;
            }
            else
            {
                cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                Global_OrganizationUnitID = objLogin_Information.LoginOrganizationUnitID;
                cmbOrganizationUnit.Visible = false;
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

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtItem);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeID);
                                            varControlArrayList.Add(txtItemTypeCode);
                                            varControlArrayList.Add(txtItemType);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfItemTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                        }
                                    }

                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                    {

                                        if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemCategoryCode);
                                            varControlArrayList.Add(txtItemCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemCategoryID.Value != "")
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                        }
                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemGroupID);
                                            varControlArrayList.Add(txtItemGroupCode);
                                            varControlArrayList.Add(txtItemGroup);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemGroupID.Value != "")
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategory);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                        }
                                    }
                                    break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorageSection_New:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == pconst_grdItemConsumption_ShelvesCode)
                                    //        {
                                    //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                    //            varControlArrayList.Add(pconst_grdItemConsumption_ShelvesCode);
                                    //            varControlArrayList.Add(pconst_grdItemConsumption_Shelves);

                                    //            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemConsumption_ShelvesID].Controls[0] as RadNumericTextBox);
                                    //            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemConsumption_ShelvesCode].Controls[0] as TextBox);
                                    //            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemConsumption_Shelves].Controls[0] as TextBox);

                                    //            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_18, varSearchComponent.Length);
                                    //            //if (txtCode.Text != "")
                                    //            //{
                                    //            //    ViewState["Search_From_TextChange"] = true;
                                    //            //    btnSearch_Click(sender, e);
                                    //            //}
                                    //            //else
                                    //            //{
                                    //            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                    //            //}
                                    //        }
                                    //    }
                                    //    break;
                            }
                        }
                    }
                    break;
            }
        }

        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdItemConsumption.ExportSettings.ExportOnlyData = true;
            grdItemConsumption.ExportSettings.IgnorePaging = true;
            grdItemConsumption.ExportSettings.OpenInNewWindow = true;
            grdItemConsumption.DataSource = (Session["AssignSelves"] as DataTable);
            grdItemConsumption.DataBind();
            grdItemConsumption.MasterTableView.ExportToPdf();
        }
        protected void grdItemConsumption_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["OrganizationMapping_Edit_Row"] == true)
            {
                for (int i = 0; i < grdItemConsumption.Items.Count; i++)
                {
                    grdItemConsumption.Items[i].Edit = true;
                }
                grdItemConsumption.Rebind();
                SetSelectColumnForAttributes();
                ViewState["OrganizationMapping_Edit_Row"] = false;
            }
        }
        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["AssignSelves"] as DataSet;
            for (int i = 0; i < grdItemConsumption.Items.Count; i++)
            {
                (grdItemConsumption.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemConsumption_Select]);
            }
            // CheckChanged();
        }
        protected void grdItemConsumption_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                // Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["AssignSelves"] = null;
                Session["AssignSelves"] = (Session["AssignSelves"] as DataSet).Copy();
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
            }
        }
        protected void grdItemConsumption_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemConsumption.DataSource = (Session["AssignSelves"] as DataSet).Tables[0];
            }
        }

        protected void btnPdf1_Click(object sender, EventArgs e)
        {
            grdItemConsumption.ExportSettings.ExportOnlyData = true;
            grdItemConsumption.ExportSettings.IgnorePaging = true;
            grdItemConsumption.ExportSettings.OpenInNewWindow = true;
            grdItemConsumption.DataSource = (Session["AssignSelves"] as DataTable);
            grdItemConsumption.DataBind();
            grdItemConsumption.MasterTableView.ExportToPdf();
        }


        protected void imgbtnItemGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }
        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategory);
            }
        }

        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, 0, Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), BL_Common.Common.Enum_SituationID.Seventeen);

            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItem.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void optCustomRange_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                }

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                && cmbOrganizationUnit.SelectedValue == "0")
            {

                ajxmngr.Alert("Please select organization unit");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnit);
                return;

            }

            if ((cmbTransactionType.SelectedValue == "" ? "0" : cmbTransactionType.SelectedValue) == "0" &&
                (txtBarcodeNo.Text.Trim() == "") &&
                (txtTransactionNumber.Text.Trim() == "") &&
                (txtItemCode.Text.Trim() == "") &&
                (txtItemTypeCode.Text.Trim() == "") &&
                (txtItemGroupCode.Text.Trim() == "") &&
                (txtItemCategoryCode.Text.Trim() == "")
               )
            {
                ajxmngr.Alert("Please Provide At Least One Search Criteria.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
                return;
            }



            ViewState["OrganizationMapping_Edit_Row"] = true;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();
            try
            {
                ds = objWS_ProductionPlanning.PP_Transaction_Within_Shelves_Details(Convert.ToInt32(cmbOrganizationUnit.SelectedValue),
                    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                    Convert.ToInt32(cmbTransactionType.SelectedValue),
                    Convert.ToInt32(hdfItemID.Value == "" ? "0" : hdfItemID.Value),
                    Convert.ToInt32(hdfItemGroupID.Value == "" ? "0" : hdfItemGroupID.Value),
                    Convert.ToInt32(hdfItemTypeID.Value == "" ? "0" : hdfItemTypeID.Value),
                    Convert.ToInt32(hdfItemCategoryID.Value == "" ? "0" : hdfItemCategoryID.Value),
                    txtBarcodeNo.Text.Trim(), 1,
                    Convert.ToInt32(cmbShalves.SelectedValue == "" ? "0" : cmbShalves.SelectedValue), txtTransactionNumber.Text.Trim(),
                     Convert.ToInt32(cmbstatusShalves.SelectedValue == "" ? "0" : cmbstatusShalves.SelectedValue)
                    );
                grdItemConsumption.DataSource = ds;
                grdItemConsumption.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdItemConsumption.CurrentPageIndex = 0;
                grdItemConsumption.Rebind();
                Session["AssignSelves"] = ds;
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No record Found");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                lblNoOfRecord.Text = "Total No of Record(s): " + Convert.ToString(ds.Tables[0].Rows.Count);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Error..." + ex.Message);
            }
        }
        #region Clear_Page_Control

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                cmbShalves.SelectedValue = "";
                //cmbShalves.Items.Clear();
                cmbShalves.Text = "";
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                cmbTransactionType.SelectedValue = "2";
                hdfItemCategoryID.Value = "";
                hdfItemGroupID.Value = "";
                hdfItemID.Value = "";
                hdfItemTypeID.Value = "";
                txtItemCategoryCode.Text = "";
                txtItemCategory.Text = "";
                hdfItemCategoryID.Value = "";
                txtItemCategoryCode.Text = "";
                txtItemCategory.Text = "";
                txtItemCode.Text = "";
                txtItem.Text = "";
                txtItemGroup.Text = "";
                txtItemGroupCode.Text = "";
                txtItemType.Text = "";
                txtItemTypeCode.Text = "";
                txtBarcodeNo.Text = "";
                txtTransactionNumber.Text = "";
                cmbstatusShalves.SelectedValue = "3";
                lnkbtnViewErrorDetails.Visible = false;
                if (cmbOrganizationUnit.SelectedValue == "0")
                {
                    cmbShalves.SelectedValue = "";
                    cmbShalves.Items.Clear();
                    cmbShalves.Text = "";
                }
                lblNoOfRecord.Text = "";
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                Set_Duration_Information(true);
                (Session["AssignSelves"] as DataSet).Tables[0].Rows.Clear();
                grdItemConsumption.DataSource = (Session["AssignSelves"] as DataSet).Tables[0];
                grdItemConsumption.VirtualItemCount = (Session["AssignSelves"] as DataSet).Tables[0].Rows.Count;
                grdItemConsumption.CurrentPageIndex = 0;
                grdItemConsumption.Rebind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion         

        protected void grdItemConsumption_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            if (
            e.Column.UniqueName == "Rate" ||
            e.Column.UniqueName == "Amount" ||
            e.Column.UniqueName == "Consumable Unit Rate" ||
            e.Column.UniqueName == "Consumable Unit Amount" ||
            e.Column.UniqueName == "Amount INR" ||
            e.Column.UniqueName == "Exchange Rate" ||
            e.Column.UniqueName == "TCDAmount" ||
            e.Column.UniqueName == "Invoice TCD Amount" ||
            e.Column.UniqueName == "External TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit Rate" ||
            e.Column.UniqueName == "Consumable Unit Invoice TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit External TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit Amount (INR)" ||
            e.Column.UniqueName == "TCD" ||
            e.Column.UniqueName == "Amount (INR)" ||
            e.Column.UniqueName == "T % C Amount" ||
            e.Column.UniqueName == "Amount Consumed" ||
            e.Column.UniqueName == "Discount" ||
            e.Column.UniqueName == "Transfer Rate" ||
            e.Column.UniqueName == "Transfer Amount"

                )
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:f2}";
            }
            if (e.Column.UniqueName == "Transaction Date" || e.Column.UniqueName == "PO Date" || e.Column.UniqueName == "Transaction date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:d}";
            }
        }

        protected void cmbTransactionType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Session["AssignSelves"] != null)
            {
                Set_Duration_Information(true);
                (Session["AssignSelves"] as DataSet).Tables[0].Rows.Clear();
                grdItemConsumption.DataSource = (Session["AssignSelves"] as DataSet).Tables[0];
                grdItemConsumption.VirtualItemCount = (Session["AssignSelves"] as DataSet).Tables[0].Rows.Count;
                grdItemConsumption.CurrentPageIndex = 0;
                grdItemConsumption.Rebind();
                txtBarcodeNo_TextChanged(null, null);
                if (cmbTransactionType.SelectedValue != "0")
                {
                    txtTransactionNumber.ReadOnly = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                }
                else
                {
                    txtTransactionNumber.ReadOnly = true;
                    txtTransactionNumber.Text = "";
                }
            }
        }

        protected void grdItemConsumption_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdItemConsumption.Rebind();
        }
        protected void grdItemConsumption_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }
        protected void grdItemConsumption_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["AssignSelves"] != null)
                {
                    foreach (DataRow row in (Session["AssignSelves"] as DataSet).Tables[0].Rows)
                    {
                        if (Convert.ToInt32(row["EditnotAllowed"]) == 0)
                        {
                            row[pconst_grdItemConsumption_Select] = true;
                        }
                    }
                }
                foreach (GridDataItem dataItem in grdItemConsumption.MasterTableView.Items)
                {
                    if (Convert.ToString((dataItem["EditnotAllowed"].Controls[0] as RadNumericTextBox).Text) == "0")
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                if (Session["AssignSelves"] != null)
                {
                    foreach (DataRow row in (Session["AssignSelves"] as DataSet).Tables[0].Rows)
                    {
                        if (Convert.ToInt32(row["EditnotAllowed"]) == 0)
                        {
                            row[pconst_grdItemConsumption_Select] = false;
                            row[pconst_grdItemConsumption_Delete] = true;
                        }
                    }
                }

                foreach (GridDataItem dataItem in grdItemConsumption.MasterTableView.Items)
                {
                    if (Convert.ToString((dataItem["EditnotAllowed"].Controls[0] as RadNumericTextBox).Text) == "0")
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
            Update_Into_Detail_DataSet();
        }
        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (Session["AssignSelves"] as DataSet);
                for (int i = 0; i < grdItemConsumption.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemConsumption.PageSize * grdItemConsumption.CurrentPageIndex) + i][pconst_grdItemConsumption_Select] = (grdItemConsumption.Items[i][pconst_grdItemConsumption_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"] = ((grdItemConsumption.Items[i]["Description"].Controls[0] as TextBox)).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShelvesID"] = (grdItemConsumption.Items[i]["ShelvesID"].Controls[0] as RadComboBox).SelectedValue.ToString();

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShelvesID"] = ((grdItemConsumption.Items[i]["ShelvesID"].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (grdItemConsumption.Items[i]["ShelvesID"].Controls[0] as RadComboBox).SelectedValue);
                    (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]) = Convert.ToDecimal((grdItemConsumption.Items[i]["Units"].Controls[0] as TextBox).Text == "" ? "0" : (grdItemConsumption.Items[i]["Units"].Controls[0] as TextBox).Text);



                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemConsumption.PageSize * grdItemConsumption.CurrentPageIndex) + i][pconst_grdItemConsumption_Delete] = !(grdItemConsumption.Items[i][pconst_grdItemConsumption_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["AssignSelves"] = SQL_MyDataSet_Detail_Information;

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

        #endregion
        #region
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                string varIsShelveExist="";
                DataSet AssignSelves = new DataSet();
                AssignSelves = (Session["AssignSelves"] as DataSet);
                //if (Convert.ToInt32((Session["AssignSelves"] as DataSet).Tables[0].Select().Where(s => s["Select"].ToString() == "True").Count()) == 0)
                //{
                //    ajxmngr.Alert("Insufficient grid information, Atleast one row information is compulsary to save data.");
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //var Item = AssignSelves.Tables[0].Rows[i]["Item"].ToString();               

                if ((Convert.ToInt32(AssignSelves.Tables[0].Select().Where(s => s["BarcodeshelvesID"].ToString() != "0").Count()) == 0
                  || AssignSelves.Tables[0].Rows.Count == 0)
                  && Convert.ToInt32(AssignSelves.Tables[0].Select().Where(s => s["Select"].ToString() == "True").Count()) == 0
                  )
                {
                    ajxmngr.Alert("Insufficient grid information, Atleast one row information is compulsary to save data.");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemConsumption, (Session["AssignSelves"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, 0, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemConsumption_ColIndex_BarcodeDetailID, pconst_grdItemConsumption_ColIndex_BarcodeNo, pconst_grdItemConsumption_ColIndex_TransactionNumber, pconst_grdItemConsumption_ColIndex_ShelvesID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                bool varIsExist = false;
              

                for (int i = 0; i < AssignSelves.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(AssignSelves.Tables[0].Rows[i]["Select"]) == true)
                    {

                        //if (AssignSelves.Tables[0].Rows[i]["ShelvesID"].ToString() != "0" && AssignSelves.Tables[0].Rows[i]["Units"].ToString() == "0")
                        //{
                        //    ajxmngr.Alert("Please Provice Units.");
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemConsumption.Items[i]["Units"].Controls[0] as TextBox));
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                          if (AssignSelves.Tables[0].Rows[i]["ShelvesID"].ToString() == "0")
                        {
                            ajxmngr.Alert("Please Select Shelves.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemConsumption.Items[i]["ShelvesID"].Controls[0] as RadComboBox));
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        
                        //if ((Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["Units"]) > (Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["unAssignUnits"]))))
                        //{
                        //    ajxmngr.Alert("Assigned Unit can not be greater than UnAssigned Unit");
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemConsumption.Items[i]["Units"].Controls[0] as TextBox));
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}



                        varIsExist = new BL_Common.Form_Common_Method().fn_check_ShelvesExist
                            (
                            Convert.ToString(AssignSelves.Tables[0].Rows[i]["BarcodeNo"]),
                            Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["BarcodeID"]),
                            Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["BarcodeDetailID"]),
                            Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["OrganizationUnitID"])
                            );
                        if (varIsExist && Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["BarcodeshelvesID"]) == 0)
                        {
                            ajxmngr.Alert("Shelves already Assign for this " + Convert.ToString(AssignSelves.Tables[0].Rows[i]["BarcodeNo"]) + " kindly Get Detail.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        //if (new BL_Common.Form_Common_Method().fn_Shelves_assignUnits(Convert.ToString(AssignSelves.Tables[0].Rows[i]["BarcodeNo"]), Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["BarcodeNo"]) ) == 0)
                        //{
                        //    ajxmngr.Alert("BalanceUnits");
                        //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, BalanceUnits);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}


                    }
                }

                for (int i = 0; i < AssignSelves.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(AssignSelves.Tables[0].Rows[i]["Select"]) == false)
                    {

                        varIsExist = new BL_Common.Form_Common_Method().fn_check_ShelvesExist
                            (
                            Convert.ToString(AssignSelves.Tables[0].Rows[i]["BarcodeNo"]),
                            Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["BarcodeID"]),
                            Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["BarcodeDetailID"]),
                            Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["OrganizationUnitID"])
                            );

                        if (varIsExist == true && AssignSelves.Tables[0].Select("Select= true and AssignMultipleShelves = true ").Length != 0)
                        {
                            ajxmngr.Alert("To change Unit or shelve remove all the shelves and assign again for Barcode No.: " + Convert.ToString(AssignSelves.Tables[0].Rows[i]["BarcodeNo"]) + ",Partial change is not allowed in case of multiple shelves for the barcode.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }                

                DataView view = new DataView(AssignSelves.Tables[0]);
                DataTable distinctValues = view.ToTable(true, "ItemId", "ShelvesID", "Code", "Select");

                for (int i = 0; i < distinctValues.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(distinctValues.Rows[i]["Select"]) == true)
                    {
                        varIsShelveExist = new BL_Common.Form_Common_Method().fn_check_ShelvesStorageLocationExist(Convert.ToInt32(distinctValues.Rows[i]["ItemId"]), Convert.ToInt32(distinctValues.Rows[i]["ShelvesID"]));
                        if (varIsShelveExist != "")
                        {
                            ajxmngr.Alert("Please select Default Storage Location for Item Code: " + distinctValues.Rows[i]["Code"] + ". Default SL Code: " + varIsShelveExist + "");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }                    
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
        
        
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["AssignSelves"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        int varError_Number = 0;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        DataSet My_DataSet_CustomerInvoice = (Session["AssignSelves"] as DataSet);
                        try
                        {
                            //varError_Number = objWS_ProductionPlanning.Assign_Shelvesto_Update((DataSet)Session["AssignSelves"], objLogin_Information.LoginUserID);

                            varError_Number = objWS_ProductionPlanning.Assign_Shelvesto_Update_New((DataSet)Session["AssignSelves"], Convert.ToString(((DataSet)Session["AssignSelves"]).DataSetName), Convert.ToString(((DataSet)Session["AssignSelves"]).Tables[0].TableName), objLogin_Information.LoginUserID);
                            varError_Number = 0;

                            if (varError_Number == 0)
                            {
                                lblMessage.Text = ("Record Update Successfully");
                                ajxmngr.Alert("Record Updated Successfully");
                                (Session["AssignSelves"] as DataSet).Tables[0].Rows.Clear();
                                grdItemConsumption.DataSource = (Session["AssignSelves"] as DataSet).Tables[0];
                                grdItemConsumption.VirtualItemCount = (Session["AssignSelves"] as DataSet).Tables[0].Rows.Count;
                                grdItemConsumption.CurrentPageIndex = 0;
                                grdItemConsumption.Rebind();
                                Clear_Page_Control();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
        }

        protected void grdItemConsumption_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdJobDelivery_Row"] = e;
            }
        }

        protected void grdItemConsumption_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemConsumption, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemConsumption, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                EnableDisableStatus((item[pconst_grdItemConsumption_ShelvesID].Controls[0] as RadComboBox));
                (item[pconst_grdItemConsumption_ShelvesID].Controls[0] as RadComboBox).Filter = RadComboBoxFilter.Contains;
                //if ((item["AssignMultipleShelves"].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdItemConsumption_ShelvesID].Controls[0] as RadComboBox).Enabled = false;
                //}
                if ((item["EditnotAllowed"].Controls[0] as RadNumericTextBox).Text == "1")
                {
                    (item[pconst_grdItemConsumption_Select].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                }


                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, "Units", BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
            }


        }
        private void EnableDisableStatus(RadComboBox radComboBox)
        {
            foreach (RadComboBoxItem itm in radComboBox.Items)
            {
                if (cmbShalves.FindItemByText(itm.Text) != null)
                {
                    itm.Visible = true;
                }
                else
                {
                    itm.Visible = false;
                }
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
            }
        }
        protected void dsShelves_Init(object sender, EventArgs e)
        {
            //ou_Set();
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsShelves, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorageSection_New, Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? "0" : cmbOrganizationUnit.SelectedValue), 1);
        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["AssignSelves"];
            if (cmbShalves.SelectedValue != "")
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeshelvesID"]) == 0)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] = true;
                        Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShelvesID"]) = cmbShalves.SelectedValue);
                        Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"]) = cmbShalves.Text);
                    }
                }

                Session["AssignSelves"] = SQL_MyDataSet_Detail_Information;
                grdItemConsumption.DataSource = SQL_MyDataSet_Detail_Information;
                grdItemConsumption.Rebind();
                ViewState["OrganizationMapping_Edit_Row"] = true;
            }
        }
        protected void cmbOrganizationUnit_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShalves, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorageSection_New, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? "0" : cmbOrganizationUnit.SelectedValue), 0);
            Global_OrganizationUnitID = Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? "0" : cmbOrganizationUnit.SelectedValue);

            (Session["AssignSelves"] as DataSet).Tables[0].Rows.Clear();
            grdItemConsumption.DataSource = (Session["AssignSelves"] as DataSet).Tables[0];
            grdItemConsumption.VirtualItemCount = (Session["AssignSelves"] as DataSet).Tables[0].Rows.Count;
            grdItemConsumption.CurrentPageIndex = 0;
            grdItemConsumption.Rebind();
            Clear_Page_Control();
            if (cmbOrganizationUnit.SelectedValue != "" && cmbShalves.Text != "")
            {
                cmbShalves.Text = "";
            }
        }
        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if ((Session["AssignSelves"] as DataSet).Tables[0].Columns.Contains("RefDocReferenceID"))
            {
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("RefDocID");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("Units");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("RefDocReferenceID");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("RefDocSoftwareSubComponentID");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("ItemID");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("ShelvesID");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("Select");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("OrganizationUnitID");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("BarcodeID");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("BarcodeDetailID");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("RowNum");
                (Session["AssignSelves"] as DataSet).Tables[0].Columns.Remove("Delete");
            }
            dt = (Session["AssignSelves"] as DataSet).Tables[0].Copy();

            string FileName = "Assign Shelves to Barcode";

            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();
        }

        protected void txtBarcodeNo_TextChanged(object sender, EventArgs e)
        {
            if (txtBarcodeNo.Text.Trim() != "")
            {
                cmbDuration.SelectedValue = "";
                cmbDuration.Enabled = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                optCustomRange.Enabled = false;
                optDuration.Enabled = false;
                optDuration.Checked = false;
                optCustomRange.Checked = false;
                cmbTransactionType.SelectedValue = "0";
            }
            else
            {
                Set_Duration_Information(true);
                optCustomRange.Enabled = true;
                optDuration.Enabled = true;
            }
        }

        protected void lnkbtnAssignMultipleShelves_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet AssignSelves = new DataSet();

                AssignSelves = (Session["AssignSelves"] as DataSet);

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                string varBarcodeNo = Convert.ToString((item["BarcodeNo"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["BarcodeNo"].Controls[0] as TextBox).Text);
                int varBarcodeID = Convert.ToInt32((item["BarcodeID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["BarcodeID"].Controls[0] as RadNumericTextBox).Text);
                int varBarcodeDetailID = Convert.ToInt32((item["BarcodeDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["BarcodeDetailID"].Controls[0] as RadNumericTextBox).Text);
                int varOrganizationUnitID = Convert.ToInt32((item["OrganizationUnitID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["OrganizationUnitID"].Controls[0] as RadNumericTextBox).Text);
                int varUnAssignUnits = Convert.ToInt32((item["BalanceUnits"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["BalanceUnits"].Controls[0] as TextBox).Text);
                int varPageOUID = Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? "0" : cmbOrganizationUnit.SelectedValue);
                int BalanceUnits = Convert.ToInt32((item["BalanceUnits"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["BalanceUnits"].Controls[0] as TextBox).Text);
                //int ID = new BL_Common.Form_Common_Method().fn_Shelves_assignUnits(varBarcodeNo, BalanceUnits);
                //if (ID != 0)
                //{

                if (BalanceUnits == 1)
                {
                    ajxmngr.Alert("For single unit no need to assign multiple shelves");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);
                    return;
                }

                int BarcodeshelvesID = Convert.ToInt32((item["BarcodeshelvesID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["BarcodeshelvesID"].Controls[0] as RadNumericTextBox).Text);
                bool AssignMultipleShelves = (item["AssignMultipleShelves"].Controls[0] as CheckBox).Checked;

                if (BarcodeshelvesID != 0 && AssignMultipleShelves == true)
                {
                    ajxmngr.Alert("Already assigned multiple shelves, to change Unit or shelve remove all shelve and assign again");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);
                    return;
                }
                if (BarcodeshelvesID != 0 && AssignMultipleShelves == false)
                {
                    ajxmngr.Alert("Already assigned single shelves, Kindly remove and proceed if you want to assign multiple shelves");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);
                    return;
                }

                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_pg_AssignMultiple_Shelvesto_Barcode('" + varBarcodeNo + "','" + varBarcodeID + "','" + varBarcodeDetailID + "','" + varOrganizationUnitID + "','" + varUnAssignUnits + "','" + varPageOUID + "');", true);

                //for (int i = 0; i < AssignSelves.Tables[0].Rows.Count; i++)
                //{
                //    bool varIsExist = false;
                //    varIsExist = new BL_Common.Form_Common_Method().fn_check_ShelvesExist
                //        (
                //        Convert.ToString(AssignSelves.Tables[0].Rows[i]["BarcodeNo"]),
                //        Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["BarcodeID"]),
                //        Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["BarcodeDetailID"]),
                //        Convert.ToInt32(AssignSelves.Tables[0].Rows[i]["OrganizationUnitID"])
                //        );
                //    if (varIsExist)
                //    {
                //        ajxmngr.Alert("Shelves already Assign for this " + Convert.ToString(AssignSelves.Tables[0].Rows[i]["BarcodeNo"]) + " kindly Get Detail.");
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);
                //        return;
                //    }                 

                //}
            }
            catch (Exception M)
            {
                ajxmngr.Alert(M.Message);
            }
        }
        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["AssignSelves_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
        protected void btnAttached_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
               && cmbOrganizationUnit.SelectedValue == "0")
            {

                ajxmngr.Alert("Please select organization unit");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnit);
                return;

            }
            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "AssignShelvesToBarcode")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "AssignShelvesToBarcode")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }



                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    ds_result = objWS_ProductionPlanning.PP_Transaction_Within_Shelves_Details_Import(Convert.ToInt32(cmbOrganizationUnit.SelectedValue),
                    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                    Convert.ToInt32(cmbTransactionType.SelectedValue),
                    Convert.ToInt32(hdfItemID.Value == "" ? "0" : hdfItemID.Value),
                    Convert.ToInt32(hdfItemGroupID.Value == "" ? "0" : hdfItemGroupID.Value),
                    Convert.ToInt32(hdfItemTypeID.Value == "" ? "0" : hdfItemTypeID.Value),
                    Convert.ToInt32(hdfItemCategoryID.Value == "" ? "0" : hdfItemCategoryID.Value),
                    txtBarcodeNo.Text.Trim(), 3,
                    Convert.ToInt32(cmbShalves.SelectedValue == "" ? "0" : cmbShalves.SelectedValue), txtTransactionNumber.Text.Trim(),
                     Convert.ToInt32(cmbstatusShalves.SelectedValue == "" ? "0" : cmbstatusShalves.SelectedValue),
                     ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString()
                    );


                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            Session["AssignSelves"] = ds_result;
                            ViewState["AssignSelves_Detail_Original"] = ds_result.Copy();
                            grdItemConsumption.DataSource = (DataSet)Session["AssignSelves"];
                            grdItemConsumption.DataBind();

                            ViewState["AssignSelves_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ViewState["OrganizationMapping_Edit_Row"] = true;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            Session["AssignSelves"] = ds_result;
                            ViewState["AssignSelves_Detail_Original"] = ds_result.Copy();
                            grdItemConsumption.DataSource = (DataSet)Session["AssignSelves"];
                            grdItemConsumption.DataBind();
                            ViewState["AssignSelves_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        Session["AssignSelves"] = ds_result;
                        ViewState["AssignSelves_Detail_Original"] = ds_result.Copy();
                        grdItemConsumption.DataSource = (DataSet)Session["AssignSelves"];
                        grdItemConsumption.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["AssignSelves_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["AssignSelves_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }
                    }

                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
            objWS_ProductionPlanning.Dispose();
            //objWS_Admin.Dispose();
        }

        protected void btnBarcodeExport_Click(object sender, EventArgs e)
        {
            if (cmbShalves.SelectedValue != "0")
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                ds = objWS_ProductionPlanning.PP_Transaction_Within_Shelves_Details(0, objLogin_Information.NullDate, objLogin_Information.NullDate,
                        0, 0, 0, 0, 0, "", 4, Convert.ToInt32(cmbShalves.SelectedValue == "" ? "0" : cmbShalves.SelectedValue), "", 0);

                if (ds.Tables[0].Rows.Count <= 0)
                {
                    ajxmngr.Alert("Nothing to Export");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShalves);
                    return;
                }
                ViewState["AssignSelves_Export"] = ds;

                DataTable dt = new DataTable();
                dt = (ViewState["AssignSelves_Export"] as DataSet).Tables[0].Copy();

                string FileName = "Barcode Detail for seleted Shelves";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();

            }
            else
            {
                ajxmngr.Alert("Please select Shelves");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShalves);
            }
        }
    }
}

