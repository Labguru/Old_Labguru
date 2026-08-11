<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MJobPreferenceType.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MJobPreferenceType" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTPriceList" runat="server">
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
    </telerik:RadStyleSheetManager>
<telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB PREFERENCE"></asp:Label>
                </td>
                <td class="Screen_Help" align="center" valign="middle">
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <br />
        <div>
            <h3>
                <a></a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCode" runat="server">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtDescription" runat="server">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader3" runat="server" Text="JOB Preference Details" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdPreferenceQuestions" runat="server" AutoGenerateColumns="false"
                                AllowPaging="true" OnNeedDataSource="grdPreferenceQuestions_NeedDataSource" GridLines="Both"
                                Width="99%" AllowMultiRowSelection="true" SkinID="Pages_Grid">
                                <PagerStyle Mode="NumericPages" Visible="false" />
                                <MasterTableView Width="99%" AutoGenerateColumns="False" CommandItemDisplay="Top"
                                    EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="PreferenceType" HeaderText="Preference Type"
                                            DataType="System.String" HeaderStyle-Width="300px" />
                                        <telerik:GridTemplateColumn UniqueName="TemplateColumn" InitializeTemplatesFirst="false"
                                            HeaderStyle-Width="300px">
                                            <FooterStyle VerticalAlign="Middle" HorizontalAlign="Center" />
                                            <HeaderTemplate>
                                                <table id="Table1" cellspacing="0" style="width: 220px;" class="myTable">
                                                    <tr>
                                                        <td style="width: 50%">
                                                            <b>Choices</b>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <table id="Table1" cellspacing="0" style="width: 220px;">
                                                    <tr>
                                                        <td style="width: 50%">
                                                            <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Choice") %>' />
                                                        </td>
                                                        <td style="width: 50%">
                                                            <asp:CheckBox ID="CheckBox2" runat="server" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                    <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                </ClientSettings>
                                <PagerStyle AlwaysVisible="true" />
                            </telerik:RadGrid>
                            <%--<asp:CompareValidator ID="cvRate" runat="server"  Display="None" SetFocusOnError="True"></asp:CompareValidator>--%>
                            <%--<asp:CompareValidator ID="cvQuantity" runat="server" Display="None" SetFocusOnError="True" ErrorMessage="qty" ControlToCompare="tx"></asp:CompareValidator>--%>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Data History" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td align="right" style="width: 20%">
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                        </td>
                        <td align="right" style="width: 35%">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" SkinID="QualityManagement_Navigate_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Min_TextBox"
                            DataType="System.Int32">
                            <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            SkinID="QualityManagement_Navigate_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" SkinID="QualityManagement_Navigate_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="QualityManagement_Operation_Button" CommandName="Refresh"
                            OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" SkinID="QualityManagement_Operation_Button" CommandName="Search"
                            OnClick="btnSearch_Click" />
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="40px" SkinID="QualityManagement_Operation_Button" CommandName="Print" />
                        <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button"
                            Width="85px" SkinID="QualityManagement_Operation_Button" CommandName="SaveAndPrint"
                            ValidationGroup="SavingValidation" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button"
                            Width="70px" SkinID="QualityManagement_Operation_Button" CommandName="Authorize" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="QualityManagement_Operation_Button" CommandName="SaveAndAuthorize" />
                        <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button"
                            Width="55px" SkinID="QualityManagement_Operation_Button" CommandName="Reverse" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            SkinID="QualityManagement_Operation_Button" ValidationGroup="SavingValidation"
                            OnClick="btnSave_Click" CommandName="Save" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="QualityManagement_Operation_Button" OnClick="btnDelete_Click"
                            CommandName="Delete" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="Operation_Button"
                            Width="45px" SkinID="QualityManagement_Operation_Button" OnClick="btnCancel_Click"
                            CommandName="Cancel" />
                        <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px"
                            SkinID="QualityManagement_Operation_Button" CommandName="Exit" OnClick="btnExit_Click" />
                        <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                        <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetDetailValidation" />
                    </td>
                </tr>
            </table>
        </div>
    </telerik:RadAjaxPanel>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:DENTASOFTConnectionString %>"
        SelectCommand="select [FeedbacktypeID], [description] from [dbo].[Auto_pp_feedbacktype] order by [FeedbacktypeID]">
    </asp:SqlDataSource>
    </form>
</body>
</html>
