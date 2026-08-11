<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_MCustomer_JobPreference.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TSetPreferences" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
</head>
<body>
    <form id="frmSetPreferences" runat="server" defaultbutton="btnrdwinClose">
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
            <%-- <telerik:AjaxSetting AjaxControlID="imgbtnProductCode">
                <UpdatedControls>        
                     <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    
                </UpdatedControls>
        </telerik:AjaxSetting>
        <telerik:AjaxSetting AjaxControlID="imgbtnDesignCode">
                <UpdatedControls>        
                     <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                     <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                     <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1"  UpdatePanelRenderMode="Inline" />
                      <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2"  UpdatePanelRenderMode="Inline" />
                      <telerik:AjaxUpdatedControl ControlID="pnlMessage"  UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
        </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtProductCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnProductCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDesignCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDesignCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbTeethID">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClearCheckBoxes">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSelectCheckBoxes">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <%--<telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkFlag">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGrid1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSubHeader2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="JOB PREFERENCES" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistorSy" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td valign="top" style="width: 60%;">
                            <asp:Panel ID="pnlSubHeader1" runat="server">
                                <table class="PanelTable">
                                    <tr>
                                        <td class="TD1">
                                        </td>
                                        <td class="TD2">
                                        </td>
                                        <td class="TD4">
                                        </td>
                                        <td class="TD4">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblProductCode" runat="server" Text="Product code" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:HiddenField ID="hdfProductID" runat="server" />
                                            <telerik:RadTextBox ID="txtProductCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                                AutoPostBack="true" OnTextChanged="txtProductCode_TextChanged" TabIndex="1">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnProductCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnProductCode_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtProduct" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDesignCode" runat="server" Text="Design code"> </asp:Label>
                                        </td>
                                        <td>
                                            <asp:HiddenField ID="hdfJobDesign" runat="server" />
                                            <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
                                            <telerik:RadTextBox ID="txtDesignCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                                AutoPostBack="true" OnTextChanged="txtJobDesignCode_TextChanged" TabIndex="2">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnDesignCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnJobDesignCode_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtDesign" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTeeth" runat="server" SkinID="RequiredField" Text="Teeth"> </asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbTeethID" runat="server" AutoPostBack="true" SkinID="Pages_Combo"
                                                OnSelectedIndexChanged="cmbTeethID_SelectedIndexChanged" TabIndex="3">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td align="right">
                                            <%--<asp:Label ID="lblSelectDeselect" runat="server" Text="Select/Deselect"> </asp:Label>--%>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkFlag" Text="Select/Deselect" runat="server" TabIndex="4" OnCheckedChanged="chkFlag_CheckedChanged"
                                                AutoPostBack="true" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                        <td>
                            <asp:Panel ID="pnlSubHeader2" runat="server">
                                <table>
                                    <tr>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 1%;">
                                        </td>
                                        <td style="width: 2%;">
                                        </td>
                                    </tr>
                                    <%-- <tr>
                                        <td colspan="19">
                                             <h3 class="trigger">
                                                  <a>
                                                    <asp:Label ID="lblAlsoApplicableTo" runat="server" Text="Also applicable to" SkinID="SectionHeaderLabel" ></asp:Label>
                                                  </a>
                                              </h3>
                                        </td>
                                    </tr>--%>
                                    <tr>
                                        <td align="center">
                                            <asp:CheckBox ID="chk1" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk2" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk3" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk4" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk5" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk6" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk7" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk8" runat="server" />
                                        </td>
                                        <td>
                                            &nbsp;
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk9" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk10" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk11" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk12" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk13" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk14" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk15" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk16" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lbl1" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td>
                                            &nbsp;
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl9" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl10" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl11" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl12" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl13" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl14" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl15" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl16" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:CheckBox ID="chk17" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk18" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk19" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk20" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk21" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk22" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk23" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk24" runat="server" />
                                        </td>
                                        <td>
                                            &nbsp;
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk25" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk26" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk27" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk28" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk29" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk30" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk31" runat="server" />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chk32" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lbl17" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl18" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl19" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl20" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl21" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl22" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl23" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl24" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td>
                                            &nbsp;
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl25" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl26" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl27" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl28" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl29" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl30" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl31" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lbl32" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                                        </td>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Preference Detail" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel">
                </asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlGrid1" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdJobPreference" runat="server" AllowMultiRowEdit="true" AllowMultiRowSelection="true"
                                OnNeedDataSource="grdJobPreference_NeedDataSource" OnItemDataBound="grdJobPreference_OnItemDataBound"
                                OnPreRender="grdJobPreference_PreRender" SkinID="Pages_Grid_Without_Height_NoAddRow"
                                Height="265px" TabIndex="5">
                                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns>
                                        <%--<telerik:GridClientSelectColumn HeaderText="Select" UniqueName="Select" HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"/>--%>
                                        <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                            ItemStyle-Width="50px" HeaderStyle-Width="40px" UniqueName="Select" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="JobPreferenceID" UniqueName="JobPreferenceID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="FeedBackDetailID" UniqueName="FeedBackDetailID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="QuestionTypeID" HeaderText="QuestionTypeID" DataType="System.String"
                                            HeaderStyle-Width="200px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Questions" UniqueName="Questions" HeaderText="Question"
                                            DataType="System.String" HeaderStyle-Width="500px" ReadOnly="true" />
                                        <telerik:GridCheckBoxColumn DataField="Compulsory" UniqueName="Compulsory" HeaderText="Compulsory"
                                            DataType="System.Boolean" HeaderStyle-Width="60px" ReadOnly="true" ItemStyle-HorizontalAlign="Center">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridTemplateColumn UniqueName="Preference" HeaderText="Preference" HeaderStyle-Width="250px"
                                            DataType="System.String">
                                            <ItemTemplate>
                                                <telerik:RadComboBox ID="QuestionChoicesID" Visible="false" runat="server" Skin="PagesSkin"
                                                    EnableEmbeddedSkins="false" Width="100%">
                                                </telerik:RadComboBox>
                                                <telerik:RadTextBox ID="DescriptiveAnswer" runat="server" Visible="false" Skin="PagesSkin"
                                                    EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                </telerik:RadTextBox>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn DataField="DescriptiveAnswer1" UniqueName="DescriptiveAnswer1"
                                            HeaderText="Preference (Org. lang.)" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="6" />
                    <%--<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" />--%>
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnCancel_Click" TabIndex="7" />
                    <%--<asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="7" />--%>
                    <%-- <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />--%>
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="9" />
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
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Some Text To be Put in over Here...."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvProductCode" runat="server" ControlToValidate="txtProductCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvTeethID" runat="server" ControlToValidate="cmbTeethID"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
