<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_MM_MItemConfiguration.aspx.cs" Inherits="DentaSoft.LinkForms.pg_MM_MItemConfiguration"
    Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<%--Test--%>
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

            function CheckAll() {
                $(document).ready(function () {
                    $('#cmbStorageLocation_i0_chkSelectHeader').click(function (event) {  //on click 
                        if (this.checked) { // check select status
                            $('#cmbStorageLocation_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbStorageLocation_DropDown input').removeAttr("checked");
                        }
                    });
                });
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMAlloy" runat="server" defaultbutton="btnrdwinClose">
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
                <telerik:AjaxSetting AjaxControlID="cmbStorageLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStorageLocation" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
              
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStorageLocation" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
      
        
                
  
             
               
              
           
            
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="Item Configuration" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCityInformation" runat="server">
                    
                    
                    
                    <table class="PanelTable" border="0">
                        <tr>
                        <td class="TD1"></td>
                        <td class="TD2"></td>
                        <td class="TD3"></td>
                        <td class="TD4"></td>
                        <td class="TD5"></td>
                        <td class="TD6"></td>
                        <td class="TD7"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCode" runat="server" Text="Default Storage Zone"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStorageLocation"  Width="233px" runat="server" Height="190px" TabIndex="1" HighlightTemplatedItems="true" MarkFirstMatch="true" DropDownWidth="300px" Filter="Contains">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkDescription" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblStorageLocationID" runat="server" Text='<%# Eval("StorageLocationID")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>

                         <td>
                            <asp:Label ID="lblBasicUDIDI" runat="server" Text="Basic UDI DI"></asp:Label>
                        </td> 
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtBasicUDIDI" AutoCompleteType="Disabled"
                                TabIndex="2" runat="server">
                            </telerik:RadTextBox>
                        </td>
                            
                        <td>
                            <asp:Label ID="lblUDIDI" runat="server" Text="UDI DI"></asp:Label>
                        </td> 
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtUDIDI" AutoCompleteType="Disabled"
                                TabIndex="3" runat="server">
                            </telerik:RadTextBox>
                        </td>
                        </tr>

                        <tr>

                         <td>
                            <asp:Label ID="lblProductType" runat="server" Text="Product Type"></asp:Label>
                        </td> 
                        <td>
                                <telerik:RadComboBox ID="cmbProductType" runat="server" SkinID="Logistic_Combo_Mid" TabIndex="4">
                                    <Items>
                                        <telerik:RadComboBoxItem Text=" " Value="0"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Premium" Value="1" ></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Tuff" Value="2"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Standard" Value="3"></telerik:RadComboBoxItem>
                                    </Items>
                                </telerik:RadComboBox>
                            </td>

                         <td>
                            <asp:Label ID="lblDescriptionOfGoods" runat="server" Text="Description Of Goods"></asp:Label>
                        </td> 
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtDescriptionOfGoods" AutoCompleteType="Disabled"
                                TabIndex="5" runat="server">
                            </telerik:RadTextBox>
                        </td>

                        </tr>
                       
                    </table>
                </asp:Panel>
            </div>
        </div>









        <table class="OperationButton_Table" border="0">
            <tr>
      
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"  
                            TabIndex="9" />                       
                        
                    </asp:Panel>
                </td>
            </tr>
        </table>
         <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="ScreenInformation">
                <%--CssClass="SectionHeaderLabel"--%>
                    </asp:Label></a></h3>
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
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <%--<asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>     --%>   
            
        </asp:Panel>
    </form>
</body>
</html>
