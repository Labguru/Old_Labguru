<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_SA_TPatientEntry_PreferenceDetails.aspx.cs" Inherits="DentaSoft.Aligners.pg_SA_TPatientEntry_PreferenceDetails"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function PrintContact() {
                var previewWnd = window.open('about:blank', '', '', false);
                var sh = '<%= ClientScript.GetWebResourceUrl(grdContactInformation.GetType(),String.Format("Telerik.Web.UI.Skins.{0}.Grid.{0}.css",grdContactInformation.Skin)) %>';
                var styleStr = "<html><head><link href = '" + sh + "' rel='stylesheet' type='text/css'></link></head>";
                var htmlcontent = styleStr + "<body>" + $find('<%= grdContactInformation.ClientID %>').get_element().outerHTML + "</body></html>";
                previewWnd.document.open();
                previewWnd.document.write(htmlcontent);
                previewWnd.document.close();
                previewWnd.print();
                previewWnd.close();
            }

            function PrintAddress() {
                var previewWnd = window.open('about:blank', '', '', false);
                var sh = '<%= ClientScript.GetWebResourceUrl(grdAddressInformation.GetType(),String.Format("Telerik.Web.UI.Skins.{0}.Grid.{0}.css",grdAddressInformation.Skin)) %>';
                var styleStr = "<html><head><link href = '" + sh + "' rel='stylesheet' type='text/css'></link></head>";
                var htmlcontent = styleStr + "<body>" + $find('<%= grdAddressInformation.ClientID %>').get_element().outerHTML + "</body></html>";
                previewWnd.document.open();
                previewWnd.document.write(htmlcontent);
                previewWnd.document.close();
                previewWnd.print();
                previewWnd.close();
            }

            function DisplayPrintButtons() {
                $('#btnPrintAddress').css('display', 'block');
                $('#btnPrintContact').css('display', 'block');
            }

            function HidePrintButtons() {
                $('#btnPrintAddress').css('display', 'none');
                $('#btnPrintContact').css('display', 'none');
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmAccount" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="gridRequestStart"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlPatientEntryPreferenceDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlPatientEntryPreferenceDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPatientEntryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPatientEntryPreferenceDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgPatientEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPatientEntryPreferenceDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rblistLocalOutstation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlPatientEntryPreferenceDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="img1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td></td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="PREFERENCE DETAILS"></asp:Label>
                </td>
                <td class="Screen_Help" align="center" valign="middle">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>

        <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
            <tr>
                <td class="TD1_1"></td>
                <td class="TD1_2"></td>
                <td class="TD1_3"></td>
                <td class="TD1_4"></td>
                <td class="TD1_5"></td>
                <td class="TD1_6"></td>
                <td class="TD1_7"></td>
                <td class="TD1_8"></td>
            </tr>

            <tr runat="server">
                <td>
                    <asp:Label ID="lblPatientEntry" runat="server" Text="Patient ID" SkinID="RequiredField"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPatientEntryCode" runat="server"
                        TabIndex="1" AutoPostBack="true" OnTextChanged="txtPatientEntryCode_TextChanged">
                    </telerik:RadTextBox>
                    <asp:ImageButton ID="imgPatientEntry" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                        OnClick="imgPatientEntry_Click" />
                    <asp:HiddenField ID="hdfPatientEntryID" runat="server" />
                    <asp:HiddenField ID="hdfPatientReferenceID" runat="server" />
                </td>
                <td colspan="2">
                    <telerik:RadTextBox ID="txtPatient" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly" Enabled="false">
                    </telerik:RadTextBox>
                    <asp:HiddenField ID="hdfBranchID" runat="server" />
                    <asp:HiddenField ID="hdfDoctor" runat="server" />
                </td>
                <td style="width: 17%" id="Contact" runat="server">
                    <asp:ImageButton ID="img1" runat="server" ImageUrl="../Image/Contact.jpg"
                        TabIndex="-1" OnClick="img1_Click" Width="20" Height="20" />
                </td>
            </tr>
        </table>


        <br />

        <asp:Panel ID="pnlPatientEntryPreferenceDetails" runat="server">
            <div class="Control_Holder_Head">
                <div class="Control_Holder" style="padding: 2px;">
                    <asp:Panel ID="pnlOtherInfo" runat="server">
                        <table border="0">
                            <tr>
                                <td valign="top">
                                    <table border="0" id="tblEnclWithCase" style="width: 175px;">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label13" runat="server" Text="Enclosed With Case" SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblImpressions" runat="server" Text="Impressions : " SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblImpression" runat="server" Text="Diagnostic Imp."></asp:Label>
                                                <asp:CheckBox ID="chkImpressionUL" runat="server" Text="U" />
                                                <asp:CheckBox ID="chkImpressionLower" runat="server" Text="L" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label16" runat="server" Text="Diagnostic Models"></asp:Label>
                                                <asp:CheckBox ID="chkModelsUL" runat="server" Text="U" />
                                                <asp:CheckBox ID="chkModelsLower" runat="server" Text="L" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblFinalImp" runat="server" Text="Final Imp."></asp:Label>
                                                <asp:CheckBox ID="chkFinalImpU" runat="server" Text="U" />
                                                <asp:CheckBox ID="chkFinalImpL" runat="server" Text="L" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label88" runat="server" Text="Full Arch Imp."></asp:Label>
                                                <asp:CheckBox ID="chkFullArch" runat="server" AutoPostBack="true" OnCheckedChanged="chkFullArch_CheckedChanged" />


                                                <telerik:RadNumericTextBox ID="txtFullArch" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="15px" Visible="false" MinValue="0" MaxValue="99" MaxLength="2" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="Label7" runat="server" Text="Final Model"></asp:Label>
                                                <asp:CheckBox ID="chkfinalmodelupper" runat="server" Text="U" />
                                                <asp:CheckBox ID="chkfinalmodellower" runat="server" Text="L" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblBite" runat="server" Text="Bite Registration"></asp:Label>
                                                <asp:CheckBox ID="chkBite" runat="server" />

                                            </td>
                                        </tr>
                                    </table>
                                </td>

                                <td valign="top">
                                    <table border="0" id="tblPhotographs" style="width: 175px;">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblPhotographs" runat="server" Text="Photographs" SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblIntraOral" runat="server" Text="Intra Oral :" SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkFrontOcclusionView" runat="server" />
                                                <asp:Label ID="lblFrontOcclusionView" runat="server" Text="Front Occlusion View"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkRightOcclusionView" runat="server" />
                                                <asp:Label ID="lblRightOcclusionView" runat="server" Text="Right Occlusion View"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkLeftOcclusionView" runat="server" />
                                                <asp:Label ID="lblLeftOcclusionView" runat="server" Text="Left Occlusion View"></asp:Label>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkUpperOcclusalView" runat="server" />
                                                <asp:Label ID="lblUpperOcclusalView" runat="server" Text="Upper Occlusal View"></asp:Label>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkLowerOcclusalView" runat="server" />
                                                <asp:Label ID="lblLowerOcclusalView" runat="server" Text="Lower Occlusal View"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAge" runat="server" Text="Age"></asp:Label>
                                                <telerik:RadNumericTextBox ID="txtAge" runat="server" TabIndex="10" MaxValue="100" MinValue="0" Width="34%"
                                                    Font-Names="Tahoma" Font-Size="11px" Skin="Pages_Text_Mid" EnableEmbeddedSkins="false">
                                                    <NumberFormat DecimalDigits="0" />
                                                </telerik:RadNumericTextBox>
                                            </td>
                                        </tr>

                                    </table>
                                </td>
                                <td valign="top">
                                    <table border="0" id="tblExtraOral" style="width: 175px;">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" Text="" SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblExtraOral" runat="server" Text="Extra Oral : " SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkFrontFaceNotSmiling" runat="server" />
                                                <asp:Label ID="lblFrontFaceNotSmiling" runat="server" Text="Front Face Not Smiling"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkFrontFaceSmiling" runat="server" />
                                                <asp:Label ID="lblFrontFaceSmiling" runat="server" Text="Front Face Smiling"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkProfileNotSmiling" runat="server" />
                                                <asp:Label ID="lblProfileNotSmiling" runat="server" Text="Profile Not Smiling"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkProfileSmiling" runat="server" />
                                                <asp:Label ID="lblProfileSmiling" runat="server" Text="Profile Smiling"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chk34thFaceSmiling" runat="server" />
                                                <asp:Label ID="lbl34thFaceSmiling" runat="server" Text="3/4th Face Smiling"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top">
                                    <table border="0" id="tblRadiographs" style="width: 175px;">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label4" runat="server" Text="" SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblRadiographs" runat="server" Text="Radiographs : " SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkOPG" runat="server" />
                                                <asp:Label ID="lblOPG" runat="server" Text="OPG"></asp:Label>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkLatCeph" runat="server" />
                                                <asp:Label ID="lblLatCeph" runat="server" Text="Lat Ceph"></asp:Label>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkCBCT" runat="server" />
                                                <asp:Label ID="lblCBCT" runat="server" Text="CBCT"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblOther" runat="server" Text="Other" SkinID="RequiredField"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkAnterior" runat="server" />
                                                <asp:Label ID="lblAnterior" runat="server" Text="Anterior"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkFullArchother" runat="server" />
                                                <asp:Label ID="lblFullArch" runat="server" Text="Full Arch"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:RadioButtonList ID="rblistLocalOutstation" runat="server" RepeatDirection="Horizontal" TabIndex="13"
                                                    OnSelectedIndexChanged="rblistLocalOutstation_SelectedIndexChanged1" AutoPostBack="true">
                                                    <asp:ListItem Value="Local">Local</asp:ListItem>
                                                    <asp:ListItem Value="Outstation Patient">Outstation Patient</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <telerik:RadDatePicker ToolTip="Available Till" SkinID="Pages_DTP" ID="dtpOutstationPatient" runat="server" TabIndex="14" Visible="false">
                                                </telerik:RadDatePicker>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" rowspan="5">
                                    <table border="0" id="tblother" style="width: 400px;">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTentativePlan" runat="server" Text="Tentative Plan"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <telerik:RadTextBox SkinID="Pages_Text" ID="txtTentativePlan" runat="server" TabIndex="-1" TextMode="MultiLine" Rows="11">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
        </asp:Panel>

        <telerik:RadComboBox ID="cmbContact" runat="server" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false"
            HighlightTemplatedItems="true" DropDownWidth="700px" TabIndex="12" Visible="false">
            <HeaderTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                        </td>
                    </tr>
                </table>
            </HeaderTemplate>
            <ItemTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                            <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </telerik:RadComboBox>

        <telerik:RadComboBox ID="cmbAddress" runat="server" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false"
            HighlightTemplatedItems="true" DropDownWidth="700px" TabIndex="12" Visible="false">
            <HeaderTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:Label ID="lblInfoAvailableCap1" runat="server" Text="Info exist"></asp:Label>
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:Label ID="lblInfoCodeCap1" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescriptionCap1" runat="server" Text="Description"></asp:Label>
                        </td>
                    </tr>
                </table>
            </HeaderTemplate>
            <ItemTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:CheckBox ID="ckInfoAvailable1" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                        </td>
                        <td style="width: 100px; text-align: left;">tltpDataOffice
                            <asp:Label ID="lblCode1" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescription1" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                            <asp:HiddenField ID="hdfIsDeactivate1" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </telerik:RadComboBox>

        <telerik:RadToolTip ID="tltpDataOffice" Position="TopRight" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="370px" Height="370px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">

            <asp:Label ID="lblDoctorOffice" runat="server" Text='' Font-Bold="true"></asp:Label>

            <telerik:RadGrid ID="grdAddressInformation" runat="server" AutoGenerateColumns="false"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Charvalue" UniqueName="Charvalue" HeaderText="Description"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            <input type="button" id="btnPrintAddress" value="Print Address" onclick="PrintAddress();" class="btn_TurGreen" style="display: none;" />

            <telerik:RadGrid ID="grdContactInformation" runat="server" AutoGenerateColumns="false"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Charvalue" UniqueName="Charvalue" HeaderText="Description"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            <input type="button" id="btnPrintContact" value="Print Contact" onclick="PrintContact();" class="btn_TurGreen" style="display: none;" />
        </telerik:RadToolTip>

        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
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
        </telerik:RadToolTip>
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
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" Visible="false" />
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

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" DestroyOnClose="true"
            Modal="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
    </form>
</body>
</html>
