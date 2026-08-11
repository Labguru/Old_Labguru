<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_TPickUP.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning1.pg_PP_TPickUP" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd ">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="refresh" content="300" />
    <title></title>
    <script type='text/javascript' src='https://cdn.firebase.com/js/client/1.0.15/firebase.js'></script>
    <script type='text/javascript' src="https://www.gstatic.com/firebasejs/3.5.2/firebase.js"></script>
    <script src="../Scripts/Firebase.js" type="text/javascript"></script>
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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_ScanRx(varRequirementID) {
                var oWnd = radopen("../LinkForms/pg_pp_LabguruRequirements_Remark.aspx?RequirementID=" + varRequirementID, "RadWindow1");
                oWnd.Center();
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

            //function Open_Manual(varCustomerID) {
            //    var oWnd = radopen("../LinkForms/pg_PP_MPickUp.aspx?CustomerID=" + varCustomerID, "RadWindow1");
            //    oWnd.Center();
            //}

            function Open_Manual(varCustomerID) {
                var oWnd = radopen("../LinkForms/pg_PP_MPickUp.aspx?CustomerID=" + varCustomerID, "RadWindow1");
                oWnd.Center();
                //  var oWnd = GetRadWindow().get_windowManager().open("../LinkForms/pg_PP_MPickUp.aspx?CustomerID=" + varCustomerID, "rdWinLinkPage1");
                // ClientShow(oWnd);
            }
        </script>

    </telerik:RadScriptBlock>
    <script type="text/javascript">

        function CheckAll() {
            $(document).ready(function () {
                $('#cmbSubHeader_i0_chkSelectHeader').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbSubHeader_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbSubHeader_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbArea_i0_chkSelectArea').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbArea_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbArea_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbMonth_i0_chkSelectMonth').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbMonth_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbMonth_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbOU_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbOU_DropDown input').removeAttr("checked");
                    }
                });
            });
        }

    </script>
</head>
<body>
    <form id="frmMJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAdance" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAdance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbState" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAdance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdPickUp">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbState">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbArea" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbState" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCity">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbArea" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnCustomerInFo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPickUp" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>


        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="Pick Up" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlEmployeeAdance" runat="server">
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
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>


                            <td>
                                <asp:Label ID="lblCustomerBranchCode" runat="server" Text="Office"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerBranchCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="true" OnTextChanged="txtCustomerBranchCode_OnTextChanged" AutoCompleteType="Disabled"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerBranch_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerBranchDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerBranchID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblArea" runat="server" Text="Area"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbArea" runat="server" SkinID="Pages_Combo_WithoutWidth" AutoPostBack="true"
                                    Width="160px" TabIndex="3" OnSelectedIndexChanged="cmbArea_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblState" runat="server" Text="State"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbState" runat="server" TabIndex="4" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbState_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCity" runat="server" Text="City"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCity" runat="server" TabIndex="5" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbCity_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblStation" runat="server" Text="Station"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStation" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="6">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFormDate" runat="server" Text="PickUp Time"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDateTimePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP_DT" TabIndex="7">
                                </telerik:RadDateTimePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtEmployeeCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtEmployeeCode_TextChanged" TabIndex="8">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmployee" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnEmployee_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployeeDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblAgeing" runat="server" Text="Ageing"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbAgeing" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="9">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                        <telerik:RadComboBoxItem Value="30" Text="00:30" />
                                        <telerik:RadComboBoxItem Value="60" Text="1:00" />
                                        <telerik:RadComboBoxItem Value="90" Text="1:30" />
                                        <telerik:RadComboBoxItem Value="120" Text="2:00" />
                                        <telerik:RadComboBoxItem Value="150" Text="2:30" />
                                        <telerik:RadComboBoxItem Value="180" Text="3:00" />
                                        <telerik:RadComboBoxItem Value="210" Text="3:30" />
                                        <telerik:RadComboBoxItem Value="240" Text="4:00" />
                                        <telerik:RadComboBoxItem Value="270" Text="4:30" />
                                        <telerik:RadComboBoxItem Value="300" Text="5:00" />
                                        <telerik:RadComboBoxItem Value="9999" Text="More than 5:00" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDays" runat="server" Text="Pickup Day"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDays" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="10">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text=" " />
                                        <telerik:RadComboBoxItem Value="3" Text="Both" />
                                        <telerik:RadComboBoxItem Value="1" Text="Today" Selected="true" />
                                        <telerik:RadComboBoxItem Value="2" Text="Tomorrow" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPickupAssign" runat="server" Text="Pickup Assign"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPickupAssign" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="10">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="All" />
                                        <telerik:RadComboBoxItem Value="1" Text="Assign" />
                                        <telerik:RadComboBoxItem Value="2" Text="Not Assign" Selected="true" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Pickup Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="10">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="-1" Text="All" />
                                        <telerik:RadComboBoxItem Value="0" Text="Not Done" Selected="true" />
                                        <telerik:RadComboBoxItem Value="1" Text="Done" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo" DropDownWidth="200px" TabIndex="12">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOU" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnManual" runat="server" ForeColor="Blue" Text="Manual PickUp"
                                    ToolTip="Click to Create Manual Entry in PickUp" OnClick="lnkbtnManual_Click"></asp:LinkButton>
                            </td>
                            <td align="right">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="11" />
                            </td>
                            <td align="right" valign="middle">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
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
                    <asp:Label ID="Label2" runat="server" Text="Pickup Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeAdvance" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdPickUp" runat="server" OnNeedDataSource="grdPickUp_NeedDataSource"
                                    OnPreRender="grdPickUp_PreRender" SkinID="Pages_Grid_Without_Height"
                                    OnItemCommand="grdPickUp_ItemCommand" OnItemDataBound="grdPickUp_ItemDataBound"
                                    OnItemCreated="grdPickUp_ItemCreated" Height="400px" GridLines="Both" BorderStyle="Solid" MasterTableView-GridLines="Both" AllowMultiRowEdit="true" TabIndex="12">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="PickUp">
                                        <Excel FileExtension="xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                                runat="server" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                                EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" Visible="false">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridNumericColumn DataField="PickUpID" HeaderText="PickUpID" DataType="System.Int32"
                                                HeaderStyle-Width="250px" UniqueName="PickUpID" Visible="false" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridBoundColumn DataField="PickNo" HeaderText="PickNo" DataType="System.String"
                                                UniqueName="PickNo" HeaderStyle-Font-Bold="false" HeaderStyle-Width="64px" />
                                            <telerik:GridBoundColumn DataField="Code" HeaderText="Code" DataType="System.String"
                                                UniqueName="Code" HeaderStyle-Font-Bold="false" HeaderStyle-Width="100px" Visible="false" />
                                            <telerik:GridNumericColumn DataField="CustomerID" HeaderText="CustomerID" DataType="System.Int32"
                                                HeaderStyle-Width="250px" UniqueName="CustomerID" Visible="false" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridBoundColumn DataField="Customer" HeaderText="Customer" DataType="System.String"
                                                HeaderStyle-Width="250px" UniqueName="Customer" HeaderStyle-Font-Bold="false" Visible="false" />
                                            <telerik:GridNumericColumn DataField="OfficeID" HeaderText="OfficeID" DataType="System.Int32"
                                                HeaderStyle-Width="150px" UniqueName="OfficeID" Visible="false" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridBoundColumn DataField="Office" HeaderText="Office" DataType="System.String"
                                                HeaderStyle-Width="130px" UniqueName="Office" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridNumericColumn DataField="StateID" HeaderText="StateID" DataType="System.Int32"
                                                HeaderStyle-Width="100px" UniqueName="StateID" Visible="false" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="State" HeaderText="State" DataType="System.String"
                                                HeaderStyle-Width="100px" UniqueName="State" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridNumericColumn DataField="CityID" HeaderText="CityID" DataType="System.Int32"
                                                HeaderStyle-Width="100px" UniqueName="CityID" Visible="false" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridBoundColumn DataField="City" HeaderText="City" DataType="System.String"
                                                HeaderStyle-Width="100px" UniqueName="City" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridNumericColumn DataField="StationID" HeaderText="StationID" DataType="System.Int32"
                                                HeaderStyle-Width="100px" UniqueName="StationID" Visible="false" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridBoundColumn DataField="Station" HeaderText="Station" DataType="System.String"
                                                HeaderStyle-Width="100px" UniqueName="Station" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridNumericColumn DataField="AreaID" HeaderText="AreaID" DataType="System.Int32"
                                                HeaderStyle-Width="100px" UniqueName="AreaID" Visible="false" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridBoundColumn DataField="Area" HeaderText="Area" DataType="System.String"
                                                HeaderStyle-Width="110px" UniqueName="Area" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridCheckBoxColumn DataField="Manual" HeaderText="Manual"
                                                DataType="System.Boolean" ItemStyle-Width="52px" HeaderStyle-Width="52px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" ReadOnly="true"
                                                HeaderText="Creation Date Time" HeaderStyle-Width="112px" DataType="System.String"
                                                HeaderStyle-Font-Bold="false" DataFormatString="{0:dd-MM-yyyy hh:mm tt}" />
                                            <telerik:GridBoundColumn DataField="PickUPDatetime" UniqueName="PickUPDatetime"
                                                HeaderText="Pickup Date" HeaderStyle-Width="72px" DataType="System.DateTime" ReadOnly="true"
                                                HeaderStyle-Font-Bold="false" DataFormatString="{0:dd-MM-yyyy hh:mm tt}" />
                                            <%--DataFormatString="{0:dd MMM}"--%>
                                            <telerik:GridBoundColumn DataField="PickUPDatetime1" UniqueName="PickUPDatetime1"
                                                HeaderText="Time" HeaderStyle-Width="72px" DataType="System.DateTime"
                                                HeaderStyle-Font-Bold="false" DataFormatString="{0:hh:mm tt}" />
                                            <telerik:GridCheckBoxColumn DataField="PickUPDone" HeaderText="PickUP Done"
                                                DataType="System.Boolean" ItemStyle-Width="52px" HeaderStyle-Width="52px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridDateTimeColumn DataField="PickUPDoneDatetime" UniqueName="PickUPDoneDatetime" PickerType="DateTimePicker"
                                                HeaderText="PickUp Done Datetime" HeaderStyle-Width="130px" DataType="System.DateTime" DataFormatString="{0:dd-MM-yyyy hh:mm tt}" />
                                            <%--DataFormatString="{0:dd MMM hh:mm tt}"--%>
                                            <telerik:GridBoundColumn DataField="OUDescription" UniqueName="OUDescription"
                                                HeaderText="OU" HeaderStyle-Width="170px" DataType="System.DateTime"
                                                HeaderStyle-Font-Bold="false" />
                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing"
                                                HeaderText="Ageing" HeaderStyle-Width="120px" DataType="System.String"
                                                HeaderStyle-Font-Bold="false" />
                                            <telerik:GridNumericColumn DataField="EmployeeID" HeaderText="EmployeeID" DataType="System.Int32"
                                                HeaderStyle-Width="250px" UniqueName="EmployeeID" Visible="false" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="EmployeeCode" HeaderText="Code" DataType="System.String"
                                                HeaderStyle-Width="250px" UniqueName="EmployeeCode" HeaderStyle-Font-Bold="true" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Employee" HeaderText="Employee" DataType="System.String"
                                                HeaderStyle-Width="146px" UniqueName="Employee#" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="Contact" HeaderText="Contact No" DataType="System.String"
                                                HeaderStyle-Width="127px" UniqueName="Contact" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridTemplateColumn UniqueName="CustomerInFo" HeaderStyle-Width="100px" HeaderText="CustomerInFo"
                                                HeaderStyle-Font-Bold="false" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnCustomerInFo" runat="server" Text="..." OnClick="lnkbtnCustomerInFo_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="ModifedBy" UniqueName="ModifedBy" HeaderText="Modifed By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="126px" Visible="true" />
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
        </div>
        <div>
            <table>
                <tr>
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
                                    <td style="width: 100px; text-align: left;">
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
                    <telerik:RadToolTip ID="tltpDataOffice" Position="TopCenter" Animation="Resize" runat="server"
                        IsClientID="true" ManualClose="true" Skin="Web20" Width="370px" Height="400px"
                        ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                        <asp:Label ID="Label1" runat="server" Text="Address Information" Style="font-weight: bold; color: blue;"></asp:Label>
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
                        <%--   <input type="button" id="btnPrintAddress"  value="Print Address" onclick="PrintAddress();" class="Button" style="display: none;" />--%>

                        <asp:Label ID="lblContact" runat="server" Text="Contact Information" Style="font-weight: bold; color: blue;"></asp:Label>
                        <asp:Button ID="btnSendSMS" runat="server" Text="Send SMS" CssClass="Button" OnClick="btnSendSMS_Click" />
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
                        <%-- <input type="button" id="btnPrintContact" value="Print Contact" onclick="PrintContact();" class="Button" style="display: none;"/>--%>
                    </telerik:RadToolTip>
                </tr>
                <%--<tr>
                    <telerik:RadToolTip ID="tltpManual" Position="TopCenter" Animation="Resize" runat="server"
                        IsClientID="true" ManualClose="true" Skin="Web20" Width="370px" Height="400px"
                        ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                        <Table>
                            <tr>
                                <td>
                                    <asp:Label ID="lblCustomer" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox ID="cmbCustomer" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                        Width="160px" TabIndex="6">
                                    </telerik:RadComboBox>
                                </td>
                            </tr>
                        </Table>
                    </telerik:RadToolTip>
                </tr>--%>
            </table>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server" Visible="false">
                    </asp:Panel>
                </td>
                <td valign="middle" align="right">
                    <asp:Panel ID="Panel1" runat="server">
                        <%--<asp:Button ID="btnManual" runat="server" Text="Manual" CssClass="Operation_Button" Width="45px"
                            OnClick="btnManual_Click" CommandName="Save" ValidationGroup="SavingValidation"
                            TabIndex="13" />--%>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            OnClick="btnSave_Click" CommandName="Save" ValidationGroup="SavingValidation"
                            TabIndex="14" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Cancel" TabIndex="15" />
                        <%-- <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="45px" OnClick="btnRefresh_Click" CommandName="Refresh" TabIndex="20" />--%>
                        <%--<asp:Button ID="btnExport" runat="server" Text="Print" CommandName="Print" CssClass="Operation_Button"
                        OnClick="btnExport_Click" Width="55px"></asp:Button>--%>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text=" " SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <%--<asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>--%>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="btnGetDetails"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <%--<asp:RequiredFieldValidator ID="rqfvEmployee" runat="server" ControlToValidate="txtEmployeeCode" Display="None"
                ErrorMessage="Please Provide Employee Code" Text="*" SetFocusOnError="True" ValidationGroup="btnGetDetails"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
