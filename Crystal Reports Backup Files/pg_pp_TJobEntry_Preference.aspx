<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobEntry_Preference.aspx.cs"
    Inherits="DentaSoft.LinkForms.pg_pp_TJobEntry_Preference" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>

    <script type="text/javascript">
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }

        function SendAndClose() {
            var oWindow = GetRadWindow();
            oWindow.Close();
        }

    </script>

</head>
<body>
    <form id="frmCommon_AvailiblityRule" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <%-----------------------ajax starts here--------------------------%>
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
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdMapCustomerTax" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOtherInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdMapCustomerTax" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdMapCustomerTax" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSearchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdMapCustomerTax" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdMapCustomerTax">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdMapCustomerTax" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%----------------------------ajax ends here-----------------------------------%>
        <%---------------------------------page header-------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="JOB ENTRY PREFERENCE"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%------------------------------------------pnl header----------------------------------%>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlHeader" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD6"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hdfSSCID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" SkinID="RequiredAndUniqueField" Text="Customer" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCode" SkinID="Pages_Text_Mid" runat="server" TabIndex="1"
                                    AutoCompleteType="Disabled" OnTextChanged="txtCode_TextChanged" AutoPostBack="true" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSearchCode_Click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                <asp:HiddenField ID="hdfBranchCustomerID" runat="server" />
                                <asp:HiddenField ID="hdfDoctorID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDescription" SkinID="Pages_Text_ReadOnly" TabIndex="-1"
                                    AutoCompleteType="Disabled" runat="server" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <%---------------------------------pnlDetail------------------------------%>
                <div class="Control_Holder_Head">
                    <div class="Control_Holder" style="padding: 2px;">
                        <asp:Panel ID="pnlOtherInfo" runat="server" ScrollBars="Horizontal">
                            <table border="0">
                                <tr>
                                    <td valign="top">
                                        <table border="0" id="tblPrepDesign" style="width: 120px;">
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="lblPredesign" runat="server" Text="Prep Design" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkShoulder" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label4" runat="server" Text="Shoulder"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkGumsMargin" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label46" runat="server" Text="Gums Margin"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkDeepMargin" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label52" runat="server" Text="Deep Margin"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkDeepChamfer" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label5" runat="server" Text="Deep Chamfer"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkLightChamfer" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label6" runat="server" Text="Light Chamfer"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSWBevel" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label7" runat="server" Text="Shoulder with Bevel"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkFeather" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label8" runat="server" Text="Feather Edge"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkChamfer" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label12" runat="server" Text="Chamfer"></asp:Label>
                                                </td>
                                            </tr>

                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" style="vertical-align: top; width: 115px;" id="tblTryIn">
                                            <tr valign="top">
                                                <td colspan="2">
                                                    <asp:Label ID="Label2" runat="server" Text="Try-In" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr valign="top">
                                                <td>
                                                    <asp:CheckBox ID="chkTrayIn" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label9" runat="server" Text="Metal Try (MT)"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr valign="top">
                                                <td>
                                                    <asp:CheckBox ID="chkBisqueBake" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lbl" runat="server" Text="Bisque Try (BT)"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr valign="top">
                                                <td>
                                                    <asp:CheckBox ID="chkCopingTryIn" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label11" runat="server" Text="Coping Try-In"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr valign="top">
                                                <td>
                                                    <asp:CheckBox ID="chkPMMATryIn" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label23" runat="server" Text="PMMA Try-In"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr valign="top">
                                                <td>
                                                    <asp:CheckBox ID="chkFinal" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label24" runat="server" Text="Final"></asp:Label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOther" runat="server" AutoPostBack="true" OnCheckedChanged="chkOther_CheckChanged" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label10" runat="server" Text="Others"></asp:Label>
                                                    <telerik:RadTextBox SkinID="Pages_Text_WithoutWidth" ID="txtOther_1" Width="30px"
                                                        Visible="false" runat="server" TabIndex="-1">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblEnclWithCase" style="width: 150px;">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label13" runat="server" Text="Enclosed With Case" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblImpression" runat="server" Text="Imp."></asp:Label>
                                                    <asp:CheckBox ID="chkImpressionUL" runat="server" Text="U" />
                                                    <asp:CheckBox ID="chkImpressionLower" runat="server" Text="L" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label16" runat="server" Text="Models"></asp:Label>
                                                    <asp:CheckBox ID="chkModelsUL" runat="server" Text="U" />
                                                    <asp:CheckBox ID="chkModelsLower" runat="server" Text="L" />
                                                </td>

                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkBite" runat="server" />

                                                    <asp:Label ID="Label15" runat="server" Text="Bite"></asp:Label>

                                                    <asp:CheckBox ID="chkTripleTray" runat="server" />
                                                    <%--AutoPostBack="true" OnCheckedChanged="chkTripleTray_CheckedChanged"--%>
                                                    <asp:Label ID="Label65" runat="server" Text="Triple Tray"></asp:Label>

                                                    <telerik:RadColorPicker runat="server" ID="cpTT" ShowIcon="true" Preset="Standard" Visible="false"
                                                        NoColorText="" PaletteModes="HSV" />
                                                </td>
                                            </tr>


                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkStudyModel" runat="server" />

                                                    <asp:Label ID="Label59" runat="server" Text="Study Model"></asp:Label>

                                                    <asp:CheckBox ID="chkPD" runat="server" />

                                                    <asp:Label ID="Label60" runat="server" Text="PD"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <em>
                                                        <asp:Label ID="Label17" runat="server" Text="Photos"></asp:Label></em>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkPhotos" runat="server" Text="In WhatsApp" />
                                                    <asp:CheckBox ID="chkPhotos_Email" runat="server" Text="In Email" />
                                                    <asp:CheckBox ID="chkPhotos_Case" runat="server" Text="In Case" />
                                                    <asp:CheckBox ID="chkPhotos_Rx" runat="server" Text="In Rx Copy" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOthers" runat="server" AutoPostBack="true" OnCheckedChanged="chkOthers_CheckChanged" />

                                                    <asp:Label ID="Label18" runat="server" Text="Others"></asp:Label>
                                                    <telerik:RadTextBox SkinID="Pages_Text_WithoutWidth" ID="txtOther_2" Visible="false"
                                                        Width="30px" runat="server" TabIndex="-1">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblStaining" style="width: 100px;">
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label25" runat="server" Text="Staining" SkinID="RequiredField"> </asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkLight" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblLight" runat="server" Text="Light"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkMedium" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label26" runat="server" Text="Medium"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkHeavy" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label27" runat="server" Text="Heavy"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkDark" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label39" runat="server" Text="Dark"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkStainingPan" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label40" runat="server" Text="Staining - Pan"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkTobacco" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label44" runat="server" Text="Tobacco"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkFlorocis" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label45" runat="server" Text="Florocis"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblOcclusalContact" style="width: 100px;">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label30" runat="server" Text="Occlusal Contact" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkFollRelief" runat="server" />

                                                    <asp:Label ID="lblFollRelief" runat="server" Text="Low bite"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkPositiveContact" runat="server" />

                                                    <asp:Label ID="Label31" runat="server" Text="Close bite"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOtherOC" runat="server" AutoPostBack="true" OnCheckedChanged="chkOtherOC_CheckChanged" />

                                                    <asp:Label ID="Label14" runat="server" Text="Others"></asp:Label>
                                                    <telerik:RadTextBox SkinID="Pages_Text_WithoutWidth" ID="txtOtherOC" Visible="false"
                                                        Width="30px" runat="server" TabIndex="-1">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblNoOcclusalClr" style="width: 140px;">
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label19" runat="server" Text="If No Occlusal clearance" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkMetalOcculusal" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label20" runat="server" Text="Metal Occlusal"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkReductionCoping" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label21" runat="server" Text="Reduction Coping"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkAdjustOpposing" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label22" runat="server" Text="Adjust Opposing"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkMetalIsland" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label58" runat="server" Text="Metal Island"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblContacts" style="width: 150px;">
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label35" runat="server" Text="Contacts and Embrasures" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left">
                                                    <asp:CheckBox ID="chkBroad" runat="server" />
                                                </td>
                                                <td align="left">
                                                    <asp:Label ID="Label36" runat="server" Text="Broad"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left">
                                                    <asp:CheckBox ID="chkLight_CE" runat="server" />
                                                </td>
                                                <td align="left">
                                                    <asp:Label ID="Label37" runat="server" Text="Light"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left">
                                                    <asp:CheckBox ID="chkTight" runat="server" />
                                                </td>
                                                <td align="left">
                                                    <asp:Label ID="Label38" runat="server" Text="Tight"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkCloseEmbrasure" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCloseEmbrasure" Text="Close Embrasures" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkDiastema" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label28" Text="Diastema - Close Mesial" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkCloseDistal" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label29" Text="Close Distal" runat="server"></asp:Label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkNoHighPoint" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label85" Text="No High Point" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblCeramicMargin" style="width: 115px;">
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label41" runat="server" Text="Ceramic Margin" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkFacial" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label42" runat="server" Text="Facial 180"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkAllAround" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label43" runat="server" Text="All Around 360"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblPonticDesign" style="width: 115px;">
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label47" runat="server" Text="Pontic Design" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkModifiedRidge" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label48" runat="server" Text="Modified Ridge"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkFullRidge" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label49" runat="server" Text="Full Ridge"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSanitary" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label50" runat="server" Text="Sanitary (Hygienic)"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOvate" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label51" runat="server" Text="Ovate"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkBullet" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label32" runat="server" Text="Bullet"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblCollarMetalDesign" style="width: 140px;">
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label53" runat="server" Text="Collar and Metal Design" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkNoMetalCollar" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label54" runat="server" Text="No Metal Collar"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkMetalLingualCollar" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label55" runat="server" Text="Metal Lingual Collar"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkMetalCollar" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label56" runat="server" Text="360 Metal Collar"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkMetalocclusalLingual" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label57" runat="server" Text="Metal occlusal/Lingual"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chk180MetalCollar" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label33" runat="server" Text="180 Metal Collar"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkPointMetalCollar" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label34" runat="server" Text="Point Metal Collar"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblSplInstructions" style="width: 155px;">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label61" runat="server" Text="Special Instructions" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkShoulderPorcelain" runat="server" />

                                                    <asp:Label ID="Label62" runat="server" Text="Shoulder Porcelain"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkPinkPorcelain" runat="server" />

                                                    <asp:Label ID="Label63" runat="server" Text="Pink Porcelain"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <em>
                                                        <asp:Label ID="Label64" runat="server" Text="Bite Raise"></asp:Label></em>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkBiteRase5MM" runat="server" Text="5 MM" />
                                                    <asp:CheckBox ID="chkBiteRase6MM" runat="server" Text="6 MM" />
                                                    <asp:CheckBox ID="chkBiteRase7MM" runat="server" Text="7 MM" />
                                                </td>

                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblImplants" style="width: 125px;">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label66" runat="server" Text="Implant" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkJig" runat="server" AutoPostBack="true" OnCheckedChanged="chkJig_CheckedChanged" />

                                                    <asp:Label ID="Label67" runat="server" Text="Jig"></asp:Label>
                                                    <telerik:RadNumericTextBox ID="txtJig" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2"></telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkBallTop" runat="server" AutoPostBack="true" OnCheckedChanged="chkBallTop_CheckedChanged" />

                                                    <asp:Label ID="Label68" runat="server" Text="Ball Top"></asp:Label>
                                                    <telerik:RadNumericTextBox ID="txtBallTop" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2"></telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkImpressionPostScrew" runat="server" AutoPostBack="true" OnCheckedChanged="chkImpressionPostScrew_CheckedChanged" />

                                                    <asp:Label ID="Label70" runat="server" Text="Imp. Post & Screw"></asp:Label>
                                                    <telerik:RadNumericTextBox ID="txtImpPostScrew" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2"></telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkAnalog" runat="server" AutoPostBack="true" OnCheckedChanged="chkAnalog_CheckedChanged" />

                                                    <asp:Label ID="Label69" runat="server" Text="Analog"></asp:Label>
                                                    <telerik:RadNumericTextBox ID="txtAnalog" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2"></telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkGingivalMask" runat="server" AutoPostBack="true" OnCheckedChanged="chkGingivalMask_CheckedChanged" />

                                                    <asp:Label ID="Label71" runat="server" Text="Gingival Mask"></asp:Label>
                                                    <telerik:RadNumericTextBox ID="txtGingivalMask" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2"></telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkAbutment" runat="server" AutoPostBack="true" OnCheckedChanged="chkAbutment_CheckedChanged" />

                                                    <asp:Label ID="Label72" runat="server" Text="Abutment"></asp:Label>
                                                    <telerik:RadNumericTextBox ID="txtAbutment" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2"></telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSmallScrew" runat="server" AutoPostBack="true" OnCheckedChanged="chkSmallScrew_CheckedChanged" />

                                                    <asp:Label ID="Label86" runat="server" Text="Small Screw"></asp:Label>
                                                    <telerik:RadNumericTextBox ID="txtSmallScrew" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2"></telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblRestorationType" style="width: 150px;">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label73" runat="server" Text="Restoration Type" SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkCementRetained" runat="server" />

                                                    <asp:Label ID="Label74" runat="server" Text="Cement-Retained"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkScrewRetained" runat="server" />

                                                    <asp:Label ID="Label75" runat="server" Text="Screw-Retained"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkCRWithScrewAccessHole" runat="server" />

                                                    <asp:Label ID="Label76" runat="server" Text="Cement-Retained With Screw Access hole"></asp:Label>
                                                </td>
                                            </tr>

                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblMarginDepthForDI" style="width: 150px;">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label77" runat="server" Text="Margin Depth For Direct Imp." SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkAbutmentFinishLine" runat="server" />

                                                    <asp:Label ID="Label78" runat="server" Text="Abutment Finish Line"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkGingivalFinishLine" runat="server" />

                                                    <asp:Label ID="Label79" runat="server" Text="Gingival Finish Line"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td valign="top">
                                        <table border="0" id="tblMarginDepthForIndirectImp" style="width: 150px;">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label80" runat="server" Text="Margin Depth For Indirect Imp." SkinID="RequiredField"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSupragingival" runat="server" />

                                                    <asp:Label ID="Label81" runat="server" Text="Supragingival"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>

                                                <td>
                                                    <asp:CheckBox ID="chkdot5mmSubgingival" runat="server" />

                                                    <asp:Label ID="Label82" runat="server" Text="0.5mm subgingival"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkEquigingival" runat="server" />

                                                    <asp:Label ID="Label83" runat="server" Text="Equigingival"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>

                                                <td>
                                                    <asp:CheckBox ID="chk1mmSubgingival" runat="server" />

                                                    <asp:Label ID="Label84" runat="server" Text="1mm subgingival"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblOtherInstructions" runat="server" Text="Other Instructions" SkinID="RequiredField"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <telerik:RadTextBox SkinID="Pages_Text" ID="txtOtherInstructions" runat="server"
                                            TabIndex="-1" TextMode="MultiLine" Rows="6" Columns="120">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </div>
                </div>

            </div>
        </div>
        <%----------------------------------operation button----------------------------------------%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle"></td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" CommandName="Save" CssClass="Operation_Button"
                            TabIndex="2" OnClick="btnSave_Click" Text="Save" ValidationGroup="SavingValidation"
                            Width="45px" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                        <asp:Button ID="btnDelete" runat="server" CommandName="Delete" CssClass="Operation_Button"
                            TabIndex="2" OnClick="btnDelete_Click" Text="Delete" ValidationGroup="SavingValidation"
                            Width="45px" Visible="false" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%-------------------------------pnl messgae-----------------------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>

                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" SkinID="DentaSoft_vSummary" ValidationGroup="SavingValidation" />

                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%-----------------------------tool tip------------------------------%>
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
                    <td class="TD1" align="right"></td>
                    <td class="TD2"></td>
                    <td class="TD3" align="right"></td>
                    <td class="TD4"></td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td>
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
                        <asp:Label ID="lblUserInformation" runat="server" Text="Organization level mapping."></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <%---------------------------------------tool tip-------------------------------------------------------%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                TabIndex="-1" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
