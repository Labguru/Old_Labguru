<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="DentaSoft.WebForm3"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="grdScanDocumentInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDocumentInfo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulDocumentInfo" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="LinkButton1">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDocumentInfo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulDocumentInfo" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadGrid ID="grdScanDocumentInformation" runat="server" TabIndex="9" SkinID="Pages_Grid_Without_Width_NoAddNewRow_Paging"
        Height="260px" AllowMultiRowEdit="true" OnNeedDataSource="grdScanDocumentInformation_NeedDataSource"
        OnPreRender="grdScanDocumentInformation_PreRender" AllowPaging="true" AllowCustomPaging="true"
        ClientSettings-Scrolling-EnableVirtualScrollPaging="true" PageSize="10">
        <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None">
            <Columns>
                <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName" HeaderText="FileName"
                    DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" />
                <telerik:GridBoundColumn DataField="FileType" ReadOnly="true" UniqueName="FileType"
                    HeaderText="FileType" DataType="System.String" HeaderStyle-Width="100px" />
                <telerik:GridBoundColumn DataField="FileSize" ReadOnly="true" UniqueName="FileSize"
                    HeaderText="FileSize" DataType="System.String" HeaderStyle-Width="100px" />
                <telerik:GridBinaryImageColumn DataField="UploadedFile" UniqueName="UploadedFile"
                    HeaderText="Uploaded File" Visible="false">
                </telerik:GridBinaryImageColumn>
                <telerik:GridTemplateColumn UniqueName="Remove" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"
                    HeaderText="Remove" ItemStyle-VerticalAlign="Middle" Visible="true">
                    <ItemTemplate>
                        <asp:ImageButton ID="imgbtnRemove" runat="server" ImageUrl="~/Image/wrong.jpg" OnClick="imgbtnRemove_Click" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                 <telerik:GridTemplateColumn UniqueName="Download" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"
                    HeaderText="Download" ItemStyle-VerticalAlign="Middle" Visible="true">
                    <ItemTemplate>
                        <asp:ImageButton ID="imgbtnDownload" runat="server" ImageUrl="~/Image/Right.jpg" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
    <FlashUpload:FlashUpload ID="FlashUpload1" runat="server" UploadPage="Upload2.axd"
        OnUploadComplete="UploadComplete()" Visible="true" FileTypeDescription="All Files"
        FileTypes="*.gif; *.png; *.jpg; *.jpeg" UploadFileSizeLimit="9999999999" TotalUploadSizeLimit="999999999" />
    <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>
    </form>
</body>
</html>
