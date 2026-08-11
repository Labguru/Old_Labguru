<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MDayWiseColorCoding.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MDayWiseColorCoding" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmDayWiseColorCoding" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDayWiseColorInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDAYWISECOLORDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDayWiseColorInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDAYWISECOLORDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDayWiseColorInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDayWiseColorInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDAYWISECOLORDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDayWiseColorInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDAYWISECOLORDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDAYWISECOLORDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDAYWISECOLORDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="DAY WISE COLOR"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlDayWiseColorInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1">
                                <asp:Label ID="lblMonday" runat="server" Text="Monday"></asp:Label>
                            </td>
                            <td class="TD2">
                                <telerik:RadColorPicker runat="server" ID="cpMonday" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="1" />
                            </td>
                            <td class="TD3">
                                <asp:Label ID="lblTuesday" runat="server" Text="Tuesday"></asp:Label>
                            </td>
                            <td class="TD4">
                                <telerik:RadColorPicker runat="server" ID="cpTuesday" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="2" />
                            </td>
                            <td class="TD5">
                                <asp:Label ID="lblWednesday" runat="server" Text="Wednesday"></asp:Label>
                            </td>
                            <td class="TD6">
                                <telerik:RadColorPicker runat="server" ID="cpWednesday" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="3" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblThursday" runat="server" Text="Thursday"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadColorPicker runat="server" ID="cpThursday" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="4" />
                            </td>
                            <td>
                                <asp:Label ID="lblFriday" runat="server" Text="Friday"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadColorPicker runat="server" ID="cpFriday" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="5" />
                            </td>
                            <td>
                                <asp:Label ID="lblSaturday" runat="server" Text="Saturday"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadColorPicker runat="server" ID="cpSaturday" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="6" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSunday" runat="server" Text="Sunday"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadColorPicker runat="server" ID="cpSunday" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="7" />
                            </td>
                            <td>
                                <asp:Label ID="lblEmergency" runat="server" Text="Emergency"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadColorPicker runat="server" ID="cpEmergency" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="8" />
                            </td>

                            <td>
                                <asp:Label ID="lblOneDayRush" runat="server" Text="One Day Rush"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadColorPicker runat="server" ID="cpOneDayRush" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="9" />
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblTwoDayRush" runat="server" Text="Two Day Rush"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadColorPicker runat="server" ID="cpTwoDayRush" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="10" />
                            </td>

                            <td>
                                <asp:Label ID="lblMoreThanSevenDay" runat="server" Text="More Than Seven Day"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadColorPicker runat="server" ID="cpMoreThanSevenDay" ShowIcon="true" Preset="Standard"
                                    Width="250px" NoColorText="" PaletteModes="HSV" TabIndex="11" />
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%--Added by sudhir --%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="DAY WISE COLOR DETAIL INFORMATION"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlDepreciationRuleAssignmentDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdDAYWISECOLORDetail" runat="server" SkinID="Pages_Grid_Without_Height"
                                    OnNeedDataSource="grdDAYWISECOLORDetail_NeedDataSource" OnItemCreated="grdDAYWISECOLORDetail_ItemCreated"
                                    OnItemDataBound="grdDAYWISECOLORDetail_ItemDataBound" OnItemCommand="grdDAYWISECOLORDetail_ItemCommand"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" OnPreRender="grdDAYWISECOLORDetail_PreRender"
                                    Height="350px">
                                    <MasterTableView CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <table id="tblCommandItem" runat="server">
                                                <tr>
                                                    <td>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdDAYWISECOLORDetail)" TabIndex="2">
                                                        </asp:LinkButton>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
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
                                            <telerik:GridNumericColumn DataField="DayWiseColorCodingDetailID" UniqueName="DayWiseColorCodingDetailID"
                                                HeaderStyle-Width="150px" HeaderText="DayWiseColorCodingDetailID" NumericType="Number"
                                                Visible="false" />
                                            <telerik:GridNumericColumn DataField="DayWiseColorCodingID" UniqueName="DayWiseColorCodingID"
                                                HeaderStyle-Width="150px" HeaderText="DayWiseColorCodingID" NumericType="Number"
                                                Visible="false" />
                                            <telerik:GridDropDownColumn DataField="Days" UniqueName="Days#"
                                                HeaderText="Days" DataType="System.String" HeaderStyle-Width="100px"
                                                DataSourceID="dsDaysID" ListTextField="Description" ListValueField="DaysID"
                                                HeaderStyle-Font-Bold="true">
                                            </telerik:GridDropDownColumn>

                                            <telerik:GridTemplateColumn DataField="DaysColor" HeaderStyle-Width="85px" HeaderStyle-Font-Bold="true"
                                                UniqueName="DaysColor" HeaderText="Days Color">
                                                <ItemTemplate>
                                                    <div id="DaysColor1" style='width: 70px; height: 16px; background-color: <%# Eval("DaysColor") %>'></div>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <telerik:RadColorPicker runat="server" ID="cpDaysColor"
                                                        Preset="Web216" NoColorText="" PaletteModes="HSV"
                                                        ShowIcon="True" Width="80px">
                                                    </telerik:RadColorPicker>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridDateTimeColumn DataField ="EffectiveFrom" UniqueName="EffectiveFrom#" DataType="System.DateTime"
                                                HeaderStyle-Width="130px" HeaderText="From Time" HeaderStyle-Font-Bold="true" PickerType="TimePicker" DataFormatString="{0:hh:mm tt}" />
                                            <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" DataType="System.DateTime"
                                                HeaderStyle-Width="100px" HeaderText="To Time"  DataFormatString="{0:hh:mm tt}" PickerType="TimePicker" />
                                            <telerik:GridBoundColumn DataField="Remark" HeaderStyle-Width="200px" UniqueName="Remark"
                                                HeaderText="Remark" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"
                                                 ReadOnly="true" HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                                DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                 ReadOnly="true" DataType="System.String" HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%--Added by sudhir --%>




        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="9" />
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
                                SkinID="DentaSoft_vSummary" />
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
        <asp:SqlDataSource ID="dsDaysID" runat="server" OnInit="dsDaysID_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
