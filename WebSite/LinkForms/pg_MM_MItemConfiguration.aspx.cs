using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.LinkForms
{
    public partial class pg_MM_MItemConfiguration : System.Web.UI.Page
    {
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        const byte pconstDataSet_Table_MM_ItemConfigration = 0;

        int pvarDataSet_RowCounter;
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                ViewState["ModuleID"] = Request.QueryString["ModuleID"].ToString();
                int ItemId = Convert.ToInt32(Request.QueryString["ModuleID"]);
                btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                SearchResult = objWS_MaterialManagement.Search_MM_MItemConfiguration(ItemId,out Sql_MyDataSet, out SQL_MyDataAdapter);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStorageLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemConfiguration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbStorageLocation.SelectedValue == "" ? "0" : cmbStorageLocation.SelectedValue),
                        Convert.ToInt32(ViewState["ModuleID"]), objLogin_Information.LoginOrganizationUnitID);
                //cmbStorageLocation.Items.Remove(0);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                ViewState["DataSet_RowCounter"] = -1;
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["MM_MItemConfiguration_DataSet"] = Sql_MyDataSet;
                    ViewState["ScreenInEditMode"] = true;
                    //ViewState["MM_MItemConfiguration_DataAdapter"] = SQL_MyDataAdapter;
                    Set_Control_Value_From_DataSet();



                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_ItemConfigration].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }


               // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStorageLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemConfiguration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbStorageLocation.SelectedValue == "" ? "0" : cmbStorageLocation.SelectedValue),ItemId,objLogin_Information.LoginOrganizationUnitID);                
                //var SelectedId = objWS_MaterialManagement.GetSelectedStorageLocationId(ItemId);
                //DefaultStorageFill(SelectedId);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid == true)
            {

                int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                try
                {

                    var ItemId = ViewState["ModuleID"].ToString();
                    string varSelectedStorsgeLocation = ""; int varSelectedListCount = 0; string varSelectedStorsgeLocationNew = "";
                    string[] varStorageLocation = Convert.ToString(cmbStorageLocation.Text == "" ? "0" : cmbStorageLocation.Text.Trim()).Split('-').ToArray();
                    string tofinal = Convert.ToString(varStorageLocation[1]).Trim();

                    for (int i = 0; i < cmbStorageLocation.Items.Count; i++)
                    {
                        if ((cmbStorageLocation.Items[i].FindControl("chkDescription") as CheckBox).Checked == true)
                        {
                            if (varSelectedStorsgeLocation == "")
                            {
                                varSelectedStorsgeLocation += (cmbStorageLocation.Items[i].FindControl("lblStorageLocationID") as Label).Text;
                                varSelectedStorsgeLocationNew = varSelectedStorsgeLocation;
                                varSelectedListCount++;
                            }
                            else
                            {
                                varSelectedStorsgeLocation += varSelectedStorsgeLocation + "," + (cmbStorageLocation.Items[i].FindControl("lblStorageLocationID") as Label).Text;
                                varSelectedStorsgeLocationNew = varSelectedStorsgeLocationNew + "," + (cmbStorageLocation.Items[i].FindControl("lblStorageLocationID") as Label).Text;
                                varSelectedListCount++;
                            }
                        }
                    }

                    ViewState["StorageLocationId"] = varSelectedStorsgeLocation;
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["MM_MItemConfiguration_DataSet"];
                        pvarDataSet_RowCounter = 0;
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_MaterialManagement.MM_MItem_Configuration(Convert.ToInt32(ItemId),
                            varSelectedStorsgeLocationNew, Convert.ToInt32(objLogin_Information.LoginUserID),
                                 txtBasicUDIDI.Text, txtUDIDI.Text,
                                 Convert.ToInt32(cmbProductType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProductType.SelectedValue),
                                 txtDescriptionOfGoods.Text
                                 );

                        Sql_MyDataSet = null;

                        if (varError_Number == 0)
                        {
                            if (Update_Into_DataSet())
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            else
                            {

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                        else
                        {
                            //$$$ If Unique Key Violation 
                            //if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            //{
                            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            //}
                            //else
                            //{
                            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            //}
                        }
                    }
                    //$$$ If Screen is in insert mode then inseert record
                    else
                    {
                        //*** Screen wise changes for parameters

                        varError_Number = objWS_MaterialManagement.MM_MItem_Configuration(Convert.ToInt32(ItemId),
                               varSelectedStorsgeLocationNew, Convert.ToInt32(objLogin_Information.LoginUserID),
                                    txtBasicUDIDI.Text, txtUDIDI.Text,
                                    Convert.ToInt32(cmbProductType.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProductType.SelectedValue),
                                    txtDescriptionOfGoods.Text
                                    );


                        if (varError_Number == 0)
                        {

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " ";
                        }
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    else
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    //objWS_ProductionPlanning = null;

                }
            }










        }
        public void DefaultStorageFill(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmbStorageLocation.Items.Count; j++)
                {
                    if ((cmbStorageLocation.Items[j].FindControl("lblStorageLocationID") as Label).Text == arrays[i].ToString()) 
                    {
                        (cmbStorageLocation.Items[j].FindControl("chkDescription") as CheckBox).Checked = true;
                    }
                }
            }
        }

        protected bool Update_Into_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();


            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_MItemConfiguration_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                var table = (ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[0];
                if (table.Rows.Count > 0)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["BasicUDIDI"] = txtBasicUDIDI.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["UDIDI"] = txtUDIDI.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["DescriptionOfGoods"] = txtDescriptionOfGoods.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["ProductTypeID"] = Convert.ToInt32(cmbProductType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProductType.SelectedValue);
                    string selectedStorageLocationId = (string)ViewState["StorageLocationId"];
                    cmbStorageLocation.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStorageLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemConfiguration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbStorageLocation.SelectedValue == "" ? "0" : cmbStorageLocation.SelectedValue), 
                        Convert.ToInt32(ViewState["ModuleID"]), objLogin_Information.LoginOrganizationUnitID);
                    //cmbStorageLocation.Items.Remove(0);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    DefaultStorageFill(selectedStorageLocationId);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["LocationValues"] = selectedStorageLocationId;
                    Sql_MyDataSet.AcceptChanges();
                }

                ViewState["MM_MItemConfiguration_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }


        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                pvarDataSet_RowCounter = 0;
                var table = (ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[0];
                if (table.Rows.Count > 0)
                {

                    txtBasicUDIDI.Text = (ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["BasicUDIDI"].ToString();
                    txtUDIDI.Text = (ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["UDIDI"].ToString();
                    txtDescriptionOfGoods.Text = (ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["DescriptionOfGoods"].ToString();
                    cmbProductType.SelectedValue = Convert.ToString((ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["ProductTypeID"]);
                    cmbStorageLocation.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStorageLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemConfiguration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbStorageLocation.SelectedValue == "" ? "0" : cmbStorageLocation.SelectedValue), Convert.ToInt32(ViewState["ModuleID"]), objLogin_Information.LoginOrganizationUnitID);
                    //cmbStorageLocation.Items.Remove(0);
                    DefaultStorageFill((ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["LocationValues"].ToString());
                    // lblModifyBy.Text = (ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    // lblModificationDate.Text = (ViewState["MM_MItemConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_ItemConfigration].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_UserConfigration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

        }
    }
}