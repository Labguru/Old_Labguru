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

namespace DentaSoft.Reports1
{
    public partial class pg_mm_MOU_wise_closing_stock : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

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
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MOU_wise_closing_stock, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["Prerender"] = true;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSupplierName, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_Supplier, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                    txtOrderForMonth.Text = "1";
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

        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);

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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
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
                            }
                        }
                    }
                    break;
            }
        }
        protected void grdItemConsumption_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Prerender"]) == true)
            {
                //for (int i = 0; i < grdItemConsumption.Items.Count; i++)
                //{
                //    if (Convert.ToDecimal(grdItemConsumption.Items[i]["ReorderPoint"].Text == "&nbsp;" ? "0" : grdItemConsumption.Items[i]["ReorderPoint"].Text) > 0)
                //    {
                //        if (Convert.ToDecimal(grdItemConsumption.Items[i]["ClosingStock"].Text == "&nbsp;" ? "0" : grdItemConsumption.Items[i]["ClosingStock"].Text) <
                //               Convert.ToDecimal(grdItemConsumption.Items[i]["ReorderPoint"].Text == "&nbsp;" ? "0" : grdItemConsumption.Items[i]["ReorderPoint"].Text))
                //        {
                //            grdItemConsumption.Items[i]["ReorderPoint"].BackColor = System.Drawing.Color.Red;
                //        }
                //        else if (Convert.ToDecimal(grdItemConsumption.Items[i]["ReorderPoint"].Text == "&nbsp;" ? "0" : grdItemConsumption.Items[i]["ReorderPoint"].Text) <
                //             Convert.ToDecimal(grdItemConsumption.Items[i]["Safety Stock"].Text == "&nbsp;" ? "0" : grdItemConsumption.Items[i]["Safety Stock"].Text) &&
                //                  Convert.ToDecimal(grdItemConsumption.Items[i]["ReorderPoint"].Text == "&nbsp;" ? "0" : grdItemConsumption.Items[i]["ReorderPoint"].Text) >
                //            Convert.ToDecimal(grdItemConsumption.Items[i]["ClosingStock"].Text == "&nbsp;" ? "0" : grdItemConsumption.Items[i]["ClosingStock"].Text))
                //        {
                //            grdItemConsumption.Items[i]["ReorderPoint"].BackColor = System.Drawing.Color.Yellow;
                //        }
                //        else
                //        {
                //            grdItemConsumption.Items[i]["ReorderPoint"].BackColor = System.Drawing.Color.Green;

                //        }
                //    }
                //}
            }

            ViewState["Prerender"] = false;
        }

        protected void grdItemConsumption_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemConsumption.DataSource = (Session["OU_wise_closing_stock"] as DataSet).Tables[0];
            }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();
            try
            {
                ds = objWS_ProductionPlanning.RPT_PP_Item_ReOrderLevel_Details(objLogin_Information.LoginCompanyID, Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID == 0 ? "0" : objLogin_Information.LoginOrganizationUnitID.ToString()), objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                   Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToDateTime(objLogin_Information.ServerDate),
                   Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value)
                   , Convert.ToInt32(hdfItemGroupID.Value == "" ? "0" : hdfItemGroupID.Value),
                   Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(BL_Common.Common.Enum_SituationID.Two), 0, false,
                   0, 1, false,
                   Convert.ToInt32(cmbSupplierName.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierName.SelectedValue), false,
                   txtOrderForMonth.Text.Trim() == "" ? 0 : Convert.ToDecimal(txtOrderForMonth.Text.Trim()),
                   0, "", Convert.ToInt32(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue)
                  ,cmbItemStatus.Text
                   );

                grdItemConsumption.MasterTableView.GroupsDefaultExpanded = true;
                GridGroupByExpression expression = new GridGroupByExpression();
                GridGroupByField gridGroupByField = new GridGroupByField();
                gridGroupByField = new GridGroupByField();
                gridGroupByField.FieldName = "ItemGroup";
                gridGroupByField.HeaderText = "ItemGroup";
                gridGroupByField.HeaderValueSeparator = " : ";
                gridGroupByField.FormatString = "<strong>{0}</strong>";
                expression.SelectFields.Add(gridGroupByField);
                gridGroupByField = new GridGroupByField();
                gridGroupByField.FieldName = "ItemGroup";
                expression.GroupByFields.Add(gridGroupByField);
                grdItemConsumption.MasterTableView.GroupByExpressions.Add(expression);

                grdItemConsumption.DataSource = ds;
                grdItemConsumption.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdItemConsumption.CurrentPageIndex = 0;
                grdItemConsumption.Rebind();
                ViewState["Prerender"] = true;
                Session["OU_wise_closing_stock"] = ds;
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No record Found");
                }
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
                //cmbOU.SelectedValue = "0";
                cmbType.SelectedValue = "0";
                cmbSupplierName.SelectedValue = "0";
                txtOrderForMonth.Text = "";
                grdItemConsumption.DataSource = null;
                grdItemConsumption.DataBind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void grdItemConsumption_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdItemConsumption.Rebind();
            ViewState["Prerender"] = true;
        }

        protected void grdItemConsumption_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridGroupHeaderItem)
            {
                GridHead(e.Item as GridGroupHeaderItem);
            }
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemConsumption);

                }

            }


        }
        private Hashtable GroupHeadersText
        {
            get
            {
                if (ViewState["groups"] == null)
                {
                    ViewState["groups"] = new Hashtable();
                }
                return (Hashtable)ViewState["groups"];
            }
            set
            {
                ViewState["groups"] = value;
            }
        }
        private void GridHead(GridGroupHeaderItem item)
        {
            string varHeaderText = "";

            if (GroupHeadersText.ContainsKey(item.GroupIndex))
            {
                varHeaderText = GroupHeadersText[item.GroupIndex].ToString();
            }
            else
            {
                varHeaderText = item.DataCell.Text;
            }
            //string varClosingStock = "", varReorderPoint = "";
            DataRow[] rows = null;
            DataRow[] rowsGroupID = null;
            if (varHeaderText != "&nbsp;")
            {
                if (Session["OU_wise_closing_stock"] != null)
                {
                    string varItemGroup = varHeaderText.Substring(varHeaderText.IndexOf(">") + 1, varHeaderText.Substring(varHeaderText.IndexOf(">") + 1).Length - "</strong>".Length);
                    rows = (Session["OU_wise_closing_stock"] as DataSet).Tables[0].Select("ClosingStock < ReorderPoint and ItemGroup ='" + varItemGroup + "'");
                    rowsGroupID = (Session["OU_wise_closing_stock"] as DataSet).Tables[0].Select("ItemGroup ='" + varItemGroup + "'");
                }
            }
            if (rows != null && rows.Length > 0)
            {
                LinkButton lnkbtnPostOrder = new LinkButton();
                lnkbtnPostOrder.ID = "PostOrder";
                lnkbtnPostOrder.ToolTip = "Click To Post Order";
                lnkbtnPostOrder.ForeColor = System.Drawing.Color.Red;
                lnkbtnPostOrder.Font.Bold = true;
                lnkbtnPostOrder.Click += new EventHandler(lnkbtnPostOrder_Click);
                item.DataCell.ForeColor = System.Drawing.Color.Red;
                item.DataCell.Font.Bold = true;

                if (item.DataCell.Text != "&nbsp;")
                {
                    if (GroupHeadersText.ContainsKey(item.GroupIndex))
                    {
                        GroupHeadersText[item.GroupIndex] = item.DataCell.Text;
                    }
                    else
                    {
                        GroupHeadersText.Add(item.GroupIndex, item.DataCell.Text);
                    }
                }
                lnkbtnPostOrder.Text = item.DataCell.Text;
                if (GroupHeadersText.ContainsKey(item.GroupIndex))
                {
                    lnkbtnPostOrder.Text = GroupHeadersText[item.GroupIndex].ToString();
                }
            }
            //else
            //{
            //    Label lblPostOrder = new Label();
            //    lblPostOrder.ID = "lPostOrder";
            //    lblPostOrder.ForeColor = System.Drawing.Color.Red;
            //    item.DataCell.ForeColor = System.Drawing.Color.Red;
            //    item.DataCell.Font.Bold = true;
            //    lblPostOrder.CssClass = "TT";
            //    lblPostOrder.Font.Bold = true;
            //    //ImageButton lnkbtn = new ImageButton();
            //    if (rowsGroupID != null && rowsGroupID.Length > 0)
            //    {
            //        //lnkbtn.ID = Convert.ToString(rowsGroupID[0]["ItemGroupID"]);
            //        // lnkbtn.ImageUrl = "../Image/download 1.jpg";
            //        //   lnkbtn.Text = "Download Consumption Report";
            //        //lnkbtn.Click += lnkbtn_Click;
            //    }

            //    if (item.DataCell.Text != "&nbsp;")
            //    {
            //        if (GroupHeadersText.ContainsKey(item.GroupIndex))
            //        {
            //            GroupHeadersText[item.GroupIndex] = item.DataCell.Text;
            //        }
            //        else
            //        {
            //            GroupHeadersText.Add(item.GroupIndex, item.DataCell.Text);
            //        }
            //    }
            //    lblPostOrder.Text = item.DataCell.Text;
            //    if (GroupHeadersText.ContainsKey(item.GroupIndex))
            //    {
            //        lblPostOrder.Text = GroupHeadersText[item.GroupIndex].ToString();
            //    }

            //    //item.DataCell.Controls.Add(lblPostOrder);
            //    //item.DataCell.Controls.Add(lnkbtn);
            //}
        }
        void lnkbtnPostOrder_Click(object sender, EventArgs e)
        {
            string varHeaderText = "";
            varHeaderText = (sender as LinkButton).Text;
            DataRow[] rows = null;
            string varItemGroup = varHeaderText.Substring(varHeaderText.IndexOf(">") + 1, varHeaderText.Substring(varHeaderText.IndexOf(">") + 1).Length - "</strong>".Length);
            rows = (Session["OU_wise_closing_stock"] as DataSet).Tables[0].Select("ItemGroup ='" + varItemGroup + "'");


        }
        protected void grdItemConsumption_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridGroupHeaderItem)
            {
                GridHead(e.Item as GridGroupHeaderItem);
            }
            if (e.Item is GridDataItem)
            {
                GridDataItem item = e.Item as GridDataItem;

                if (Convert.ToDecimal(item["ReorderPoint"].Text == "&nbsp;" ? "0" : item["ReorderPoint"].Text) > 0)
                {
                    if (Convert.ToDecimal(item["ClosingStock"].Text == "&nbsp;" ? "0" : item["ClosingStock"].Text) <
                               Convert.ToDecimal(item["ReorderPoint"].Text == "&nbsp;" ? "0" : item["ReorderPoint"].Text))
                    {
                        item["ReorderPoint"].Style["background-color"] = "red";
                    }
                    else if (Convert.ToDecimal(item["ReorderPoint"].Text == "&nbsp;" ? "0" : item["ReorderPoint"].Text) <
                         Convert.ToDecimal(item["Safety Stock"].Text == "&nbsp;" ? "0" : item["Safety Stock"].Text) &&
                              Convert.ToDecimal(item["ReorderPoint"].Text == "&nbsp;" ? "0" : item["ReorderPoint"].Text) >
                        Convert.ToDecimal(item["ClosingStock"].Text == "&nbsp;" ? "0" : item["ClosingStock"].Text))
                    {
                        item["ReorderPoint"].Style["background-color"] = "yellow";
                    }
                    else
                    {
                        item["ReorderPoint"].Style["background-color"] = "green";
                    }

                }
                    //item["ShipName"].BackColor = System.Drawing.Color.Lime;*
            }
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            if ((Session["OU_wise_closing_stock"] as DataSet).Tables[0].Columns.Contains("ItemID"))
            {
                (Session["OU_wise_closing_stock"] as DataSet).Tables[0].Columns.Remove("ItemID");
            }
            ExportToExcel(Session["OU_wise_closing_stock"] as DataSet);
        }
        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();
            dt = MyDataset.Tables[0].Copy();
            string FileName = "OU Wise Closing Stock";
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
    }
}
