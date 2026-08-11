<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MTeethNumberingSystem.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MTethNumberingSystem" Theme="DentaSoftSkin"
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
    <form id="frmMTeethNumberingSystem" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumberingSystemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSetToothNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="TEETH NUMBERING SYSTEM"
                    class="Screen_HeaderInformation"></asp:Label>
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
            <asp:Panel ID="pnlTeethNumberingSystemInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                            &nbsp;
                        </td>
                        <td class="TD3">
                            <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td class="TD4">
                            <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCode_Click" TabIndex="-1" />
                        </td>
                        <td class="TD6">
                            &nbsp;
                        </td>
                        <td class="TD5">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Pages_Text" AutoCompleteType="Disabled"
                                TabIndex="2">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label2" runat="server" Text="Set Tooth Number" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSetToothNumber" runat="server">
                <table style="width: 100%; height: 100%" border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="5">
                            <telerik:RadTextBox ID="txtUL" runat="server" SkinID="Pages_Text" TabIndex="3">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="3">
                            &nbsp;
                        </td>
                        <td align="center">
                            <asp:Image ID="imgborder1" ImageUrl="../Image/Page_Left_Border.gif" runat="server"
                                Width="10px" Height="15px" />
                        </td>
                        <td colspan="3">
                            &nbsp;
                        </td>
                        <td align="center" colspan="5">
                            <telerik:RadTextBox ID="txtUR" runat="server" SkinID="Pages_Text" TabIndex="12">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td height="7">
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL8" runat="server" Text="8"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL7" runat="server" Text="7"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL6" runat="server" Text="6"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL5" runat="server" Text="5"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL4" runat="server" Text="4"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL3" runat="server" Text="3"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL2" runat="server" Text="2"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL1" runat="server" Text="1"></asp:Label>
                        </td>
                        <td align="center">
                            <asp:Image ID="imgborder2" ImageUrl="../Image/Page_Left_Border.gif" runat="server"
                                Width="10px" Height="15px" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR1" runat="server" Text="1"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR2" runat="server" Text="2"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR3" runat="server" Text="3"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR4" runat="server" Text="4"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR5" runat="server" Text="5"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR6" runat="server" Text="6"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR7" runat="server" Text="7"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR8" runat="server" Text="8"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth1" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="4">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth2" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="5">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth3" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="6">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth4" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="7">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth5" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="8">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth6" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="9">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth7" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="10">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth8" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="11">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center">
                            <asp:Image ID="imgborder3" ImageUrl="../Image/Page_Left_Border.gif" runat="server"
                                Width="10px" Height="15px" />
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth9" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="13">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth10" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="14">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth11" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="15">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth12" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="16">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth13" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="17">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth14" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="18">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth15" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="19">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth16" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="20">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td height="5px" style="background: url(../Image/Page_Top_Border.gif) repeat-x top;"
                            colspan="18">
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL8" runat="server" Text="8"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL7" runat="server" Text="7"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL6" runat="server" Text="6"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL5" runat="server" Text="5"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL4" runat="server" Text="4"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL3" runat="server" Text="3"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL2" runat="server" Text="2"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL1" runat="server" Text="1"></asp:Label>
                        </td>
                        <td align="center">
                            <asp:Image ID="imgborder5" ImageUrl="../Image/Page_Left_Border.gif" runat="server"
                                Width="10px" Height="15px" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR1" runat="server" Text="1"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR2" runat="server" Text="2"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR3" runat="server" Text="3"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR4" runat="server" Text="4"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR5" runat="server" Text="5"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR6" runat="server" Text="6"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR7" runat="server" Text="7"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR8" runat="server" Text="8"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth17" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="22">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth18" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="23">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth19" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="24">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth20" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="25">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth21" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="26">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth22" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="27">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth23" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="28">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth24" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="29">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center">
                            <asp:Image ID="imgborder6" ImageUrl="../Image/Page_Left_Border.gif" runat="server"
                                Width="10px" Height="15px" />
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth25" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="31">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth26" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="32">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth27" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="33">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth28" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="34">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth29" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="35">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth30" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="36">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth31" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="37">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtTeeth32" runat="server" SkinID="Pages_Tiny_TextBox_For_Byte"
                                EnabledStyle-HorizontalAlign="Center" TabIndex="38">
                                <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td height="5">
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="5">
                            <telerik:RadTextBox ID="txtLL" runat="server" SkinID="Pages_Text" TabIndex="21">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="3">
                            &nbsp;
                        </td>
                        <td align="center">
                            <asp:Image ID="imgborder7" ImageUrl="../Image/Page_Left_Border.gif" runat="server"
                                Width="10px" Height="15px" />
                        </td>
                        <td colspan="3">
                            &nbsp;
                        </td>
                        <td align="center" colspan="5">
                            <telerik:RadTextBox ID="txtLR" runat="server" SkinID="Pages_Text" TabIndex="30">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="45"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32" TabIndex="46">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="47"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="48"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="39" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="40" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="41" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="42" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="43" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="44" />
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
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Teeth Numbering System"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
