using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Windows.Forms;

namespace BL_Reports
{
    public static class Reports
    {
        public const int Const_Default_Zoom_Percentage = 100;

        //const string Const_Color_For_Report_Title_Font = "#999966";
        const string Const_Color_For_Report_Title_Font = "#000";
        const string Const_Color_For_Report_Title_Line = "#000";

        //const string Const_Color_For_Report_Header_Line = "#999966";
        //const string Const_Color_For_Report_Header_Line1 = "#999966";
        const string Const_Color_For_Report_Header_Line = "#000";
        const string Const_Color_For_Report_Header_Line1 = "#fff";

        //const string Const_Color_For_Report_Title_Line = "#999966";

        //const string Const_Color_For_Field_Header_Background = "#999966";
        //const string Const_Color_For_Field_Header_Background_Border = "#999966";
        //const string Const_Color_For_Field_Header_Font = "#fff";
        //const string Const_Color_For_Field_Header_Font_1 = "#000";
        //const string Const_Color_For_Field_Value_Font_1 = "#666666";
        const string Const_Color_For_Field_Header_Background = "#fff";
        const string Const_Color_For_Field_Header_Background_Border = "#000";
        const string Const_Color_For_Field_Header_Font = "#000";
        const string Const_Color_For_Field_Header_Font_1 = "#000";
        const string Const_Color_For_Field_Value_Font_1 = "#000";

        ////const string Const_Color_For_Group_Header_Background = "#009999";
        //const string Const_Color_For_Group_Header_Line = "#009999";
        ////const string Const_Color_For_Group_Header_Font = "#fff";
        const string Const_Color_For_Group_Header_Background = "#fff";
        const string Const_Color_For_Group_Header_Line = "#000";
        const string Const_Color_For_Group_Header_Font = "#000";

        //const string Const_Color_For_Group_Header_Background1 = "#acd5d5";
        //const string Const_Color_For_Group_Header_Line11 = "#acd5d5";
        const string Const_Color_For_Group_Header_Background1 = "#fff";
        const string Const_Color_For_Group_Header_Line1 = "#000";

        //const string Const_Color_For_Group_Header_Font1 = "#0099cc";
        const string Const_Color_For_Group_Header_Font1 = "#000";

        ////const string Const_Color_For_Group_Footer_Summary_Background = "#009999";
        ////const string Const_Color_For_Group_Footer_Summary_Font = "#fff";
        ////const string Const_Color_For_Group_Footer_Summary_Label_Font = "#009999";
        const string Const_Color_For_Group_Footer_Summary_Background = "#fff";
        const string Const_Color_For_Group_Footer_Summary_Font = "#000";
        const string Const_Color_For_Group_Footer_Summary_Label_Font = "#000";
        
        //const string Const_Color_For_Group_Footer_Line = "#999966";
        const string Const_Color_For_Group_Footer_Line = "#000";

        //const string Const_Color_For_Group_Footer_Summary_Background1 = "#acd5d5";
        //const string Const_Color_For_Group_Footer_Summary_Font1 = "#0099cc";
        //const string Const_Color_For_Group_Footer_Summary_Label_Font1 = "#0099cc";
        const string Const_Color_For_Group_Footer_Summary_Background1 = "#fff";
        const string Const_Color_For_Group_Footer_Summary_Font1 = "#000";
        const string Const_Color_For_Group_Footer_Summary_Label_Font1 = "#000";

        //const string Const_Color_For_Report_Footer_Summary_Border = "#999967";
        //const string Const_Color_For_Report_Footer_Summary_Background = "#999966";
        //const string Const_Color_For_Report_Footer_Summary_Font = "#fff";
        //const string Const_Color_For_Report_Footer_Summary_Label_Font = "#999966";
        const string Const_Color_For_Report_Footer_Summary_Border = "#fff";
        const string Const_Color_For_Report_Footer_Summary_Background = "#fff";
        const string Const_Color_For_Report_Footer_Summary_Font = "#000";
        const string Const_Color_For_Report_Footer_Summary_Label_Font = "#000";

        //const string Const_Color_For_Report_Footer_Line = "#999966";
        const string Const_Color_For_Report_Footer_Line = "#000";
        #region Common_Reports
        public enum Enum_Report_Date_Selection_Type : byte
        {
            AsOnDate = 1,
            StartEndDate = 2,
            CompareStartEndDate = 3
        }

        public static void Set_Company_Logo(System.Web.SessionState.HttpSessionState Session, ReportDocument myReportDocument)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow drow;
            DataTable dtReportDataTable = new DataTable("Image");
            dtReportDataTable.Columns.Add("LoginCompanyLogo", System.Type.GetType("System.Byte[]"));
            dtReportDataTable.Columns.Add("eSolutionLogo", System.Type.GetType("System.Byte[]"));
            drow = dtReportDataTable.NewRow();
            drow[0] = objLogin_Information.LoginCompanyLogo;
            drow[1] = objLogin_Information.LoginCompanyLogo;
            dtReportDataTable.Rows.Add(drow);
            dtReportDataTable.AcceptChanges();

            for (int i = 0; i < myReportDocument.Database.Tables.Count; i++)
            {
                if (myReportDocument.Database.Tables[i].Name.Contains("Image") == true)
                {
                    myReportDocument.Database.Tables["Image"].SetDataSource(dtReportDataTable);
                    return;
                }
            }
        }

        public static ReportDocument Set_Common_Report_Activity_For_SubReport(ReportDocument myReportDocument, BL_Common.Common.Enum_SoftwareComponent enumEnum_SoftwareComponent)
        {
            for (int varSectionCounter = 0; varSectionCounter < myReportDocument.ReportDefinition.Sections.Count; varSectionCounter++)
            {
                switch (myReportDocument.ReportDefinition.Sections[varSectionCounter].Name)
                {
                    case "secFieldHeader":
                        {
                            (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects["objFieldHeaderBox"] as CrystalDecisions.CrystalReports.Engine.BoxObject).FillColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                            (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects["objFieldHeaderBox"] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background_Border);

                            for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects).Count; varSectionObjects++)
                            {
                                if (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font);
                                    if ((myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Name.Contains("txt_"))
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font_1);
                                    }
                                }
                            }
                        }
                        break;
                    case "secFieldHeader1":
                        {
                            (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects["objFieldHeaderBox1"] as CrystalDecisions.CrystalReports.Engine.BoxObject).FillColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                            (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects["objFieldHeaderBox1"] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background_Border);

                            for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects).Count; varSectionObjects++)
                            {
                                if (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font);
                                    if ((myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Name.Contains("txt_"))
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font_1);
                                    }
                                }
                                if (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects["objFieldHeaderLine1"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                                }
                            }
                        }
                        break;
                    case "secReportFooterSummary":
                        {
                            for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects).Count; varSectionObjects++)
                            {
                                if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects["objSummaryLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Line);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Label_Font);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Font);
                                    (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Background);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.BoxObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Background);
                                    (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Border);
                                }
                            }
                        }
                        break;
                    case "secGroupHeader":
                        {
                            for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects).Count; varSectionObjects++)
                            {
                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Font);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Line);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.BoxObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).FillColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Background);
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Background);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Font);
                                }
                            }
                        }
                        break;
                    case "secGroupHeader1":
                        {
                            for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects).Count; varSectionObjects++)
                            {
                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Font1);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Font1);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Line1);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.BoxObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).FillColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Background1);
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Background1);
                                }
                            }
                        }
                        break;
                    case "secGroupFooterSummary":
                        {
                            for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects).Count; varSectionObjects++)
                            {
                                if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Label_Font);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Font);
                                    (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Background);
                                }
                            }
                        }
                        break;
                    case "secGroupFooterSummary1":
                        {
                            for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects).Count; varSectionObjects++)
                            {
                                if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Label_Font1);
                                }
                                if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Font1);
                                    (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Background1);
                                }
                            }
                        }
                        break;
                }
            }
            return myReportDocument;
        }

        public static ReportDocument Set_Common_Report_Activity(System.Web.SessionState.HttpSessionState Session, ReportDocument myReportDocument, BL_Common.Common.Enum_SoftwareComponent enumEnum_SoftwareComponent, BL_Common.Common.Enum_SoftwareSubComponent enumSoftwareSubComponent, short varReportTypeID)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Set_Company_Logo(Session, myReportDocument);

                Set_Report_Control_Right_To_Left(Session, myReportDocument, 0);
                myReportDocument = BL_Reports.Reports.Set_Report_Control_Text(Session, enumSoftwareSubComponent, varReportTypeID, myReportDocument);

                for (int varFormulaFieldCounter = 0; varFormulaFieldCounter < myReportDocument.DataDefinition.FormulaFields.Count; varFormulaFieldCounter++)
                {
                    switch (myReportDocument.DataDefinition.FormulaFields[varFormulaFieldCounter].Name)
                    {
                        case "PrintReportHeaderOnEachPage":
                            {
                                myReportDocument.DataDefinition.FormulaFields["PrintReportHeaderOnEachPage"].Text = objLogin_Information.PrintReportHeaderOnEachPage.ToString();
                            }
                            break;
                        case "PrintCompanyInformationOnEachPage":
                            {
                                myReportDocument.DataDefinition.FormulaFields["PrintCompanyInformationOnEachPage"].Text = objLogin_Information.PrintCompanyInformationOnEachPage.ToString();
                            }
                            break;
                    }
                }

                for (int varSectionCounter = 0; varSectionCounter < myReportDocument.ReportDefinition.Sections.Count; varSectionCounter++)
                {
                    switch (myReportDocument.ReportDefinition.Sections[varSectionCounter].Name)
                    {
                        case "secPageHeader":
                            {
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secPageHeader"].ReportObjects).Count; varSectionObjects++)
                                {
                                    switch (myReportDocument.ReportDefinition.Sections["secPageHeader"].ReportObjects[varSectionObjects].Name)
                                    {
                                        case "txtReportTitle":
                                            (myReportDocument.ReportDefinition.Sections["secPageHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Title_Font);
                                            break;
                                        case "txtReportTitle1":
                                            (myReportDocument.ReportDefinition.Sections["secPageHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Title_Font);
                                            break;
                                        case "txtReportTitle2":
                                            (myReportDocument.ReportDefinition.Sections["secPageHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Title_Font);
                                            break;
                                    }
                                }
                                //(myReportDocument.ReportDefinition.Sections["secPageHeader"].ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Title_Font);
                                (myReportDocument.ReportDefinition.ReportObjects["txtReportDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Set_Value_In_Arabic(objLogin_Information.ServerDate.ToString("dd-MM-yyyy"), objLogin_Information.LoginLanguageID) + " " + Set_Value_In_Arabic(objLogin_Information.ServerDate.ToShortTimeString(), objLogin_Information.LoginLanguageID);
                            }
                            break;
                        case "secPageInformation":
                            {
                                (myReportDocument.ReportDefinition.Sections["secPageInformation"].ReportObjects["txtUserName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginUser;
                            }
                            break;
                        case "secHeaderInformation":
                            {
                                (myReportDocument.ReportDefinition.Sections["secHeaderInformation"].ReportObjects["objHeaderLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Header_Line);
                                (myReportDocument.ReportDefinition.Sections["secHeaderInformation"].ReportObjects["objHeaderLine1"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Header_Line1);
                            }
                            break;
                        case "secReportFooterInformation":
                            {
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secReportFooterInformation"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secReportFooterInformation"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterInformation"].ReportObjects["objFooterLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Line);
                                    }
                                }
                            }
                            break;
                        case "secFieldHeader":
                            {
                                (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects["objFieldHeaderBox"] as CrystalDecisions.CrystalReports.Engine.BoxObject).FillColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                                (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects["objFieldHeaderBox"] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background_Border);

                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font);
                                        if ((myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Name.Contains("txt_"))
                                        {
                                            (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font_1);
                                        }
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font);

                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secFieldHeader"].ReportObjects["objFieldHeaderLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                                    }
                                }
                            }
                            break;
                        case "secFieldHeader1":
                            {
                                (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects["objFieldHeaderBox1"] as CrystalDecisions.CrystalReports.Engine.BoxObject).FillColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                                (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects["objFieldHeaderBox1"] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background_Border);

                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font);
                                        if ((myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Name.Contains("txt_"))
                                        {
                                            (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Font_1);
                                        }
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secFieldHeader1"].ReportObjects["objFieldHeaderLine1"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                                    }
                                }
                            }
                            break;
                        case "secFieldValue":
                            for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secFieldValue"].ReportObjects).Count; varSectionObjects++)
                            {
                                if (myReportDocument.ReportDefinition.Sections["secFieldValue"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                {
                                    if ((myReportDocument.ReportDefinition.Sections["secFieldValue"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Name.Contains("fld_"))
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secFieldValue"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Value_Font_1);
                                    }
                                }
                            }
                            break;
                        case "secGroupHeader":
                            {
                                (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects["objGroupdHeaderBox"] as CrystalDecisions.CrystalReports.Engine.BoxObject).FillColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Background);
                                (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects["objGroupdHeaderBox"] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Background);
                                (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects["objGroupHeaderLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Line);

                                if (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects["objFieldHeaderLine1"] is CrystalDecisions.CrystalReports.Engine.LineObject)
                                {
                                    (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects["objFieldHeaderLine1"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Field_Header_Background);
                                }
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Font);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupHeader"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Font);
                                    }
                                }
                            }
                            break;
                        case "secGroupHeader1":
                            {
                                (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects["objGroupdHeaderBox1"] as CrystalDecisions.CrystalReports.Engine.BoxObject).FillColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Background1);
                                (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects["objGroupdHeaderBox1"] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Background1);
                                (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects["objGroupHeaderLine1"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Line1);
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Font1);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupHeader1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Header_Font1);
                                    }
                                }
                            }
                            break;
                        case "secGroupFooterSummary":
                            {
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Label_Font);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Font);
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Background);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                    {
                                        //(myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects["objSummaryLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml("#999966");
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects["objGroupLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Line);
                                    }
                                }
                            }
                            break;
                        case "secGroupFooterSummary1":
                            {
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Label_Font1);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Font1);
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Background1);
                                    }
                                }
                            }
                            break;
                        case "secGroupFooterSummary2":
                            {
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Label_Font1);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Font1);
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Background1);
                                    }
                                }
                            }
                            break;
                        case "secGroupFooterSummary3":
                            {
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Label_Font1);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Font1);
                                        (myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Group_Footer_Summary_Background1);
                                    }
                                }
                            }
                            break;
                        case "secReportFooterSummary":
                            {
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Label_Font);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Font);
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Background);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.BoxObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Background);
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Border);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.LineObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary"].ReportObjects["objSummaryLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Line);
                                    }
                                }
                            }
                            break;
                        case "secReportFooterSummary1":
                            {
                                for (int varSectionObjects = 0; varSectionObjects < (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects).Count; varSectionObjects++)
                                {
                                    if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Label_Font);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.FieldObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Color = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Font);
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.FieldObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Background);
                                    }
                                    if (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects[varSectionObjects].Kind == ReportObjectKind.BoxObject)
                                    {
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BackgroundColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Background);
                                        (myReportDocument.ReportDefinition.Sections["secReportFooterSummary1"].ReportObjects[varSectionObjects] as CrystalDecisions.CrystalReports.Engine.BoxObject).Border.BorderColor = System.Drawing.ColorTranslator.FromHtml(Const_Color_For_Report_Footer_Summary_Border);
                                    }
                                }
                            }
                            break;
                        case "secReportFooter":
                            {
                            }
                            break;
                    }
                }
            }
            catch (Exception)
            {

            }

            return myReportDocument;
        }

        public static string Set_Report_Selection(string varCode, string varDescription)
        {
            return ((varCode == "" && varDescription == "") ? "" : "( " + varCode + " ) - " + varDescription);
        }

        public static string Set_Report_Date_Selection(byte varLoginLanguageID, DateTime varStartDate, DateTime varEndDate, Enum_Report_Date_Selection_Type enumReport_Date_Selection_Type)
        {
            if (enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.AsOnDate)
            {
                return Set_Value_In_Arabic(varEndDate.ToShortDateString(), varLoginLanguageID);
            }
            else if (enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.StartEndDate)
            {
                return Set_Value_In_Arabic(varStartDate.ToShortDateString(), varLoginLanguageID) + " : " + Set_Value_In_Arabic(varEndDate.ToShortDateString(), varLoginLanguageID);
            }
            else if (enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.CompareStartEndDate)
            {
                return "Comparision Duration - From : " + Set_Value_In_Arabic(varStartDate.ToShortDateString(), varLoginLanguageID) + " To : " + Set_Value_In_Arabic(varEndDate.ToShortDateString(), varLoginLanguageID);
            }
            else
            {
                return "";
            }
        }

        public static string Set_Report_Date_Selection_New(byte varLoginLanguageID, DateTime varStartDate, DateTime varEndDate, Enum_Report_Date_Selection_Type enumReport_Date_Selection_Type)
        {
            if (enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.AsOnDate)
            {
                return Set_Value_In_Arabic(varEndDate.ToShortDateString(), varLoginLanguageID);
            }
            else if (enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.StartEndDate)
            {
                return Set_Value_In_Arabic(varStartDate.ToString("dd-MM-yyyy"), varLoginLanguageID) + " : " + Set_Value_In_Arabic(varEndDate.ToString("dd-MM-yyyy"), varLoginLanguageID);
            }
            else if (enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.CompareStartEndDate)
            {
                return "Comparision Duration - From : " + Set_Value_In_Arabic(varStartDate.ToString("dd-MM-yyyy"), varLoginLanguageID) + " To : " + Set_Value_In_Arabic(varEndDate.ToString("dd-MM-yyyy"), varLoginLanguageID);
            }
            else
            {
                return "";
            }
        }

        public static void Set_GroupBy_OrderBy(ReportDocument myReportDocument, string varGroupBy, string varTableName, string varFieldNameForRealign, string varGroupByText)
        {
            DatabaseFieldDefinition crDatabaseFieldDefinition;
            SortField crSortField;

            crDatabaseFieldDefinition = myReportDocument.Database.Tables[varTableName].Fields[varGroupBy];
            if (crDatabaseFieldDefinition.ValueType == FieldValueType.DateTimeField)
            {
                myReportDocument.DataDefinition.FormulaFields["GroupByDate"].Text = "{" + varTableName + "." + varGroupBy + "}";
                myReportDocument.ReportDefinition.Sections["grpDate"].SectionFormat.EnableSuppress = false;
                (myReportDocument.ReportDefinition.ReportObjects["txtGroupByDateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGroupByText;
            }
            else
            {
                myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = "{" + varTableName + "." + varGroupBy + "}";
            }
            crSortField = myReportDocument.DataDefinition.SortFields[0];


            (myReportDocument.ReportDefinition.ReportObjects["txtGroupByText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGroupByText;
            //(myReportDocument.ReportDefinition.ReportObjects["txt" + varGroupBy] as CrystalDecisions.CrystalReports.Engine.TextObject).ObjectFormat.EnableSuppress = true;
            //(myReportDocument.ReportDefinition.ReportObjects["fld" + varGroupBy] as CrystalDecisions.CrystalReports.Engine.FieldObject).ObjectFormat.EnableSuppress = true;
            if (varFieldNameForRealign != "")
            {
                (myReportDocument.ReportDefinition.ReportObjects["txt" + varFieldNameForRealign] as CrystalDecisions.CrystalReports.Engine.TextObject).Top = (myReportDocument.ReportDefinition.ReportObjects["txt" + varGroupBy] as CrystalDecisions.CrystalReports.Engine.TextObject).Top;
                (myReportDocument.ReportDefinition.ReportObjects["fld" + varFieldNameForRealign] as CrystalDecisions.CrystalReports.Engine.FieldObject).Top = (myReportDocument.ReportDefinition.ReportObjects["fld" + varGroupBy] as CrystalDecisions.CrystalReports.Engine.FieldObject).Top;
            }
        }

        #region Report_Selection_Date_Validation

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Report_Selection_Date_Validation(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, DataTable DataTable_Common_Error_Msg_Session, DateTime varStartingDate, DateTime varEndingDate)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varEndingDate != objLogin_Information.NullDate && varStartingDate != objLogin_Information.NullDate)
            {
                if (varStartingDate > varEndingDate)
                {
                    //ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Start_Date_End_Date_ValidRange]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                //ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Start_Date_End_Date_Compulsory]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        //#region EntryDate_Validation

        //public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Date_Validation(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, Label varDateLabel1, DataTable DataTable_Common_Error_Msg_Session, DateTime varDate)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (varDate.Date < objLogin_Information.LoginFinYearStartingDate.Date)
        //    {
        //        ajxmngr.Alert(varDateLabel1.Text + " " + DataTable_Common_Error_Msg_Session.Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ServerDateViolation]["Description"].ToString());
        //        return Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    else if (varDate.Date > objLogin_Information.LoginFinYearStartingDate.Date)
        //    {
        //        ajxmngr.Alert(varDateLabel1.Text + " " + DataTable_Common_Error_Msg_Session.Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_EntryDate_TransactionDate_Compare]["Description"].ToString() + " " + varDateLabel2.Text);
        //        return Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    else if (varEntryDate.Date < varOUCalendarStartingDate.Date)
        //    {
        //        ajxmngr.Alert(varDateLabel1.Text + " " + DataTable_Common_Error_Msg_Session.Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OUStartingDateViolation]["Description"].ToString());
        //        return Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    return Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //}

        //#endregion

        #endregion

        #region Property_Variable_Declaration

        private static MM_Reports varClsMM_Reports;
        private static SD_Reports varClsSD_Reports;
        //private static Admin_Reports varClsAdmin_Reports;

        private static Accounts_Reports varClsAccounts_Reports;
    
        //private static RE_RealEstate_Reports varClsRE_RealEstate_Reports;
        private static HR_Reports varClsHR_Reports;
        //private static Admin_Reports varClsAdmin_Reports;

        #endregion

        #region Property_Declaration

        public static MM_Reports ClsMM_Reports
        {
            get
            {
                return varClsMM_Reports;
            }
        }
        //public static Admin_Reports ClsAdmin_Reports
        //{
        //    get
        //    {
        //        return varClsAdmin_Reports;
        //    }
        //}
        public static SD_Reports ClsSD_Reports
        {
            get
            {
                return varClsSD_Reports;
            }
        }
        public static Accounts_Reports ClsAccounts_Reports
        {
            get
            {
                return varClsAccounts_Reports;
            }
        }

        //public static RE_RealEstate_Reports ClsRE_RealEstate_Reports
        //{
        //    get
        //    {
        //        return varClsRE_RealEstate_Reports;
        //    }
        //}

        public static HR_Reports ClsHR_Reports
        {
            get
            {
                return varClsHR_Reports;
            }
        }

        //public static Admin_Reports ClsAdmin_Reports
        //{
        //    get
        //    {
        //        return varClsAdmin_Reports;
        //    }
        //}

        #endregion

        #region Class_Initialization

        public static void Initialize_ClsMM_Reports()
        {
            varClsMM_Reports = new MM_Reports();
        }

        //public static void Initialize_ClsAdmin_Reports()
        //{
        //    varClsAdmin_Reports = new Admin_Reports();
        //}
        //public static void Initialize_ClsAdmin_Reports()
        //{
        //    varClsAdmin_Reports = new Admin_Reports();
        //}

        public static void Initialize_ClsSD_Reports()
        {
            varClsSD_Reports = new SD_Reports();
        }
        public static void Initialize_ClsAccounts_Reports()
        {
            varClsAccounts_Reports = new Accounts_Reports();
        }
       

        //public static void Initialize_ClsRE_RealEstate_Reports()
        //{
        //    varClsRE_RealEstate_Reports = new RE_RealEstate_Reports();
        //}

        public static void Initialize_ClsHR_Reports()
        {
            varClsHR_Reports = new HR_Reports();
        }
        

        #endregion

        #region SubReport_DataSet

        public static void SubReport_Admin_MClassDetailInformation(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet, BL_Common.Common.Enum_Auto_admin_infotype varInfoTypeID, BL_Common.Common.Enum_Auto_admin_infosubtype varInfoSubTypeID, int varModuleID, int varModuleReferenceID, short varSoftwareSubComponentID)
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            SQL_MyDataAdapter.SelectCommand = new SqlCommand();
            SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Admin_mclassdetailInformation";
            SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

            if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
            }
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", (byte)varInfoTypeID);
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)varInfoSubTypeID);
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);

            SQL_MyDataAdapter.Fill(SQL_MyDataSet, "usp_rpt_select_Admin_mclassdetailInformation");
        }

        #endregion

        #region SoftwareSubcomponent_Abbriviation_DataSet

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SoftwareSubcomponent_Abbriviation(System.Web.SessionState.HttpSessionState Session, ReportDocument myReportDocument)
        {
            DataSet SQL_ReportDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_softwaresubcomponent_abbriviation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_softwaresubcomponent_abbriviation");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_softwaresubcomponent_abbriviation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.None, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_softwaresubcomponent_abbriviation"]);
                    Session["Report_LinkReport"] = myReportDocument;
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        #endregion

        #region KPI_Abbriviation_DataSet

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful KPI_Abbriviation(System.Web.SessionState.HttpSessionState Session, ReportDocument myReportDocument, byte varParentKPIID)
        {
            DataSet SQL_ReportDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Auto_common_kpi";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentKPIID", varParentKPIID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_Auto_common_kpi");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_select_Auto_common_kpi"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.None, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_select_Auto_common_kpi"]);
                    Session["Report_LinkReport"] = myReportDocument;
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        #endregion

        #region InsertReportLableInMultiLanguage
        public static ReportDocument InsertReportLableInMultiLanguage(
        System.Web.SessionState.HttpSessionState Session,
        ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        short varReportTypeID,
        byte varLanguageID,
        string abrevationForLang,
        string DBName,
        string TableName)
        {
            string strConString = BL_Common.Login_Information.varConnectionString;
            SqlConnection con = new SqlConnection(strConString);
            SqlCommand cmd;
            SqlDataReader dr;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                con.Open();
                string strCTRLValue = "";
                string strQuery = "";

                for (int varSectionObjects = 0; varSectionObjects < myReportDocument.ReportDefinition.Sections.Count; varSectionObjects++)
                {
                    for (int varReportObjects = 0; varReportObjects < (myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects).Count; varReportObjects++)
                    {
                        if (myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Kind == ReportObjectKind.TextObject)
                        {
                            strCTRLValue = myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Name;
                            strCTRLValue = (myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Text;
                            strQuery = "insert into " + DBName + ".dbo." + TableName + " (LanguageID,SoftwareSubComponentID,ControlID,RowIndex,ColumnIndex,ControlState,ControlValue,IsTextField,IsMandatory,IsUnique,SingleValueControl,FullForm,InterfaceTypeID,SituationID,ReportTypeID,SubReportName)  " +
                                                                            " values(" + varLanguageID + "," + varSoftwareSubComponentID + ",'" + myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Name + "' ,0,0,'0','" + strCTRLValue + "',0,0,0,0,'" + strCTRLValue + "',2,0," + varReportTypeID + ",'' );";
                            cmd = new SqlCommand(strQuery, con);
                            dr = cmd.ExecuteReader();
                            dr.Close();
                        }
                    }
                }
                if (myReportDocument.Subreports.Count > 0)
                {
                    for (int varSubReportObjects = 0; varSubReportObjects < myReportDocument.Subreports.Count; varSubReportObjects++)
                    {
                        for (int varSectionObjects = 0; varSectionObjects < myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections.Count; varSectionObjects++)
                        {
                            for (int varReportObjects = 0; varReportObjects < (myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects).Count; varReportObjects++)
                            {
                                if (myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Kind == ReportObjectKind.TextObject)
                                {
                                    strCTRLValue = myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Name;
                                    strCTRLValue = (myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Text;
                                    strQuery = "insert into " + DBName + ".dbo." + TableName + " (LanguageID,SoftwareSubComponentID,ControlID,RowIndex,ColumnIndex,ControlState,ControlValue,IsTextField,IsMandatory,IsUnique,SingleValueControl,FullForm,InterfaceTypeID,SituationID,ReportTypeID,SubReportName)  " +
                                                                                    " values(" + varLanguageID + "," + varSoftwareSubComponentID + ",'" + myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Name + "' ,0,0,'0','" + strCTRLValue + "',0,0,0,0,'" + strCTRLValue + "',2,0," + varReportTypeID + ",'" + myReportDocument.Subreports[varSubReportObjects].Name + "' );";
                                    cmd = new SqlCommand(strQuery, con);
                                    dr = cmd.ExecuteReader();
                                    dr.Close();
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Dispose();
            }
            return myReportDocument;
        }
        #endregion

        #region Set_Report_Control_Text

        public static ReportDocument Set_Report_Control_Text
            (
                System.Web.SessionState.HttpSessionState Session,
                BL_Common.Common.Enum_SoftwareSubComponent enumSoftwareSubComponent,
                short varReportTypeID,
                ReportDocument myReportDocument
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
            {
                try
                {
                    DataSet returnDataSet = new DataSet();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_I18N_information";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)enumSoftwareSubComponent);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InterfaceTypeID", (byte)BL_Common.Common.Enum_InterfaceType.InterfaceType_Report);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", (byte)BL_Common.Common.Enum_SituationID.None);
                    SQL_MyDataAdapter.Fill(returnDataSet);

                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Close();
                    }

                    DataRow[] dr;
                    for (int varSectionObjects = 0; varSectionObjects < myReportDocument.ReportDefinition.Sections.Count; varSectionObjects++)
                    {
                        for (int varReportObjects = 0; varReportObjects < (myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects).Count; varReportObjects++)
                        {
                            if (myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Kind == ReportObjectKind.TextObject)
                            {
                                dr = returnDataSet.Tables[0].Select("ControlID = '" + myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Name + "' and InterfaceTypeID = 2 and ReportTypeID =" + varReportTypeID + "and SubReportName = ''");
                                if (dr.Length != 0)
                                {
                                    (myReportDocument.ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = dr[0]["ControlValue"].ToString();
                                }
                            }
                        }
                    }
                    if (myReportDocument.Subreports.Count > 0)
                    {
                        for (int varSubReportObjects = 0; varSubReportObjects < myReportDocument.Subreports.Count; varSubReportObjects++)
                        {
                            for (int varSectionObjects = 0; varSectionObjects < myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections.Count; varSectionObjects++)
                            {
                                for (int varReportObjects = 0; varReportObjects < (myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects).Count; varReportObjects++)
                                {
                                    if (myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Kind == ReportObjectKind.TextObject)
                                    {
                                        dr = returnDataSet.Tables[0].Select("ControlID = '" + myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects].Name + "' and InterfaceTypeID = 2 and ReportTypeID =" + varReportTypeID + "and SubReportName = '" + myReportDocument.Subreports[varSubReportObjects].Name + "'");
                                        if (dr.Length != 0)
                                        {
                                            (myReportDocument.Subreports[varSubReportObjects].ReportDefinition.Sections[varSectionObjects].ReportObjects[varReportObjects] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = dr[0]["ControlValue"].ToString();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    objLogin_Information = null;
                    throw ex;
                }
            }
            return myReportDocument;
        }

        #endregion

        public static void Set_Report_Control_Right_To_Left(System.Web.SessionState.HttpSessionState Session, ReportDocument myReportDocument, int varpageWidth)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
            {
                myReportDocument.DataDefinition.FormulaFields["LoginLanguageID"].Text = objLogin_Information.LoginLanguageID.ToString();

                if (varpageWidth == 0)
                {
                    varpageWidth = myReportDocument.PrintOptions.PageContentWidth;
                }
                ReportDocument mySubReportDocument;
                foreach (ReportObject ro in (myReportDocument.ReportDefinition.ReportObjects))
                {
                    if (ro.Kind == ReportObjectKind.CrossTabObject)
                    {
                    }
                    else if (ro.Kind == ReportObjectKind.LineObject)
                    {
                        int top = ((LineObject)ro).Top;
                        int bottom = ((LineObject)ro).Bottom;
                        int left = ((LineObject)ro).Left;

                        LineStyle lnst = ((LineObject)ro).LineStyle;
                        int linethickness = ((LineObject)ro).LineThickness;
                        System.Drawing.Color linecolor = ((LineObject)ro).LineColor;

                        ((LineObject)ro).Top = ((LineObject)ro).Bottom;

                        ((LineObject)ro).Left = varpageWidth - ro.Width - ro.Left;
                        ((LineObject)ro).Right = ro.Left + ro.Width;

                        ((LineObject)ro).Top = top;
                        ((LineObject)ro).Bottom = bottom;
                        ((LineObject)ro).LineStyle = lnst;
                        ((LineObject)ro).LineThickness = linethickness;
                        ((LineObject)ro).LineColor = linecolor;
                    }
                    else
                    {
                        ro.Left = varpageWidth - ro.Width - ro.Left;
                        if (ro.Kind == ReportObjectKind.SubreportObject)
                        {
                            mySubReportDocument = new ReportDocument();
                            mySubReportDocument = (ro as SubreportObject).OpenSubreport((ro as SubreportObject).SubreportName);
                            Set_Report_Control_Right_To_Left(Session, mySubReportDocument, (ro as SubreportObject).Width);
                        }
                        else
                        {
                            if (ro.ObjectFormat.HorizontalAlignment == Alignment.LeftAlign)
                            {
                                ro.ObjectFormat.HorizontalAlignment = Alignment.RightAlign;
                            }
                            else if (ro.ObjectFormat.HorizontalAlignment == Alignment.RightAlign)
                            {
                                ro.ObjectFormat.HorizontalAlignment = Alignment.LeftAlign;
                            }
                            else if (ro.ObjectFormat.HorizontalAlignment == Alignment.HorizontalCenterAlign)
                            {
                                ro.ObjectFormat.HorizontalAlignment = Alignment.HorizontalCenterAlign;
                            }
                        }
                    }
                }
            }
        }
        public static string Set_Value_In_Arabic(string varString, byte varLoginLanguageID)
        {
            string varReturnString;
            varReturnString = varString;
            if (varLoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
            {
                varReturnString = varString.Replace("0", @"٠").Replace("1", @"١").Replace("2", @"٢").Replace("3", @"٣").Replace("4", @"٤").Replace("5", @"٥").Replace("6", @"٦").Replace("7", @"٧").Replace("8", @"٨").Replace("9", @"٩");
            }
            return varReturnString;
        }

    }
}
