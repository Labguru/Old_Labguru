<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_MM_MItemTaxMapping.aspx.cs" Inherits="DentaSoft.LinkForms.pg_MM_MItemTaxMapping" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>


<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN   " "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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

            //function CalculateGST(type) {
            //    debugger;
            //    var IGST;
            //    var CGST;
            //    var SGST;
            //    if (type == "Sale") {
            //         IGST = document.getElementById("txtIGSTPercentage_text");
            //         CGST = document.getElementById("txtCGSTPercentage_text");
            //         SGST = document.getElementById("txtSGSTPercentage_text");
            //    }
            //    else
            //    {
            //        IGST = document.getElementById("txtIGSTPurchasePercentage_text");
            //        CGST = document.getElementById("txtCGSTPurchasePercentage_text");
            //        SGST = document.getElementById("txtSGSTPurchasePercentage_text");
            //    }
            //    if (IGST.value == "") {
            //        return;
            //        //alert("Please Provide IGST %.");
            //    }
            //    else if (parseFloat(IGST.value) <= 100) {

            //        var GST = (parseFloat(IGST.value) / 2);

            //        CGST.value = parseFloat(GST);
            //        SGST.value = parseFloat(GST);
            //    }
            //    else {
            //        IGST.focus();
            //        IGST.value = 0;
            //        CGST.value = "";
            //        SGST.value = "";

            //        alert("Percentage should not be greater than 100.");

            //    }
            //}
        </script>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmItemTaxMapping" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtIGSTPercentage">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtIGSTPurchasePercentage">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>



                <%--Sale Type textbox --%>
                <telerik:AjaxSetting AjaxControlID="txtIGSTSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIGSTSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnIGSTSearchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTPercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCGSTSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCGSTSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCGSTSearchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSGSTSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSGSTSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSGSTSearchCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--Local Purchase type textbox --%>
                <telerik:AjaxSetting AjaxControlID="txtIGSTLocalPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIGSTLocalPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnIGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCGSTLocalPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCGSTLocalPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSGSTLocalPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSGSTLocalPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--Import Purchase type textbox --%>
                <telerik:AjaxSetting AjaxControlID="txtIGSTImportPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIGSTImportPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnIGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCGSTImportPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCGSTImportPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSGSTImportPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSGSTImportPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>



                <%--Export Sale type textbox --%>
                <telerik:AjaxSetting AjaxControlID="txtIGSTExportSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIGSTExportSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnIGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTPercentage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCGSTExportSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCGSTExportSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSGSTExportSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSGSTExportSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>



                <%--Sale type imgBtn--%>
                <telerik:AjaxSetting AjaxControlID="imgbtnIGSTSearchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfIGSTSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTPercentage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCGSTSearchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCGSTSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSGSTSearchCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSGSTSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--Local Purchase Type imgBtn--%>
                <telerik:AjaxSetting AjaxControlID="imgbtnIGSTLocalPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfIGSTLocalPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCGSTLocalPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCGSTLocalPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSGSTLocalPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSGSTLocalPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTLocalPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--Import Purchase Type imgBtn--%>
                <telerik:AjaxSetting AjaxControlID="imgbtnIGSTImportPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfIGSTImportPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCGSTImportPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCGSTImportPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="imgbtnSGSTImportPurchaseType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSGSTImportPurchaseTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTImportPurchaseType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPurchasePercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <%--Export Sale Type imgBtn--%>
                <telerik:AjaxSetting AjaxControlID="imgbtnIGSTExportSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfIGSTExportSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIGSTPercentage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCGSTExportSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCGSTExportSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCGSTPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="imgbtnSGSTExportSaleType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSGSTExportSaleTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTExportSaleType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSGSTPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="ITEM TAX MAPPING"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlItemTaxMapping" runat="server">
            <table border="0">

                <tr>
                    <td style="text-align: center;">
                        <asp:Label ID="lblTCDType" runat="server" Font-Bold="true" Text="TCD Type" Width="150px"></asp:Label>
                    </td>
                    <td style="text-align: center;">
                        <asp:Label ID="lblSaleType" runat="server" Font-Bold="true" Text="Sale Type" Width="200px"></asp:Label>
                    </td>

                    <td style="text-align: center;">
                        <asp:Label ID="lblPercentage" runat="server" Font-Bold="true" Text="Sale %" Width="100px"></asp:Label>
                    </td>
                    <td style="text-align: center;">
                        <asp:Label ID="lblLocalPurchase" runat="server" Font-Bold="true" Text="Purchase Type(Local)" Width="200px"></asp:Label>
                    </td>

                    <td style="text-align: center;">
                        <asp:Label ID="lblPurchasePercentage" runat="server" Font-Bold="true" Text="Local Purchase %" Width="100px"></asp:Label>
                    </td>

                    <td style="text-align: center;">
                        <asp:Label ID="lblImportPurchase" runat="server" Font-Bold="true" Text="Purchase Type(Import)" Width="200px"></asp:Label>
                    </td>

                    <td style="text-align: center;">
                        <asp:Label ID="lblExportSale" runat="server" Font-Bold="true" Text="Sale Type(Export)" Width="200px"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="1" AutoCompleteType="Disabled" ID="txtIGST" Enabled="false" runat="server" Width="150px">
                        </telerik:RadTextBox>
                    </td>
                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="2" AutoPostBack="true" AutoCompleteType="Disabled" ID="txtIGSTSaleType" runat="server" Width="200px" OnTextChanged="txtIGSTSaleType_TextChanged1"> <%--txtIGSTSaleType_TextChanged--%>
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfIGSTSaleTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnIGSTSearchCode" OnClick="imgbtnIGSTSearchCode_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>
                    <%--  onchange="CalculateGST('Sale')" --%>
                    <td style="text-align: center;">
                        <telerik:RadNumericTextBox ID="txtIGSTPercentage" TabIndex="3" runat="server" AutoPostBack="true" SkinID="Pages_Text_Mid_AllowNegativeValues" MaxValue="100"
                            EnabledStyle-HorizontalAlign="Right" Width="100px" AutoCompleteType="Disabled" OnTextChanged="txtIGSTPercentage_TextChanged">
                        </telerik:RadNumericTextBox>
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="3" AutoPostBack="true" AutoCompleteType="Disabled" ID="txtIGSTLocalPurchaseType" runat="server" Width="200px" OnTextChanged="txtIGSTLocalPurchaseType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfIGSTLocalPurchaseTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnIGSTLocalPurchaseType" OnClick="imgbtnIGSTLocalPurchaseType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>
                    <%-- onchange="CalculateGST('Purchase')"--%>
                    <td style="text-align: center;">
                        <telerik:RadNumericTextBox ID="txtIGSTPurchasePercentage" TabIndex="4" runat="server" AutoPostBack="true" SkinID="Pages_Text_Mid_AllowNegativeValues" MaxValue="100"
                            EnabledStyle-HorizontalAlign="Right" Width="100px" AutoCompleteType="Disabled" OnTextChanged="txtIGSTPurchasePercentage_TextChanged">
                        </telerik:RadNumericTextBox>
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="5" AutoPostBack="true" AutoCompleteType="Disabled" ID="txtIGSTImportPurchaseType" runat="server" Width="200px" OnTextChanged="txtIGSTImportPurchaseType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfIGSTImportPurchaseTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnIGSTImportPurchaseType" OnClick="imgbtnIGSTImportPurchaseType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="5" AutoPostBack="true" AutoCompleteType="Disabled" ID="txtIGSTExportSaleType" runat="server" Width="200px" OnTextChanged="txtIGSTExportSaleType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfIGSTExportSaleTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnIGSTExportSaleType" OnClick="imgbtnIGSTExportSaleType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>


                </tr>
                <tr>
                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="6" AutoCompleteType="Disabled" ID="txtCGST" Enabled="false" runat="server" Width="150px">
                        </telerik:RadTextBox>
                    </td>
                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="7" AutoPostBack="true" AutoCompleteType="Disabled" ID="txtCGSTSaleType" runat="server" Width="200px" OnTextChanged="txtCGSTSaleType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfCGSTSaleTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnCGSTSearchCode" OnClick="imgbtnCGSTSearchCode_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadNumericTextBox ID="txtCGSTPercentage" Width="100px" TabIndex="10" runat="server" SkinID="Pages_Text_Mid_AllowNegativeValues"
                            EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled" Enabled="false">
                        </telerik:RadNumericTextBox>
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="8" AutoPostBack="true" AutoCompleteType="Disabled" ID="txtCGSTLocalPurchaseType" runat="server" Width="200px" OnTextChanged="txtCGSTLocalPurchaseType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfCGSTLocalPurchaseTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnCGSTLocalPurchaseType" OnClick="imgbtnCGSTLocalPurchaseType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>


                    <td style="text-align: center;">
                        <telerik:RadNumericTextBox ID="txtCGSTPurchasePercentage" Width="100px" TabIndex="5" runat="server" SkinID="Pages_Text_Mid_AllowNegativeValues"
                            EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled" Enabled="false">
                        </telerik:RadNumericTextBox>
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="9" AutoPostBack="true" Visible="false" AutoCompleteType="Disabled" ID="txtCGSTImportPurchaseType" runat="server" Width="200px" OnTextChanged="txtCGSTImportPurchaseType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfCGSTImportPurchaseTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnCGSTImportPurchaseType" OnClick="imgbtnCGSTImportPurchaseType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="5" AutoPostBack="true" Visible="false" AutoCompleteType="Disabled" ID="txtCGSTExportSaleType" runat="server" Width="200px" OnTextChanged="txtCGSTExportSaleType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfCGSTExportSaleTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnCGSTExportSaleType" OnClick="imgbtnCGSTExportSaleType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>

                </tr>
                <tr>
                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="11" AutoCompleteType="Disabled" ID="txtSGST" runat="server" Width="150px">
                        </telerik:RadTextBox>
                    </td>
                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="12" AutoPostBack="true" AutoCompleteType="Disabled" ID="txtSGSTSaleType" runat="server" Width="200px" OnTextChanged="txtSGSTSaleType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfSGSTSaleTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnSGSTSearchCode" OnClick="imgbtnSGSTSearchCode_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>
                    <td style="text-align: center;">
                        <telerik:RadNumericTextBox ID="txtSGSTPercentage" TabIndex="15" runat="server" SkinID="Pages_Text_Mid_AllowNegativeValues"
                            EnabledStyle-HorizontalAlign="Right" Width="100px" AutoCompleteType="Disabled" Enabled="false">
                        </telerik:RadNumericTextBox>
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="13" AutoPostBack="true" AutoCompleteType="Disabled" ID="txtSGSTLocalPurchaseType" runat="server" Width="200px" OnTextChanged="txtSGSTLocalPurchaseType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfSGSTLocalPurchaseTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnSGSTLocalPurchaseType" OnClick="imgbtnSGSTLocalPurchaseType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadNumericTextBox ID="txtSGSTPurchasePercentage" TabIndex="5" runat="server" SkinID="Pages_Text_Mid_AllowNegativeValues"
                            EnabledStyle-HorizontalAlign="Right" Width="100px" AutoCompleteType="Disabled" Enabled="false">
                        </telerik:RadNumericTextBox>
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="14" AutoPostBack="true" Visible="false" AutoCompleteType="Disabled" ID="txtSGSTImportPurchaseType" runat="server" Width="200px" OnTextChanged="txtSGSTImportPurchaseType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfSGSTImportPurchaseTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnSGSTImportPurchaseType" OnClick="imgbtnSGSTImportPurchaseType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>

                    <td style="text-align: center;">
                        <telerik:RadTextBox SkinID="Pages_Text_Mid" TabIndex="5" AutoPostBack="true" Visible="false" AutoCompleteType="Disabled" ID="txtSGSTExportSaleType" runat="server" Width="200px" OnTextChanged="txtSGSTExportSaleType_TextChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfSGSTExportSaleTypeID" runat="server" />
                        <asp:ImageButton ID="imgbtnSGSTExportSaleType" OnClick="imgbtnSGSTExportSaleType_Click" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" />
                    </td>
                </tr>

            </table>
        </asp:Panel>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">

                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="22" />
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
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />


    </form>
</body>
</html>

