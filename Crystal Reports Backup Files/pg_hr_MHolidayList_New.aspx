<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MHolidayList_New.aspx.cs"
    Inherits="MetaCube.HR.pg_hr_MHolidayList_New" StylesheetTheme="HRSkin" Theme="MetaCubeSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>



    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_MHolidayList_New_Mapping(varDate, varHolidayListID, varIsSalaryProcess) {
                debugger;
                //var oWnd = radopen("../LinkForms/pg_pp_MHoliday_City_Mapping.aspx?Date=" + varDate + "&HolidayListID=" + varHolidayListID, "RadWindow1");
                var oWnd = radopen("../LinkForms/pg_pp_MHoliday_City_Mapping.aspx?Date=" + varDate + "&HolidayListID=" + varHolidayListID + "&IsSalaryProcess=" + varIsSalaryProcess, "RadWindow1");
                oWnd.Center();
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmHolidaylist" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="False">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                            LoadingPanelID="RadAjaxLoadingPanel1" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdHolidayInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdHolidayInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCalendar">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyDec" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCompanyCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyDec" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdHolidayInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="HOLIDAY LIST" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlHolidayInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblCompany" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="HR_Text_ReadOnly" ReadOnly="true"
                                    OnTextChanged="txtCompanyCode_TextChanged" AutoPostBack="true" TabIndex="-1"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCompanyCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCompanyCode_Click" TabIndex="-1" Visible="false" />
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCompanyDec" runat="server" SkinID="HR_Text_ReadOnly" AutoPostBack="true"
                                    TabIndex="-1" AutoCompleteType="Disabled" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCompanyID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCalendar" runat="server" Text="Financial Year"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCalendar" runat="server" TabIndex="5" SkinID="HR_Combo"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbCalendar_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Holiday Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdHolidayInformation" runat="server" SkinID="HR_Grid_Without_Height"
                                AutoGenerateColumns="false" AllowPaging="false" OnPreRender="grdHolidayInformation_PreRender"
                                OnNeedDataSource="grdHolidayInformation_NeedDataSource" OnItemCreated="grdHolidayInformation_ItemCreated"
                                ClientSettings-Scrolling-SaveScrollPosition="false" OnItemDataBound="grdHolidayInformation_ItemDataBound"
                                OnItemCommand="grdHolidayInformation_ItemCommand">
                                <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdHolidayInformation)" TabIndex="3">
                                        </asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="" runat="server" SkinID="No_Skin"></asp:Label>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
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
                                        <telerik:GridNumericColumn DataField="HolidayListID" UniqueName="HolidayListID" Visible="false"
                                            ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID" Visible="false"
                                            ReadOnly="true" NumericType="Number" />
                                        <telerik:GridDateTimeColumn DataField="Date" UniqueName="Date#" HeaderText="Date"
                                            DataFormatString="{0:dd-MM-yyyy}" PickerType="DatePicker" DataType="System.DateTime" HeaderStyle-Width="120px"
                                            HeaderStyle-Font-Bold="true">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description#" HeaderText="Holiday Name"
                                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridCheckBoxColumn DataField="IsNationalHoliday" UniqueName="IsNationalHoliday"
                                            HeaderText="National Holiday" DataType="System.Boolean" HeaderStyle-Width="95px"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
                                        <telerik:GridBoundColumn DataField="Description1" UniqueName="Description1" HeaderText="Holiday(Org.)"
                                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false" />

                                        <%--<telerik:GridDropDownColumn DataField="CityID" UniqueName="CityID" HeaderText="City" HeaderStyle-Width="100px" DataType="System.Int32"
                                            DataSourceID="dsCityID" HeaderStyle-Font-Bold="true" ListTextField="City_Name" ListValueField="CityID" Visible="true">
                                        </telerik:GridDropDownColumn>--%>


                                        <%-- <telerik:GridTemplateColumn HeaderStyle-Width="35px" HeaderText="City" DataField="City"
                                            UniqueName="City" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="lnkbtnCity" runat="server" ForeColor="Blue" Text="..." ToolTip="City"
                                                    OnClick="lnkbtnCity_Click"></asp:LinkButton>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>--%>



                                        <telerik:GridTemplateColumn HeaderStyle-Width="35px" HeaderText="City" DataField="City"
                                            UniqueName="City" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnCity" runat="server" ForeColor="Blue" Text='...' ToolTip="City"
                                                    OnClick="lnkbtnCity_Click"></asp:LinkButton>
                                                <asp:HiddenField ID="HolidayListID" runat="server" Value='<%# Eval("HolidayListID")%>' />
                                                <asp:HiddenField ID="Date" runat="server" Value='<%# Eval("Date")%>' />
                                                <asp:HiddenField ID="IsSalaryProcess" runat="server" Value='<%# Eval("IsSalaryProcess")%>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn UniqueName="Language" HeaderText="Lang.." HeaderStyle-Width="100px"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                            <EditItemTemplate>
                                                <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="IsSalaryProcess" UniqueName="IsSalaryProcess" HeaderText="Is Salary Process"
                                            ReadOnly="true" DataType="System.Boolean" HeaderStyle-Width="80px" Visible="false" DefaultInsertValue="False" />

                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                </ClientSettings>
                                <PagerStyle AlwaysVisible="false" />
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <%-- <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="17"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="18">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="lblRecord1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="19"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="20"></asp:LinkButton>
                </asp:Panel>
            </td>--%>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            TabIndex="11" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                        <%--<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="12" />--%>
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            TabIndex="13" Width="45px" OnClick="btnClear_Click" CommandName="Clear" Visible="false" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            TabIndex="14" Width="45px" OnClick="btnDelete_Click" CommandName="Delete" Visible="false" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            TabIndex="15" Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <%--<asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        TabIndex="16" Width="60px" CommandName="Language" />--%>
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
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
                    <td class="TD1" align="right">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td class="TD2">
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td class="TD3" align="right">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td class="TD4">
                        <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCompany" runat="server" ControlToValidate="txtCompanyCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfModuleID" runat="server" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <%--<asp:SqlDataSource ID="dsCityID" runat="server" OnInit="dsCityID_Init"></asp:SqlDataSource>--%>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
    </form>
</body>
</html>
