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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_RedoCasesDashboardDetails : System.Web.UI.Page
    {
        #region Varibles_Declaration
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    //*** Screen wise changes for softwaresubcomponent


                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["Customer"] = Convert.ToString(Request["Customer"]);
                    ViewState["Office"] = Convert.ToString(Request["Office"]);
                    ViewState["Doctor"] = Convert.ToString(Request["Doctor"]);
                    ViewState["OU"] = Convert.ToInt32(Request["OUID"]);
                    ViewState["ReporType"] = Convert.ToInt32(Request["ReportType"]);
                    ViewState["Duration"] = Convert.ToInt32(Request["Duration"]);
                    ViewState["GroupBy"] = Convert.ToString(Request["Group"]);
                    ViewState["Filter"] = Convert.ToByte(Request["Filter"]);
                    string varMonths = "";
                    if (Convert.ToString(ViewState["Duration"]) == "365")
                    {
                        varMonths = "1 YEAR";
                    }
                    else if (Convert.ToString(ViewState["Duration"]) == "275")
                    {
                        varMonths = "9 MONTHS";
                    }
                    else if (Convert.ToString(ViewState["Duration"]) == "180")
                    {
                        varMonths = "6 MONTHS";
                    }
                    else if (Convert.ToString(ViewState["Duration"]) == "90")
                    {
                        varMonths = "3 MONTHS";
                    }
                    else
                    {
                        varMonths = "30 DAYS";
                    }
                    if (Convert.ToString(ViewState["ReporType"]) == "3038")
                    {
                        lblScreenInformation.Text = "REDO CASES OF THE CUSTOMER " + Convert.ToString(ViewState["Customer"]).ToUpper() + " IN LAST " + varMonths;
                    }
                    else
                    {
                        lblScreenInformation.Text = "CORRECTION CASES OF THE CUSTOMER " + Convert.ToString(ViewState["Customer"]).ToUpper() + " IN LAST " + varMonths;
                    }

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    DataSet MyDataset = new DataSet();
                    MyDataset = objWS_ProductionPlanning.PP_RedoCases_Dashboard_CaseDetails((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                        objLogin_Information.NatureOfBusinessID, Convert.ToString(ViewState["Office"]), Convert.ToString(ViewState["Doctor"]), Convert.ToInt32(ViewState["Duration"]), 1,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    Convert.ToInt32(ViewState["OU"]), true, Convert.ToByte(ViewState["Filter"]), Convert.ToString(ViewState["GroupBy"]),
                    Convert.ToInt32(ViewState["ReporType"]), Convert.ToString(ViewState["Customer"]));
                    grdInvoiceDetail.DataSource = MyDataset;
                    grdInvoiceDetail.DataBind();
                    ViewState["grd4"] = MyDataset;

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




        protected void grdInvoiceDetail_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd4"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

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

                    //break;
            }
        }

        protected void grdInvoiceDetail_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdInvoiceDetail.Items.Count; i++)
            {
                grdInvoiceDetail.Items[i].Edit = true;
            }
            grdInvoiceDetail.Rebind();
        }
        protected void grdInvoiceDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            //if (e.RebindReason == GridRebindReason.ExplicitRebind)
            //{
            //    grdInvoiceDetail.DataSource = (Session["PP_DueDateDashboard"] as DataSet).Tables[0];
            //}
        }

        protected void grdInvoiceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdInvoiceDetail.Rebind();
        }


        protected void grdInvoiceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //if (e.Item is GridFooterItem)
            //{
            //    if (ViewState["grd4"] != null)
            //    {
            //        if ((ViewState["grd4"] as DataSet).Tables[0].Rows.Count > 0)
            //        {
            //            GridFooterItem item = (GridFooterItem)e.Item;
            //            item["Cases Redo %"].Text = "% : 0";
            //            item["Units Redo %"].Text = "% : 0";
            //            string varNewCase = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([New Cases])", "").ToString();
            //            string varRedoCase = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([Redo Cases])", "").ToString();
            //            string varNewUnits = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([New Units])", "").ToString();
            //            string varRedoUnits = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([Redo Units])", "").ToString();

            //            if (Convert.ToInt32(varNewCase) > 0 && Convert.ToInt32(varRedoCase) > 0)
            //            {
            //                item["Cases Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoCase) / Convert.ToDecimal(varNewCase)) * 100), 2).ToString();
            //            }
            //            if (Convert.ToInt32(varNewUnits) > 0 && Convert.ToInt32(varRedoUnits) > 0)
            //            {
            //                item["Units Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoUnits) / Convert.ToDecimal(varNewUnits)) * 100), 2).ToString();
            //            }
            //        }

            //    }
            //}
        }



    }
}
