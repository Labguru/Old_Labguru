<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_PriceList_BulkMapping.aspx.cs" Inherits="DentaSoft.LinkForms.pg_pp_PriceList_BulkMapping"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnExportToExcel") != -1) || (eventArgs.EventTarget.indexOf("btnDownload") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function CheckAll() {
                $(document).ready(function () {

                    $('#cmbPriceList_i0_chkPriceList').click(function (event) {  //on click 
                        
                        if (this.checked) { // check select status
                            
                            $('#cmbPriceList_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbPriceList_DropDown input').removeAttr("checked");
                        }
                    });

                    $('#cmbProduct_i0_chkProduct').click(function (event) {  //on click 
                        if (this.checked) { // check select status
                            $('#cmbProduct_DropDown input').attr("checked", true);

                        } else {
                            $('#cmbProduct_DropDown input').removeAttr("checked");
                        }
                    });

                });
            }

            function onlyDotsAndNumbers(txt, event) {
                var charCode = (event.which) ? event.which : event.keyCode
                if (charCode == 46) {
                    if (txt.value.indexOf(".") < 0)
                        return true;
                    else
                        return false;
                }

                if (txt.value.indexOf(".") > 0) {
                    var txtlen = txt.value.length;
                    var dotpos = txt.value.indexOf(".");
                    if ((txtlen - dotpos) > 2)
                        return false;
                }

                if (charCode > 31 && (charCode < 48 || charCode > 57))
                    return false;

                return true;
            }

            function ExcludeKey_HashAndDollar(txt, e) {
                var keynum
                var keychar
                var numcheck
                // For Internet Explorer
                if (window.event) {
                    keynum = e.keyCode;
                }
                // For Netscape/Firefox/Opera
                else if (e.which) {
                    keynum = e.which;
                }
                keychar = String.fromCharCode(keynum);
                //List of special characters you want to restrict
                if (keychar == "#" || keychar == "|") {
                    return false;
                } else {
                    return true;
                }

                //if (txt.value.indexOf('|') > -1) {                  
                //    alert("Pipe character not allowed to be entered");                 
                //}

                //if (txt.value.indexOf('#') > -1) {

                //    alert("Hash character not allowed to be entered");

                //}

            }

            function FillDropDownTextValues(txt) {

                if (txt.id == 'cmbProduct_i0_txtPrice') {
                    var count = $('#cmbProduct_DropDown input').length;
                    for (i = 1; i < count; i++) {
                        var txtID = 'cmbProduct_i' + i + '_txtPrice';
                        var txtPrice = document.getElementById(txtID);
                        if (txtPrice != null)
                            txtPrice.value = txt.value;
                        else
                            break;
                    }
                }

                if (txt.id == 'cmbProduct_i0_txtRemarks') {
                    var count = $('#cmbProduct_DropDown input').length;
                    for (i = 1; i < count; i++) {
                        var txtID = 'cmbProduct_i' + i + '_txtRemarks';
                        var txtRemarks = document.getElementById(txtID);
                        if (txtRemarks != null)
                            txtRemarks.value = txt.value;
                        else
                            break;
                    }
                }
            }

        </script>
        <style type="text/css">
            /*.demo-container label {
                padding-right: 10px;
                width: 185px;
                display: inline-block;
            }

            .demo-container .RadButton {
                margin-top: 20px;
            }*/


            /** Columns */
            .rcbHeader ul,
            .rcbFooter ul,
            .rcbItem ul,
            .rcbHovered ul,
            .rcbDisabled ul {
                margin: 0;
                padding: 0;
                width: 100%;
                display: inline-block;
                list-style-type: none;
            }

            .exampleRadComboBox.RadComboBoxDropDown .rcbHeader {
                padding: 5px 27px 4px 7px;
            }

            /*.rcbScroll {
                overflow: scroll !important;
                overflow-x: hidden !important;
            }*/

            .col1,
            .col2 {
                margin: 0;
                padding: 0 5px 0 0;
                width: 30%;
                line-height: 14px;
                float: left;
            }
        </style>
    </telerik:RadScriptBlock>
</head>

<body>
    <form id="frmMBulkMappingPriceList" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnExportToExcel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceListType" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExportToExcel">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceListType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnExportToExcel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceListType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnUpdate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnExportToExcel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceListType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnExportToExcel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceListType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbPriceListType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnExportToExcel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceListType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="DivManual" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="DivExcel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="HeaderID" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnExportToExcelError">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDownload">
                    <UpdatedControls>
                       <%-- <telerik:AjaxUpdatedControl ControlID="btnDownload" UpdatePanelRenderMode="Inline" />--%>
                          <telerik:AjaxUpdatedControl ControlID="cmbPriceListUplaodType" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="dtpFromDate" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="dtpToDate" UpdatePanelRenderMode="Inline" />
                        <%--   <telerik:AjaxUpdatedControl ControlID="DivExcel" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnExportToExcel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPriceListType" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                   <telerik:AjaxSetting AjaxControlID="lnkbtnViewErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpImportErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

               

                <telerik:AjaxSetting AjaxControlID="btnExceluploadbtnClear">
                    <UpdatedControls>
                         <telerik:AjaxUpdatedControl ControlID="cmbPriceListUplaodType" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="dtpFromDate" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="dtpToDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PRICELIST MAPPING WITH PRODUCTS" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <%--<div class="demo-container size-narrow">--%>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_2"></td>
                        <td class="TD1_3"></td>
                        <td class="TD1_4"></td>
                        <td class="TD1_5"></td>
                        <td class="TD1_6"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label1" SkinID="RequiredField" runat="server" Text="Type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbType" runat="server" SkinID="Pages_Combo" TabIndex="1" Style="color: Black; font-family: Tahoma; font-size: 11px; width: 200px;"
                                AccessibilityMode="true" AutoPostBack="true" Visible="true" OnSelectedIndexChanged="cmbType_SelectedIndexChanged">
                                <Items>
                                    <telerik:RadComboBoxItem Value="1" Text="Excel" />
                                    <telerik:RadComboBoxItem Value="2" Text="Manual" />
                                </Items>
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPriceListType" runat="server" Text="Price list type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbPriceListType" runat="server" SkinID="Pages_Combo" TabIndex="1"
                                OnSelectedIndexChanged="cmbPriceListType_SelectedIndexChanged" AutoPostBack="true">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvPriceListType" runat="server" ControlToValidate="cmbPriceListType"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>

                        </td>
                    </tr>


                </table>
            </div>
        </div>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="HeaderID" runat="server" Text="Excel Upload" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="Panel1" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="Label7" runat="server" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <div id="DivManual" runat="server" visible="false">
            <%--bob--%>
            <table class="PanelTable">
                <tr>
                    <td class="TD1_1"></td>
                    <td class="TD1_2"></td>
                    <td class="TD1_3"></td>
                    <td class="TD1_4"></td>
                    <td class="TD1_5"></td>
                    <td class="TD1_6"></td>

                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblPriceList" SkinID="RequiredField" runat="server" Text="PriceList Code"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbPriceList" runat="server" DropDownWidth="200px" Height="190px" TabIndex="1" HighlightTemplatedItems="true" MarkFirstMatch="true" OnClientFocus="CheckAll()">
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkPriceList" runat="server" Text='<%# Eval("Code")%>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPriceListID" runat="server" Text='<%# Eval("ID")%>' Visible="false"></asp:Label>
                                        </td>

                                    </tr>
                                </table>
                            </ItemTemplate>
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblProdcut" SkinID="RequiredField" runat="server" Text="Product Code & Price"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbProduct" runat="server" Height="190px" Width="660px"
                            TabIndex="2" DropDownCssClass="exampleRadComboBox" HighlightTemplatedItems="true" MarkFirstMatch="true" OnClientFocus="CheckAll()">
                            <HeaderTemplate>
                                <ul>
                                    <li class="col1">Code</li>
                                    <li class="col2">Price</li>
                                    <li>Remarks</li>
                                </ul>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <ul>
                                    <li class="col1">
                                        <asp:Label ID="lblProductID" runat="server" Text='<%# Eval("ID")%>' Visible="false"></asp:Label>
                                        <asp:CheckBox ID="chkProduct" runat="server" Text='<%# Eval("Code")%>' />

                                    </li>
                                    <li class="col2">
                                        <asp:TextBox ID="txtPrice" runat="server" MaxLength="8" onkeypress="return onlyDotsAndNumbers(this,event)" onblur="FillDropDownTextValues(this)"></asp:TextBox>

                                    </li>
                                    <li class="col3">
                                        <asp:TextBox ID="txtRemarks" runat="server" MaxLength="150" Width="200px" onkeypress="return ExcludeKey_HashAndDollar(this,event)" onblur="FillDropDownTextValues(this)"></asp:TextBox>
                                    </li>
                                </ul>
                            </ItemTemplate>
                        </telerik:RadComboBox>
                    </td>

                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnExportToExcel" runat="server" Text="Export To Excel" CssClass="Button"
                            OnClick="btnExportToExcel_Click" TabIndex="3" />
                    </td>
                </tr>
            </table>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">

                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                CommandName="Save" OnClick="btnSave_Click"
                                TabIndex="3" />

                            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Operation_Button" Width="45px"
                                CommandName="Save" OnClick="btnUpdate_Click"
                                TabIndex="4" />

                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                                Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="5" />

                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="6" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>

        </div>








        <div id="DivExcel" runat="server">
            <table class="PanelTable">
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
                        <asp:Label ID="Label3" runat="server" Text="Upload Type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox ID="cmbPriceListUplaodType" runat="server" SkinID="Pages_Combo" TabIndex="1" ZIndex="50001" Style="color: Black; font-family: Tahoma; font-size: 11px;" 
                            AccessibilityMode="true" AutoPostBack="true" Visible="true">
                            <Items>
                                <telerik:RadComboBoxItem Value="1" Text="Version Update" />
                                <telerik:RadComboBoxItem Value="2" Text="Add Product" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="Label4" runat="server" Text="From Date" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpFromDate" SkinID="Pages_DTP"  runat="server" TabIndex="1"></telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Label ID="Label5" runat="server" Text="To Date" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpToDate" SkinID="Pages_DTP"  runat="server" TabIndex="2"></telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Button ID="btnDownload" runat="server" Text="Download" CssClass="btn_LightBlue" OnClick="btnDownload_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnExceluploadbtnClear" runat="server" Text="Clear" CssClass="btn_LightBlue" OnClick="ExceluploadbtnClear_Click"/>
                    </td>

                </tr>
                <tr>
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">

                        <Triggers>

                            <asp:PostBackTrigger ControlID="btnAttached" />

                        </Triggers>

                        <ContentTemplate>
                          
                            <td>

                                <asp:FileUpload ID="fuBtnUpload" runat="server" />
                            </td>
                            <td></td>
                            <td colspan="2">
                                <asp:Button ID="btnAttached" runat="server" Text="Attach And Save" CssClass="btn_LightBlue" OnClick="btnAttached_Click" />
                            </td>
                        </ContentTemplate>

                    </asp:UpdatePanel>

                    <td colspan="2">
                        <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail"
                            Font-Bold="true" OnClick="lnkbtnViewErrorDetails_Click" Visible="false">
                        </asp:LinkButton>
                    </td>
                </tr>
            </table>
        </div>

        <telerik:RadToolTip ID="tltpImportErrorDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="700px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblHeader" runat="server" SkinID="lblMessage" Text="File upload error details"></asp:Label>
                        <asp:Label ID="lblCount" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnExportToExcelError" runat="server" OnClick="btnExportToExcelError_Click" Text="Export To Excel" CssClass="btn_Red" TabIndex="17" />

                        <telerik:RadGrid ID="grdUploadErrorDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="25px" OnItemCommand="grdUploadErrorDetails_ItemCommand">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcelError" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>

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
                            <asp:ValidationSummary ID="vSummary" runat="server"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
