<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MEmployee_FAMI_SPDate.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MEmployee_FAMI_SPDate" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script type="text/javascript" src="../scripts/collapsible_div.js"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmPages_MEmployee_FAMI_SPDate" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSearchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdFamilyDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdFamilyDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdSpecialDate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSpecialDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                    Text="FAMILY DETAIL AND SPECIAL DATE"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <asp:Panel ID="pnlEmployeeDetail" runat="server">
            <table class="PanelTable">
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
                        &nbsp;
                    </td>
                    <td>
                        <asp:Label ID="lblEmployeeCodeCap" runat="server" Text="Employee" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                            OnTextChanged="txtCode_TextChanged" AutoCompleteType="Disabled" TabIndex="1">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnSearchCode_Click" TabIndex="-1" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="HR_Text_ReadOnly"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <telerik:RadTabStrip ID="rdtabdetails" runat="server" MultiPageID="rdmulpagedetails"
                SkinID="HR_RadTabStrip" SelectedIndex="0">
                <Tabs>
                    <telerik:RadTab Text="Family Detail" PageViewID="pgvFamilyDetail" TabIndex="2">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Special Date Detail" PageViewID="pgvSpecialDate" TabIndex="4">
                    </telerik:RadTab>
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rdmulpagedetails" runat="server" SelectedIndex="0" Height="350px">
                <telerik:RadPageView ID="pgvFamilyDetail" runat="server" SkinID="HR_RadPageView_Without_Border">
                    <telerik:RadGrid ID="grdFamilyDetail" runat="server" SkinID="HR_Grid_Without_Height"
                        Height="340px" OnNeedDataSource="grdFamilyDetail_NeedDataSource" OnItemCreated="grdFamilyDetail_ItemCreated"
                        ClientSettings-Scrolling-SaveScrollPosition="false" OnItemDataBound="grdFamilyDetail_ItemDataBound"
                        OnItemCommand="grdFamilyDetail_ItemCommand" OnPreRender="grdFamilyDetail_PreRender">
                        <MasterTableView TableLayout="Fixed" EditMode="InPlace" CommandItemDisplay="Top">
                            <%--<CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdFamilyDetail)" TabIndex="3">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnText" Text="Selected Family Member Name : " runat="server"
                                    SkinID="No_Skin"></asp:Label>
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                            </CommandItemTemplate>--%>
                            <CommandItemTemplate>
                                <table id="tblCommandItem" runat="server">
                                    <tr>
                                        <td>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdFamilyDetail)" TabIndex="3">
                                            </asp:LinkButton>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblFixedColumnText" Text="Selected Family Member Name : " runat="server"
                                                SkinID="No_Skin"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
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
                                <telerik:GridNumericColumn DataField="FamilyDetailID" UniqueName="FamilyDetailID"
                                    Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="Name" UniqueName="Name#" HeaderText="Family Member Name"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="Name1" UniqueName="Name1" HeaderText="Family Member Name(Org.Lang.)"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="False" HeaderStyle-Font-Bold="true" />
                                <telerik:GridNumericColumn DataField="RelationUserDefineTypeID" UniqueName="RelationUserDefineTypeID"
                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="RelationUserDefineTypeCode" runat="server" UniqueName="RelationUserDefineTypeCode@"
                                    HeaderText="Relation Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="RelationUserDefineType" UniqueName="RelationUserDefineType"
                                    HeaderText="Relation" HeaderStyle-Width="250px" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                <telerik:GridDropDownColumn UniqueName="GenderID" HeaderText="Gender" HeaderStyle-Width="200px"
                                    DataType="System.Byte" ListTextField="Description" ListValueField="GenderID"
                                    DataSourceID="dsGender">
                                </telerik:GridDropDownColumn>
                                <telerik:GridBoundColumn DataField="Gender" UniqueName="Gender" DataType="System.String"
                                    ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px" Visible="false" />
                                <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="DateOfBirth" UniqueName="DateOfBirth"
                                    HeaderText="Date Of Birth" DataType="System.DateTime" HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridCheckBoxColumn DataField="Dependent" HeaderText="Dependent" DataType="System.Boolean"
                                    ItemStyle-Width="75px" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" UniqueName="Dependent" />
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.Lang.)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="False" />
                                <telerik:GridTemplateColumn UniqueName="Language" HeaderText="Lang.." HeaderStyle-Width="100px"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridNumericColumn DataField="RelationUserDefineTypeID_Old" UniqueName="RelationUserDefineTypeID_Old"
                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvSpecialDate" runat="server" SkinID="HR_RadPageView_Without_Border">
                    <telerik:RadGrid ID="grdSpecialDate" runat="server" SkinID="HR_Grid_Without_Height_Max_Width_NoAddRow"
                        Height="340px" AllowMultiRowEdit="true" OnPreRender="grdSpecialDate_PreRender"
                        OnNeedDataSource="grdSpecialDate_NeedDataSource" OnItemDataBound="grdSpecialDate_ItemDataBound"
                        OnItemCreated="grdSpecialDate_ItemCreated" TabIndex="5">
                        <MasterTableView TableLayout="Fixed" EditMode="InPlace">
                            <Columns>
                                <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                    ItemStyle-Width="45px" HeaderStyle-Width="40px" UniqueName="Select" ItemStyle-HorizontalAlign="Center" />
                                <telerik:GridNumericColumn DataField="SpecialDateID" UniqueName="SpecialDateID" Visible="false"
                                    ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="SpecialDateUserDefineTypeID" UniqueName="SpecialDateUserDefineTypeID"
                                    Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Special Date"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Description1" UniqueName="Description1" HeaderText="Special Date(Org.Lang.)"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="Date" UniqueName="Date#"
                                    HeaderText="Date" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridCheckBoxColumn DataField="Yearly" HeaderText="Yearly" DataType="System.Boolean"
                                    ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" UniqueName="Yearly" />
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.Lang.)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridTemplateColumn UniqueName="Language" HeaderText="Lang.." HeaderStyle-Width="100px"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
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
                        SkinID="HR_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                        CommandName="Save" TabIndex="6" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="HR_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                        TabIndex="7" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="HR_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="8" />
                    <%--<asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" SkinID="HR_Operation_Button" TabIndex="9" />--%>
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
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="MetaCube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:SqlDataSource ID="dsGender" runat="server" OnInit="dsGender_Init"></asp:SqlDataSource>
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
