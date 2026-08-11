using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Telerik.Web.UI;
using System.Data;
using System.Collections;
using System.Web.UI.WebControls;
using System.Web.SessionState;

namespace BL_Common
{
    public class Search_Component
    {
        private static string varPageTitle;
        private static string varResult_Column_Index;

        public static string PageTitle
        {
            get
            {
                return varPageTitle;
            }
        }

        public static string Result_Column_Index
        {
            get
            {
                return varResult_Column_Index;
            }
        }

        public enum Enum_Result_Pattern
        {
            Result_Pattern_1,
            Result_Pattern_2,
            Result_Pattern_3,
            Result_Pattern_4,
            Result_Pattern_5,
            Result_Pattern_6,
            Result_Pattern_7,
            Result_Pattern_8,
            Result_Pattern_9,
            Result_Pattern_10,
            Result_Pattern_11,
            Result_Pattern_12,
            Result_Pattern_13,
            Result_Pattern_14,
            Result_Pattern_15,
            Result_Pattern_16,
            Result_Pattern_17,
            Result_Pattern_18,
            Result_Pattern_19,
            Result_Pattern_20,
            Result_Pattern_21,
            Result_Pattern_22,
            Result_Pattern_23,
            Result_Pattern_24,
            Result_Pattern_25,
            Result_Pattern_26,
            Result_Pattern_27,
            Result_Pattern_28,
            Result_Pattern_29,
            Result_Pattern_30,
            Result_Pattern_31,
            Result_Pattern_32,
            Result_Pattern_33,
            Result_Pattern_34,
            Result_Pattern_35,
            Result_Pattern_36,
            Result_Pattern_37,
            Result_Pattern_38,
            Result_Pattern_39,
            Result_Pattern_40,
            Result_Pattern_41,
            Result_Pattern_42,
            Result_Pattern_43,
            Result_Pattern_44,
            Result_Pattern_45,
            Result_Pattern_46,
            Result_Pattern_117
        }

        private DataSet Get_Page_Title_LanguageWise()
        {
            DataSet SQL_MyDataSet = new DataSet();
            return SQL_MyDataSet;
        }

        public static void Software_SubComponent_Wise_Set_Grid_Information(System.Web.SessionState.HttpSessionState Session, short varSoftwareSubComponent, RadGrid grdSearch)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (varSoftwareSubComponent)
            {
                //Add By gokul
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeEarningAccountDefination:
                    {
                        varPageTitle = "Select Employee Earning Account Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                // Code By Tarun

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook:
                    {
                        varPageTitle = "Select Impression No";

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Impression No";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Product";
                        (grdSearch.Columns[17] as GridBoundColumn).HeaderText = "Job Design";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.Columns[4].Visible = true;
                        grdSearch.Columns[11].Visible = true;
                        grdSearch.Columns[17].Visible = true;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType:
                    {
                        varPageTitle = "Select Ticket Type";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_StateWise:
                    {
                        varPageTitle = "Select Customer";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketSource:
                    {
                        varPageTitle = "Select Ticket Source";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MDueTime:
                    {
                        varPageTitle = "Select Due Time";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "DueTimeDays";
                        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "DueTimeHrsMin";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Today";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift:
                    {
                        varPageTitle = "Select Shift";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation:
                    {
                        varPageTitle = "Select Location";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShipmentRateSheet:
                    {
                        varPageTitle = "Select Shipment Rate";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile:
                    {
                        varPageTitle = "Select Customer Contact Profile";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance:
                    {
                        varPageTitle = "Select Impression/Product";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[7] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[9] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Impression Number";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Job Entry Date";
                        (grdSearch.Columns[6] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Product Code";
                        (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Product";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate:
                    {
                        varPageTitle = "Select Exchnage Rate";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[1] as GridBoundColumn).HeaderText = "As On Date";
                        (grdSearch.Columns[1] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient:
                    {
                        varPageTitle = "Select Patient";
                        (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Patient";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM:
                    {
                        varPageTitle = "Select Impression";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Customer";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TInternalRedo:
                    {
                        varPageTitle = "Select Impression";
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Job Entry No";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Product";
                        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Client";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Unit";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch:
                    {
                        varPageTitle = "Select Employee";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).HeaderText = "EmployeeID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Employee Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Employee";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Customer:
                    {
                        varPageTitle = "Select Customer";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Customer Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Customer";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[12] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[13] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Invoice Number";
                        (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Invoice Date";

                        (grdSearch.Columns[12] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Amount";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Amount";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise:
                    {
                        //Start...Srinivas...Increment column sequence no by 1.
                        varPageTitle = "Select Impression Number";
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[14] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[13] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Product Code";
                            (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Job Design Code";
                            (grdSearch.Columns[13] as GridBoundColumn).HeaderText = "Process Plan Code ";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Impression Number";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Product";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Job Design ";
                        (grdSearch.Columns[14] as GridBoundColumn).HeaderText = "Process Plan";
                        //End...Srinivas...Increment column sequence no by 1.
                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreditCases:
                    {
                        varPageTitle = "Select Impression Number";
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[12] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[19] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[27] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Impression Number";
                        (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Product";
                        (grdSearch.Columns[19] as GridBoundColumn).HeaderText = "Design";
                        (grdSearch.Columns[27] as GridBoundColumn).HeaderText = "Tooth No.";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                //sudhir

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase:
                    {
                        varPageTitle = "Select Miscellaneous Purchase";
                        (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[8] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase:
                    {
                        varPageTitle = "Select Phase";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_JobReceivedForProcessingDetail_FileName:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[13] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;

                        //(grdSearch.Columns[6] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[13] as GridBoundColumn).HeaderText = "File Name";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Impression No";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[11] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_JobIssueForProcessingDetail_FileName:
                    {
                        varPageTitle = "Select File Name";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "FileName";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing:
                    {
                        varPageTitle = "Select Dispatch Number";
                        (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[11] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[11] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                    {
                        varPageTitle = "Select Company";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_QuickSearch:
                    {
                        varPageTitle = "Select Company";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery:
                    {
                        varPageTitle = "Select Job Delivery";
                        (grdSearch.Columns[10] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Transaction Number";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob:
                    {
                        varPageTitle = "Select Receiving Job";
                        (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[11] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_ParentNode:
                    {
                        varPageTitle = "Select Parent Node";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                    {
                        varPageTitle = "Select Chart Of Account";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup:
                    {
                        varPageTitle = "Select Account Group";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[9] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Chart Of Account Code";
                        (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Chart Of Account";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                    {
                        varPageTitle = "Select General Ledger Account";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                    {
                        varPageTitle = "Select General Ledger Account";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch_New:
                    {
                        varPageTitle = "Select General Ledger Account";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if (grdSearch.Columns.Count > 5)
                        {
                            (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Client Code";
                            (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Name";
                        }

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch:
                    {
                        varPageTitle = "Select General Ledger Account";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch:
                    {
                        varPageTitle = "Select Account Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:
                    {
                        varPageTitle = "Select TCD";
                        (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[12] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD_QuickSearch:
                    {
                        varPageTitle = "Select TCD";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition:
                    {
                        varPageTitle = "Select Bank Cash Account Definition";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination:
                    {
                        varPageTitle = "Select TCD Account Definition";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination:
                    {
                        varPageTitle = "Select Customer Group Account Definition";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination:
                    {
                        varPageTitle = "Select Supplier Group Account Definition";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                    {
                        varPageTitle = "Select Role";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                    {
                        varPageTitle = "Select User";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser_QuickSearch:
                    {
                        varPageTitle = "Select User";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        //if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        //{
                        //    (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        //    (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        //}

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign:
                    {
                        varPageTitle = "Select Product / Job Design";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "ModuleID";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "ReferenceID";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        if (grdSearch.Columns.Count > 8)
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[8] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Tracking No";
                            (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Courier Code";
                            (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Courier";
                        }
                        //if (grdSearch.Columns.Count == 10)
                        //{
                        //    varPageTitle = "Select Job Document Number";
                        //}
                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn:
                    {
                        varPageTitle = "Select JobIn";
                        (grdSearch.Columns[10] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Transaction Number";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut:
                    {
                        varPageTitle = "Select Job Out";
                        (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Job Out Number";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[11] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                    {
                        varPageTitle = "Select Group TCD";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                    {
                        varPageTitle = "Select Sales Area";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                    {
                        varPageTitle = "Select Customer Office";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info:
                    {
                        varPageTitle = "Select Supplier Office";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch:
                    {
                        varPageTitle = "Select Office";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch_Doctor:
                    {
                        varPageTitle = "Select Doctor";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                    {
                        varPageTitle = "Select Price List";
                        (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[9] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template:
                    {
                        varPageTitle = "Select Incentive";
                        (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[9] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_BulkMapping:
                    {
                        varPageTitle = "Select Price List";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                    {
                        varPageTitle = "Select Courier Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                //    {
                //        varPageTitle = "Select Supplier";
                //        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                //        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                //        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                //        {
                //            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                //            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                //        }

                //        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                //        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                //        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                //        grdSearch.Columns[0].Visible = false;
                //        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                //    }
                //    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_QuickSearch:
                    {
                        varPageTitle = "Select Supplier";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch:
                    {
                        varPageTitle = "Select Price List";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback:
                    {
                        varPageTitle = "Select Job Preference Setup";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                    {
                        varPageTitle = "Select Impression Number";

                        (grdSearch.Columns[12] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[13] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[14] as GridBoundColumn).Visible = false;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Impression Number";
                        (grdSearch.Columns[13] as GridBoundColumn).HeaderText = "Impression Date";
                        (grdSearch.Columns[13] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShadeGuide:
                    {
                        varPageTitle = "Select Shade Guide";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade:
                    {
                        varPageTitle = "Select Shade";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_PP_TTeethstructure:
                    {
                        varPageTitle = "Select Teeth";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                    {
                        varPageTitle = "Select Organization Unit";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                    {
                        varPageTitle = "Select Organization Unit";
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_Without_UserAccess:
                    {
                        varPageTitle = "Select Organization Unit";
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute:
                    {
                        varPageTitle = "Select Attribute";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "ClassAttributeID";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                    {
                        varPageTitle = "Select Calender";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                    {
                        varPageTitle = "Select PayTerm";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                    {
                        varPageTitle = "Select Customer";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                    {
                        varPageTitle = "Select Customer";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[44] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[44] as GridBoundColumn).HeaderText = "Status";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch_ForJobEntry:
                    {
                        varPageTitle = "Select Customer";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                        //(grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        //(grdSearch.Columns[9] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[18] as GridBoundColumn).Visible = true;//Status BLOCK--UNBLOCK                       

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Customer Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Customer";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Branch Code";
                        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Branch";
                        //(grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Doctor";
                        (grdSearch.Columns[18] as GridBoundColumn).HeaderText = "Status";
                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerTerritory:
                    {
                        varPageTitle = "Select Customer Territory";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                //    {
                //        varPageTitle = "Select Price List";
                //        (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                //        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                //        (grdSearch.Columns[9] as GridBoundColumn).Visible = true;

                //        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                //        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Code";
                //        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Description";
                //        (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Description(Org. Lang.)";

                //        grdSearch.Columns[0].Visible = false;
                //        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                //        ViewState["ID"] = "PriceListID";
                //    }
                //    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup:
                    {
                        varPageTitle = "Select Customer Group";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason:
                    {
                        varPageTitle = "Select Reason";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type:
                    {
                        varPageTitle = "Select Reason";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                    {
                        varPageTitle = "Select Process";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess_Quicksearch:
                    {
                        varPageTitle = "Select Process";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Stage:
                    {
                        varPageTitle = "Select Process";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                    {
                        varPageTitle = "Select Info Type";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                    {
                        varPageTitle = "Select Department";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartmentType:
                    {
                        varPageTitle = "Select Department";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab:
                    {
                        varPageTitle = "Select Third Party Lab";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDeliveryZone://vIvEk
                    {
                        varPageTitle = "Select Delivery Zone";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone://rupesh
                    {
                        varPageTitle = "Select Sales Zone";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                   (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MTax:
                    {
                        varPageTitle = "Select Tax";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                    {
                        varPageTitle = "Select Employee";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";



                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                    {
                        varPageTitle = "Select Employee";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MQualityCode:
                    {
                        varPageTitle = "Select Quality Code";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MTeethNumberingSystem:
                    {
                        varPageTitle = "Select Teeth Numbering System";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy:
                    {
                        varPageTitle = "Select Alloy";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TAlloy:
                    {
                        varPageTitle = "Select Alloy IN / Out";
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[12] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Transactionnumber";
                        (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "TransactionDate";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerStatementNote:
                    {
                        varPageTitle = "Select Customer Statement Note";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation:
                    {
                        varPageTitle = "Select Download Information";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerCredit:
                    {
                        varPageTitle = "Select Customer Credit";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                    {
                        varPageTitle = "Select Job Design";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceListCategory:
                    {
                        varPageTitle = "Select Price List Category";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage:
                    {
                        varPageTitle = "Select Job Stage";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory:
                    {
                        varPageTitle = "Select Product Category";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup:
                    {
                        varPageTitle = "Select Product Group";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Preferences:
                    {
                        varPageTitle = "Select Query Preference";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory:
                    {
                        varPageTitle = "Select Category";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductType:
                    {
                        varPageTitle = "Select Product Type";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCityGroup:
                    {
                        varPageTitle = "Select City Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;





                case (short)BL_Common.Common.Enum_SoftwareSubComponent.pp_MEvents:
                    {
                        varPageTitle = "Select Events";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MImplantCompany:
                    {
                        varPageTitle = "Select Implant Company";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType:
                    {
                        varPageTitle = "Select Sale type";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        // (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        //(grdSearch.Columns[8] as GridBoundColumn).HeaderText = "ParentTCDIDPerc";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategorySetup:
                    {
                        varPageTitle = "Select Product Category";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                                  (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterialUsedproject:
                    {
                        varPageTitle = "Select Material Used Project";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                   (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Chat_MTag:
                    {
                        varPageTitle = "Select Tag";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Chat_MLogin:
                    {
                        varPageTitle = "Select Login";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Chat_MGroup:
                    {
                        varPageTitle = "Select Tag";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup:
                    {
                        varPageTitle = "Select Sale type Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer:
                    {
                        varPageTitle = "Select Product Code";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductBrand:
                    {
                        varPageTitle = "Select Product Brand";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_FeedBack:
                    {
                        varPageTitle = "Select Product Code";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            //(grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            //(grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                // Ankit Change Start
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect_Branch_Info:
                    {
                        varPageTitle = "Select Prospect Office";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                // Ankit Change End

                // Ankit Change Start
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect:
                    {
                        varPageTitle = "Select Prospect";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                // Ankit Change End

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan:
                    {
                        varPageTitle = "Select Process Plan";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template:
                    {
                        varPageTitle = "Select Query Template";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                      
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                   (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                      
                       

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial:
                    {
                        varPageTitle = "Select Material";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType:
                    {
                        varPageTitle = "Select Purchase Type";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerRequestType:
                    {
                        varPageTitle = "Select Feedback Type Configuration";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                    {
                        varPageTitle = "Select User Define Code";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess_Product_QuickSearch:
                    {
                        varPageTitle = "Select Impression Number/Product/Job Design";
                        (grdSearch.Columns[9] as GridBoundColumn).Visible = true;
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Product Code";
                            (grdSearch.Columns[14] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[14] as GridBoundColumn).HeaderText = "Job Design Code";
                        }

                        (grdSearch.Columns[12] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[15] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Impression No.";
                        (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Product";
                        (grdSearch.Columns[15] as GridBoundColumn).HeaderText = "Job Design";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess:
                    {
                        varPageTitle = "Select Job Process Number";
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[12] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Job Process Number";
                        (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Current Date";
                        (grdSearch.Columns[12] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                    {
                        varPageTitle = "Select Custommer Office Doctor";
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Doctor Name";

                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity:
                    {
                        varPageTitle = "Select City";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MPageGroup:
                    {
                        varPageTitle = "Select Page Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MStation:
                    {
                        varPageTitle = "Select Station";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Issue Date";
                        (grdSearch.Columns[3] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry:
                    {
                        varPageTitle = "Select Patient Entry No";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Patient Name";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_TPointsAdjustment_WithProcess:
                    {
                        varPageTitle = "Select Impression";
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[7] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Job Entry No";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Product";
                        (grdSearch.Columns[7] as GridBoundColumn).HeaderText = "Client";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Unit";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;

            }
        }

        public static void Set_Selected_Value_On_Page_Control(short varSoftwareSubComponent, ArrayList varControlArrayList, DataTable Search_Component_Result, Enum_Result_Pattern enumResultPattern, int varHiddenFieldLength)
        {
            if (varHiddenFieldLength == 3)
            {
                switch (varSoftwareSubComponent)
                {
                    //Masters
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceListCategory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_ParentNode:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MQualityCode:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MTeethNumberingSystem:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerTerritory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerCredit:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartmentType:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDeliveryZone:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone:

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MTax:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TAlloy:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerStatementNote:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShadeGuide:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShade:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Preferences:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory:
                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_Without_UserAccess:

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductBrand:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.pp_MEvents:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MImplantCompany:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPurchaseType:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductType:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MQuery_Template:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerRequestType:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Branch_Info:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch_ForJobEntry:
                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_StateWise:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketSource:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Stage:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MPageGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MStation:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser_QuickSearch:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_PP_TTeethstructure:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterialUsedproject:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Chat_MTag:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Chat_MLogin:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Chat_MGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorageSection_New:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCityGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategorySetup:
                    ///
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "0,2,3,6,7";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_6:
                                    {
                                        varResult_Column_Index = "0,2,3,5";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_7:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,8,9,10,11,12,13,14,43";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_8:
                                    {
                                        varResult_Column_Index = "2,5";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_9:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_10:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_11:
                                    {
                                        varResult_Column_Index = "0,1,2,11,12,13";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_12:
                                    {
                                        varResult_Column_Index = "0,2,3,5,6";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_13:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_14:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,32,33,34,35";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_15:
                                    {
                                        varResult_Column_Index = "0,1,2,10";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_16: // for custome ,office  and currency and contact person
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,19,39";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_17:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,36,37,38,39";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_18:
                                    {
                                        varResult_Column_Index = "0,2,3,7";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_19:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,19";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_20:
                                    {
                                        varResult_Column_Index = "0,1,2,19";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_21:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,21,22,23,";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_22:
                                    {
                                        varResult_Column_Index = "0,1,2,5,6,7,12,13,14,15";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_23:
                                    {
                                        varResult_Column_Index = "0,2";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_24:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,36,37,38,39,40,41,42";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_25:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,40";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_26:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,36,37,38,39,40,41,42";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_27:
                                    {
                                        varResult_Column_Index = "0,1,2,12";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_28:
                                    {
                                        varResult_Column_Index = "0,1,2,12,19";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_29:
                                    {
                                        varResult_Column_Index = "0,1,2,19,40,41,42";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_30:
                                    {
                                        varResult_Column_Index = "1,2";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_31:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,40,47";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_32:
                                    {
                                        varResult_Column_Index = "0,1,2,4,5";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_33:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,36,37,38,39,40,41,42,45,46";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_34:
                                    {
                                        varResult_Column_Index = "0,1,2,4,5,7";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_35:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,19,44";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_36:
                                    {
                                        varResult_Column_Index = "0,1,2,19,40,41,42,44";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_37:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,36,37,38,39,40,41,42,46";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_38:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,36,37,38,39,40,41,42,45,46,48,49,50";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_39:
                                    {
                                        varResult_Column_Index = "0,1,2,19,40,41,42,44,48,49,50";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_40:
                                    {
                                        varResult_Column_Index = "0,1,2,12,13,14,15,16,17,18,19,21,22,23,24,25,26,27,28,31,40,47,48";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_41:
                                    {
                                        varResult_Column_Index = "10,10,11";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_42:
                                    {
                                        varResult_Column_Index = "0,2,3,9";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_43:
                                    {
                                        varResult_Column_Index = "0,1,2,7";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_44:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_45:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_46:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8";
                                    }
                                    break;

                            }
                        }
                        break;


                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "1,2,3,4,5,6,7,8,9,10,11,12,13,14";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16";
                                    }
                                    break;
                            }
                        }
                        break;
                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity:
                    //    {
                    //        switch (enumResultPattern)
                    //        {
                    //            case Enum_Result_Pattern.Result_Pattern_2:
                    //                {
                    //                    varResult_Column_Index = "0,2,3";
                    //                }
                    //                break;
                    //        }
                    //    }
                    //    break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2,4,5,6,7,8,9,10";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,1,2,4,5,6,7,8,9,10,11";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShipmentRateSheet:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,4,5";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MDueTime:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3,8";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,9,10";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "9,10";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "4,9,10,12,13";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,2,3,8,10,12,16,20,22";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "4,9,10";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_6:
                                    {
                                        varResult_Column_Index = "4,9,10,12,13";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_7:
                                    {
                                        varResult_Column_Index = "0,9,10,13,28,12,17,19,21,29,26,31";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_8:
                                    {
                                        varResult_Column_Index = "4,9,10,19";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,31";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "1,6,7";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "6,7";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,6,7";
                                    }
                                    break;
                            }
                        }
                        break;


                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "1,6,7";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "6,7";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,6,7";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_BulkMapping:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,4,5,6";
                                    }
                                    break;
                                //Neha
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,4,5,6,9";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_Without_UserAccess:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,4,5,6";
                                    }
                                    break;
                                //Neha
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,4,5,6,9";
                                    }
                                    break;
                            }
                        }
                        break;



                    //Transactions
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "11,12";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,11";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "2,4,5";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,1,11,22,23,24,26,27,28,29,30,31,32,33,34,35";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "0,1,11,13";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_6:
                                    {
                                        varResult_Column_Index = "0,13";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_7:
                                    {
                                        varResult_Column_Index = "0,1,3,11";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_8:
                                    {
                                        varResult_Column_Index = "0,1,11,22,23,24";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_9:
                                    {
                                        varResult_Column_Index = "0,1,11";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess_Quicksearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,2,3,5,6,7";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,2,3,7";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "0,2,3,5,6,7,13";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_6:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,2,3,6,7";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,2,3,6";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch_New:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,1,2,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,1,2,3,5";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,10";
                                    }
                                    break;
                            }
                        }
                        break;
                    //Special case for product
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3,12,13,14,15,16,18";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "1,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_FeedBack:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                            }
                        }
                        break;



                    //Special case for customer
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3,10,11,12,13";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,2,3,20";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,2,3,26";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "0,2,3,40,41,42,43,44,46,47,48,50,51,52,24,25";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,9";
                                    }
                                    break;
                            }
                        }
                        break;


                    //Jobout
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,9";
                                    }
                                    break;
                            }
                        }
                        break;

                    //JobProcess
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "9,10";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "10,11";
                                    }
                                    break;
                            }
                        }
                        break;

                    //Job Delivery
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,9";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,9,10";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "9";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,9,10";
                                    }
                                    break;
                            }
                        }
                        break;


                    //PP_MEmployee
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "2,3,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,2,3,67";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_6:
                                    {
                                        varResult_Column_Index = "0,2,3,119";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_7:
                                    {
                                        varResult_Column_Index = "0,1,2,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_8:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_9:
                                    {
                                        varResult_Column_Index = "0,1,2,5";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,9,10";
                                    }
                                    break;
                            }
                        }
                        break;

                    //PP_Reference_QuickSearch
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        //varResult_Column_Index = "1,2,3,4,5,7,8";
                                        varResult_Column_Index = "1,2,4,5,6,7,8,9";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "1,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "1,2,9";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_6:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_7:
                                    {
                                        varResult_Column_Index = "0,1,2,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_8:
                                    {
                                        varResult_Column_Index = "0,1,2,3,5,6,7,8";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_9:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,8,9,10";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_10:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                            }
                        }
                        break;
                 

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,2,3,7";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_5:
                                    {
                                        varResult_Column_Index = "0,2,3,5,7";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_6:
                                    {
                                        varResult_Column_Index = "0,2,3,5";
                                    }
                                    break;
                            }
                        }
                        break;

                    //PP_MProductDesign
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "1,2,3,4";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "1,2,3,5";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "1,2,3";
                                    }
                                    break;
                            }
                        }
                        break;

                    //JobProcess
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess_Product_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,3,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "8";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,2,3,21,24,25,26,27,28,29,30,31,32";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3:
                                    {
                                        varResult_Column_Index = "0,2,3,20,23,24,25,26,27,28,29,30,31";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch_Doctor:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "6";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,9";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_JobReceivedForProcessingDetail_FileName:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "5,6,7,8,9,10,11,12,18,19,17";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1: // get all columns
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2: // get Job entry, product,design,customer information
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,13,14";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_3: // get productid,productcode,product
                                    {
                                        varResult_Column_Index = "3,4,5";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_4: // Pattern For ImpNo in JobIn
                                    {
                                        varResult_Column_Index = "2,3,4,5,6,7,8,9,10";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreditCases:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "6";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,10,11";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,10,11";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,10,11";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Customer:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TQualityAssurance:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "1,2,4,5,6,7,8,10,11"; // retrive impressin no, product, patient, doctor
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "6,7,8"; // retrive impressin no, product, patient, doctor
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TInternalRedo:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10";
                                    }
                                    break;

                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_HR_TPointsAdjustment_WithProcess:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10";
                                    }
                                    break;

                            }
                        }
                        break;



                }


                /////////////
                DataRow[] dr;
                dr = Search_Component_Result.Select("Select = 1");
                string[] arrColumnIndex = varResult_Column_Index.Split(new Char[] { ',' });
                if (dr.Length != 0)
                {   
                    for (int i = 0; i < varControlArrayList.Count; i++)
                    {
                        if (varControlArrayList[i] is RadTextBox)
                        {
                            (varControlArrayList[i] as RadTextBox).Text = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is RadNumericTextBox)
                        {
                            (varControlArrayList[i] as RadNumericTextBox).Text = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is TextBox)
                        {
                            (varControlArrayList[i] as TextBox).Text = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is RadComboBox)
                        {
                            (varControlArrayList[i] as RadComboBox).SelectedValue = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is RadDatePicker)
                        {
                            if (dr[0][Convert.ToInt32(arrColumnIndex[i])] == DBNull.Value)
                            {
                                (varControlArrayList[i] as RadDatePicker).SelectedDate = null;
                            }
                            else
                            {
                                (varControlArrayList[i] as RadDatePicker).SelectedDate = Convert.ToDateTime(dr[0][Convert.ToInt32(arrColumnIndex[i])]);
                            }
                        }
                        if (varControlArrayList[i] is RadDateTimePicker)
                        {
                            if (dr[0][Convert.ToInt32(arrColumnIndex[i])] == DBNull.Value)
                            {
                                (varControlArrayList[i] as RadDateTimePicker).SelectedDate = null;
                            }
                            else
                            {
                                (varControlArrayList[i] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(dr[0][Convert.ToInt32(arrColumnIndex[i])]);
                            }
                        }
                        if (varControlArrayList[i] is HiddenField)
                        {
                            (varControlArrayList[i] as HiddenField).Value = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is CheckBox)
                        {
                            (varControlArrayList[i] as CheckBox).Checked = Convert.ToBoolean(dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString());
                        }
                        if (varControlArrayList[i] is Label)
                        {
                            (varControlArrayList[i] as Label).Text = Convert.ToString(dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString());
                        }
                        if (varControlArrayList[i] is RadioButton)
                        {
                            (varControlArrayList[i] as RadioButton).Checked = Convert.ToBoolean(dr[0][Convert.ToInt32(arrColumnIndex[i])]);
                        }
                        if (varControlArrayList[i] is RadioButtonList)
                        {
                            (varControlArrayList[i] as RadioButtonList).SelectedValue = Convert.ToString(dr[0][Convert.ToInt32(arrColumnIndex[i])]);
                        }
                        //if (varControlArrayList[i] is RadUpload)
                        //{

                        //    (varControlArrayList[i] as RadUpload). = Convert.ToBoolean(dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString());
                        //}           
                    }
                }
            }
        }

        public static void Set_Selected_Value_On_Page_Control_New(System.Web.SessionState.HttpSessionState Session, byte enumSituationID, short varSoftwareSubComponent, ArrayList varControlArrayList, DataTable Search_Component_Result, Enum_Result_Pattern enumResultPattern, int varHiddenFieldLength, params object[] arrArgument)
        {
            if (varHiddenFieldLength == 4)
            {
                switch (varSoftwareSubComponent)
                {

                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision:
                    //    {
                    //        switch (enumResultPattern)
                    //        {
                               
                    //            case Enum_Result_Pattern.Result_Pattern_4:
                    //                {
                    //                    varResult_Column_Index = "0,1,2,3,4,5,6,7";
                    //                }
                    //                break;

                    //        }
                    //    }
                    //    break;
                    //=====================================================================================================
                    //=====================================================================================================
                    //Code Added By Vishal 03/08/2015
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3,4";

                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "1,2";

                                    }
                                    break;
                            }
                        }
                        break;
                    //=====================================================================================================
                    //=====================================================================================================




                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_QuickSearch:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,3";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift:
                        switch (enumResultPattern)
                        {
                            case Enum_Result_Pattern.Result_Pattern_1:
                                {
                                    varResult_Column_Index = "0,1,2";
                                }
                                break;
                            case Enum_Result_Pattern.Result_Pattern_2:
                                {
                                    varResult_Column_Index = "0,1,2,4";
                                }
                                break;
                            case Enum_Result_Pattern.Result_Pattern_3:
                                {
                                    varResult_Column_Index = "0,1,2,4,9,10,11";
                                }
                                break;
                        }
                        break;


                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two
                                || enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three
                                || enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four
                                || enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Six
                                )
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,9,10";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,6,7,8,15";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2,9";      // compnayid, code, desc and countryid
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:      // compnayid, code, desc and natureofbusinessid
                                        {
                                            varResult_Column_Index = "0,1,2,10";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "0,1,2,6,7,8,15,16";
                                        }
                                        break;

                                }
                            }

                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShipmentRateSheet:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,4,5";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                }
                            }

                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "1,2,3,10";
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seventeen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;

                                }
                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }

                            }
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }

                            }
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }
                            }
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "3,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                }
                            }
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                }
                            }

                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11";
                                        }
                                        break;
                                }
                            }
                           

                        }
                        break;

                    //Controlling 
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MControllingArea:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy:
                    //Controlling
                    //SD Module
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MShippingPoint:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MVolumeRebateGroup:

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDivision:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup:
                    //sudhir
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MContractTypeAccountDefination:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination:

                    //Account Asset
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDepreciation:
                    //Account PM
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra:
                    //Account RM
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt:

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformatinDetail:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher:
                    //Account
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                    //Gokul
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryStructure:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MWorkPattern:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MTimeTable:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Report:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TSundryReceipt:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEOSCalculationTemplate:

                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_8:
                                        {
                                            varResult_Column_Index = "0,10,11";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";// This Pattern Is Used For Customer Name Component Search
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,5";// This Pattern Is Used For TCD Component Search
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";// This Pattern Is Used For Customer Name Component Search
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6,7,8,11,12,13,14,15,16";//  Cust Branch/ Currency/ group tcd/payterm
                                        }
                                        break;
                                }
                            }

                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five) // For Report
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Six) // FOR REAL ESTATE ONE TIME CUSTOMER
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seven) // FOR REAL ESTATE ONE TIME CUSTOMER
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Twelve)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,8,9,10,11,12,13,14,15,16,17,18";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,8"; //Currency
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3: // Contractsaleorder,
                                        {
                                            varResult_Column_Index = "0,1,2,5,6,7,8"; // cust, custbranch, curr
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6,7,9,10";// Cust Branch/ Currency/ CreditLimit
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2,10";// CreditLimit
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6,7,8,17"; // cust, custbranch, curr
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_15:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4"; // cust, custbranch, curr
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "2,3,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_11:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_12:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_13:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_14:
                                        {
                                            varResult_Column_Index = "1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_8:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_9:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_10:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_16:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_17:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6";
                                        }
                                        break;
                                }

                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesOrganization_Mapping:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "5,2,3";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "2,10,5,6,7";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;

                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seven)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3: //rupesh
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:  //rupesh
                                        {
                                            varResult_Column_Index = "0,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4";
                                        }
                                        break;

                                }
                            }
                        }
                        break;

                
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;

                                }
                            }
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;

                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two || (byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three || (byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four || (byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seven)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Eight)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,6";
                                        }
                                        break;
                                }

                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Thirteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Forteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Fifteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Six)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    //sudhir
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2,3";
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MDivision:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSubCategory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorageSection_New:
                    //Account
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAirTicket:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MShift:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Percentage_Slab:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPerformanceBonus_ExtraUnit_Rate:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeaveApplication:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:
                                        {
                                            varResult_Column_Index = "1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_8:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_15:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6";
                                        }
                                        break;
                                }
                                break;
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,4,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "3,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,2,3,5,6";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "0,2,3,9,10";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_8:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17"; // Customer Branch Info (SituationID=2)
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_9:
                                        {
                                            varResult_Column_Index = "5,6,7"; // numbering system for asset class
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_10:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17"; // Customer Branch Info (SituationID=2)
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_11:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17"; // Customer Branch Info (SituationID=2)
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_12:
                                        {
                                            varResult_Column_Index = "0"; // Customer Branch Info (SituationID=2)
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_13:
                                        {
                                            varResult_Column_Index = "0,1,3";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_14:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_15:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,7";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "1,2,3";
                                        }
                                        break;

                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seven)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                }
                                break;
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Nine)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                                break;
                            }

                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                }
                                break;
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_8:
                                        {
                                            varResult_Column_Index = "0,2,3,7,9,10,12,13,15,16,18,19";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_9:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_10:
                                        {
                                            varResult_Column_Index = "0,1,2,7"; //Warehouse
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_11:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_12:
                                        {
                                            varResult_Column_Index = "0,2,3,5,7"; //Employee Assignment
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_13:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_14:
                                        {
                                            varResult_Column_Index = "5,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_15:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_16:
                                        {
                                            varResult_Column_Index = "0,1,2,4,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_17:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_18:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_19:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4";
                                        }
                                        break;
                                }
                            }


                        }
                        break;





                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingValueKey:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,4,9,10,11";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4://----this is used for supplier direct invoice---///
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5://----this is used for Purchasing key values---///
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9,10";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6,7"; //Used In Employee Attendance
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "0,1,2,5,10,11,12";   // supplier with currency & BRANCH... used on contract,supplier order inv.
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_8:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_9:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_10:   //supplierdirectinvoice (isgroupsupplier and companyid)
                                        {
                                            varResult_Column_Index = "0,1,2,5,10,11,12,13,14";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_11:   //Asset disposal
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_12:   //Asset disposal
                                        {
                                            varResult_Column_Index = "0,1,2,3,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_13:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                }
                            }
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,7,9,10,11,12,13";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0";// This Pattern Is Used For Supplier Name Component Search
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five) //Supplier Report
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                }
                            }
                        }
                        break;


                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_OU:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;

                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }

                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2,3,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "0,1,2,3,6,7";
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                }
                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,11,12";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,11,12";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,5,8,11";//--POID,POCode,PODescription,ComapnyID,OUID,POLevelID ---->>> Pattern Used in Scheduling Agreement----//
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4: //--this pattern is used in suppliercredit note----//
                                        {
                                            varResult_Column_Index = "0,1,2,4,10";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:  //this is used for supplier credit debit note
                                        {
                                            varResult_Column_Index = "0,1,2,5,8,11";
                                        }
                                        break;
                                }
                            }
                        }
                        break;




                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }
                            }

                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,7,8";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two || (byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three || (byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four || (byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seven)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Eight)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,6";
                                        }
                                        break;
                                }

                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Thirteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Forteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Fifteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Six)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5";
                                        }
                                        break;
                                }
                            }
                        }
                        break;


                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4"; // deactivate
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2"; // deactivate
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2,3";//ParentPaytermID,code,Description
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2,3,4";//deactivate
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "1,2,3,4,5,6,7,8,9"; //parentid,code, desc,Due days, due %, disc days, disc %, penulty %
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,2,3";//PaytermID,code,Description
                                        }
                                        break;


                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";//PaytermID,code,Description
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,2,3,12";//PaytermID,code,Description,Amendmend number
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,2,3,7";//PaytermID,code,Description and credit days
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four) // For Report
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                }
                            }

                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                }
                                break;
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                        }
                        break;


                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "2,5,6,7,8,24,25,26,27,28";
                                    }
                                    break;

                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9,10,11,12,13,14,15,16";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6:
                                        {
                                            varResult_Column_Index = "0,1,2,10,11,12";
                                        }
                                        break;

                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2,4,5";
                                    }
                                    break;

                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                            }
                        }
                        break;







                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumptionReturn:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TMiscellaneous_Outward:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TAssets:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five) //FOR REPORT
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractQuotation:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }
                        }
                        break;


                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt_OU:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_OrganizationUnit:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10"; //Shipping details
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; //Shipping details
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3"; // with ref ID
                                        }
                                        break;
                                }
                            }

                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,3,5,6,7,8,12,13,14,15,16,17,18";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2,3,5,6,7,8,12,13,15,16,19,20";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_6: //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_7:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,6,7,8,9,13,14,15,16,17,18,19,20,21,22";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_8:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,6,7,8,9,13,14,15,16,17,18,19,20,21,22,23";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_9: //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                        {
                                            varResult_Column_Index = "1,2,3,4,5,6,7,8,9,10,11,13,14,15,16,18,20,26,27,28,29,30,31,32";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_10: //New Changes As on 11.04.2019 By Sudhir
                                        {
                                            varResult_Column_Index = "1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_11: //add by rupesh for asset testing
                                        {
                                            // varResult_Column_Index = "1,2,3,4,6,7,8,9,13,14,16,18,20,21,24,19,39";
                                            varResult_Column_Index = "1,2,3,4,6,7,8,9,13,14,16,18,19,20,21";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,9"; // Used In SUP.Direct Inv.
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2"; // Used In SUP.Direct Inv.
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,9"; // Used In SUP.Direct Inv.
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,10"; // Used In SUP.Direct Inv.
                                        }
                                        break;



                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;


                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Six)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;


                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seven)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,10";
                                        }
                                        break;

                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Eight)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "11,12,13,14";/*Used In Item company Configuration*/
                                        }
                                        break;
                                }

                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Eleven)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8";/*Used In Item company Configuration*/
                                        }
                                        break;
                                }

                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Twelve)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_5:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,11";
                                        }
                                        break;
                                }

                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,8,9";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }

                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Fifteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";/*Used In Purchase Report*/
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Sixteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";/*Used In Sales Report*/
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seventeen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";/*Used In Stock Report*/
                                        }
                                        break;
                                }
                            }
                            else if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Nineteen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6,7";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,4,5,6,7,9";
                                        }
                                        break;
                                }
                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,2,3";
                                    }
                                    break;
                                case Enum_Result_Pattern.Result_Pattern_2:
                                    {
                                        varResult_Column_Index = "0,2,3,11,12";
                                    }
                                    break;
                            }
                        }
                        break;







                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                        {
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateExit_OU:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;

                                }
                            }
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "2";
                                        }

                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,3,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:              //For Bank Credit Invoice Detail
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,6,7,10";
                                        }
                                        break;

                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4";
                                        }
                                        break;

                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }

                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Six)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }

                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                }
                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_ItemKitReturn:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpenKitItem:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractOrder:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt:

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5,6"; // GoodsReceipt
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:
                                        {
                                            varResult_Column_Index = "0,1,2,3,6,7"; // Debit/Credit Note[6-Amount 7 - BalanceAmount]*Nikhil*
                                        }
                                        break;

                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4,5";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_4:      //Rupesh  6jan2020
                                        {
                                            varResult_Column_Index = "0,1,2,3,6,7";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Seventeen)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Three)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,3,7,8,9";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Four) // FOR DOCUMENT
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_3:
                                        {
                                            varResult_Column_Index = "0,1,2,3,7,8,9";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Five) // FOR DOCUMENT
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Six) // FOR DOCUMENT
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Eight) // FOR DOCUMENT
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6,7,8,9,10,11,12,13,14,15,16,17";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Twelve)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2,8,9,10,11,12,13,14,15,16,17,18";
                                        }
                                        break;
                                }
                            }
                        }
                        break;



                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;

                                }
                            }
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One || (byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;

                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Ten)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "2,3";
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    //Add By gokul
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeEarningAccountDefination:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                                break;
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup:
                        {
                            if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }
                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.Two)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,1,2";
                                        }
                                        break;
                                }
                            }

                            else if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                            {
                                switch (enumResultPattern)
                                {
                                    case Enum_Result_Pattern.Result_Pattern_1:
                                        {
                                            varResult_Column_Index = "0,2,3";
                                        }
                                        break;
                                    case Enum_Result_Pattern.Result_Pattern_2:
                                        {
                                            varResult_Column_Index = "0,1,2,3,4";
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    //PM_Acc_TEmployeePaymentReceipt
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployer_SeprationReason:
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_SeprationReason:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "0,1,2";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        //Chnage By gokul
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        //Chnage By gokul
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentive_Payment:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        //Chnage By gokul
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcessTargetUnits:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        //Chnage By gokul
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TOverrTimeForm:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        //Chnage By gokul
                                        varResult_Column_Index = "1,2";
                                    }
                                    break;
                            }
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeave_Application:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        //Chnage By gokul
                                        varResult_Column_Index = "1,15";
                                    }
                                    break;
                            }
                        }
                        break;

                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance:
                        {
                            switch (enumResultPattern)
                            {
                                case Enum_Result_Pattern.Result_Pattern_1:
                                    {
                                        varResult_Column_Index = "2,3";
                                    }
                                    break;
                            }
                        }
                        break;
                }


                /////////////
                DataRow[] dr;
                dr = Search_Component_Result.Select("Select = 1");
                string[] arrColumnIndex = varResult_Column_Index.Split(new Char[] { ',' });
                if (dr.Length != 0)
                {
                    for (int i = 0; i < varControlArrayList.Count; i++)
                    {
                        // "1,2,3,4,6,7,8,9,13,14,16,18,20,21,24,19,39";

                        if (varControlArrayList[i] is RadTextBox)
                        {
                            (varControlArrayList[i] as RadTextBox).Text = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is RadNumericTextBox)
                        {
                            (varControlArrayList[i] as RadNumericTextBox).Text = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is TextBox)
                        {
                            DateTime dt;
                            if (DateTime.TryParse(dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString(), out dt) == true)
                            {
                                (varControlArrayList[i] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString()).ToShortDateString());
                            }
                            else
                            {
                                (varControlArrayList[i] as TextBox).Text = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                            }
                        }
                        if (varControlArrayList[i] is RadDatePicker)
                        {
                            if (dr[0][Convert.ToInt32(arrColumnIndex[i])] == DBNull.Value || dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString() == "")
                            {
                                (varControlArrayList[i] as RadDatePicker).SelectedDate = null;
                            }
                            else
                            {
                                (varControlArrayList[i] as RadDatePicker).SelectedDate = Convert.ToDateTime(dr[0][Convert.ToInt32(arrColumnIndex[i])]);
                            }
                        }

                        if (varControlArrayList[i] is Label)
                        {
                            (varControlArrayList[i] as Label).Text = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is HiddenField)
                        {
                            (varControlArrayList[i] as HiddenField).Value = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is RadComboBox)
                        {
                            (varControlArrayList[i] as RadComboBox).SelectedValue = dr[0][Convert.ToInt32(arrColumnIndex[i])].ToString();
                        }
                        if (varControlArrayList[i] is CheckBox)
                        {
                            (varControlArrayList[i] as CheckBox).Checked = Convert.ToBoolean(dr[0][Convert.ToInt32(arrColumnIndex[i])]);
                        }
                       
                        
                    }

                }
            }
        }

        public static void Software_SubComponent_Wise_Set_Grid_Information_New(System.Web.SessionState.HttpSessionState Session, byte enumSituationID, short varSoftwareSubComponent, RadGrid grdSearch, params object[] arrArgument)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (varSoftwareSubComponent)
            {
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeEarningAccountDefination:
                    {
                        varPageTitle = "Select Employee Earning Account Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment:
                    {
                        varPageTitle = "Select Invoice No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice No";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:
                    {
                        varPageTitle = "Select Invoice No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice No";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk:
                    {
                        varPageTitle = "Select Invoice No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice No";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TSundryReceipt:
                    {
                        varPageTitle = "Select Invoice No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice No";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt:
                    {
                        varPageTitle = "Select Invoice No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice No";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk:
                    {
                        varPageTitle = "Select Invoice No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice No";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                //Add on 26/08/2015
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEOSCalculationTemplate:
                    {
                        varPageTitle = "Select EOS Calculation Template";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                //New Addd on 20/8/2015
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                    {
                        varPageTitle = "Select Salary Head";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;



                // By Vishal Singh
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                    {
                        varPageTitle = "Select Chart Of Account";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus:
                    {
                        varPageTitle = "Select Voucher Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Voucher Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Voucher Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Process Number ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Process Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Process Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Performance Bonus Number ";
                        }
                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Performance Bonus Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Performance Bonus Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentive_Payment:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Incentive Number ";
                        }
                (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Incentive Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Incentive Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcessTargetUnits:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Process Target Unit Number ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Process Target Unit Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Process Target Unit Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TOverrTimeForm:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select OT Number ";
                        }
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "OT Number";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "OT Date";
                        (grdSearch.Columns[3] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeave_Application:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Leave Form Number ";
                        }
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[16] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[16] as GridBoundColumn).HeaderText = "Entry Date";
                        (grdSearch.Columns[16] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Process Attendance Number";
                        }
                        //(grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                //New Addd on 17/8/2015
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeWorkProfile:
                    {
                        varPageTitle = "Select Work Profile";

                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                            {
                                (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                            }
                        }
                        else if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                            {
                                (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                            }
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Employee Attendence No. ";
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Employee Attendence No. ";
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt:
                    {
                        varPageTitle = "Select Dropship Receipt Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Receipt Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Receipt Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure:
                    {
                        varPageTitle = "Select Salary Structure";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Invoice Number ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility:
                    {
                        varPageTitle = "Select Job Responsibility";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Invoice Number ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[9] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Invoice Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Invoice Date";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Amount";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Customer";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Customer Debit Credit Note No. ";
                        }
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        }
                        else
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        }
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Customer Credit Note No. ";
                        }
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;


                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        }
                        else
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[6] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Customer";
                            (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Net Amount";

                        }
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                //SD Module
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                    {
                        varPageTitle = "Select Customer";

                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                            case (byte)BL_Common.Common.Enum_SituationID.Five:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                            case (byte)BL_Common.Common.Enum_SituationID.Six:
                                {
                                    (grdSearch.Columns[1] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[1] as GridBoundColumn).HeaderText = "Customer Name";
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                }
                                break;
                        }
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation:
                    {
                        varPageTitle = "Select Customer Item ";
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[12] as GridBoundColumn).Visible = true;
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Customer Item ";
                        (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Customer Item(Org. Lang.) ";


                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MShippingPoint:
                    {
                        varPageTitle = "Select Shipping Point";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MVolumeRebateGroup:
                    {
                        varPageTitle = "Select Volume Rebate";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Customer Debit Credit Note No. ";
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Note Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Note Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher:
                    {
                        varPageTitle = "Select Supplier Adjustment No: ";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:
                    {
                        //varPageTitle = "Select Voucher No. ";
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Seventeen))
                        {
                            varPageTitle = "Select Process Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Voucher No. ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder:
                    {
                        varPageTitle = "Select Contract Sale Order Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Contract Sale Order Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Contract Sale Order Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints:
                    {
                        varPageTitle = "Select Customer Complaint Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Complaint Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher:
                    {
                        varPageTitle = "Select Customer Adjustment No: ";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Customer Advance Receipt Number ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Customer Advance Receipt Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Customer Advance Receipt Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry:
                    {
                        varPageTitle = "Select Customer Inquiry";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                    {
                        varPageTitle = "Select Dropship Sale Order Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Sale Order Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Sale Order Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                //Account asset sudhir
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination:
                    {
                        varPageTitle = "Select Asset Class Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Supplier Debit Credit Note No. ";
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Note Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Note Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Supplier Debit Credit Note No. ";
                        }
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[5] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        }
                        else
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice:
                    {
                        varPageTitle = "Select Supplier Direct Invoice";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Invoice No. ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher:
                    {
                        varPageTitle = "Select Voucher No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision:
                    {
                        varPageTitle = "Select JVProvision No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits:
                    {
                        varPageTitle = "Select Employee Benefits No.";
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[12] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[12] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher:
                //    {
                //        varPageTitle = "Select Voucher No.";
                //        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                //        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                //        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                //        {
                //            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                //            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                //        }

                //        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                //        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                //        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "TransactionDate";
                //        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                //        grdSearch.Columns[1].Visible = false;
                //        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                //    }
                //    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip:
                    {
                        varPageTitle = "Select PackSlip Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                    {
                        varPageTitle = "Select Sale Order Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        if (enumSituationID == 1)
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[6] as GridBoundColumn).Visible = true; //rupesh 07jan2020
                        }
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Sale Order Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Sale Order Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if (enumSituationID == 1)
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "NetAmount";        //rupesh 7jan2020
                            (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Customer";
                        }
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch:
                    {
                        varPageTitle = "Select Sale Order Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        if (enumSituationID == 1)
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[6] as GridBoundColumn).Visible = true; //rupesh 07jan2020
                        }
                   (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Sale Order Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Sale Order Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if (enumSituationID == 1)
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "NetAmount";        //rupesh 7jan2020
                            (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Customer";
                        }
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation:
                    {
                        varPageTitle = "Select Sales Quotation Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Sales Quotation Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Sales Quotation Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Sale Return Number";
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Sale Return Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Sale Return Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget:
                    {
                        varPageTitle = "Select Sales Target";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MContractTypeAccountDefination:
                    {
                        varPageTitle = "Select Contract Type Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MExpenseTypeAccountDefination:
                    {
                        varPageTitle = "Select Purchase Type Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MRevenueTypeAccountDefination:
                    {
                        varPageTitle = "Select Revenue Type Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                //sudhir

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation:
                    {
                        varPageTitle = "Select Asset Location";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation:
                    {
                        varPageTitle = "Select Asset ";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformatinDetail:
                    {
                        varPageTitle = "Select Asset Tag ";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory:
                    {
                        varPageTitle = "Select Depreciation Category";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp:
                    {
                        varPageTitle = "Select Depreciation Rule";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[6] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Depreciation Method";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Depreciation Basis";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory:
                    {
                        varPageTitle = "Select Customer Category";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup:
                    {
                        varPageTitle = "Select Customer Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                    {
                        varPageTitle = "Select Sales Organization";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                    {
                        varPageTitle = "Select Distribution Channel";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup:
                    {
                        varPageTitle = "Select Commission Group";
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One)
                           || enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                        {
                            (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                            {
                                (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                            }

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        }
                        else
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                            {
                                (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                            }

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDivision:
                    {
                        varPageTitle = "Select Division";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType:
                    {
                        varPageTitle = "Select Sale Type";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer:
                    {
                        varPageTitle = "Select Supplier Transfer No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift:
                    {
                        varPageTitle = "Select Shift";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation:
                    {
                        varPageTitle = "Select Location";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShipmentRateSheet:
                    {
                        varPageTitle = "Select Shipment Rate";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                    {
                        varPageTitle = "Select PriceList";

                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem:
                    {
                        varPageTitle = "Select Numbering System";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU:
                    {
                        varPageTitle = "Select Stock Adjustment Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Stock Adjustment Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Stock Adjustment Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn:
                    {
                        varPageTitle = "Select Purchase Return Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Purchase Return Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Purchase Return Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                    {
                        varPageTitle = "Select Supplier";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                            case (byte)BL_Common.Common.Enum_SituationID.Four:
                            case (byte)BL_Common.Common.Enum_SituationID.Five:
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                }
                                break;

                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[1] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[1] as GridBoundColumn).HeaderText = "Supplier Name";
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                }
                                break;
                        }

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;





                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                    {
                        varPageTitle = "Select Storage Location";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase:
                    {
                        varPageTitle = "Select Phase";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                    {
                        varPageTitle = "Select Purchasing Organization";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination:
                    {
                        varPageTitle = "Select TCD Account defination Number";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;




                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                    {
                        varPageTitle = "Select User";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "USer Name (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "User Name";


                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry:
                    {
                        varPageTitle = "Select Gate Entry Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract:
                    {
                        varPageTitle = "Select Contract Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock:

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateExit_OU:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_OrganizationUnit:
                    {
                        varPageTitle = "Select Stock Transfer Order Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Stock Transfer Order Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Stock Transfer Order Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                    {
                        varPageTitle = "Select Valid UDT";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange:
                    {
                        varPageTitle = "Select Valid Range";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Valid Range";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                //================================================================================================

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm:
                    {
                        varPageTitle = "Select PayTerm";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }


                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                //================================================================================================= 



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU:
                    {
                        varPageTitle = "Select Stock Transfer Note.: ";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination:
                    {
                        varPageTitle = "Select Supplier Group Account Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                    {
                        varPageTitle = "Select Class";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSubcontractBOM:
                    {
                        varPageTitle = "Select SubcontractBOM Code";
                        (grdSearch.Columns[8] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[9] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate:
                    {
                        varPageTitle = "Select Exchnage Rate";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[1] as GridBoundColumn).HeaderText = "As On Date";
                        (grdSearch.Columns[1] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail:
                    {
                        varPageTitle = "Select Document Number";
                        if (enumSituationID == (byte)BL_Common.Common.Enum_SituationID.None)
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Document Number";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Document Date";
                            (grdSearch.Columns[3] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            grdSearch.Columns[0].Visible = false;
                        }
                        else
                        {
                            (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Document Number";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Document Date";
                            (grdSearch.Columns[3] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            grdSearch.Columns[0].Visible = false;
                        }
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                    {
                        varPageTitle = "Select Cash Detail";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                    {
                        varPageTitle = "Select Bank";

                        if ((byte)enumSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                        {
                            (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Bank Reference Id";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Bank Name";

                            if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                            {
                                (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Bank Name (Org. Lang.)";
                            }
                        }
                        else
                        {
                            (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                            (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                            (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Bank Code";
                            (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Bank Name";

                            if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                            {
                                (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Bank Name (Org. Lang.)";
                            }
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                    {
                        varPageTitle = "Select Calendar";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingGroup:
                    {
                        varPageTitle = "Select Purchase Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip:
                    {
                        varPageTitle = "Select Release Slip";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder:
                    {
                        varPageTitle = "Select Purchase Order";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Document Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Document Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption:
                    {
                        varPageTitle = "Select Consumption No";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Consumption Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Consumption Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale:
                    {
                        varPageTitle = "Select Sale No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        if (enumSituationID == 2)
                        {
                            (grdSearch.Columns[6] as GridBoundColumn).Visible = false;  //rupesh 06jan2020
                        }
                        else
                        {
                            (grdSearch.Columns[6] as GridBoundColumn).Visible = true;
                        }
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Sale Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Sale Date";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Amount";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        if (enumSituationID != 2)
                        {
                            (grdSearch.Columns[6] as GridBoundColumn).HeaderText = "Customer";
                        }


                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice:
                    {
                        varPageTitle = "Select Sale Invoice No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Sale Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Sale Date";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Amount";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit:
                    {
                        varPageTitle = "Select Kit No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "kit Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Kit Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_ItemKitReturn:
                    {
                        varPageTitle = "Select Item Kit Return No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Item kit Return Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Item Kit Return Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpenKitItem:
                    {
                        varPageTitle = "Select Open Kit Item No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Item kit Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Item Kit Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem:
                    {
                        varPageTitle = "Select Produce Item No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Produce Item Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Produce Item Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectPurchase:
                    {
                        varPageTitle = "Select Purchase No.";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Purchase Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Purchase Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt:
                    {
                        varPageTitle = "Select Goods Receipt Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Goods Receipt Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Goods Receipt Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption:
                    {
                        varPageTitle = "Select Consumption Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Consumption Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Consumption Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumptionReturn:
                    {
                        varPageTitle = "Select Consumption Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Consumption Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Consumption Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TMiscellaneous_Outward:
                    {
                        varPageTitle = "Select Miscellaneous Outward Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Miscellaneous Outward Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Miscellaneous Outward Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TAssets:
                    {
                        varPageTitle = "Select Asset Status Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Asset Status Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Asset Status Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory:
                    {
                        varPageTitle = "Select Purchase Type";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        //(grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        // (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "ParentTCDIDPerc";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup:
                    {
                        varPageTitle = "Select Purchase Type Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MDivision:
                    {
                        varPageTitle = "Select Division";

                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSubCategory:
                    {
                        varPageTitle = "Select Item Sub Category";

                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                   (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New:
                    {
                        varPageTitle = "Select Warehouse";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorageSection_New:
                    {
                        varPageTitle = "Select Storage Section";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";


                        grdSearch.Columns[0].Visible = false;
                        grdSearch.ClientSettings.ClientEvents.OnRowDblClick = "SendAndClose";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation:
                    {
                        varPageTitle = "Select RFQ";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "RFQ Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "RFQ Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit:
                    {
                        varPageTitle = "Select Transfer Request Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transfer Request Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transfer Request Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination:
                    {
                        varPageTitle = "Select Customer Group Account Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Numbering System";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory:
                    {
                        varPageTitle = "Select Supplier Category";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup:
                    {
                        varPageTitle = "Select Supplier Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                    {
                        varPageTitle = "Select Item Category";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Journal Voucher Account No. ";
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Journal Voucher Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Journal Voucher Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate:
                    {
                        varPageTitle = "Select Recurring Voucher Account Code";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Recurring Voucher Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_Company:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_OU:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Stock Issue Number";
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer:
                    {
                        varPageTitle = "Select Direct Stock Transfer Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                    {
                        varPageTitle = "Select Role";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        //(grdSearch.Columns[8] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        //(grdSearch.Columns[8] as GridBoundColumn).HeaderText = "Role Type";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                    {
                        varPageTitle = "Select Item";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode:
                    {
                        varPageTitle = "Select Item";
                        if (enumSituationID == 27) //MM_TConsumptionReturn
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[13] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[33] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[34] as GridBoundColumn).Visible = true;
                        }
                        else if (enumSituationID == 28) //MM_TMiscellaneousReturn
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[13] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[33] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[34] as GridBoundColumn).Visible = true;
                        }
                        else if (enumSituationID == 29) //MM_TAssetsReturn
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[11] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[13] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[33] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[34] as GridBoundColumn).Visible = true;
                        }
                        //else
                        //{
                        //    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        //    (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        //    (grdSearch.Columns[15] as GridBoundColumn).Visible = true;
                        //    (grdSearch.Columns[19] as GridBoundColumn).Visible = true;
                        //    (grdSearch.Columns[20] as GridBoundColumn).Visible = true;
                        //    (grdSearch.Columns[21] as GridBoundColumn).Visible = true;
                        //}

                        else if (enumSituationID == 25) // Direct Sale // Generate kit // Direct Sale Order
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[15] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[19] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[20] as GridBoundColumn).Visible = true;
                            //(grdSearch.Columns[21] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[23] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[25] as GridBoundColumn).Visible = true;
                        }
                        else if (enumSituationID == 24) //Stock Transfer
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[15] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[19] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[20] as GridBoundColumn).Visible = true;
                            //(grdSearch.Columns[21] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[23] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[24] as GridBoundColumn).Visible = true;
                        }
                        else if (enumSituationID == 22) //Asset Movement
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[15] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[19] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[20] as GridBoundColumn).Visible = true;
                            //(grdSearch.Columns[21] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[25] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[26] as GridBoundColumn).Visible = true;
                        }
                        else if (enumSituationID == 21) //Consumption // Miscellaneous Outward
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[15] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[19] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[20] as GridBoundColumn).Visible = true;
                            //(grdSearch.Columns[21] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[25] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[26] as GridBoundColumn).Visible = true;
                        }

                        //if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        //{
                        //    (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        //    (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        //}


                        if (enumSituationID == 27)//MM_TConsumptionReturn
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ItemID";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description";
                            (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Barcode No";
                            (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Available Units";
                            (grdSearch.Columns[13] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[13] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            (grdSearch.Columns[14] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[33] as GridBoundColumn).HeaderText = "Shelves";
                            (grdSearch.Columns[34] as GridBoundColumn).HeaderText = "Transaction Number";
                        }
                        else if (enumSituationID == 28)//MM_TMiscellaneousReturn
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ItemID";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description";
                            (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Barcode No";
                            (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Available Units";
                            (grdSearch.Columns[13] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[13] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            (grdSearch.Columns[14] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[33] as GridBoundColumn).HeaderText = "Shelves";
                            (grdSearch.Columns[34] as GridBoundColumn).HeaderText = "Transaction Number";
                        }
                        else if (enumSituationID == 29)//MM_TAssetsReturn
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ItemID";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description";
                            (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Barcode No";
                            (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Available Units";
                            (grdSearch.Columns[13] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[13] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            (grdSearch.Columns[14] as GridBoundColumn).HeaderText = "Transaction Number";
                            (grdSearch.Columns[33] as GridBoundColumn).HeaderText = "Shelves";
                            (grdSearch.Columns[34] as GridBoundColumn).HeaderText = "Transaction Number";
                        }
                        //else
                        //{
                        //    (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ItemID";
                        //    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Code";
                        //    (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description";
                        //    (grdSearch.Columns[15] as GridBoundColumn).HeaderText = "BarcodeNo";
                        //    (grdSearch.Columns[19] as GridBoundColumn).HeaderText = "AvailableUnits";
                        //    (grdSearch.Columns[20] as GridBoundColumn).HeaderText = "TransactionDate";
                        //    (grdSearch.Columns[20] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                        //    (grdSearch.Columns[21] as GridBoundColumn).HeaderText = "Transaction Number";
                        //}

                        else if (enumSituationID == 25)// Direct Sale // Generate kit // Direct Sale Order
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ItemID";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description";
                            (grdSearch.Columns[15] as GridBoundColumn).HeaderText = "Barcode No";
                            (grdSearch.Columns[19] as GridBoundColumn).HeaderText = "Available Units";
                            (grdSearch.Columns[20] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[20] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            (grdSearch.Columns[23] as GridBoundColumn).HeaderText = "Shelves";
                            (grdSearch.Columns[25] as GridBoundColumn).HeaderText = "Transaction Number";
                        }
                        else if (enumSituationID == 24)//Stock Transfer
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ItemID";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description";
                            (grdSearch.Columns[15] as GridBoundColumn).HeaderText = "Barcode No";
                            (grdSearch.Columns[19] as GridBoundColumn).HeaderText = "Available Units";
                            (grdSearch.Columns[20] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[20] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            (grdSearch.Columns[23] as GridBoundColumn).HeaderText = "Shelves";
                            (grdSearch.Columns[24] as GridBoundColumn).HeaderText = "Transaction Number";
                        }
                        else if (enumSituationID == 22)//Asset Movement
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ItemID";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description";
                            (grdSearch.Columns[15] as GridBoundColumn).HeaderText = "Barcode No";
                            (grdSearch.Columns[19] as GridBoundColumn).HeaderText = "Available Units";
                            (grdSearch.Columns[20] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[20] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            (grdSearch.Columns[25] as GridBoundColumn).HeaderText = "Shelves"; //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                            (grdSearch.Columns[26] as GridBoundColumn).HeaderText = "Transaction Number";
                        }
                        else if (enumSituationID == 21)//Consumption // Miscellaneous Outward
                        {
                            (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ItemID";
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Code";
                            (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description";
                            (grdSearch.Columns[15] as GridBoundColumn).HeaderText = "Barcode No";
                            (grdSearch.Columns[19] as GridBoundColumn).HeaderText = "Available Units";
                            (grdSearch.Columns[20] as GridBoundColumn).HeaderText = "Transaction Date";
                            (grdSearch.Columns[20] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";
                            (grdSearch.Columns[25] as GridBoundColumn).HeaderText = "Shelves"; //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                            (grdSearch.Columns[26] as GridBoundColumn).HeaderText = "Transaction Number";
                        }
                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingValueKey:
                    {
                        varPageTitle = "Select Purchaseing Value Key";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                    {
                        varPageTitle = "Select Item Type";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                    {
                        varPageTitle = "Select Branch";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest:
                    {
                        varPageTitle = "Select Item Request Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Item Request Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Item Request Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractQuotation:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation:
                    {
                        varPageTitle = "Select Purchase Quotation Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Purchase Quotation Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Purchase Quotation Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt_OU:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Stock Receipt Number";
                        }

                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Stock Receipt Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Stock Receipt Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation:
                    {
                        varPageTitle = "Select Supplier Item";
                        (grdSearch.Columns[9] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[11] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[3] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[9] as GridBoundColumn).HeaderText = "Item Number";
                        (grdSearch.Columns[11] as GridBoundColumn).HeaderText = "Item Name";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[10] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[10] as GridBoundColumn).HeaderText = "Item Number (Org. Lang.)";
                            (grdSearch.Columns[12] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[12] as GridBoundColumn).HeaderText = "Item Name (Org. Lang.)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;



                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                    {
                        varPageTitle = "Select GroupTCD";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition:
                    {
                        varPageTitle = "Select Bank / Cash Information";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[12] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[13] as GridBoundColumn).Visible = false;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                    {
                        varPageTitle = "Select Item Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                    {
                        varPageTitle = "Select Unit of Measure";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Decimal Allowed";
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;




                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup:
                    {
                        varPageTitle = "Select Unit of Measure Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination:
                    {
                        varPageTitle = "Select Item Group Account Definition";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD:
                    {
                        varPageTitle = "Select TCD";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MNote:
                    {
                        varPageTitle = "Select Note Code ";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement:
                    {
                        varPageTitle = "Select Scheduling Agreement";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";


                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest:
                    {
                        varPageTitle = "Select Request";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                //Controlling
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MControllingArea:
                    {
                        varPageTitle = "Select Controlling Area";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                    {
                        varPageTitle = "Select Cost Center";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy:
                    {
                        varPageTitle = "Select Transaction Number";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;


                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup:
                    {
                        varPageTitle = "Select Cost Center Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                //Controlling
                //Account
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccountGroup:
                    {
                        varPageTitle = "Select General Ledger Account Group";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                    {
                        varPageTitle = "Select Account";
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        }

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;
                //Account Asset..
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDepreciation:
                    {
                        varPageTitle = "Select Asset Depreciation";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Asset Depreciation Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Asset Depreciation Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetDisposal:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal No. ";
                        }
                        else
                        {
                            varPageTitle = "Select Asset Disposal No. ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Transaction Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;
                    }
                    break;

                //Add by Gokul
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveConfiguration:
                    {
                        varPageTitle = "Select Leave Configuration Code";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment:
                    {
                        varPageTitle = "Select Department";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAirTicket:
                    {
                        varPageTitle = "Select Air Ticket";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList:
                    {
                        varPageTitle = "Select HolidayList";
                        (grdSearch.Columns[1] as GridBoundColumn).Visible = false;
                        (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                        {
                            (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                            (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Language)";
                        }
                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                    {
                        varPageTitle = "Select Grade";

                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob:
                    {
                        varPageTitle = "Select Job";

                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale:
                    {
                        varPageTitle = "Select Payscale";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;


                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Percentage_Slab:
                    {
                        varPageTitle = "Select PB Percentage Slab";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;


                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPerformanceBonus_ExtraUnit_Rate:
                    {
                        varPageTitle = "Select Extra Unit Rate";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;


                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition:
                    {
                        varPageTitle = "Select Position";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }
                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetup:
                    {
                        varPageTitle = "Select Loan Information";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup:
                //    {
                //        varPageTitle = "Select Advance Information";
                //        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                //        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                //        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                //        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                //        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                //        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                //        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";

                //        grdSearch.Columns[0].Visible = false;

                //    }
                //    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup:
                    {
                        varPageTitle = "Select Advance Information";
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                        //(grdSearch.Columns[5] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Transaction Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Date";
                        // (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation:
                    {
                        if (enumSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten))
                        {
                            varPageTitle = "Select Reversal Number ";
                        }
                        else
                        {
                            varPageTitle = "Select Vacation Number ";
                        }
                        (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                        (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                        (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Vacation Number";
                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Vacation Date";
                        (grdSearch.Columns[4] as GridBoundColumn).DataFormatString = "{0:dd-MM-yyyy}";

                        grdSearch.Columns[0].Visible = false;

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule:
                    {
                        varPageTitle = "Select Eligibility And Recovery Rule";

                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;


                        }


                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLeaveTypeSetup:
                    {
                        varPageTitle = "Select Leave Type Setup";

                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }
                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                    {
                        varPageTitle = "Select Employee";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                            case (byte)BL_Common.Common.Enum_SituationID.Seven:
                            case (byte)BL_Common.Common.Enum_SituationID.Four:
                            case (byte)BL_Common.Common.Enum_SituationID.Eight:
                            case (byte)BL_Common.Common.Enum_SituationID.Nine:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Report:
                    {
                        varPageTitle = "Select Employee";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)))
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";

                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }

                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MWorkPattern:
                    {
                        varPageTitle = "Select Work Pattern";
                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                                }
                                break;
                        }
                        grdSearch.Columns[0].Visible = false;

                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MTimeTable:
                    {
                        varPageTitle = "Select Time Table";

                        switch (enumSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    (grdSearch.Columns[2] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;

                                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                    {
                                        (grdSearch.Columns[4] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[2] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Description";
                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_SituationID.None:
                                {
                                    (grdSearch.Columns[3] as GridBoundColumn).Visible = true;
                                    (grdSearch.Columns[4] as GridBoundColumn).Visible = true;

                                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                    {
                                        (grdSearch.Columns[5] as GridBoundColumn).Visible = true;
                                        (grdSearch.Columns[5] as GridBoundColumn).HeaderText = "Description (Org. Lang.)";
                                    }

                                    (grdSearch.Columns[1] as GridBoundColumn).UniqueName = "ID";
                                    (grdSearch.Columns[3] as GridBoundColumn).HeaderText = "Code";
                                    (grdSearch.Columns[4] as GridBoundColumn).HeaderText = "Description";
                                    grdSearch.Columns[0].Visible = false;
                                }
                                break;
                        }


                    }
                    break;


            }

        }


    }
}
