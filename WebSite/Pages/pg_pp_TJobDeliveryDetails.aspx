<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobDeliveryDetails.aspx.cs" Inherits="DentaSoft.Pages.pg_pp_TJobDeliveryDetails" Theme="DentaSoftSkin" StylesheetTheme ="PagesSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script> 
</head>
<body>
    <form id="frmMJobEntry" runat="server">
    <telerik:RadCodeBlock ID="radcode1" runat="server">
    <script language="javascript" type="text/javascript">
        function HandleKeyPress(sender, eventArgs) {
            if (eventArgs.get_domEvent().keyCode == 26) {
                eventArgs.set_cancel(false);
            }
            else if (eventArgs.get_domEvent().keyCode == 27) {
                eventArgs.set_cancel(false);
            }
            else {
                eventArgs.set_cancel(true);
            }
        }
    </script>
    </telerik:RadCodeBlock>
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <%--<td class="Screen_Image">
                        <img src="../Image/Pages_Screen_Image.gif" />
                    </td>--%>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB DELIVERY DETAILS></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center" valign="middle">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/Pages_Screen_Help.gif" />
                    </td>
                </tr>
            </table>
            <br />
            <%--<div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Customer Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <table class="PanelTable">
                    <tr>
                        <td align="right" style="width: 200px">
                            <asp:Label ID="lblPurchasingOrganizationCopy" runat="server" Text="Purchasing org"></asp:Label>
                        </td>
                        <td style="width: 270px">
                            <telerik:RadComboBox SkinID="Pages_Mid_Combo" ID="cmbPurchasingOrganizationCopy"
                                runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td align="right" style="width: 200px">
                            <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                        </td>                        <td>
                            <telerik:RadComboBox SkinID="Pages_Mid_Combo" ID="cmbCompany" runat="server">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Mid_Combo" ID="cmbCustomer" runat="server">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>--%>
        <%--<div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Select Product Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">--%>
                <table class="PanelTable" border="0">
                    <tr>
                        <td align="right" class="trWidth">
                            <asp:Label ID="lblProduct" runat="server" Text="Product" ></asp:Label>
                        </td>
                        <td >
                            <telerik:RadComboBox SkinID="Pages_Max_Combo" ID="cmbProduct" runat="server" Filter="Contains">
                            </telerik:RadComboBox>
                               
                        </td>
                        
                    </tr>
                    <tr>
                        <td align="right" class="trWidth">
                            &nbsp;
                        </td>
                        
                    </tr>
                </table>
            
                <table style="width: 95%; height: 100%; float: left" border="0" cellpadding="0"
                    cellspacing="0">
                    <tr>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL1" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL2" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL3" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL4" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL5" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL6" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL7" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUL8" runat="server" />
                        </td>
                        <%--<img src="../Image/Page_Left_Border.gif" />--%>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR1" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR2" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR3" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR4" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR5" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR6" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR7" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkUR8" runat="server" />
                        </td>
                    </tr>
                    <tr>
                       <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL1" runat="server" SkinID="Pages_Tiny_Label" ></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUL8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <%--</table>
                    <table style="width:400px">--%>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR1" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblUR8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                    </tr>
                    <tr><td height="7"></td></tr>
                    <tr>
                       <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth1" runat="server" SkinID="Pages_Tiny_TextBox" ></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth2" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth3" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth4" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth5" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth6" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth7" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth8" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <%--</table>
                    <table style="width:400px">--%>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth1" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth2" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth3" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth4" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth5" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth6" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth7" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth8" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%">
                    <tr>
                        <td style="height:5px;">
                        </td>
                    </tr>
                </table>
                <table style="width: 100%">
                    <tr>
                        <td height="19" style="background: url(../Image/Page_Top_Border.gif) repeat-x top;">
                        </td>
                    </tr>
                </table>
                <table style="width: 95%; height: 100%; float: left" border="0" cellpadding="0"
                    cellspacing="0">
                    <tr>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL1" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL2" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL3" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL4" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL5" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL6" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL7" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLL8" runat="server" />
                        </td>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR1" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR2" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR3" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR4" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR5" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR6" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR7" runat="server" />
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:CheckBox ID="chkLR8" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL1" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLL8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR1" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR2" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR3" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR4" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR5" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR6" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR7" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                        <td align="center" style="width: 50px">
                            <asp:Label ID="lblLR8" runat="server" SkinID="Pages_Tiny_Label"></asp:Label>
                        </td>
                    </tr>
                    <tr><td height="7"></td></tr>
                    <tr>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth9" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth10" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth11" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth12" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth13" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth14" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth15" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtULTeeth16" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td width="20" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth9" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth10" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth11" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth12" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth13" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth14" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth15" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                        <td align="center" style="width: 50px">
                            <telerik:RadNumericTextBox ID="txtURTeeth16" runat="server" SkinID="Pages_Tiny_TextBox"></telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                    </tr>
                    <%--<asp:Button ID="btnOK" runat="server" Text="OK" CssClass="Button"  />
                    <asp:Button ID="Button2" runat="server" Text="Cancel" CssClass="Button"  />--%>
                </table>
                 <table class="PanelTable" border="0">
                    <tr>
                        <td align="right" class="trWidth">
                            <asp:ImageButton ID="btnAdd" runat="server" ImageUrl="../Image/Down.gif"/>
                        </td>
                        <td align="Center">
                              <asp:ImageButton ID="btnRemove" runat="server" ImageUrl="../Image/Up.gif"/>
                        </td>
                        
                    </tr>
                    
                </table>
                   <table class="PanelTable">
                        <tr>
                            <td >
                            <telerik:RadGrid ID="grdTeethNumberInformation"
                                runat="server" 
                                AutoGenerateColumns="false"
                                AllowPaging="true"
                                Width="880px"                            
                                SkinID="Pages_Grid"
                                PageSize="10"
                                OnPreRender="grdTeethNumberInformation_PreRender" 
                                GridLines="Both" 
                                OnNeedDataSource="grdTeethNumberInformation_NeedDataSource"
                                AllowCustomPaging="true" 
                             ><%--
                                OnPreRender="grdItemInformation_PreRender"
                                OnItemCreated="grdItemInformation_ItemCreated"
                                OnItemDataBound="grdItemInformation_ItemDataBound"
                                OnPageIndexChanged="grdItemInformation_PageIndexChanged"
                                OnItemCommand="grdItemInformation_ItemCommand"--%>
                              <PagerStyle Mode="NumericPages" Visible="false"/>
                                 <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" >
                                    <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif" ></telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                            <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode#" HeaderText="Product Code" DataType="System.String" HeaderStyle-Width="200px" />
                                            <%--<telerik:GridTemplateColumn DataField="Select"  UniqueName="Select" HeaderText="..." HeaderStyle-Width="30px">
                                           <EditItemTemplate>
                                                <asp:Button ID="btnToothSelection" runat="server" Text="..." CssClass="Button_Small"  onclick="btnToothSelection_Click"/>
                                           </EditItemTemplate> 
                                            </telerik:GridTemplateColumn>--%>
                                             <telerik:GridBoundColumn DataField="SelectedToothNumber" UniqueName="SelectedToothNumber" HeaderText="Selected Tooth Number" ReadOnly="true" DataType="System.String" HeaderStyle-Width="300px"/>
                                             <telerik:GridBoundColumn DataField="NumberOfUnit" UniqueName="NumberOfUnit" HeaderText="Number Of Unit" ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px"/>
                                             <telerik:GridBoundColumn DataField="Alloy" UniqueName="Alloy" HeaderText="Alloy" ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px"/>
                                             <telerik:GridBoundColumn DataField="AlloyWeight" UniqueName="AlloyWeight" HeaderText="Alloy Weight" DataType="System.String" HeaderStyle-Width="150px"/>
                                             
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField="ModifiedBy" UniqueName="ModifiedBy" HeaderText="Modified By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                        </Columns>
                                    </MasterTableView>
                                     <ClientSettings AllowKeyboardNavigation="true" >
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>  <%--<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="true" FrozenColumnsCount="2"></Scrolling>--%>
                                            <Selecting AllowRowSelect="true" />
                                            <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                                 <%--<asp:CompareValidator ID="cvRate" runat="server"  Display="None" SetFocusOnError="True"></asp:CompareValidator>--%>
                                 <%--<asp:CompareValidator ID="cvQuantity" runat="server" Display="None" SetFocusOnError="True" ErrorMessage="qty" ControlToCompare="tx"></asp:CompareValidator>--%>
                            </td>
                        </tr>
                    </table>
                    
                     <table>
                        <tr>
                            <td align="right">
                               &nbsp;
                            </td>
                        </tr>
                    </table>
                    
                     <table class="PanelTable">
                        <tr>
                            <td >
                            <telerik:RadGrid ID="grdChargesInformation"
                                runat="server" 
                                AutoGenerateColumns="false"
                                AllowPaging="true"
                                Width="880px"                            
                                SkinID="Pages_Grid"
                                PageSize="10"
                                OnPreRender="grdChargesInformation_PreRender" 
                                GridLines="Both" 
                                OnNeedDataSource="grdChargesInformation_NeedDataSource"
                                AllowCustomPaging="true" 
                             ><%--
                                OnPreRender="grdItemInformation_PreRender"
                                OnItemCreated="grdItemInformation_ItemCreated"
                                OnItemDataBound="grdItemInformation_ItemDataBound"
                                OnPageIndexChanged="grdItemInformation_PageIndexChanged"
                                OnItemCommand="grdItemInformation_ItemCommand"--%>
                              <PagerStyle Mode="NumericPages" Visible="false"/>
                                 <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" >
                                    <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif" ></telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                            <telerik:GridBoundColumn DataField="Charges" UniqueName="Charges#" HeaderText="Charges" DataType="System.String" HeaderStyle-Width="200px" />
                                            <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" DataType="System.String" HeaderStyle-Width="200px" />
                                            
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField="ModifiedBy" UniqueName="ModifiedBy" HeaderText="Modified By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                        </Columns>
                                    </MasterTableView>
                                     <ClientSettings AllowKeyboardNavigation="true" >
                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>  <%--<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="true" FrozenColumnsCount="2"></Scrolling>--%>
                                            <Selecting AllowRowSelect="true" />
                                            <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                                 <%--<asp:CompareValidator ID="cvRate" runat="server"  Display="None" SetFocusOnError="True"></asp:CompareValidator>--%>
                                 <%--<asp:CompareValidator ID="cvQuantity" runat="server" Display="None" SetFocusOnError="True" ErrorMessage="qty" ControlToCompare="tx"></asp:CompareValidator>--%>
                            </td>
                        </tr>
                    </table>
                    
                    <table>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblComment" runat="server" Text="Comments for customer"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox SkinID="Pages_Mid_Remark_Text" ID="txtComment" runat="server">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
            <%--</div>
        </div>--%>
            
        <div class="Control_Holder_Head">
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Data History" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td align="right" style="width: 20%">
                                <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCreatedBy" runat="server" ></asp:Label>
                            </td>
                            <td align="right" style="width: 35%">
                                <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="lblCreationDate" runat="server" ></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="lblModifyBy" runat="server" ></asp:Label>
                            </td>
                            <td align="right">
                                <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                            </td>
                            <td align="left">
                                <asp:Label ID="lblModificationDate" runat="server" ></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox  ID="txtRecord" runat="server" 
                                SkinID="Pages_RecordCounter_TextBox" DataType="System.Int32"></telerik:RadNumericTextBox>
<%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                            <asp:Label ID="Label1" Height = "16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height = "16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server" onclick="lnkbtnNext_Click" Text =">" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server" onclick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton> 
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" />
                </asp:Panel>
                    </td>
                </tr>
            </table>
            
            <div class="Control_Holder_Head">
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> 
                <table class="PanelTable">
                    <tr>
                        <td style="color: Red;">
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                        </td>
                    </tr>
                </table>
            </div>
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:DENTASOFTConnectionString %>" SelectCommand="select [JobtypeID], [description] from [dbo].[Auto_pp_jobtype] order by [JobtypeID]">
            </asp:SqlDataSource>

        </telerik:RadAjaxPanel>
    </form>
</body>
</html>
