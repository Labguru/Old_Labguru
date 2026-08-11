<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_ReportViewer.aspx.cs" Inherits="DentaSoft.Admin.Reports.pg_Admin_ReportViewer" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
</head>
<body>
    <form id="frmReportViewer" runat="server">
        <CR:CrystalReportViewer 
            ID="CrystalReportViewer1" 
            runat="server" 
            BorderStyle="Solid" 
            EnableToolTips="false" 
            HasDrillUpButton="False" 
            HasViewList="False" 
            ToolbarStyle-BackColor="AliceBlue" 
            ToolbarStyle-BorderColor="AliceBlue" 
            GroupTreeStyle-BackColor="AliceBlue" 
            GroupTreeStyle-BorderColor="AliceBlue"
            AutoDataBind="true" 
            HasCrystalLogo="False" 
            BestFitPage="True" 
            Width="100%" 
            Height="500px"
            EnableDrillDown="false"
            DisplayToolbar="True" 
            EnableParameterPrompt="False" 
            Visible="true"
            />
    </form>
</body>
</html>
