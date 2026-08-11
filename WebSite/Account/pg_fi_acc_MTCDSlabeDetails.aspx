<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_MTCDSlabeDetails.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_acc_MTCDSlabeDetails" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script type="text/javascript" src="/Scripts/collapsible_div.js"></script>

    <script src="/Scripts/Script.js" type="text/javascript"></script>

    

</head>
<body id="body1" runat="server">
    <form id="frmTCDSlabDetail" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdTCDSlabDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdTCDSlabDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSlabBasis">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdTCDSlabDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdTCDSlabDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbVersionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdTCDSlabDetail" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <asp:HiddenField ID="hdfItemID" runat="server" />
    <asp:HiddenField ID="hdfStatusID" runat="server" />
    <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
    <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" CssClass="Screen_HeaderInformation"
                    SkinID="ScreenInformation" Text="TCD SLAB DETAILS"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"> </asp:HyperLink>
                <img alt="" src="../Image/Finance_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblTCDCode" runat="server" Text="TCD code"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtTCDCode" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtTCDDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblType" runat="server" Text="Type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtType" runat="server" SkinID="Finance_Text_ReadOnly_Mid">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblBasis" runat="server" Text="Basis"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBasis" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblAppliedOn" runat="server" Text="Applied on"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAppliedOn" runat="server" SkinID="Finance_Text_ReadOnly_Mid">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblSlabBasis" runat="server" Text="Slab basis" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbSlabBasis" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbSlabBasis_SelectedIndexChanged"
                                SkinID="Finance_Combo">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvSlabBasis" runat="server" ControlToValidate="cmbSlabBasis"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblUOM" runat="server" Text="UOM code"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_ReadOnly" ID="txtUOMCode" runat="server"
                                AutoPostBack="true" OnTextChanged="txtUOMCode_TextChanged">
                            </telerik:RadTextBox>&nbsp;
                            <asp:HiddenField ID="hdfUOMID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtUOMdescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblVersionNo" runat="server" Text="Version no"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbVersionNo" runat="server" SkinID="Finance_Combo" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbVersionno_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEffectiveFrom" runat="server" Text="Effective from" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Finance_DTP" ID="dtpEffectiveFrom" runat="server">
                            </telerik:RadDatePicker>
                            <asp:RequiredFieldValidator ID="rqfvEffectiveFrom" runat="server" ControlToValidate="dtpEffectiveFrom"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblEffectiveto" runat="server" Text="Effective to"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Finance_DTP" ID="dtpEffectiveto" runat="server">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbStatus" runat="server">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderTCDSlab" runat="server" Text="TCD Slab Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdTCDSlabDetail" runat="server" SkinID="Finance_Grid" OnPreRender="grdTCDSlabDetail_PreRender"
                            OnNeedDataSource="grdTCDSlabDetail_NeedDataSource" OnItemCreated="grdTCDSlabDetail_ItemCreated"
                            OnItemDataBound="grdTCDSlabDetail_ItemDataBound"                             OnItemCommand="grdTCDSlabDetail_ItemCommand">
                            <MasterTableView CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="LinkButton2" runat="server" CommandName="InitInsert" Text="Add new record">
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
                                    <telerik:GridNumericColumn DataField="MinimumQuantity" UniqueName="MinimumQuantity"
                                        HeaderText="Minimum Quantity" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" NumericType="Number">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridNumericColumn DataField="MaximumQuantity" UniqueName="MaximumQuantity"
                                        HeaderText="Maximum Quantity" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" NumericType="Number">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridNumericColumn DataField="MinimumValue" UniqueName="MinimumValue" HeaderText="Minimum Value"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" NumericType="Number">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridNumericColumn DataField="MaximumValue" UniqueName="MaximumValue" HeaderText="Maximum Value"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" NumericType="Number">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridNumericColumn DataField="TCDValue" UniqueName="TCDValue#" HeaderText="TCD Value"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" NumericType="Number">
                                    </telerik:GridNumericColumn>
                                    <telerik:GridNumericColumn DataField="TCDSlabDetailID" UniqueName="TCDSlabDetailID"
                                        Visible="false" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="TCDSlabID" Visible="false" UniqueName="TCDSlabID"
                                        NumericType="Number" DataType="System.Int32">
                                    </telerik:GridNumericColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize"
                        OnClick="btnSaveAndAuthorize_Click" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel">
                </asp:Label></a></h3>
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
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="TCD Slab Detail"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:HiddenField ID="hdfTCDSlabID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" />
    </form>
</body>
</html>
