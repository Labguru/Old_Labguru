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

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItem_ReorderDashboard_T1 : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;


        #endregion
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            GetDetails();
        }

        private void GetDetails()
        {
            ViewState["ItemStockLive"] = null;
            grdItemStock.DataSource = null;
            grdItemStock.DataBind();
            ViewState["Prerender"] = true;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            ds = objWS_ProductionPlanning.RPT_PP_Item_ReOrderLevel_Details(objLogin_Information.LoginCompanyID, Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOrganizationUnit.SelectedValue : objLogin_Information.LoginOrganizationUnitID.ToString()), objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                    Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToDateTime(objLogin_Information.ServerDate),
                    Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value)
                    , Convert.ToInt32(cmbItemGroup.SelectedValue == "" ? "0" : cmbItemGroup.SelectedValue),
                    Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), 0, Convert.ToInt32(cmbFilter.SelectedValue), false,
                    Convert.ToByte(cmbReorderLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReorderLevel.SelectedValue), 1, false,
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), true,
                    txtOrderForMonth.Text == "" ? 0 : Convert.ToDecimal(txtOrderForMonth.Text),
                    Convert.ToInt32(hdfItemSubGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemSubGroupID.Value), txtOwnName.Text.Trim(),0,"");
            //ViewState["ItemStockLive"] = ds;
            //grdItemStock.DataSource = ds;
            //grdItemStock.DataBind();


            grdItemStock.DataSource = ds;
            ViewState["ItemStockLive"] = ds;
            grdItemStock.VirtualItemCount = (ViewState["ItemStockLive"] as DataSet).Tables[0].Rows.Count;
            grdItemStock.Rebind();

            if (ds.Tables[0].Rows.Count > 0 && cmbItemGroup.SelectedValue != "0")
                imgDownload.Visible = true;
            else
                imgDownload.Visible = false;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                try
                {

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemStock);
                    ViewState["Prerender"] = true;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                            (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                            0, objLogin_Information.LoginUserID, false, true);

                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Visible = false;
                        // GetDetails();
                    }

                    cmbFilter.Items.Insert(0, new RadComboBoxItem("", "0"));
                    cmbFilter.Items.Insert(1, new RadComboBoxItem("All", "1"));
                    cmbFilter.Items.Insert(2, new RadComboBoxItem("In Stock", "2"));
                    cmbFilter.Items.Insert(3, new RadComboBoxItem("Out of Stock", "3"));
                    cmbFilter.SelectedValue = "0";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbItemGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReorderLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReorderLevel, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbItemGroup.Items.Insert(0, new RadComboBoxItem("All", "0"));
                    Set_Atribute_For_Search_Component_And_Link_Window();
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupppler.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemSubGroupCode, txtItemSubGroupCode.ID, imgbtnItemSubGroup.ID, "", 0, "");
        }
        protected void cmbOrganizationUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetDetails();
        }

        protected void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilter.SelectedValue != "0")
            {
                GetDetails();
            }
            else
            {
                ViewState["Prerender"] = false;
                grdItemStock.DataSource = null;
                grdItemStock.DataBind();
            }
        }

        protected void cmbReorderLevel_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbReorderLevel.SelectedValue != "0")
            {
                GetDetails();
            }
            else
            {
                ViewState["Prerender"] = false;
                grdItemStock.DataSource = null;
                grdItemStock.DataBind();
            }
        }

        protected void cmbItemGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilter.SelectedValue != "0")
            {
                GetDetails();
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
                                                GetDetails();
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

                                            if (hdfItemTypeID.Value != "")
                                            {
                                                GetDetails();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                        }
                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemSubGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemSubGroupID);
                                            varControlArrayList.Add(txtItemSubGroupCode);
                                            varControlArrayList.Add(txtItemSubGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemSubGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemSubGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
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
                                                GetDetails();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        varControlArrayList.Add(hdfSupplierID);
                                        varControlArrayList.Add(txtSupplierCode);
                                        varControlArrayList.Add(txtSupplierDescription);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_13, varSearchComponent.Length);
                                        if (hdfSupplierID.Value != "")
                                        {
                                            GetDetails();
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbItemGroup);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                        }

                                    }
                                    break;
                            }
                        }
                    }
                    break;
            }
        }

        protected void grdItemStock_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Prerender"]) == true)
            {
                for (int i = 0; i < grdItemStock.Items.Count; i++)
                {
                    if (
                        //Convert.ToDecimal(grdItemStock.Items[i]["ClosingStock"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["ClosingStock"].Text) > 0 &&
                        Convert.ToDecimal(grdItemStock.Items[i]["ReorderPoint"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["ReorderPoint"].Text) > 0
                        //&&
                        //  Convert.ToDecimal(grdItemStock.Items[i]["SafetyStock"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["SafetyStock"].Text) > 0 &&
                        // grdItemStock.Items[i]["ClosingStock"].Text != "&nbsp;" &&
                        // grdItemStock.Items[i]["ReorderPoint"].Text != "&nbsp;" &&
                        //grdItemStock.Items[i]["SafetyStock"].Text != "&nbsp;"
                        )
                    {


                        if (Convert.ToDecimal(grdItemStock.Items[i]["ClosingStock"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["ClosingStock"].Text) <
                             Convert.ToDecimal(grdItemStock.Items[i]["ReorderPoint"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["ReorderPoint"].Text))
                        {
                            grdItemStock.Items[i]["ReorderPoint"].BackColor = System.Drawing.Color.Red;
                        }
                        else if (Convert.ToDecimal(grdItemStock.Items[i]["ReorderPoint"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["ReorderPoint"].Text) <
                             Convert.ToDecimal(grdItemStock.Items[i]["SafetyStock"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["SafetyStock"].Text) &&
                                  Convert.ToDecimal(grdItemStock.Items[i]["ReorderPoint"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["ReorderPoint"].Text) >
                            Convert.ToDecimal(grdItemStock.Items[i]["ClosingStock"].Text == "&nbsp;" ? "0" : grdItemStock.Items[i]["ClosingStock"].Text))
                        {
                            grdItemStock.Items[i]["ReorderPoint"].BackColor = System.Drawing.Color.Yellow;
                        }
                        else
                        {
                            grdItemStock.Items[i]["ReorderPoint"].BackColor = System.Drawing.Color.Green;

                        }
                    }

                }

            }
            ViewState["Prerender"] = false;

        }

        protected void grdItemStock_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridGroupHeaderItem)
            {
                GridHead(e.Item as GridGroupHeaderItem);

            }

            if (e.Item is GridItem)
            {

                grdItemStock.Columns.FindByUniqueName("OrderForMonth").HeaderText = "Order For " + (txtOrderForMonth.Text == "" ? "0" : Convert.ToString(txtOrderForMonth.Text)) + "  Month";


                if ((ViewState["ItemStockLive"] as DataSet) != null && (ViewState["ItemStockLive"] as DataSet).Tables[0].Rows.Count > 0)
                {

                    string varCols = Convert.ToString((ViewState["ItemStockLive"] as DataSet).Tables[0].Rows[0]["Cols"]);

                    if (varCols != null || varCols != "")
                    {
                        string[] varColName = varCols.Split(',');

                        for (int i = 0; i < varColName.Length; i++)
                        {
                            //13
                            if (varColName[i].Contains(Convert.ToString("13_")) &&
                                grdItemStock.Columns.FindByUniqueName("13") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("13").HeaderText = "Current Month";
                            }
                            //12
                            if (varColName[i].Contains(Convert.ToString("12_")) &&
                                grdItemStock.Columns.FindByUniqueName("12") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("12").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //11
                            if (varColName[i].Contains(Convert.ToString("11_")) &&
                               grdItemStock.Columns.FindByUniqueName("11") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("11").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //10
                            if (varColName[i].Contains(Convert.ToString("10_")) &&
                              grdItemStock.Columns.FindByUniqueName("10") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("10").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //9
                            if (varColName[i].Contains(Convert.ToString("9_")) &&
                                grdItemStock.Columns.FindByUniqueName("9") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("9").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //8
                            if (varColName[i].Contains(Convert.ToString("8_")) &&
                                grdItemStock.Columns.FindByUniqueName("8") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("8").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //7
                            if (varColName[i].Contains(Convert.ToString("7_")) &&
                                grdItemStock.Columns.FindByUniqueName("7") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("7").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //6
                            if (varColName[i].Contains(Convert.ToString("6_")) &&
                               grdItemStock.Columns.FindByUniqueName("6") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("6").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //5
                            if (varColName[i].Contains(Convert.ToString("5_")) &&
                                grdItemStock.Columns.FindByUniqueName("5") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("5").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //4
                            if (varColName[i].Contains(Convert.ToString("4_")) &&
                               grdItemStock.Columns.FindByUniqueName("4") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("4").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //3
                            if (varColName[i].Contains(Convert.ToString("3_")) &&
                                grdItemStock.Columns.FindByUniqueName("3") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("3").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //2
                            if (varColName[i].Contains(Convert.ToString("2_")) &&
                               grdItemStock.Columns.FindByUniqueName("2") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("2").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                            //1
                            if (varColName[i].Contains(Convert.ToString("1_")) &&
                                 grdItemStock.Columns.FindByUniqueName("1") != null)
                            {
                                grdItemStock.Columns.FindByUniqueName("1").HeaderText = Convert.ToString(varColName[i]).Replace(Convert.ToString((varColName[i].Split('_'))[0] + "_"), "");
                            }
                        }
                    }


                }
                else
                {
                    //13
                    if (grdItemStock.Columns.FindByUniqueName("13") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("13").HeaderText = "13";
                    }
                    //12
                    if (grdItemStock.Columns.FindByUniqueName("12") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("12").HeaderText = "12";
                    }
                    //11
                    if (grdItemStock.Columns.FindByUniqueName("11") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("11").HeaderText = "11";
                    }
                    //10
                    if (grdItemStock.Columns.FindByUniqueName("10") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("10").HeaderText = "10";
                    }
                    //9
                    if (grdItemStock.Columns.FindByUniqueName("9") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("9").HeaderText = "9";
                    }
                    //8
                    if (grdItemStock.Columns.FindByUniqueName("8") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("8").HeaderText = "8";
                    }
                    //7
                    if (grdItemStock.Columns.FindByUniqueName("7") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("7").HeaderText = "7";
                    }
                    //6
                    if (grdItemStock.Columns.FindByUniqueName("6") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("6").HeaderText = "6";
                    }
                    //5
                    if (grdItemStock.Columns.FindByUniqueName("5") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("5").HeaderText = "5";
                    }
                    //4
                    if (grdItemStock.Columns.FindByUniqueName("4") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("4").HeaderText = "4";
                    }
                    //3
                    if (grdItemStock.Columns.FindByUniqueName("3") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("3").HeaderText = "3";
                    }
                    //2
                    if (grdItemStock.Columns.FindByUniqueName("2") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("2").HeaderText = "2";
                    }
                    //1
                    if (grdItemStock.Columns.FindByUniqueName("1") != null)
                    {
                        grdItemStock.Columns.FindByUniqueName("1").HeaderText = "1";
                    }
                }
            }
        }

        protected void grdItemStock_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridGroupHeaderItem)
            {
                GridHead(e.Item as GridGroupHeaderItem);
            }
        }
        //private Hashtable groupHeadersText;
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
                if (ViewState["ItemStockLive"] != null)
                {
                    string varItemGroup = varHeaderText.Substring(varHeaderText.IndexOf(">") + 1, varHeaderText.Substring(varHeaderText.IndexOf(">") + 1).Length - "</strong>".Length);
                    rows = (ViewState["ItemStockLive"] as DataSet).Tables[0].Select("ClosingStock < ReorderPoint and ItemGroup ='" + varItemGroup + "'");
                    rowsGroupID = (ViewState["ItemStockLive"] as DataSet).Tables[0].Select("ItemGroup ='" + varItemGroup + "'");
                }
                // varClosingStock = (ViewState["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(ClosingStock)", "ItemGroup ='" + varHeaderText.Substring(varHeaderText.IndexOf(">") + 1, varHeaderText.Substring(varHeaderText.IndexOf(">") + 1).Length - "</strong>".Length) + "'").ToString();
                //varReorderPoint = (ViewState["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(ReorderPoint)", "ItemGroup ='" + varHeaderText.Substring(varHeaderText.IndexOf(">") + 1, varHeaderText.Substring(varHeaderText.IndexOf(">") + 1).Length - "</strong>".Length) + "'").ToString();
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
                //ImageButton lnkbtn = new ImageButton();
                //if (rowsGroupID != null && rowsGroupID.Length > 0)
                //{
                //    lnkbtn.ID = Convert.ToString(rowsGroupID[0]["ItemGroupID"]);
                //    lnkbtn.ImageUrl = "../Image/download 1.jpg";
                // //   lnkbtn.Text = "Download Consumption Report";
                //    lnkbtn.Click += lnkbtn_Click;
                //}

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

                item.DataCell.Controls.Add(lnkbtnPostOrder);
                // item.DataCell.Controls.Add(lnkbtn);
            }
            else
            {
                Label lblPostOrder = new Label();
                lblPostOrder.ID = "lPostOrder";
                lblPostOrder.ForeColor = System.Drawing.Color.Red;
                item.DataCell.ForeColor = System.Drawing.Color.Red;
                item.DataCell.Font.Bold = true;
                lblPostOrder.CssClass = "TT";
                lblPostOrder.Font.Bold = true;
                //ImageButton lnkbtn = new ImageButton();
                //if (rowsGroupID != null && rowsGroupID.Length > 0)
                //{
                //    lnkbtn.ID = Convert.ToString(rowsGroupID[0]["ItemGroupID"]);
                //    lnkbtn.ImageUrl = "../Image/download 1.jpg";
                //    //   lnkbtn.Text = "Download Consumption Report";
                //    lnkbtn.Click += lnkbtn_Click;
                //}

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
                lblPostOrder.Text = item.DataCell.Text;
                if (GroupHeadersText.ContainsKey(item.GroupIndex))
                {
                    lblPostOrder.Text = GroupHeadersText[item.GroupIndex].ToString();
                }

                item.DataCell.Controls.Add(lblPostOrder);
                // item.DataCell.Controls.Add(lnkbtn);
            }
        }



        void lnkbtnPostOrder_Click(object sender, EventArgs e)
        {
            string varHeaderText = "";
            varHeaderText = (sender as LinkButton).Text;
            DataRow[] rows = null;
            string varItemGroup = varHeaderText.Substring(varHeaderText.IndexOf(">") + 1, varHeaderText.Substring(varHeaderText.IndexOf(">") + 1).Length - "</strong>".Length);
            rows = (ViewState["ItemStockLive"] as DataSet).Tables[0].Select("PreferedSupplier is not null and ItemGroup ='" + varItemGroup + "'");

            if (rows != null && rows.Length == 0)
            {
                ajxmngr.Alert("Please Provide Prefered Supplier for any one of the items in selected Item Group.");
                return;
            }
            else
            {
                int varSupplierID = Convert.ToInt32(rows[0]["SupplierID"]);
                string varSupplier = Convert.ToString(rows[0]["SupplierCode"]);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_PurchaseOrder(" + varSupplierID + ",'" + varSupplier + "');", true);
            }
        }

        protected void lnkbtn_Click(object sender, ImageClickEventArgs e)
        {
            if (cmbItemGroup.SelectedItem != null)
            {
                string varDays = (ViewState["ItemStockLive"] as DataSet).Tables[0].Select("ItemGroup ='" + cmbItemGroup.SelectedItem.Text + "'")[0]["Days"].ToString();
                string varOUID = (ViewState["ItemStockLive"] as DataSet).Tables[0].Select("ItemGroup ='" + cmbItemGroup.SelectedItem.Text + "'")[0]["OrganizationUnitID"].ToString();
                string varItemGroupID = (ViewState["ItemStockLive"] as DataSet).Tables[0].Select("ItemGroup ='" + cmbItemGroup.SelectedItem.Text + "'")[0]["ItemGroupID"].ToString();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet ds = new DataSet();
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                ds = objWS_ProductionPlanning.RPT_PP_Item_Details(objLogin_Information.LoginCompanyID,
                                Convert.ToInt32(varOUID),
                                objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                            Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-Convert.ToInt32(varDays))), Convert.ToDateTime(objLogin_Information.ServerDate),
                            0, Convert.ToInt32(varItemGroupID), 0, 0,
                            Convert.ToInt32(8), 0, false, 0, 1, false, "",false, objLogin_Information.LoginUserID );
                if (ds != null)
                {
                    string FileName = "Consumption";

                    string attachment = "attachment; filename=" + FileName + ".xls";
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                    HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                    string sTab = "";
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        DataTable dt = new DataTable();
                        dt = ds.Tables[0];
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

        }


        protected void grdItemStock_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemStock.DataSource = (ViewState["ItemStockLive"] as DataSet).Tables[0];
            }
        }
        protected void grdItemStock_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdItemStock.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemStock);
        }
        //protected void grdItemStock_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdItemStock.DataSource = (ViewState["ItemStockLive"] as DataSet);
        //    }
        //}
        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdItemStock.ExportSettings.ExportOnlyData = true;
            grdItemStock.ExportSettings.IgnorePaging = true;
            grdItemStock.ExportSettings.OpenInNewWindow = true;
            grdItemStock.DataSource = (ViewState["ItemStockLive"] as DataTable);
            grdItemStock.DataBind();
            grdItemStock.MasterTableView.ExportToPdf();
        }
        //protected void lnkbtnInward_Click(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    LinkButton imgbtnview = sender as LinkButton;
        //    GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
        //    string varItemID = (item["AverageConsumption"].FindControl("hdfItemID") as HiddenField).Value;
        //    string varItem = (item["AverageConsumption"].FindControl("hdfItem") as HiddenField).Value;
        //    string varOUID = (item["AverageConsumption"].FindControl("hdfOUID") as HiddenField).Value;
        //    string varDays = (item["AverageConsumption"].FindControl("hdfDays") as HiddenField).Value;
        //    DataSet ds = new DataSet();
        //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //    ds = objWS_ProductionPlanning.RPT_PP_Item_Details(objLogin_Information.LoginCompanyID,
        //                    Convert.ToInt32(varOUID),
        //                    objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
        //                Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-Convert.ToInt32(varDays))), Convert.ToDateTime(objLogin_Information.ServerDate),
        //                Convert.ToInt32(varItemID),
        //                0, 0, 0,
        //                Convert.ToInt32(5), 0, false, 0, 1, false);
        //    if (ds != null)
        //    {
        //        grdInwardOutward.DataSource = ds;
        //        grdInwardOutward.DataBind();
        //        tltpOutward.Show();
        //    }

        //    //   ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + varItem + "'," + varItemID + ",'" + objLogin_Information.LoginFinYearStartingDate.Date.AddMonths(-12) + "','" + objLogin_Information.ServerDate + "'," + varOUID + ", 3);", true);
        //}
        protected void lnkbtnOrderPlaced_Click(object sender, EventArgs e)
        {

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            if (imgbtnview.Text == "NA")
            {
                ajxmngr.Alert("Order not placed");
                return;
            }
            else
            {
                string varPONO = (item["AverageConsumption"].FindControl("hdfPONO") as HiddenField).Value;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_PurchaseOrder_Order('" + varPONO.Trim() + "');", true);
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            dt = (ViewState["ItemStockLive"] as DataSet).Tables[0].Copy();

            string FileName = "ItemReorderLevelDashboard";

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

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }
        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }
        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }
        protected void imgbtnSupppler_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }
        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                GetDetails();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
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
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seventeen);

            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItem.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                GetDetails();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                GetDetails();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }
        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplierDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                GetDetails();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbItemGroup);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }
        protected void ImgbtnItemSubGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemSubGroupCode_TextChanged(sender, e);
        }
        protected void txtItemSubGroupCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemSubGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemSubGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemSubGroupID.Value = My_DataRow["ID"].ToString();
            txtItemSubGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemSubGroup.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemSubGroupCode);
            }


        }

        protected void lnkbtnViewDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            ViewState["LinkButton"] = null;

            int itemID = Convert.ToInt32(item["ItemID"].Text == "&nbsp;" ? "0" : item["ItemID"].Text);
            string Code = Convert.ToString(item["ItemCode"].Text == "&nbsp;" ? "0" : item["ItemCode"].Text);
            DataSet ds = new DataSet();
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                ds = objWS_ProductionPlanning.RPT_PP_Item_ReOrderLevel_Details(objLogin_Information.LoginCompanyID, Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOrganizationUnit.SelectedValue : objLogin_Information.LoginOrganizationUnitID.ToString()), objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                        Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToDateTime(objLogin_Information.ServerDate),
                        Convert.ToInt32(itemID), Convert.ToInt32(cmbItemGroup.SelectedValue == "" ? "0" : cmbItemGroup.SelectedValue),
                        Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), 1, Convert.ToInt32(cmbFilter.SelectedValue), false,
                        Convert.ToByte(cmbReorderLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReorderLevel.SelectedValue), 1, false,
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), true,
                        txtOrderForMonth.Text == "" ? 0 : Convert.ToDecimal(txtOrderForMonth.Text),
                        Convert.ToInt32(hdfItemSubGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemSubGroupID.Value), txtOwnName.Text.Trim(),
                        0,"");

                grdAccountEffect.DataSource = ds;
                ViewState["LinkButton"] = ds;
                grdAccountEffect.DataBind();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbltext.Text = ("Last 5 GR Detail for the Item : " + Code);
                    tltpAccountEffect.Visible = true;
                    tltpAccountEffect.Show();
                }
                else
                {
                    ajxmngr.Alert("Nothing to display !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                }
            }
            catch (Exception s)
            {
                ajxmngr.Alert(s.Message);
                throw;
            }

        }
    }
}