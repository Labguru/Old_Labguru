<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TDepartment_INOUT2.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TDepartment_INOUT2"
    Theme="MetaCubeSkin" StylesheetTheme="SalesDistributionSkin" EnableEventValidation="false" %>


<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>


    <script type="text/javascript">

        function CheckScanner() {

            var keyupFiredCount = 0;

            function DelayExecution(f, delay) {
                var timer = null;
                return function () {
                    var context = this, args = arguments;

                    clearTimeout(timer);
                    timer = window.setTimeout(function () {
                        f.apply(context, args);
                    },
                    delay || 30);
                };
            }
            $.fn.ConvertToBarcodeTextbox = function () {

                debugger;
                $(this).focus(function () { $(this).select(); $("#lblMessage").html(""); });

                $(this).keydown(function (event) {
                    var keycode = (event.keyCode ? event.keyCode : event.which);

                    if ($(this).val() == '') {
                        keyupFiredCount = 0;
                    }
                    if (keycode == 13) {//enter key
                        //$(".nextcontrol").focus();
                        return false;
                        // event.stopPropagation();
                    }
                });

                $(this).keyup(DelayExecution(function (event) {
                    var keycode = (event.keyCode ? event.keyCode : event.which);
                    keyupFiredCount = keyupFiredCount + 1;
                }));

                $(this).blur(function (event) {
                    debugger;
                    if ($(this).val() == '')
                        return false;

                    if (keyupFiredCount <= 1) {
                        //$(this).focus();
                        //$("#lblMessage").html("<span style='color:green'>Its Scanner! whoa</span>");
                        //$('#btnImpression').click();
                        $($(this).attr('buttonnear')).click();
                    }
                    else {
                        var key_Allowed = checkCookie();
                        if (key_Allowed == "False") {
                            $($(this).attr('buttonnear')).click();
                        }
                        else {
                            $(this).focus();
                            //$("#lblMessage").html("<span style='color:red'>Manual Entry Not Allowed</span>");
                            alert("Manual Entry Not Allowed");
                            $(this).val('');

                            return false;
                        }
                    }

                    keyupFiredCount = 0;
                });
            };
            try {
                debugger;
                $(".barcodeinput").ConvertToBarcodeTextbox();
                //if ($(".barcodeinput").val() == '')
                //    $(".barcodeinput").focus();
                //else
                //    // $(".nextcontrol").focus();
                //    $(".barcodeinput").focus();
            } catch (e) { }


        }

        function getCookie(cname) {
            var name = cname + "=";
            var ca = document.cookie.split(';');
            for (var i = 0; i < ca.length; i++) {
                var c = ca[i];
                while (c.charAt(0) == ' ') {
                    c = c.substring(1);
                }
                if (c.indexOf(name) == 0) {
                    return c.substring(name.length, c.length);
                }
            }
            return "";
        }

        function checkCookie() {
            var key_Allow = getCookie("KeyBoard=KeyBoard");
            if (key_Allow != "") {
                return key_Allow;
            } else {
                return key_Allow;
            }
        }

    </script>
    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function OnResponseEnd_DI(sender, args) {

                var varbtnSave = document.getElementById("btnSave");
                varbtnSave.disabled = false;
            }
        </script>

    </telerik:RadScriptBlock>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            font-size: smaller;
        }

        .button-success {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: smaller;
        }

        .button-Confirm {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: 12px;
        }
    </style>
</head>
<body>
    <form id="frmTDepartmentINOUT" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0" EnablePartialRendering="true">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd_DI" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnRedoCorrection">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDoneBy">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoneBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoneBYID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGivenBy">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtGivenBy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGivenByID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>






        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>

                <td class="Screen_Information" align="left">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DEPARTMENT IN/OUT MOVEMENT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
            </tr>
        </table>

        <asp:Panel ID="pnlTDepartmentINOUT" runat="server">
            <table class="PanelTable" width="100%" border="0">
                <tr>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                </tr>
                <tr style="border: double;">

                    <td>
                        <asp:Label ID="lblDepartment" runat="server" Text="Department" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                    </td>
                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <telerik:RadComboBox SkinID="SD_Combo_WithoutWidth" ID="cmbDepartment" runat="server" TabIndex="1"
                            Width="200px" DropDownWidth="250px">
                        </telerik:RadComboBox>

                    </td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td>
                        <asp:Label ID="lblImpNo" runat="server" Text="Imp. No." Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                    </td>
                    <td>

                        <telerik:RadTextBox ID="txtImpressionNo" runat="server" OnTextChanged="txtImpressionNo_TextChanged" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque"
                            Width="200px" AutoPostBack="true" AutoCompleteType="Disabled"
                            TabIndex="3">
                        </telerik:RadTextBox>
                    </td>
                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="Done By" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDoneBy" runat="server" AutoPostBack="false" AutoCompleteType="Disabled" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque"
                                TabIndex="4" CssClass="barcodeinput" buttonnear="#btnDoneBy" Width="200px">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDoneBYID" runat="server" />
                            <asp:Button OnClick="txtDoneBy_TextChanged" Style="display: none;" runat="server" ID="btnDoneBy" />
                        </td>
                        <td></td>
                        <td></td>
                        <td></td>

                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Given By" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtGivenBy" runat="server" AutoPostBack="false" AutoCompleteType="Disabled" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque"
                                TabIndex="5" CssClass="barcodeinput" buttonnear="#btnGivenBy" Width="200px">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfGivenByID" runat="server" />
                            <asp:Button OnClick="txtGivenBy_TextChanged" Style="display: none;" runat="server" ID="btnGivenBy" />
                        </td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td align="center">

                            <asp:Button ID="btnSave" CssClass="btn_TurGreen" runat="server" OnClick="btnSave_Click"
                                Text="Confirm" TabIndex="6" />
                        </td>
                    </tr>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>

                    <td colspan="12" valign="top">
                        <telerik:RadGrid ID="grdDept" runat="server"
                            SkinID="SD_Grid_Without_Height_DI_new"
                            Height="200px" TabIndex="-1"
                            AllowPaging="false" AllowCustomPaging="false"
                            OnNeedDataSource="grdDept_NeedDataSource"
                            OnPreRender="grdDept_PreRender" OnItemCommand="grdDept_ItemCommand">
                            <ExportSettings FileName="ScannedImpressions">
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None" TableLayout="Auto" Font-Size="Small">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridEditCommandColumn HeaderText="Update" UniqueName="Edit" Visible="false"
                                        ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                        EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="X" ButtonType="ImageButton" HeaderStyle-Font-Size="Small"
                                        HeaderStyle-Width="25px" ImageUrl="../Image/False1.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                    </telerik:GridButtonColumn>
                                    <telerik:GridBoundColumn DataField="Count" UniqueName="Count" HeaderText="No."
                                        HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" DataType="System.String" Visible="false" ReadOnly="true" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Size="Small" />
                                    <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="Imp. No." HeaderStyle-Font-Size="Small"
                                        HeaderStyle-Width="60px" DataType="System.String" Visible="true" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="TypeID" UniqueName="TypeID" HeaderText="TypeID" HeaderStyle-Font-Size="Small"
                                        HeaderStyle-Width="80px" DataType="System.String" Visible="false" />
                                    <telerik:GridBoundColumn DataField="DepartmentID" UniqueName="DepartmentID" HeaderText="DepartmentID" HeaderStyle-Font-Size="Small"
                                        HeaderStyle-Width="80px" DataType="System.String" Visible="false" />
                                    <telerik:GridBoundColumn DataField="UserID" UniqueName="UserID" HeaderText="UserID" HeaderStyle-Font-Size="Small"
                                        HeaderStyle-Width="80px" DataType="System.String" Visible="false" />
                                    <telerik:GridBoundColumn DataField="LocationID" UniqueName="LocationID" HeaderText="LocationID" HeaderStyle-Font-Size="Small"
                                        HeaderStyle-Width="80px" DataType="System.String" Visible="false" />

                                </Columns>
                            </MasterTableView>

                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td colspan="8">
                        <asp:Label ID="lblMessage" runat="server" Style="color: red; font: bold; font-size: large; font-family: 'Times New Roman'; animation: alternate-reverse;"></asp:Label>

                    </td>
                </tr>
            </table>


        </asp:Panel>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnRedoCorrection" OnClick="btnRedoCorrection_Click" Style="display: none;" />
    </form>
</body>
</html>
