<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MCustomer_BranchInformation.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MCustomer_BranchInformation" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <style type="text/css">
        .blue {
            margin-left: 380px;
            display: inline-block;
            padding: 6px 10px;
            font-size: 13px;
            cursor: pointer;
            text-align: center;
            text-decoration: none;
            outline: none;
            color: #fff;
            border: none;
            border-radius: 8px;
            background-color: #5098bd;
            box-shadow: 0 2px 6px 0 rgb(0 0 0 / 20%), 0 3px 2px 0 rgb(0 0 0 / 19%);
        }
    </style>


    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">



            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_Doctor_Preference(varViewPref, varCustomerID, varCustomerBranchID, varDoctorID) {
                var oWnd = radopen("../Portal/pg_pp_Preferences.aspx?ViewPref=" + varViewPref + "&CustomerID=" + varCustomerID + " &CustomerBranchID=" + varCustomerBranchID + " &DoctorID=" + varDoctorID, "RadWindow1");
                oWnd.Center();
            }

            function Open_Entry_Preference(varViewPref, varCustomerID, varCustomerBranchID, varDoctorID) {

                var oWnd = radopen("../LinkForms/pg_pp_TJobEntry_Preference.aspx?ViewPref=" + varViewPref + "&CustomerID=" + varCustomerID + " &CustomerBranchID=" + varCustomerBranchID + " &DoctorID=" + varDoctorID, "RadWindow1");
                oWnd.Center();
            }
            function Open_Branch_ZoneMapping(varCustomerBranchID, varCustomerBranchCode, varCustomerBranchDescription) {
                debugger;
                //   var oWnd = GetRadWindow().get_windowManager().open("../LinkForms/pg_pp_MCustomer_Branch_ZoneMapping.aspx?CustomerBranchID=" + varCustomerBranchID + "&Code=" + varCustomerBranchCode + "&Description=" + varCustomerBranchDescription, "rdWinLinkPage");
                var oWnd = radopen("../LinkForms/pg_pp_MCustomer_Branch_ZoneMapping.aspx?CustomerBranchID=" + varCustomerBranchID + "&Code=" + varCustomerBranchCode + "&Description=" + varCustomerBranchDescription, "rdWinLinkPage1");
                oWnd.Center();
                //  ClientShow(oWnd);
            }

            function CheckNo(value) {
                debugger;
                if (value.name == 'grdTaxInformation_ctl00_ctl04_txtCharValue_text') {
                    var masterTable = $find("<%= grdTaxInformation.ClientID %>").get_masterTableView();
                    var item1 = $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[0];
                    var item2 = $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6];

                    var PanNo = item1.value.substring(2, 12);
                    if (item1.value != "") {
                        if (item1.value.length != 15) {
                            alert('GST No Lenght Should Be 15 character');
                            item1.focus();
                            item1.value = "";
                            item2.value = "";
                            return false;
                        }
                        if (item1.value.length == 15) {
                            item2.focus();
                            item2.value = PanNo;
                            $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].disabled = true;
                        }
                        else {
                            $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].value = "";
                            item2.focus();
                            $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].disabled = false;
                        }

                    }
                    else {
                        $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].value = "";
                        item2.focus();
                        $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].disabled = false;
                    }
                }
                if (value.name == 'grdTaxInformation_ctl00_ctl06_txtCharValue_text') {
                    var masterTable = $find("<%= grdTaxInformation.ClientID %>").get_masterTableView();
                    var item1 = $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[0];
                    var item2 = $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6];
                    if (item2.value.length != 10) {
                        alert('PAN No Lenght Should Be 10 character');
                        item2.focus();
                        item2.value = "";
                        return false;
                    }
                }
            }
            function ValidateCustomerSupportNo() {
                debugger;
                var vartxtCustomerSupportNo = $find("<%= txtCustomerSupportNo.ClientID%>").get_value();
                //var phoneRGEX = /^(\d{4},)*\d{4}$/;
                //var phoneRGEX = /^[0-9]+$/;
                var phoneRGEX = /^\d{4}$/;
                var Result = phoneRGEX.test(vartxtCustomerSupportNo);
                //alert(Result);
                if (vartxtCustomerSupportNo != "") {
                    if (!Result) {
                        alert('Please Enter 4 digit number ');
                        $find("<%= txtCustomerSupportNo.ClientID%>").focus();
                        $find("<%=txtCustomerSupportNo.ClientID%>").clear();
                        return false;
                    }
                }

                //var charValue = String.fromCharCode(e.keyCode)
                //    , valid = /^[0-9]+$/.test(charValue);

                //if (!valid) {
                //    e.preventDefault();
                //}

            }
            function ValidateTechnicalSupportNo() {
                debugger;
                var vartxtTechnicalSupportNo = $find("<%= txtTechnicalSupportNo.ClientID%>").get_value();
                var phoneRGEX = /^(\d{10},)*\d{10}$/;
                var Result = phoneRGEX.test(vartxtTechnicalSupportNo);
                if (vartxtTechnicalSupportNo != "") {
                    if (!Result) {
                        alert('Please Enter 10 digit comma separated number ');
                        $find("<%= txtTechnicalSupportNo.ClientID%>").focus();
                        $find("<%=txtTechnicalSupportNo.ClientID%>").clear();
                        return false;
                    }
                }

            }

            function ValidateEmail() {
                debugger;
                var email = $find("<%= txtHeartlandEmailID.ClientID%>").get_value();
                var regex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
                var IsValid = regex.test(email);

                if (!IsValid) {
                    alert('Please Enter Valid Email ID ');
                    $find("<%= txtHeartlandEmailID.ClientID%>").focus();
                    $find("<%= txtHeartlandEmailID.ClientID%>").clear();
                    return false;
                }
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMBranchinformation" defaultbutton="btnrdwinClose" runat="server">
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
                        <telerik:AjaxUpdatedControl ControlID="grdUserMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbWarrantyCardType" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDoctorInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdDoctorInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpAlignerPref" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDoctor_AI" />

                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="ckhBilling_Shiiping_Different">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="ckhBilling_Shiiping_Different" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbGSTState" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblGSTState" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCalendarID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCalendarID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnBranch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlBranchInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerareacode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerareaID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerareacode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerareadescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerarea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerareaID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerareacode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerareadescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPayTermCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPayTerm">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPayTermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTerm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGroupTCDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnGroupTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPriceListCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPriceList">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCurrency">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceListID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUserMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdUserMapping">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdUserMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkMapUser">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnZoneBranchMapping">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnZoneBranchMapping" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdContactInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdContactInformation" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpDoctor_AI">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDoctor_AI" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpOfficeAI">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpOfficeAI" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnDoctor">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnDoctor" />
                        <%--  <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdDoctorInfo" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDoctor_AI" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnOfficeAI">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lnkbtnOfficeAI" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpOfficeAI" />
                    </UpdatedControls>
                </telerik:AjaxSetting>





            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%----------------------------------ajax ends here----------------------------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="OFFICE INFORMATION" CssClass="Screen_HeaderInformation"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%------------------------------------------pnlBranchInfo-----------------------------------------------------------%>
        <div class="Control_Holder_Head">
            <asp:Panel ID="pnlBranchInfo" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1"></td>
                        <td class="TD3"></td>
                        <td class="TD4"></td>
                        <td class="TD5"></td>
                        <td class="TD6"></td>
                        <td class="TD1"></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" TabIndex="1" runat="server" SkinID="Pages_Text_Mid"
                                OnTextChanged="txtCustomerCode_TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomer_Click" Visible="false" />
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            <asp:HiddenField ID="hdfCalendarID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblBranchcode" runat="server" Text="Office code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Pages_Text_Mid" TabIndex="2">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnBranch_Click" />
                            <asp:HiddenField ID="hdfBranchID" runat="server" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkHeadOffice" runat="server" TabIndex="3" Text="Head office" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkIsdeactivate" runat="server" TabIndex="4" Text="Deactivate" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" SkinID="RequiredAndUniqueField" Text="Description"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtBranchDescription" runat="server" SkinID="Pages_Text_Withoutwidth"
                                AutoCompleteType="Disabled" TabIndex="5" Width="91%">
                            </telerik:RadTextBox>
                        </td>

                        <td></td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lbllegacy" runat="server" SkinID="RequiredField" Text="Legacy"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtlegacy" runat="server" AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" TabIndex="6" Width="91%">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblTechnicalSupportNo" runat="server" Text="Technical Support No." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtTechnicalSupportNo" runat="server" AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" TabIndex="8" Width="91%"
                                onchange="ValidateTechnicalSupportNo()">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblCustomersareacode" runat="server" SkinID="RequiredField" Text="Sales area" Visible="true"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerareacode" runat="server" AutoPostBack="true" OnTextChanged="txtCustomerareacode_TextChanged" SkinID="Pages_Text_Mid" TabIndex="8" Visible="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerarea" runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnCustomerarea_Click" TabIndex="-1" Visible="true" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerareadescription" runat="server" AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_WidthoutWidth" TabIndex="-1" Visible="true" Width="380px">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerareaID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>

                        <td>
                            <asp:Label ID="lblContactPerson" runat="server" Text="Contact person"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtContactperson" runat="server" AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" TabIndex="8">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblWarrantyCard" runat="server" Text="Warranty Card Preference" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="220px" ID="cmbWarrantyCardType" runat="server" TabIndex="9">
                            </telerik:RadComboBox>
                        </td>

                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Billing & Shiiping add. Diff.?"></asp:Label>
                        </td>

                        <td>

                            <asp:CheckBox ID="ckhBilling_Shiiping_Different" runat="server" TabIndex="10" Text=""
                                AutoPostBack="true" OnCheckedChanged="ckhBilling_Shiiping_Different_CheckedChanged" />

                        </td>
                        <td>
                            <asp:Label ID="lblGSTState" runat="server" Text="GST State"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="220px" ID="cmbGSTState" runat="server" TabIndex="11">
                            </telerik:RadComboBox>
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td valign="top">
                            <asp:Label ID="lblParticular" runat="server" Text="Particulars"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtParticular" runat="server" SkinID="Pages_Text" TabIndex="11" Width="91%">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblCustomerSupportNo" runat="server" Text="Extension No."></asp:Label>
                            <%--<asp:Label ID="Label6" runat="server" Text="Customer Support No."></asp:Label>--%>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerSupportNo" runat="server" AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" TabIndex="8" Width="12%" onchange="ValidateCustomerSupportNo()">
                            </telerik:RadTextBox>
                        </td>

                        <td>
                            <asp:Label ID="Label6" runat="server" Text="Cost Center (For Heartland Customers)"></asp:Label>
                        </td>
                         <td>
                            <telerik:RadTextBox ID="txtCostCenter" runat="server"  TabIndex="12" Width="115px" MaxLength="15" >
                            </telerik:RadTextBox>
                        </td>

                        <td>
                            <asp:Label ID="Label8" runat="server" Text="Business Unit (For Heartland Customers)"></asp:Label>
                        </td>
                         <td>
                            <telerik:RadTextBox ID="txtBusinessUnit" runat="server" TabIndex="13" Width="115px" MaxLength="15">
                            </telerik:RadTextBox>
                        </td>
                        
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblHeartlandOfficeID" runat="server" Text="Office ID (For Heartland Customers)"></asp:Label>
                        </td>
                         <td>
                            <telerik:RadNumericTextBox ID="txtHeartlandOfficeID" runat="server" TabIndex="14" Width="115px" MaxLength="10" DataType="System.Int32"
                                Type="Number" NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="" MinValue="0">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblHeartlandEmailID" runat="server" Text="Email ID (For Heartland Customers)"></asp:Label>
                        </td>
                         <td>
                            <telerik:RadTextBox ID="txtHeartlandEmailID" runat="server" TabIndex="15" Width="200px" onchange="ValidateEmail()">
                            </telerik:RadTextBox>
                        </td>
                    </tr>

                </table>
            </asp:Panel>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Address & Contact Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadTabStrip ID="rdtabDetailInformation" runat="server" MultiPageID="rdmulpageDetailInformation"
                                SkinID="Pages_RadTabStrip" SelectedIndex="0">
                                <Tabs>
                                    <telerik:RadTab Text="Address Information" PageViewID="pgvAddressClass">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Contact Information" PageViewID="pgvContactClass">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Tax Information" PageViewID="pgvTaxClass">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Doctor Information" PageViewID="pgvDoctorInfo">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Group User Mapping" PageViewID="pgvUserMapping">
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Sales Information" PageViewID="pgvCustInfo">
                                    </telerik:RadTab>
                                </Tabs>
                            </telerik:RadTabStrip>
                            <telerik:RadMultiPage ID="rdmulpageDetailInformation" runat="server" SelectedIndex="0"
                                Height="300px" SkinID="Pages_MultiPage">
                                <telerik:RadPageView ID="pgvAddressClass" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAddressclass" runat="server" Text="Address template"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                                    TabIndex="12" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="700px">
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
                                                                    <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblAddressclassDescription" runat="server" Text="Description"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtAddressClassDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnAddressClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                    OnClick="imgbtnAddressClassCancel_OnClick" TabIndex="9" />
                                                <asp:ImageButton ID="imgbtnAddressClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                                    OnClick="imgbtnAddressClassConfirm_OnClick" TabIndex="8" />
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdAddressInformation" runat="server" OnNeedDataSource="grdAddressInformation_NeedDataSource"
                                        OnPreRender="grdAddressInformation_PreRender" OnItemDataBound="grdAddressInformation_ItemDataBound"
                                        AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="200px" TabIndex="13">
                                        <MasterTableView>
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                    HeaderStyle-Width="250px" DataType="System.String">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                        <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                            runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                            Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                            Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                            IncrementSettings-InterceptMouseWheel="false">
                                                        </telerik:RadNumericTextBox>
                                                        <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadDatePicker>
                                                        <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadComboBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                                    HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                    Visible="false" />
                                                <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                    UniqueName="AttributeFormatTypeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                                    UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                    UniqueName="AttributeValidRangeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                    UniqueName="ClassDetailInformationID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                    UniqueName="ClassManagementID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                    UniqueName="ClassAttributeID" Visible="false" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgvContactClass" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblContactClassCode" runat="server" Text="Contact template"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox ID="cmbContact" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbContact_SelectedIndexChanged"
                                                    SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="700px" TabIndex="14">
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
                                            </td>
                                            <td>
                                                <asp:Label ID="lblContactClassDescription" runat="server" Text="Description"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtContactClassDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnContactClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                    OnClick="imgbtnContactClassCancel_OnClick " TabIndex="14" />
                                                <asp:ImageButton ID="imgbtnContactClassConfirm" runat="server" ImageUrl="../Image/AddRecord.gif"
                                                    OnClick="imgbtnContactClassConfirm_OnClick" TabIndex="13" />
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdContactInformation" runat="server" OnNeedDataSource="grdContactInformation_NeedDataSource"
                                        OnPreRender="grdContactInformation_PreRender" OnItemDataBound="grdContactInformation_ItemDataBound" OnItemCreated="grdContactInformation_ItemCreated"
                                        AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="200px" TabIndex="15">
                                        <MasterTableView>
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                    HeaderStyle-Width="250px" DataType="System.String">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadTextBox>
                                                        <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                            runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                            Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                            SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="false">
                                                        </telerik:RadNumericTextBox>
                                                        <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadDatePicker>
                                                        <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadComboBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                                    HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false">
                                                        </telerik:RadTextBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                    Visible="false" />
                                                <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                    UniqueName="AttributeFormatTypeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                                    UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                    UniqueName="AttributeValidRangeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                    UniqueName="ClassDetailInformationID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                    UniqueName="ClassManagementID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                    UniqueName="ClassAttributeID" Visible="false" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgvTaxClass" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTaxclass" runat="server" Text="Tax template"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox ID="cmbTax" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbTax_SelectedIndexChanged"
                                                    SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                    DropDownWidth="700px" TabIndex="17">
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
                                                                    <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTaxclassDescription" runat="server" Text="Description"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtTaxClassDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnTaxClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                    OnClick="imgbtnTaxClassCancel_OnClick" TabIndex="19" />
                                                <asp:ImageButton ID="imgbtnTaxClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                                    OnClick="imgbtnTaxClassConfirm_OnClick" TabIndex="18" />
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdTaxInformation" runat="server" OnNeedDataSource="grdTaxInformation_NeedDataSource"
                                        OnPreRender="grdTaxInformation_PreRender" OnItemDataBound="grdTaxInformation_ItemDataBound"
                                        AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                        Height="200px" TabIndex="20">
                                        <MasterTableView>
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                    DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                                    HeaderStyle-Width="250px" DataType="System.String">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll" onchange="CheckNo(this)">
                                                            <%--<ClientEvents OnValueChanging="CheckNo(this.value)" />--%>
                                                        </telerik:RadTextBox>
                                                        <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                            runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                            Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                            Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                            IncrementSettings-InterceptMouseWheel="false">
                                                        </telerik:RadNumericTextBox>
                                                        <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadDatePicker>
                                                        <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%">
                                                        </telerik:RadComboBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                                    HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                    <EditItemTemplate>
                                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                                    DataType="System.String" HeaderStyle-Width="250px">
                                                    <EditItemTemplate>
                                                        <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                            EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                                        </telerik:RadTextBox>
                                                    </EditItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                                    Visible="false" />
                                                <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                                    UniqueName="AttributeFormatTypeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                                    Visible="false" />
                                                <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                                    UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                                    UniqueName="AttributeValidRangeID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                                    UniqueName="ClassDetailInformationID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                                    UniqueName="ClassManagementID" Visible="false" />
                                                <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                                    UniqueName="ClassAttributeID" Visible="false" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="pgvDoctorInfo" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <telerik:RadGrid ID="grdDoctorInfo" runat="server" SkinID="Pages_Grid_Without_Height"
                                        OnPreRender="grdDoctorInfo_PreRender" OnNeedDataSource="grdDoctorInfo_NeedDataSource"
                                        OnItemCommand="grdDoctorInfo_ItemCommand" OnItemDataBound="grdDoctorInfo_ItemDataBound"
                                        Height="240px" OnItemCreated="grdDoctorInfo_ItemCreated">
                                        <MasterTableView CommandItemDisplay="Top">
                                            <CommandItemTemplate>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    onkeydown="AddNewRow(grdDoctorInfo)" TabIndex="20">
                                                </asp:LinkButton>
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblFixedColumnText" Text="Selected Doctor : " runat="server" SkinID="No_Skin"></asp:Label>
                                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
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
                                                <telerik:GridNumericColumn DataField="DoctorID" UniqueName="DoctorID" HeaderText="DoctorID"
                                                    DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                                    ReadOnly="true" />
                                                <telerik:GridNumericColumn DataField="CustomerBranchID" UniqueName="CustomerBranchID"
                                                    Visible="false" NumericType="Number" DataType="System.Int32" />
                                                <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" HeaderStyle-Width="150px"
                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                    Visible="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="Description" UniqueName="Description#" HeaderText="Description"
                                                    HeaderStyle-Width="300px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn DataField="Description1" UniqueName="Description1" HeaderText="Description (Org. Lang.)"
                                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String">
                                                </telerik:GridBoundColumn>

                                                <telerik:GridNumericColumn DataField="MobileNo" UniqueName="MobileNo" HeaderText="Mobile No"
                                                    DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" MaxLength="10">
                                                </telerik:GridNumericColumn>
                                                <telerik:GridBoundColumn DataField="EmailID" UniqueName="EmailID" HeaderText="Email ID"
                                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String">
                                                </telerik:GridBoundColumn>
                                                 <telerik:GridBoundColumn DataField="LicenseNumber" UniqueName="LicenseNumber" HeaderText="License Number/Registration Number"
                                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridNumericColumn DataField="AssignedCustomerNo" UniqueName="AssignedCustomerNo" HeaderText="Assigned Customer Support No."
                                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.Int32" MaxLength="12">
                                                </telerik:GridNumericColumn>
                                                <%--      <telerik:GridBoundColumn DataField="EmailID" UniqueName="EmailID" HeaderText="Doctor"
                                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                    DataType="System.String">
                                                </telerik:GridBoundColumn>--%>
                                                <telerik:GridTemplateColumn UniqueName="CustomerBranchID" HeaderStyle-Width="80px" HeaderText="Additional Information"
                                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle">
                                                    <ItemTemplate>
                                                        <asp:LinkButton Text="AI" ID="lnkbtnDoctor_AI" runat="server" OnClick="lnkbtnDoctor_AI_Click"
                                                            ForeColor="Blue"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridCheckBoxColumn DataField="IsImportant" HeaderText="IsImportant" HeaderStyle-Width="100px"
                                                    UniqueName="IsImportant" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />

                                                <telerik:GridTemplateColumn HeaderStyle-Width="1250px" HeaderText="Do Not Allow Case Queries"
                                                    DataField="QueryNotAllowed" UniqueName="QueryNotAllowed"
                                                    DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <table width="100%">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblImpNotClear" Text="Imp. Not Clear" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblMargin" Text="Margin" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblOcclusalClearance" Text="Occlusal Clearance" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblImplantPartsNeeded" Text="Implant Parts Needed" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblPathOfInsertionUndercut" Text="Path Of Insertion Undercut" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblShade" Text="Shade" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblStumpShade" Text="Stump Shade" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblRedoReason" Text="Redo Reason" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblPhotosRequired" Text="Photos Required" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblConfirmPrep" Text="Confirm Prep" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblConfirmBiteReg" Text="Confirm Bite Reg." runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblBiteRegNeeded" Text="Bite Reg. Needed" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr align="center">
                                                                <td align="center">
                                                                    <asp:CheckBox ID="ImpNotClear" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("ImpNotClear")).Equals(""))?Boolean.Parse("false"): Eval("ImpNotClear") %>' />
                                                                </td>
                                                                <td align="center">
                                                                    <asp:CheckBox ID="Margin" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("Margin")).Equals(""))?Boolean.Parse("false"): Eval("Margin") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="OcclusalClearance" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("OcclusalClearance")).Equals(""))?Boolean.Parse("false"): Eval("OcclusalClearance") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="ImplantPartsNeeded" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("ImplantPartsNeeded")).Equals(""))?Boolean.Parse("false"): Eval("ImplantPartsNeeded") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="PathOfInsertionUndercut" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("PathOfInsertionUndercut")).Equals(""))?Boolean.Parse("false"): Eval("PathOfInsertionUndercut") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="Shade" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("Shade")).Equals(""))?Boolean.Parse("false"): Eval("Shade") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="StumpShade" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("StumpShade")).Equals(""))?Boolean.Parse("false"): Eval("StumpShade") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="RedoReason" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("RedoReason")).Equals(""))?Boolean.Parse("false"): Eval("RedoReason") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="PhotosRequired" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("PhotosRequired")).Equals(""))?Boolean.Parse("false"): Eval("PhotosRequired") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="ConfirmPrep" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("ConfirmPrep")).Equals(""))?Boolean.Parse("false"): Eval("ConfirmPrep") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="ConfirmBiteReg" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("ConfirmBiteReg")).Equals(""))?Boolean.Parse("false"): Eval("ConfirmBiteReg") %>' />
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="BiteRegNeeded" runat="server" Enabled="false" Checked='<%# (Convert.ToString(Eval("BiteRegNeeded")).Equals(""))?Boolean.Parse("false"): Eval("BiteRegNeeded") %>' />
                                                                </td>
                                                            </tr>
                                                        </table>

                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn UniqueName="viewPref" HeaderStyle-Width="80px" HeaderText="View / Edit Preference"
                                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkbtnviewPreference" runat="server" OnClick="lnkbtnviewPreference_Click"><img src="../Image/preferences.png" alt="Show.." height="20px" width="20px"/></asp:LinkButton>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="entryPref" HeaderStyle-Width="80px" HeaderText="Entry Preference"
                                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle">
                                                    <ItemTemplate>
                                                        <asp:LinkButton Text="Entry" ID="lnkbtnEntryPreference" runat="server" OnClick="lnkbtnEntryPreference_Click"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn UniqueName="AlignerPref" HeaderStyle-Width="80px" HeaderText="Aligner Preference"
                                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle">
                                                    <ItemTemplate>
                                                        <asp:LinkButton Text="Aligner Pref" ID="lnkbtnAlignerPreference" runat="server" OnClick="lnkbtnAlignerPreference_Click"
                                                            ForeColor="Blue"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridCheckBoxColumn DataField="Deactivated" HeaderText="Deactivate" HeaderStyle-Width="80px" 
                                                    UniqueName="Deactivated" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"  />
                                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                    ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                                    HeaderStyle-Font-Italic="true" />
                                            </Columns>
                                            <%--<HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />--%>
                                        </MasterTableView>
                                        <%--<ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True" />
                                        <Selecting AllowRowSelect="true" />
                                        <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                                    </ClientSettings>--%>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>

                                <telerik:RadPageView ID="pgvUserMapping" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1_1"></td>
                                            <td class="TD1_3"></td>
                                            <td class="TD1_2"></td>
                                            <td class="TD1_5"></td>
                                            <td class="TD1_4"></td>
                                            <td class="TD1_7"></td>
                                            <td class="TD1_6"></td>
                                            <td class="TD1_8"></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox AutoPostBack="true" ID="chkMapUser" runat="server" OnCheckedChanged="chkMapUser_CheckedChanged"
                                                    TabIndex="1" />
                                                <asp:Label ID="lblMapUser" runat="server" Text="Map User"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                    <telerik:RadGrid ID="grdUserMapping" runat="server" SkinID="Pages_Grid_Without_Height" OnItemCreated="grdUserMapping_ItemCreated"
                                        OnPreRender="grdUserMapping_PreRender" OnNeedDataSource="grdUserMapping_NeedDataSource"
                                        OnItemCommand="grdUserMapping_ItemCommand" OnItemDataBound="grdUserMapping_ItemDataBound"
                                        Height="240px">
                                        <MasterTableView CommandItemDisplay="Top">
                                            <CommandItemTemplate>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    onkeydown="AddNewRow(grdUserMapping)" TabIndex="20">
                                                </asp:LinkButton>
                                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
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
                                                <telerik:GridNumericColumn DataField="MappingID" UniqueName="MappingID"
                                                    Visible="false" ReadOnly="true" NumericType="Number" HeaderStyle-Width="150px" />
                                                <telerik:GridNumericColumn DataField="CustomerID" HeaderText="CustomerID" DataType="System.Int32"
                                                    HeaderStyle-Width="250px" UniqueName="CustomerID" Visible="false" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridNumericColumn DataField="CustomerBranchID" HeaderText="CustomerBranchID" DataType="System.Int32"
                                                    HeaderStyle-Width="250px" UniqueName="CustomerBranchID" Visible="false" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridNumericColumn DataField="UserID" HeaderText="UserID" DataType="System.Int32"
                                                    HeaderStyle-Width="250px" UniqueName="UserID" Visible="false" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="UserCode" HeaderText="Code" DataType="System.String"
                                                    HeaderStyle-Width="250px" UniqueName="UserCode" HeaderStyle-Font-Bold="true" Visible="false" />
                                                <telerik:GridBoundColumn DataField="User" HeaderText="User" DataType="System.String"
                                                    HeaderStyle-Width="146px" UniqueName="User#" HeaderStyle-Font-Bold="true" />
                                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" Visible="true" />
                                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" Visible="true" />
                                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                    Visible="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime"
                                                    HeaderStyle-Width="150px" />
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadPageView>

                                <telerik:RadPageView ID="pgvCustInfo" runat="server" SkinID="Pages_RadPageView_Without_Border">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1"></td>
                                            <td class="TD2"></td>
                                            <td class="TD4"></td>
                                            <td class="TD3"></td>
                                            <td class="TD5"></td>
                                            <td class="TD6"></td>
                                        </tr>
                                        <tr>

                                            <td></td>
                                            <td>
                                                <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                                    TabIndex="6" DropDownWidth="250px" HighlightTemplatedItems="true" Width="145px" AutoPostBack="true"
                                                    OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged">
                                                    <HeaderTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblISOCodeCap" runat="server" Text="Code"></asp:Label>
                                                                </td>
                                                                <td style="width: 150px; text-align: left;">
                                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="width: 100px; text-align: left;">
                                                                    <asp:Label ID="lblISOCode" runat="server" Text='<%# Eval("ISOCode")%>'></asp:Label>
                                                                </td>
                                                                <td style="width: 150px; text-align: left;">
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                        <%-- Sudhir --%>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:Label ID="lblPriceList" runat="server" Text="Price list"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtPriceListCode" runat="server" SkinID="Pages_Text_Mid"
                                                    AutoPostBack="true" OnTextChanged="txtPriceListCode_TextChanged" TabIndex="8">
                                                </telerik:RadTextBox>
                                                <%--<asp:RequiredFieldValidator ID="rqfvPriceListCode" runat="server" ControlToValidate="txtPriceListCode"
                            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                        </asp:RequiredFieldValidator>--%>
                                                <asp:ImageButton ID="imgbtnPriceListCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    TabIndex="-1" OnClick="imgbtnPriceListCode_Click" />
                                            </td>

                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtPriceList" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    AutoCompleteType="Disabled" TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfPriceListID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:Label ID="lblPayTerm" runat="server" Text="Pay term"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtPayTermCode" runat="server" SkinID="Pages_Text_Mid"
                                                    AutoPostBack="true" OnTextChanged="txtPayTermCode_TextChanged" TabIndex="9">
                                                </telerik:RadTextBox>
                                                <%--<asp:RequiredFieldValidator ID="rqfvPayTermCode" runat="server" ControlToValidate="txtPayTermCode"
                            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                        </asp:RequiredFieldValidator>--%>
                                                <asp:ImageButton ID="imgbtnPayTermCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    TabIndex="-1" OnClick="imgbtnPayTermCode_Click" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtPayTerm" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    AutoCompleteType="Disabled" TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfPayTermID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtGroupTCDCode" runat="server" SkinID="Pages_Text_Mid"
                                                    AutoPostBack="true" OnTextChanged="txtGroupTCDCode_TextChanged" TabIndex="10">
                                                </telerik:RadTextBox>
                                                <%--<asp:RequiredFieldValidator ID="rqfvGroupTCDCode" runat="server" ControlToValidate="txtGroupTCDCode"
                            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                        </asp:RequiredFieldValidator>--%>
                                                <asp:ImageButton ID="imgbtnGroupTCDCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    TabIndex="-1" OnClick="imgbtnGroupTCDCode_Click" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtGroupTCD" runat="server" SkinID="Pages_Text_ReadOnly"
                                                    AutoCompleteType="Disabled" TabIndex="-1">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfGroupTCDID" runat="server" />
                                            </td>
                                            <%-- Sudhir --%>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>
                            </telerik:RadMultiPage>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="PanelTable" border="0">
            <tr>
                <td>
                    <asp:LinkButton ID="lnkbtnZoneBranchMapping" runat="server" Text="Zone Mapping" OnClick="lnkbtnZoneBranchMapping_Click"
                        CssClass="Operation_Button" />
                    <asp:LinkButton ID="lnkbtnOfficeAI" runat="server" Text="Additional Info" CssClass="Operation_Button" OnClick="lnkbtnOfficeAI_Click" />
                </td>

            </tr>
        </table>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="23"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="24">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="25"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="26"></asp:LinkButton>
                    </asp:Panel>
                </td>

                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="18" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="19" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="20" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="21" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="22" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%---------------------------------------------pnlMessage------------------------------------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%-------------------------------------------------------tootip start--------------------------------------%>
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
                <tr>
                    <td align="right">
                        <asp:Label ID="lblMobileNoCap" runat="server" Text="Mobile No : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblMobileNo" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblEmailIDCap" runat="server" Text="EmailID : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblEmailID" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>


        <telerik:RadToolTip ID="tltpAlignerPref" Position="TopCenter" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1200px" Height="1500px"
            BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto">
            <div class="Control_Holder">
                <asp:Panel ID="pnlBranchDoctors" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <div style="border: 2px solid #a1a1a1; padding: 3px 40px; width: 300px; background-color: burlywood; font-weight: bold; border-radius: 25px; margin-left: 192px; text-align: center">
                                    ALIGNER   PREFREENCE
                                </div>
                            </td>

                        </tr>
                    </table>
                    <br />
                    <asp:Table runat="server">
                        <asp:TableRow>
                            <asp:TableCell VerticalAlign="Middle">
                              &nbsp; &nbsp; &nbsp;
                            </asp:TableCell>

                            <asp:TableCell VerticalAlign="Middle">
                                <asp:Label ID="lblCaseReviewPreference" runat="server" Text="Case Review Preference" Font-Bold="true"></asp:Label>
                                <div style="height: 20px;"></div>
                                <telerik:RadTextBox SkinID="Pages_Text" ID="txtPreference_CR" runat="server"
                                    TabIndex="27" TextMode="MultiLine" Rows="6" Columns="120">
                                </telerik:RadTextBox>
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle">
                                <asp:Label ID="lblCaseVirtualSetupPreference" runat="server" Text="Case Virtual Setup Preference" Font-Bold="true"></asp:Label>
                                <div style="height: 20px;"></div>
                                <telerik:RadTextBox SkinID="Pages_Text" ID="txtPreference_VS" runat="server"
                                    TabIndex="28" TextMode="MultiLine" Rows="6" Columns="120">
                                </telerik:RadTextBox>
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle">
                                <asp:Label ID="lblCaseFabricationSetup" runat="server" Text="Case Fabrication Setup" Font-Bold="true"></asp:Label>
                                <div style="height: 20px;"></div>
                                <telerik:RadTextBox SkinID="Pages_Text" ID="txtPreference_F" runat="server"
                                    TabIndex="29" TextMode="MultiLine" Rows="6" Columns="120">
                                </telerik:RadTextBox>
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle">
                              &nbsp; &nbsp; &nbsp;
                            </asp:TableCell>


                        </asp:TableRow>


                    </asp:Table>
                    <table>
                        <tr>
                            <td>


                                <asp:Button ID="btnSaveAlignerpref" runat="server" Text="Save" CssClass="blue" TabIndex="30" OnClick="btnSaveAlignerpref_Click" />


                            </td>
                        </tr>
                    </table>
                    <div style="height: 20px;"></div>
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1" align="right"></td>
                            <td class="TD2"></td>
                            <td class="TD3" align="right"></td>
                            <td class="TD4"></td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="Label3" runat="server" Text="Created by : "></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCreatedBy_AlignerPref" runat="server"></asp:Label>
                            </td>
                            <td align="right">
                                <asp:Label ID="Label5" runat="server" Text="Creation date : "></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCreationDate_AlignerPref" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="Label7" runat="server" Text="Modify by : "></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblModifyBy_AlignerPref" runat="server"></asp:Label>
                            </td>
                            <td align="right">
                                <asp:Label ID="Label9" runat="server" Text="Modification date : "></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblModificationDate_AlignerPref" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                    <br />
                </asp:Panel>
            </div>
        </telerik:RadToolTip>


        <telerik:RadToolTip ID="tltpOfficeAI" Position="Center" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="250px"
            BackColor="Gold" ShowEvent="FromCode">
            <asp:Panel ID="Panel1" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <div style="border: 2px solid #a1a1a1; padding: 3px 40px; width: 500px; background-color: burlywood; font-weight: bold; border-radius: 25px; margin-left: 192px; text-align: center; margin-top: -4px; font-size: 16px;">
                                Office Additional Information
                            </div>
                        </td>

                    </tr>
                    <tr>
                        <td class="TD1"></td>
                        <td class="TD2"></td>
                        <td class="TD3"></td>
                        <td class="TD4"></td>
                        <td class="TD5"></td>
                        <td class="TD6"></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblBranchCode_AI" runat="server" Text="Branch Code" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtBranchCodeAI" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblbranchdescription_ai" runat="server" Text="Description" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtDescriptionAI" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblClinicName" runat="server" Text="Clinic Name"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtClinicName" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDentistName" runat="server" Text="Dentist Name"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtDentistName" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblServices" runat="server" Text="Services"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtServices" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblClinicTiming" runat="server" Text="Clinic Timing"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtClinicTiming" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>

                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblLatitude" runat="server" Text="Latitude 1"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtLatitude" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblLongitude" runat="server" Text="Longitude 1"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtLongitude" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>

                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblLatitude2" runat="server" Text="Latitude 2"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtLatitude2" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblLongitude2" runat="server" Text="Longitude 2"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtLongitude2" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblDistanceType" runat="server" Text="Distance Type"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtDistanceType" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>

                        <td>
                            <asp:Label ID="lblURL" runat="server" Text="URL"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtURL" runat="server"
                                ReadOnly="true" Enabled="false" Width="120px">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                    </tr>

                    <tr>
                    </tr>
                    <%--hdfCustomerID.Value,hdfBranchID.Value--%>
                </table>
                <br />







            </asp:Panel>
        </telerik:RadToolTip>

        <telerik:RadToolTip ID="tltpDoctor_AI" Position="Center" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="200px"
            BackColor="Gold" ShowEvent="FromCode">
            <asp:Panel ID="Panel2" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <div style="border: 2px solid #a1a1a1; padding: 3px 40px; width: 350px; background-color: burlywood; font-weight: bold; border-radius: 25px; margin-left: 192px; text-align: center; margin-top: -7px; font-size: 16px;">
                                Doctor Additional Information
                            </div>
                        </td>

                    </tr>
                    <tr>
                        <td class="TD1"></td>
                        <td class="TD2"></td>
                        <td class="TD3"></td>
                        <td class="TD4"></td>
                        <td class="TD5"></td>
                        <td class="TD6"></td>
                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblDoctorBranchCode" runat="server" Text="Branch Code" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtDoctorBranchCode" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDoctorBranchDescription" runat="server" Text="Description" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtDoctorBranchDescription" runat="server" ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>

                    </tr>
                    <tr>
                        <td></td>

                        <td>
                            <asp:Label ID="lblDoctorNameAI" runat="server" Text="Doctor Name" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtDoctorNameAI" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>

                         <td>
                            <asp:Label ID="Label4" runat="server" Text="Qualification" ></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbAIQualification" runat="server" TabIndex="1"  ZIndex="50001" >
                            </telerik:RadComboBox>
                        </td>
                       <%-- <td>
                            <asp:Label ID="lblQualification" runat="server" Text="Qualification"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtQualification" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>--%>


                        <td></td>

                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblYearOfExperience" runat="server" Text="Year Of Experience"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtYearOfExperience" runat="server"
                                ReadOnly="false" Enabled="true">
                            </telerik:RadTextBox>
                        </td>

                         <td>
                            <asp:Label ID="lblAISpeciality" runat="server" Text="Speciality" ></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbAISpeciality" runat="server" TabIndex="1"  ZIndex="50001" >
                            </telerik:RadComboBox>
                        </td>

                       <%-- <td>
                            <asp:Label ID="lblSpeciality" runat="server" Text="Speciality"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtSpeciality" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>--%>




                    </tr>
                    <tr>
                        <td></td>
                         <td>
                            <asp:Label ID="lblEducation" runat="server" Text="Education" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbAIEducation" runat="server" TabIndex="1"  ZIndex="50001" >
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                        <%--<td>
                            <asp:Label ID="lblEducation" runat="server" Text="Education"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtEducation" runat="server"
                                ReadOnly="true" Enabled="false">
                            </telerik:RadTextBox>
                        </td>--%>
                        <td >
                            <asp:Label ID="lblOtherTreatmentArea" runat="server" Text="Other Treatment Area"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtOtherTreatmentArea" runat="server"
                                ReadOnly="false" Enabled="true">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>

                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblLanguageSpoken" runat="server" Text="Language Spoken"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtLanguageSpoken" runat="server"
                                ReadOnly="false" Enabled="true">
                            </telerik:RadTextBox>
                        </td>

                        <td>
                            <asp:Label ID="lblPastExperience" runat="server" Text="Past Experience"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtPastExperience" runat="server"
                                ReadOnly="false" Enabled="true">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>

                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Label ID="lblRegistratorNo" runat="server" Text="Registrator No"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtRegistratorNo" runat="server"
                                ReadOnly="false" Enabled="true">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblProfessionalMembership" runat="server" Text="Professional Membership"></asp:Label>
                        </td>
                        <td colspan="2">

                            <telerik:RadTextBox SkinID="Pages_Text" ID="txtProfessionalMembership" runat="server"
                                ReadOnly="false" Enabled="true">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="2"></td>
                       <td colspan="4">
                                            <asp:Button ID="btnSaveAIInfo" runat="server" Text="Save" CssClass="btn_LightBlue" OnClick="btnSaveAIInfo_Click" />
                            </td>
                        <td colspan="2"></td>
                    </tr>

                    <%--hdfCustomerID.Value,hdfBranchID.Value--%>
                </table>
                <br />







            </asp:Panel>
        </telerik:RadToolTip>


        <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Customer Branch Information"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
        <%-------------------------------------------------------tootip end--------------------------------------%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" ControlToValidate="txtCustomerCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvBranchCode" runat="server" ControlToValidate="txtCode"
                Display="None" SetFocusOnError="True" ErrorMessage="*" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvBranchDescription" runat="server" ControlToValidate="txtBranchDescription"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerareacode" runat="server" ControlToValidate="txtCustomerareacode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation" ErrorMessage="*" Visible="true">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtlegacy"
                Display="None" ErrorMessage="Please Provide Legacy" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvcmbCurrency" runat="server" ControlToValidate="cmbCurrency"
                Display="None" ErrorMessage="Please Select Currency" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvcmbWarrantyCardType" runat="server" ControlToValidate="cmbWarrantyCardType"
                Display="None" ErrorMessage="Please Select Warranty Card Type." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqftGSTState" runat="server" ControlToValidate="cmbGSTState"
                Display="None" ErrorMessage="Please Select State." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqftTechnicalSupportNo" runat="server" ControlToValidate="txtTechnicalSupportNo"
                Display="None" ErrorMessage="Please Provide TechnicalSupport No." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
