<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MEmployee_ID_Lang.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MEmployee_ID_Lang" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script type="text/javascript" src="../scripts/KeyDownEvent.js"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMEmployeeIDLang" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdIdentification">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdIdentification" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdLanguagesKnown">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdLanguagesKnown" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="IDENTIFICATION AND LANGUAGE"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlEmployeeInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblEmployeeCode" runat="server" SkinID="RequiredField" Text="Employee"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtEmployeeCode" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="True"
                                OnTextChanged="txtEmployeeCode_TextChanged" AutoCompleteType="Disabled" TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnEmployeeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnEmployeeCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="2">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <telerik:RadTabStrip ID="rdtabdetails" runat="server" MultiPageID="rdmulpagedetails"
                SkinID="Pages_RadTabStrip" SelectedIndex="0">
                <Tabs>
                    <telerik:RadTab Text="Identification Detail" PageViewID="pgvIdentificationDetail">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Languages Known" PageViewID="pgvLanguagesKnown">
                    </telerik:RadTab>
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rdmulpagedetails" runat="server" SelectedIndex="0" Height="350px">
                <telerik:RadPageView ID="pgvIdentificationDetail" runat="server" SkinID="Pages_RadPageView_Without_Border"
                    TabIndex="3">
                    <telerik:RadGrid ID="grdIdentification" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width"
                        OnPreRender="grdIdentification_PreRender" OnNeedDataSource="grdIdentification_NeedDataSource"
                        OnItemDataBound="grdIdentification_ItemDataBound" OnItemCommand="grdIdentification_ItemCommand"
                        OnItemCreated="grdIdentification_ItemCreated" Height="340px">
                        <MasterTableView Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="LinkButton2" runat="server" CommandName="InitInsert" Text="Add new record"
                                    TabIndex="4">
                                </asp:LinkButton>
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                    ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                    InsertImageUrl="../Image/AddRecord.gif">
                                </telerik:GridEditCommandColumn>
                                <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                    HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                </telerik:GridButtonColumn>
                                <telerik:GridNumericColumn DataField="IdentificationDetailID" UniqueName="IdentificationDetailID"
                                    Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="IdentificationUserDefineTypeID" UniqueName="IdentificationUserDefineTypeID#"
                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="IdentificationUserDefineTypeCode" UniqueName="IdentificationUserDefineTypeCode@"
                                    HeaderText="Identification Code" HeaderStyle-Width="150px" DataType="System.String"
                                    ItemStyle-HorizontalAlign="Left" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="IdentificationUserDefineType" UniqueName="IdentificationUserDefineType$"
                                    HeaderText="Identification" HeaderStyle-Width="250px" DataType="System.String"
                                    ItemStyle-HorizontalAlign="Left" />
                                <telerik:GridBoundColumn DataField="DocumentNumber" UniqueName="DocumentNumber#"
                                    HeaderText="Document Number" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="DocumentNumber1" UniqueName="DocumentNumber1"
                                    HeaderText="Document Number(Org. Lang.)" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="PlaceOfIssue" UniqueName="PlaceOfIssue" HeaderText="Place Of Issue"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="PlaceOfIssue1" UniqueName="PlaceOfIssue1" HeaderText="Place Of Issue(Org. Lang.)"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="IssuingAuthority" UniqueName="IssuingAuthority"
                                    HeaderText="Issuing Authority" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="IssuingAuthority1" UniqueName="IssuingAuthority1"
                                    HeaderText="Issuing Authority(Org. Lang.)" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />
                                <telerik:GridDateTimeColumn DataField="DateOfIssue" UniqueName="DateOfIssue" HeaderText="Date Of Issue"
                                     DataFormatString="{0:dd-MM-yyyy}"  DataType="System.DateTime" HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridDateTimeColumn DataField="ValidFrom" UniqueName="ValidFrom" HeaderText="Valid From"
                                     DataFormatString="{0:dd-MM-yyyy}"  DataType="System.DateTime" HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridDateTimeColumn DataField="ValidTill" UniqueName="ValidTill" HeaderText="Valid Till"
                                     DataFormatString="{0:dd-MM-yyyy}"  DataType="System.DateTime" HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org. Lang.)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvLanguagesKnown" runat="server" SkinID="Pages_RadPageView_Without_Border"
                    TabIndex="5">
                    <telerik:RadGrid ID="grdLanguagesKnown" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width"
                        AllowMultiRowEdit="true" OnPreRender="grdLanguagesKnown_PreRender" Height="340px"
                        TabIndex="6">
                        <MasterTableView Width="100%" EditMode="InPlace">
                            <Columns>
                                <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                    HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    UniqueName="Select" />
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                    NumericType="Number" ReadOnly="true" />
                                <telerik:GridNumericColumn DataField="LanguageID" UniqueName="LanguageID" Visible="false"
                                    NumericType="Number" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="Language" UniqueName="Language" HeaderText="Language"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
            </telerik:RadMultiPage>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        SkinID="Pages_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                        CommandName="Save" TabIndex="7" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="Pages_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                        TabIndex="8" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="Pages_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="9" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" SkinID="Pages_Operation_Button" TabIndex="10" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Identification and Language"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
