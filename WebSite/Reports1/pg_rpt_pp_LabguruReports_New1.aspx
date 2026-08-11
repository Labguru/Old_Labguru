<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_LabguruReports_New1.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_LabguruReports_New" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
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
        //Added Sudhir 
        function buildHtmlTable(selector) {
            var columns = addAllColumnHeaders(myList, selector);

            for (var i = 0; i < myList.length; i++) {
                var row$ = $('<tr/>');
                for (var colIndex = 0; colIndex < columns.length; colIndex++) {
                    var cellValue = myList[i][columns[colIndex]];
                    if (cellValue == null) cellValue = "";
                    row$.append($('<td/>').html(cellValue));
                }
                $(selector).append(row$);
            }
        }

        //End 
        $(document).ready(function () {
            $('#btnGetDetails').click(function () {
                debugger;
                //var varReporttype = document.getElementById('cmbReporttype').value;
                //var varReporttype = document.getElementById("cmbReporttype").selectedIndex;
                var varReporttype = $find('cmbReporttype').get_selectedItem().get_value();
                if (varReporttype == '3999' || varReporttype == '3974') {
                    var varRedoReason = 0;
                    var varDeliveryMode = 0;
                    var varOutAWBNo = '';
                    var varoutgoingcourierid = 0;
                    var varDeliveryBoyEMPID = 0;
                    var varCustomerArea = 0;
                    var varState = 0;
                    var varCity = 0;
                    var varStation = 0;
                }
                else if (varReporttype == '3964') {
                    var varRedoReason = document.getElementById('hdfRedoReason').value == "" ? "0" : document.getElementById('hdfRedoReason').value;
                }
                else if (varReporttype == '3986') {
                    var varDeliveryMode = document.getElementById('cmbDeliveryMode').value == "" ? "0" : document.getElementById('cmbDeliveryMode').value;
                    var varOutAWBNo = document.getElementById('txtOutgoingCourierAWBNo').value == "" ? "" : document.getElementById('txtOutgoingCourierAWBNo').value;
                    var varoutgoingcourierid = document.getElementById('hdfoutgoingcourierid').value == "" ? "0" : document.getElementById('hdfoutgoingcourierid').value;
                    var varDeliveryBoyEMPID = document.getElementById('hdfDeliveryBoyEMPID').value == "" ? "0" : document.getElementById('hdfDeliveryBoyEMPID').value;
                }
                else if (varReporttype == '3165') {
                    var varCustomerArea = $find('cmbCustomerArea').get_selectedItem().get_value();
                    //document.getElementById('cmbCustomerArea').value;
                    var varState = $find('cmbState').get_selectedItem().get_value();
                    //document.getElementById('cmbState').value == null ? "0" : document.getElementById('cmbState').value;
                    var varCity = $find('cmbCity').get_selectedItem().get_value();
                    //document.getElementById('cmbCity').value == null ? "0" : document.getElementById('cmbCity').value;
                    var varStation = $find('cmbStation').get_selectedItem().get_value();
                    //document.getElementById('cmbStation').value == null ? "0" : document.getElementById('cmbStation').value;
                }

                var varCustomerID = document.getElementById('hdfCustomerID').value == "" ? "0" : document.getElementById('hdfCustomerID').value;
                var varRefCustomerID = document.getElementById('hdfRefCustomerID').value == "" ? "0" : document.getElementById('hdfRefCustomerID').value;
                var varCustomerOfficeID = document.getElementById('hdfCustomerOfficeID').value == "" ? "0" : document.getElementById('hdfCustomerOfficeID').value;
                var varDoctorID = document.getElementById('hdfDoctorID').value == "" ? "0" : document.getElementById('hdfDoctorID').value;
                var varFromImpNo = document.getElementById('txtFromImpressionNo').value == "" ? "" : document.getElementById('txtFromImpressionNo').value;
                var varToImpNo = document.getElementById('txtToImpressionNo').value == "" ? "" : document.getElementById('txtToImpressionNo').value;
                var varJobtype = $find('cmbJobtype').get_selectedItem().get_value();
                //document.getElementById('cmbJobtype').value == null ? "" : document.getElementById('cmbJobtype').value;
                var varDiscard = document.getElementById('chkDiscard').value == "on" ? false : document.getElementById('chkDiscard').value;
                var varStartDate = document.getElementById('dtpStartingDate').value == "" ? "" : document.getElementById('dtpStartingDate').value;
                var varEndDate = document.getElementById('dtpEndingDate').value == "" ? "" : document.getElementById('dtpEndingDate').value;
                var varLoginRoleTypeID = document.getElementById('hdfLoginRoleTypeID').value == "" ? "0" : document.getElementById('hdfLoginRoleTypeID').value;
                var varLoginUserID = document.getElementById('hdfLoginUserID').value == "" ? "0" : document.getElementById('hdfLoginUserID').value;
                var varLoginReferenceID = document.getElementById('hdfLoginReferenceID').value == "" ? "0" : document.getElementById('hdfLoginReferenceID').value;
                var varParentCustomerID = document.getElementById('hdfParentCustomerID').value == "" ? "0" : document.getElementById('hdfParentCustomerID').value;
                var varLoginCompanyID = document.getElementById('hdfLoginCompanyID').value == "" ? "0" : document.getElementById('hdfLoginCompanyID').value;
                var varSelOU = document.getElementById('cmbOU').value == "" ? "0" : document.getElementById('cmbOU').value;
                var varLoginOrganizationUnitID = document.getElementById('hdfLoginOrganizationUnitID').value == "" ? "0" : document.getElementById('hdfLoginOrganizationUnitID').value;
                var varThirdPartylab = document.getElementById('cmbThirdPartylab').value == "" ? "0" : document.getElementById('cmbThirdPartylab').value;

                var product = {
                    varReporttype: varReporttype,
                    varCustomerArea: varCustomerArea,
                    varCustomerID: varCustomerID,
                    varRefCustomerID: varRefCustomerID,
                    varCustomerOfficeID: varCustomerOfficeID,
                    varDoctorID: varDoctorID,
                    varFromImpressionNo: varFromImpNo,
                    varToImpressionNo: varToImpNo,
                    varJobtype: varJobtype,
                    varDiscard: varDiscard,
                    varRedoReason: varRedoReason,
                    varDeliveryMode: varDeliveryMode,
                    varOutgoingCourierAWBNo: varOutAWBNo,
                    varoutgoingcourierid: varoutgoingcourierid,
                    varDeliveryBoyEMPID: varDeliveryBoyEMPID,
                    varStartingDate: varStartDate,
                    varEndingDate: varEndDate,
                    varLoginRoleTypeID: varLoginRoleTypeID,
                    varLoginUserID: varLoginUserID,
                    varLoginReferenceID: varLoginReferenceID,
                    varParentCustomerID: varParentCustomerID,
                    varLoginCompanyID: varLoginCompanyID,
                    varSelectedOU: varSelOU,
                    varLoginOrganizationUnitID: varLoginOrganizationUnitID,
                    varState: varState,
                    varCity: varCity,
                    varStation: varStation,
                    varThirdPartylab: varThirdPartylab
                }

                $.ajax({
                    type: "POST",
                    url: "pg_rpt_pp_LabguruReports_New.aspx/BindDatatable",
                    data: JSON.stringify(product),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        debugger;
                        //

                        var col = [];
                        var objects = JSON.stringify(data.d);
                        var obj1 = jQuery.parseJSON(data.d);
                        var con = console.log(obj1);
                        var table = document.createElement("table");

                        table.border = "1";
                        //var tr = table.insertRow(-1);
                        col = obj1.Table[0]["ColumnName"].split(",");

                        //////////////Header Part////////////////////////
                        var tr = document.createElement("tr");      // TABLE NEW ROW

                        for (var i = 0; i < col.length; i++) {
                            var th = document.createElement("th");      // TABLE HEADER.
                            th.innerHTML = col[i];
                            tr.appendChild(th);
                            th.innerHTML += th.innerHTML;
                        }
                        table.appendChild(tr);
                        //////////////Header Part////////////////////////
                        for (var i = 0; i < obj1.Table.length; i++) {
                            tr = table.insertRow(-1);
                            for (var j = 0; j < col.length; j++) {
                                var tabCell = tr.insertCell(-1);
                                tabCell.innerHTML = obj1.Table[i][col[j]];
                            }
                            tr.appendChild(tabCell);
                        }
                        var divContainer = document.getElementById("showData");
                        divContainer.innerHTML = "";
                        divContainer.appendChild(table);
                    },
                    failure: function (response) {
                        alert(response.d);
                    },
                    error: function (xhr, error, response) {
                        debugger;
                        alert(xhr.response);
                    }
                });
            })
        });

        function addAllColumnHeaders(myList, selector) {
            debugger;
            var columnSet = [];
            var headerTr$ = $('<tr/>');

            for (var i = 0; i < myList.length; i++) {
                var rowHash = myList[i];
                for (var key in rowHash) {
                    if ($.inArray(key, columnSet) == -1) {
                        columnSet.push(key);
                        headerTr$.append($('<th/>').html(key));
                    }
                }
            }
            $(selector).append(headerTr$);

            return columnSet;
        }

    </script>
</head>
<body>
    <form id="frmLabguruReports" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlLabguruReports" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSeachCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReporttype">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbState" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtParentCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgParentCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerOfficeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDoctorCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDoctorCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerAreaCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreaCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerAreaID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRedoReasonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRedoReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRedoReasonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRedoReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRedoReasonDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOutgoingcourier">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfoutgoingcourierid" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutgoingcourier" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutgoingdescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCourier">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfoutgoingcourierid" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutgoingcourier" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOutgoingdescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDeliveryBoyEMPCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDeliveryBoyEMPID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMPCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMP" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDeliveryBoyEMP">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDeliveryBoyEMPID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMPCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyEMP" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbState">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlLabguruReports" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerArea" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomerArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlLabguruReports" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCity">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlLabguruReports" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="LABGURU REPORT" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlLabguruReports" runat="server">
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
                                <asp:Label ID="lblreporttype" runat="server" Text="Report type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbReporttype" runat="server" TabIndex="1"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbReporttype_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="3999" Text="Job Entry Register" Selected="true" />
                                        <telerik:RadComboBoxItem Value="3964" Text="Redo Job Register" />
                                        <telerik:RadComboBoxItem Value="3040" Text="Correction Job Register" />
                                        <telerik:RadComboBoxItem Value="3986" Text="Job Delivery Register" />
                                        <telerik:RadComboBoxItem Value="3974" Text="Pending Jobs" />
                                        <telerik:RadComboBoxItem Value="3143" Text="Courier Register" />
                                        <telerik:RadComboBoxItem Value="3969" Text="Turn Around Days" />
                                        <telerik:RadComboBoxItem Value="3046" Text="Invalid JobEntry For Invoice" />
                                        <telerik:RadComboBoxItem Value="3165" Text="Job Dispatch" />
                                        <telerik:RadComboBoxItem Value="3084" Text="Collect New Job" />
                                        <telerik:RadComboBoxItem Value="9005" Text="Query Registration" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkDataFromAllCustomers" runat="server" Text="Show data from all customers" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerArea" runat="server" Text="Customer area" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerAreaCode" runat="server" SkinID="Pages_Text_Mid" Visible="false"
                                    AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="3" OnTextChanged="txtCustomerAreaCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerAreaCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomerAreaCode_Click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfCustomerAreaID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerArea" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOU" runat="server" DropDownWidth="200px" TabIndex="12" SkinID="Pages_Combo_WithoutWidth" Width="150px">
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
                            <td>
                                <asp:Label ID="lblParentCustomerCode" runat="server" Text="Parent customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtParentCustomerCode" runat="server"
                                    TabIndex="12" AutoPostBack="true" OnTextChanged="txtParentCustomerCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgParentCustomerCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgParentCustomerCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtParentDescription" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfParentCustomerID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                <%--Sudhir--%>
                                <asp:HiddenField ID="hdfLoginRoleTypeID" runat="server" />
                                <asp:HiddenField ID="hdfLoginUserID" runat="server" />
                                <asp:HiddenField ID="hdfLoginReferenceID" runat="server" />
                                <asp:HiddenField ID="hdfLoginCompanyID" runat="server" />
                                <asp:HiddenField ID="hdfLoginOrganizationUnitID" runat="server" />
                                <%--End Sudhir--%>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblRefCustomer" runat="server" Text="Ref. customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefCustomerCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" TabIndex="5" OnTextChanged="txtRefCustomerCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRefCustomerCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnRefCustomerCode_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfRefCustomerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtRefCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerOffice" runat="server" Text="Cust. office"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerOfficeCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerOfficeCode_TextChanged"
                                    TabIndex="6">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerOffice" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomerOffice_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerOfficeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerOffice" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDoctor" runat="server" Text="Doctor"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDoctorCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" TabIndex="7" OnTextChanged="txtDoctorCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDoctorCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnDoctorCode_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfDoctorID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblThirdPartylab" runat="server" Text="Third Party Lab"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbThirdPartylab" SkinID="Pages_Combo" TabIndex="4"
                                    runat="server" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFromImpressionNo" runat="server" Text="From imp. no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtFromImpressionNo" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="8">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblToImpressionNo" runat="server" Text="To imp. no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtToImpressionNo" runat="server" SkinID="Pages_Text_Withoutwidth" Width="162px"
                                    AutoCompleteType="Disabled" TabIndex="9">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblJobtype" runat="server" Text="Job type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbJobtype" runat="server" TabIndex="10">
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkDiscard" runat="server" Text="Search discard only" />
                            </td>
                        </tr>
                        <tr id="tr1" runat="server">
                            <td>
                                <asp:Label ID="lblRedoReasonCode" runat="server" Text="Redo reason"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtRedoReasonCode" runat="server"
                                    TabIndex="11" AutoPostBack="true" OnTextChanged="txtRedoReasonCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRedoReasonCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnRedoReasonCode_Click" />
                                <asp:HiddenField ID="hdfRedoReason" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtRedoReasonDescription"
                                    runat="server">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr id="tr2" runat="server">
                            <td>
                                <asp:Label ID="lblDeliveryMode" runat="server" Text="Delivery mode"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDeliveryMode" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbDeliveryMode_SelectedIndexChanged" TabIndex="12">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOutgoingCourierAWBNo" runat="server" Text="Tracking no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Withoutwidth" ID="txtOutgoingCourierAWBNo" runat="server" Width="155px"
                                    AutoCompleteType="Disabled" TabIndex="13">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr id="tr3" runat="server">
                            <td>
                                <asp:Label ID="lblOutgoingcourier" runat="server" Text="Out. courier"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOutgoingcourier" runat="server"
                                    OnTextChanged="txtOutgoingcourier_TextChanged" AutoPostBack="true" TabIndex="14"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCourier" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCourier_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfoutgoingcourierid" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOutgoingdescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDeliveryBoyEMP" runat="server" Text="Delivery person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDeliveryBoyEMPCode" runat="server"
                                    OnTextChanged="txtDeliveryBoyEMPCode_TextChanged" AutoPostBack="true" TabIndex="15"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDeliveryBoyEMP" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnDeliveryBoyEMP_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfDeliveryBoyEMPID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDeliveryBoyEMP" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr id="tr4" runat="server">
                            <td>
                                <asp:Label ID="lblSalesState" runat="server" Text="State"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbState" runat="server" TabIndex="2" AutoPostBack="true" OnSelectedIndexChanged="cmbState_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="City"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCity" runat="server" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="cmbCity_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Station"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStation" runat="server" TabIndex="4">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Cust. Area"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomerArea" runat="server" TabIndex="5" AutoPostBack="true" OnSelectedIndexChanged="cmbCustomerArea_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    Text="Duration" TextAlign="Right" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TabIndex="16" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDuration" runat="server" TabIndex="17"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    Text="Custom range" TextAlign="Right" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TabIndex="18" />
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="19">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="And"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="20">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <%--<asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="21" />--%>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                    ValidationGroup="GetValidation" TabIndex="21" />

                            </td>
                            <td>
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Button"
                                    OnClick="btnClear_Click" TabIndex="22" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Case Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
            </div>
        </div>
        <div id="showData"></div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />

        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />

    </form>
</body>
</html>
