<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_HR_MAttandanceRule.aspx.cs" Inherits="DentaSoft.HR1.pg_HR_MAttandanceRule"
    Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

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
</head>
<script type="text/javascript">
    function gridRequestStart(grid, eventArgs) {
        if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnExport") != -1)) {
            eventArgs.EnableAjax = false;
        }
        centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
</script>



<body>
    <form id="frmMAttendanceRule" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>

        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="cmbType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttendanceRule" UpdatePanelRenderMode="Inline" />
                       <telerik:AjaxUpdatedControl ControlID="pnlAttendanceRule" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbRule">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttendanceRule" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdAttendanceRule">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttendanceRule" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlAttendanceRule" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>



                <telerik:AjaxSetting AjaxControlID="pnlAttendanceRule">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttendanceRule" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlAttendanceRule" UpdatePanelRenderMode="Inline" />
                         
                    </UpdatedControls>
                </telerik:AjaxSetting>


                 <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                         <telerik:AjaxUpdatedControl ControlID="grdAttendanceRule" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttendanceRule" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                       
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlAttendanceRule" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="grdAttendanceRule" UpdatePanelRenderMode="Inline" />               
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                       
                    </UpdatedControls>
                </telerik:AjaxSetting>








            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ATTENDANCE  RULE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>

        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlAttendanceRule" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                            <td class="TD1_9"></td>
                            <td class="TD1_10"></td>
                            <td class="TD1_11"></td>
                            <td class="TD1_12"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblType" runat="server" Text="Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbType" runat="server" SkinID="HR_Combo" TabIndex="7"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbType_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblRule" runat="server" Text="Rule" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbRule" runat="server" SkinID="HR_Combo" TabIndex="7"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbRule_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                        </tr>



                    </table>
                </asp:Panel>
            </div>
        </div>


        <div class="Control_Holder">
            <br />

            <asp:Panel ID="pnlAttendanceRulegrdpnl" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                        </td>
                    </tr>
                    <tr>

                        <td>
                            <telerik:RadGrid ID="grdAttendanceRule" runat="server" OnNeedDataSource="grdAttendanceRule_NeedDataSource"
                                OnPreRender="grdAttendanceRule_PreRender" SkinID="Hr_Grid_Without_Height"
                                OnItemCommand="grdAttendanceRule_ItemCommand" OnItemDataBound="grdAttendanceRule_ItemDataBound"
                                OnItemCreated="grdAttendanceRule_ItemCreated" Height="400px" GridLines="Both" BorderStyle="Solid">
                                <ExportSettings>
                                    <Excel FileExtension="xls" />
                                    <Pdf PageTitle="Report" Title="Report" />
                                </ExportSettings>
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>

                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdAttendanceRule)" TabIndex="13">
                                        </asp:LinkButton>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                            EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>

                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="45px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>

                                        <telerik:GridNumericColumn DataField="RuleDetailID" Visible="false" DataType="System.Int32" HeaderText="RuleDetail ID"
                                            UniqueName="RuleDetailID" HeaderStyle-Width="100px">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="RuleID" Visible="false" DataType="System.Int32"
                                            UniqueName="RuleID"  HeaderStyle-Width="60px" HeaderText="Rule ID">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom"
                                            HeaderText="Effective From" HeaderStyle-Width="60px" DataType="System.DateTime"
                                            DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" />

                                        <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo"
                                            HeaderText="Effective To" HeaderStyle-Width="60px" DataType="System.DateTime"
                                            DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="false" />


                                        <telerik:GridCheckBoxColumn DataField="IsAllowanceApplicable" UniqueName="IsAllowanceApplicable" HeaderText="IsAllowance Applicable"
                                            HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.Boolean" HeaderStyle-Font-Bold="false" />



                                        <telerik:GridNumericColumn DataField="MalePercentage" HeaderText="Male %" DataType="System.Decimal"
                                            HeaderStyle-Width="60px" UniqueName="MalePercentage" MaxLength="8" HeaderStyle-Font-Bold="false" DefaultInsertValue="0" DataFormatString="{0:#####0.00}">
                                        </telerik:GridNumericColumn>

                                        <telerik:GridNumericColumn DataField="FemalePercentage" HeaderText="Female %" DataType="System.Decimal"
                                            HeaderStyle-Width="60px" UniqueName="FemalePercentage" MaxLength="8" HeaderStyle-Font-Bold="false"  DefaultInsertValue="0" DataFormatString="{0:#####0.00}">
                                        </telerik:GridNumericColumn>

                                        <telerik:GridDateTimeColumn DataField="TimeIn" UniqueName="TimeIn"
                                            HeaderText="TimeIn" HeaderStyle-Width="60px" DataType="System.DateTime"
                                            DataFormatString="{0:t}" HeaderStyle-Font-Bold="true" PickerType="TimePicker"  />
                                         

                                        <telerik:GridDateTimeColumn DataField="TimeOut" UniqueName="TimeOut"
                                            HeaderText="TimeOut" HeaderStyle-Width="60px" DataType="System.DateTime"
                                            DataFormatString="{0:t}" PickerType="TimePicker" HeaderStyle-Font-Bold="true" />


                                        <telerik:GridDateTimeColumn DataField="Duration" UniqueName="Duration"
                                            HeaderText="Duration" HeaderStyle-Width="60px" DataType="System.DateTime" PickerType="TimePicker"
                                            DataFormatString="{0:t}" HeaderStyle-Font-Bold="true" />

                                        <telerik:GridBoundColumn DataField="Remarks" UniqueName="Remarks" HeaderText="Remark"
                                           DataType="System.String" HeaderStyle-Width="60px" Visible="true" />

                                         <telerik:GridBoundColumn DataField="IsDefault" UniqueName="IsDefault" HeaderText="IsDefault"
                                                ReadOnly="true" DataType="System.Boolean" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" Visible="false" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="false" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>

                </table>
            </asp:Panel>

        </div>
         <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="6" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
         <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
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

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    </form>
</body>
</html>
