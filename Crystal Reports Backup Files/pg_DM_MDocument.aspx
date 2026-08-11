<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_DM_MDocument.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_DM_MDocument" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>


    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function Open_Document_UploadPage(varDocumnetSubCategoryID, varDocumnetCategoryID, varDocumnetCategory, varDocumnetSubCategory) {
                var oWnd = radopen("../Document/pg_DM_MDocument_Upload.aspx?DocumnetSubCategoryID=" + varDocumnetSubCategoryID + "&DocumnetCategoryID=" + varDocumnetCategoryID + "&DocumnetCategory=" + varDocumnetCategory + "&DocumnetSubCategory=" + varDocumnetSubCategory, "RadWindow1");
                oWnd.Center();
            }

            function gridRequestStart(grid, eventArgs) {
                debugger;
                if ((eventArgs.EventTarget.indexOf("lnkbtnDownload") != -1)) {

                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>
        <style type="text/css">
            .customClass {
                font-size: 15px !important;
            }
        </style>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmRolePrivilege" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rdtrvwModules">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdRightsInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtrvwModules" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdRightsInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdRightsInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%--------------------------form section header info---------------------------------------------%>

        <%--------------------------------------------form header section-------------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="UPLOAD & DOWNLOAD" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>

            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlRolePrivilegeInfo" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>


                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Document Category" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
                    <tr>
                        <td style="width: 20%"></td>
                        <td style="width: 80%"></td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <telerik:RadTreeView runat="server" ID="rdtrvwModules" DataFieldID="SoftwareSubComponentID"
                                DataTextField="Description" DataValueField="SoftwareSubComponentID" OnNodeClick="NodeClick_Click"
                                BorderStyle="Solid" BorderColor="#A32B2B" BorderWidth="1px" Height="360px" Width="200px"
                                TabIndex="3">
                                <DataBindings>
                                    <telerik:RadTreeNodeBinding TextField="Description" Expanded="false" Checked="true"
                                        Checkable="true" />
                                </DataBindings>
                            </telerik:RadTreeView>
                        </td>
                        <td valign="top">
                            <telerik:RadGrid ID="grdRightsInformation" TabIndex="4" runat="server" SkinID="Pages_Grid_Without_Height_NoAddRow"
                                AllowMultiRowEdit="true" Height="360px" OnItemDataBound="grdRightsInformation_ItemDataBound"
                                OnPreRender="grdRightsInformation_PreRender"
                                OnNeedDataSource="grdRightsInformation_NeedDataSource">
                                <MasterTableView TableLayout="Auto" CommandItemDisplay="None">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="DocumnetSubCategory" HeaderStyle-Width="100px" ItemStyle-Width="250px" DataType="System.String"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Bold="true" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            <HeaderTemplate>
                                                <table align="center" style="width: 100%;">
                                                    <tr>
                                                        <td valign="top">
                                                            <asp:Label ID="lblDocumnetSubCategory" runat="server" Text="Sub Category" Style="color: White"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblDocumnetSubCategory" runat="server" Text='<%# Eval("DocumnetSubCategory")%>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="DocumnetSubCategoryID" UniqueName="DocumnetSubCategoryID" Visible="false"
                                            HeaderStyle-Width="50px" NumericType="Number" DataType="System.Int32" />

                                        <telerik:GridTemplateColumn UniqueName="Upload" HeaderStyle-Width="60px" HeaderText="Upload"
                                            HeaderStyle-VerticalAlign="NotSet" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnUpload" runat="server" OnClick="lnkbtnUpload_Click" Text="" ToolTip="Click to Upload File">
                                                                <img src="../Image/upload.png" alt="Verify"   runat="server" />
                                                </asp:LinkButton>
                                                <asp:Label ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>' Visible="false"
                                                    Style="color: Black; font-family: Tahoma; font-size: 20px;"></asp:Label>


                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn UniqueName="Download" HeaderStyle-Width="60px" HeaderText="Download"
                                            HeaderStyle-VerticalAlign="NotSet" ItemStyle-HorizontalAlign="Center" HeaderStyle-Font-Bold="true"
                                            ItemStyle-VerticalAlign="Middle" Visible="false"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnDownload" runat="server" OnClick="lnkbtnDownload_Click" Text="" ToolTip="Click to Download File">
                                            <img src="../Image/Download_2.png" alt="Verify" too="Click to Download File" runat="server"
                                                   />
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridBoundColumn DataField="Description" Visible="false" UniqueName="Description"
                                            ReadOnly="true" HeaderText="Description" DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />

                                        <telerik:GridBoundColumn DataField="Count" UniqueName="Count" HeaderStyle-ForeColor="White" HeaderStyle-Font-Bold="true"
                                            ReadOnly="true" HeaderText="Count" DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true">
                                           
                                        </telerik:GridBoundColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>

        <%-------------------pnlmessage-------------------------------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%------------------------------------------tool tip------------------------------%>
        <%--------------------------------------tool tip ends here-----------------------------------------%>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>

        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />

    </form>
</body>
</html>
