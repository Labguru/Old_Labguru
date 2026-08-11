using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.HR
{
    public partial class pg_hr_MSalaryHeadSetup : System.Web.UI.Page
    {
        #region Varible_Declaration
        const string pconst_grdSalaryHeadSetup_Edit = "Edit";
        const string pconst_grdSalaryHeadSetup_Delete = "Delete";
        const string pconst_grdSalaryHeadSetup_SalaryHeadID = "SalaryHeadId";
        const string pconst_grdSalaryHeadSetup_SalaryHeadCode = "SalaryHeadCode#";
        const string pconst_grdSalaryHeadSetup_Remarks = "Remarks";

        const byte pconstDataSet_Table_hr_SalaryHeadSetup = 0;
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHeadSetup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_hr_SalaryHeadSetup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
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

     
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Clear_Grid(grdSalaryHeadSetup);
            Set_Grid_Value_From_DataSet_SalaryHeadSetup();

            if ((ViewState["hr_SalaryHeadSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_SalaryHeadSetup].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());               
            }
           
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varID = 0;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                  
                        varID = objWS_HR.Hr_MSalaryHeadSetup_Save_Information(Session, objLogin_Information.LoginUserID, (ViewState["hr_SalaryHeadSetup_DataSet"] as DataSet));

                        if (varID == 0)
                        {
                         
                            Set_Grid_Value_From_DataSet_SalaryHeadSetup();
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
        private void Set_Grid_Value_From_DataSet_SalaryHeadSetup()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                WS_MetaCube.WS_HR  objWS_HR = new WS_MetaCube.WS_HR();
               
                SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_SalaryHeadSetup();

                ViewState["hr_SalaryHeadSetup_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["hr_SalaryHeadSetup_DataSet_new"] = SQL_MyDataSet_Detail_Information.Copy();

                grdSalaryHeadSetup.DataSource = (DataSet)ViewState["hr_SalaryHeadSetup_DataSet"];
                grdSalaryHeadSetup.DataBind();            

            }
            catch (Exception ex)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHeadSetup);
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
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalaryHeadSetup_Row"];
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent[2].ToString() == pconst_grdSalaryHeadSetup_SalaryHeadCode.Replace("#", ""))
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_SalaryHeadID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_Remarks].Controls[0] as TextBox));
                                                    }
                                                    
                                                }
                                            }
                                        }

                                        Session["grdSalaryHeadSetup_Row"] = null;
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
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalaryHeadSetup_Row"];         

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
               
                if (varGridSearchComponent[3] == pconst_grdSalaryHeadSetup_SalaryHeadCode && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead))
                {
                    txtgrdSalaryHeadCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox), e);
                }              
            }
        }

        protected void txtgrdSalaryHeadCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), true, true, pconst_grdSalaryHeadSetup_SalaryHeadCode, out My_DataRow);

            (varGridEditableItem[pconst_grdSalaryHeadSetup_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdSalaryHeadSetup_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox));
            }           
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalaryHeadSetup_Remarks].Controls[0] as TextBox));
            }
        }

        #region Grid Events
        protected void grdSalaryHeadSetup_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {                
                grdSalaryHeadSetup.DataSource = (ViewState["hr_SalaryHeadSetup_DataSet"] as DataSet);
            }
        }

        protected void grdSalaryHeadSetup_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalaryHeadSetup, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdSalaryHeadSetup);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;                              
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalaryHeadSetup, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox), (item[pconst_grdSalaryHeadSetup_Remarks].Controls[0] as TextBox));
                                           
            }

        }

        protected void grdSalaryHeadSetup_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalaryHeadSetup_Row"] = e;
              
                ((e.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdSalaryHeadCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, ((e.Item as GridEditableItem)[pconst_grdSalaryHeadSetup_SalaryHeadCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalaryHeadSetup_SalaryHeadCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalaryHeadSetup.ID);// ""

              
            }
        }

        protected void grdSalaryHeadSetup_ItemCommand(object source, GridCommandEventArgs e)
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
                        grdSalaryHeadSetup.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_SalaryHeadSetup_DataSet"];

                }
                
            }
        }

        protected void grdSalaryHeadSetup_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSalaryHeadSetup.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSalaryHeadSetup, (ViewState["hr_SalaryHeadSetup_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_SalaryHeadSetup], pconst_grdSalaryHeadSetup_Edit, pconst_grdSalaryHeadSetup_Delete, i);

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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_SalaryHeadSetup_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerGridID == grdSalaryHeadSetup.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_SalaryHeadSetup].Rows[e.Item.ItemIndex];
                        }
                        BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    if (e.Canceled == false) ///New added @@@@@@@@
                        {                                                      
                                if (e.Item.OwnerGridID == grdSalaryHeadSetup.ID)
                                {
                                    DataSet_Row[pconst_grdSalaryHeadSetup_Edit] = true;
                                }
                                ViewState["hr_SalaryHeadSetup_DataSet"] = SQL_MyDataSet_Detail_Information;                       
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
                
                if (varColumnUniqueName == pconst_grdSalaryHeadSetup_SalaryHeadCode)
                {
                    ajxmngr.Alert("Please provide Salary Head.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdSalaryHeadSetup, varItemIndex, pconst_grdSalaryHeadSetup_SalaryHeadCode);
                }
                

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
    }
}