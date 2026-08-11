using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DentaSoft.Finance
{
    public partial class Test : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


            //var countofgridtables = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
            //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            //{
            //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == false)
            //    {
            //        int varCustomerDebitCreditNoteWOInvDetailID;
            //        decimal varAmount;
            //        varCustomerDebitCreditNoteWOInvDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID]);
            //        varAmount = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1)]), 2);

            //        string varValidate = ViewState["Const_Common_fi_acc_TJVProvision"].ToString();
            //        string[] stringArray = varValidate.Split(',');

            //        int pos = Array.IndexOf(stringArray, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"].ToString());
            //        if (pos > -1)
            //        {
            //            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null) || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == false)
            //            //if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == false)
            //            {
            //                if ((chkIsReversalEntry.Checked == false))
            //                {
            //                    if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null)
            //                    {
            //                        ajxmngr.Alert("Please Provide Cost Center");
            //                        BL_Common.Grid_Common_Function. Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                    }
            //                    if (((System.Data.DataSet)(Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)])).Tables.Count == 0)
            //                    {
            //                        ajxmngr.Alert("Please Provide Cost Center");
            //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                    }

            //                    //  SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
            //                    var Sessiontablescount = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count;
            //                    for (int j = 0; j < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count; j++)
            //                    {
            //                        if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[j].Rows.Count == 0)
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                    }

            //                    if (countofgridtables != Sessiontablescount)
            //                    {
            //                        ajxmngr.Alert("Please Provide Cost Center");
            //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                    }

            //                }


            //                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            //                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false);
            //                if ((chkIsReversalEntry.Checked == false))
            //                {
            //                    //for (int k = 0; i < SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count; k++)
            //                    //{
            //                    //   decimal varAmountcostcenter = Math.Round(Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows[i]["Amount"]), 2);
            //                    //    if(varAmount != varAmountcostcenter)
            //                    //    {

            //                    //        ajxmngr.Alert("Total Of Cost Center Amount And Invoice Amount Should be Equal");
            //                    //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


            //                    //    }
            //                    //}
            //                }

            //                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            //                {
            //                    if ((chkIsReversalEntry.Checked == false))
            //                    {


            //                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null)
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }

            //                        if ((SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0) && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null))
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }

            //                        var Sessiontablescount = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count;
            //                        for (int j = 0; j < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count; j++)
            //                        {
            //                            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[j].Rows.Count == 0)
            //                            {
            //                                ajxmngr.Alert("Please Provide Cost Center");
            //                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                            }

            //                            if (countofgridtables != Sessiontablescount)
            //                            {
            //                                ajxmngr.Alert("Please Provide Cost Center");
            //                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                            }
            //                            //if ((chkIsReversalEntry.Checked == false))
            //                            //{
            //                            //    for (int k = 0; i < SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count; k++)
            //                            //    {
            //                            //        decimal varAmountcostcenter = Math.Round(Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows[i]["Amount"]), 2);
            //                            //        if (varAmount != varAmountcostcenter)
            //                            //        {

            //                            //            ajxmngr.Alert("Total Of Cost Center Amount And Invoice Amount Should be Equal");
            //                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


            //                            //        }
            //                            //    }
            //                            //}

            //                        }
            //                    }


            //                    if ((chkIsReversalEntry.Checked == false) && SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
            //                    {
            //                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //                        {
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                    }

            //                }
            //            }
            //            else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == true)
            //            {
            //                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            //                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false);
            //                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            //                {
            //                    //if (((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0))
            //                    //{
            //                    //    ajxmngr.Alert("Please Provide Cost Center");
            //                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                    //}
            //                    if ((chkIsReversalEntry.Checked == false))
            //                    {
            //                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null)
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables.Count == 0 && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null))
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                        var Sessiontablescount = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count;
            //                        for (int j = 0; j < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count; j++)
            //                        {
            //                            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[j].Rows.Count == 0)
            //                            {
            //                                ajxmngr.Alert("Please Provide Cost Center");
            //                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                            }

            //                            if (countofgridtables != Sessiontablescount)
            //                            {
            //                                ajxmngr.Alert("Please Provide Cost Center");
            //                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                            }
            //                            //if ((chkIsReversalEntry.Checked == false))
            //                            //{
            //                            //    for (int k = 0; i < SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count; k++)
            //                            //    {
            //                            //        decimal varAmountcostcenter = Math.Round(Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows[i]["Amount"]), 2);
            //                            //        if (varAmount != varAmountcostcenter)
            //                            //        {

            //                            //            ajxmngr.Alert("Total Of Cost Center Amount And Invoice Amount Should be Equal");
            //                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


            //                            //        }
            //                            //    }
            //                            //}

            //                        }
            //                    }


            //                    if ((chkIsReversalEntry.Checked == false) && SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
            //                    {
            //                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //                        {
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //        else
            //        {
            //            bool varIsExist = false;
            //            varIsExist = objWS_Account.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory_new(Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            //            if (varIsExist == false)
            //            {
            //                ajxmngr.Alert("Cost Center Mandatory not checked in general ledger master.");
            //                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //            }
            //            if ((chkIsReversalEntry.Checked == false))
            //            {
            //                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null)
            //                {
            //                    ajxmngr.Alert("Please Provide Cost Center");
            //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                }
            //                if (((System.Data.DataSet)(Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)])).Tables.Count == 0)
            //                {
            //                    ajxmngr.Alert("Please Provide Cost Center");
            //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                }
            //                var Sessiontablescount = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count;
            //                for (int j = 0; j < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count; j++)
            //                {
            //                    if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[j].Rows.Count == 0)
            //                    {
            //                        ajxmngr.Alert("Please Provide Cost Center");
            //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                    }
            //                    if (countofgridtables != Sessiontablescount)
            //                    {
            //                        ajxmngr.Alert("Please Provide Cost Center");
            //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                    }
            //                    //if ((chkIsReversalEntry.Checked == false))
            //                    //{
            //                    //    for (int k = 0; i < SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count; k++)
            //                    //    {
            //                    //        decimal varAmountcostcenter = Math.Round(Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows[i]["Amount"]), 2);
            //                    //        if (varAmount != varAmountcostcenter)
            //                    //        {

            //                    //            ajxmngr.Alert("Total Of Cost Center Amount And Invoice Amount Should be Equal");
            //                    //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


            //                    //        }
            //                    //    }
            //                    //}
            //                }
            //            }


            //            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null) || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == false)
            //            //if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == false)
            //            {
            //                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            //                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false);
            //                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            //                {
            //                    if ((chkIsReversalEntry.Checked == false))
            //                    {
            //                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null)
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0 && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null))
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                        var Sessiontablescount = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count;
            //                        for (int j = 0; j < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count; j++)
            //                        {
            //                            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[j].Rows.Count == 0)
            //                            {
            //                                ajxmngr.Alert("Please Provide Cost Center");
            //                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                            }
            //                            if (countofgridtables != Sessiontablescount)
            //                            {
            //                                ajxmngr.Alert("Please Provide Cost Center");
            //                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                            }
            //                            //if ((chkIsReversalEntry.Checked == false))
            //                            //{
            //                            //    for (int k = 0; i < SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count; k++)
            //                            //    {
            //                            //        decimal varAmountcostcenter = Math.Round(Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows[i]["Amount"]), 2);
            //                            //        if (varAmount != varAmountcostcenter)
            //                            //        {

            //                            //            ajxmngr.Alert("Total Of Cost Center Amount And Invoice Amount Should be Equal");
            //                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


            //                            //        }
            //                            //    }
            //                            //}

            //                        }
            //                    }


            //                    if ((chkIsReversalEntry.Checked == false) && SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
            //                    {
            //                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //                        {
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                    }
            //                }
            //            }
            //            else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == true)
            //            {
            //                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            //                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false);
            //                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            //                {

            //                    //if (((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0))
            //                    //{
            //                    //    ajxmngr.Alert("Please Provide Cost Center");
            //                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                    //}
            //                    if ((chkIsReversalEntry.Checked == false))
            //                    {
            //                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null)
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }

            //                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables.Count == 0 && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null))
            //                        {
            //                            ajxmngr.Alert("Please Provide Cost Center");
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }

            //                        var Sessiontablescount = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count;
            //                        for (int j = 0; j < (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Count; j++)
            //                        {
            //                            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[j].Rows.Count == 0)
            //                            {
            //                                ajxmngr.Alert("Please Provide Cost Center");
            //                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                            }
            //                            if (countofgridtables != Sessiontablescount)
            //                            {
            //                                ajxmngr.Alert("Please Provide Cost Center");
            //                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                            }
            //                            //if ((chkIsReversalEntry.Checked == false))
            //                            //{
            //                            //    for (int k = 0; i < SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count; k++)
            //                            //    {
            //                            //        decimal varAmountcostcenter = Math.Round(Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows[i]["Amount"]), 2);
            //                            //        if (varAmount != varAmountcostcenter)
            //                            //        {

            //                            //            ajxmngr.Alert("Total Of Cost Center Amount And Invoice Amount Should be Equal");
            //                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


            //                            //        }
            //                            //    }
            //                            //}
            //                        }
            //                    }


            //                    if ((chkIsReversalEntry.Checked == false) && SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
            //                    {
            //                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //                        {
            //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
            //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
        }
    }
}