

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MCustomer_DiscountType_Mapping.aspx.cs"
   Inherits="DentaSoft.LinkForms.pg_pp_MCustomer_DiscountType_Mapping"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <%--<script src="../Scripts/GridFunctions.js" type="text/javascript"></script>--%>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">


            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            //function AddNewRow1(grd)
            //{
            //    alert("hi");
            //    var Grid = $find(grd.id);
            //    masterTable = Grid.get_masterTableView();
            //    if (masterTable.get_dataItems().length == 0 && masterTable.get_isItemInserted() == false)
            //    {
            //        masterTable.fireCommand("InitInsert", 0);
            //    }
            //}
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmCustomermapping" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomer_ProductDiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="tdhelp">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpValidationMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

              
                <telerik:AjaxSetting AjaxControlID="grdCustomer_DiscountTypeMapping">
                    <UpdatedControls>
                        
                        <telerik:AjaxUpdatedControl ControlID="lblProductWiseDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="divCustomer_ProductDiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="divCustomer_DiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="DivProductAndBill" UpdatePanelRenderMode="Inline" />

                        <%-- <telerik:AjaxUpdatedControl ControlID="lblDiscountBill" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountBill" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnDiscount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpProductWise" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpCustomerWiseDiscount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpProductAndCustomerWiseDiscount" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdCustomer_ProductDiscountTypeMappingDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomer_ProductDiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                       <%-- <telerik:AjaxUpdatedControl ControlID="grdCustomer_ProductDiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSaveDiscountType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomer_DiscountTypeMapping" UpdatePanelRenderMode="Inline" />
                         <%--<telerik:AjaxUpdatedControl ControlID="grdCustomer_ProductDiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomer_ProductDiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="divCustomer_ProductDiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="divCustomer_DiscountTypeMappingDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProductCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProductCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER DISCOUNT MAPPING"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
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
                <asp:Panel ID="pnlPortalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer code" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerCode" runat="server"
                                    SkinID="Pages_Text_Mid" ReadOnly="true"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" readonly="true" Visible="false" />
                            </td>

                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer name" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>


                            <td>
                                <asp:Label ID="lblProduct" runat="server" Text="Product"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtProductCode" runat="server" AutoPostBack="true"
                                    TabIndex="1" OnTextChanged="txtProductCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnProductCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnProductCode_Click" /><asp:HiddenField ID="hdfProductID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtProduct" runat="server">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="4" />
                            </td>

                        </tr>


                        <tr>

                            <td style="display: none;">
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td style="display: none;">
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>






                        </tr>
                        <tr>
                            <td colspan="8"></td>

                            <td style="display: none;">
                                <asp:CheckBox ID="chkshowcurrent" runat="server" Text="Show Current" Checked="true"
                                    TabIndex="1" />
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>

        <%-- <div>
            <table>
                <tr>
                     <td align="right">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="4" />
                            </td>
                </tr>
            </table>
             
        </div>--%>





        <%-- Discount Type Mapping--%>

        <div class="Control_Holder_Head" id="Div1" runat="server">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label2" runat="server" Text="Customer Discount Type" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <asp:Panel ID="Panel4" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdCustomer_DiscountTypeMapping" runat="server" SkinID="Pages_Grid_Without_Height" Width="500px"
                                    Height="200px" OnPreRender="grdCustomer_DiscountTypeMapping_PreRender" OnNeedDataSource="grdCustomer_DiscountTypeMapping_NeedDataSource"
                                    OnItemCreated="grdCustomer_DiscountTypeMapping_ItemCreated" OnItemDataBound="grdCustomer_DiscountTypeMapping_ItemDataBound"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdCustomer_DiscountTypeMapping_ItemCommand"  
                                    OnSelectedIndexChanged="grdCustomer_DiscountTypeMapping_SelectedIndexChanged">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdCustomer_DiscountTypeMapping)" TabIndex="5">
                                            </asp:LinkButton>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                           <asp:Label ID="lblFixedColumnText" Text="" runat="server" SkinID="No_Skin"></asp:Label>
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
                                           
                                             <telerik:GridCheckBoxColumn DataField="IsDeactivate" UniqueName="IsDeactivate" HeaderText="IsDeactivate"
                                                DataType="System.Boolean" HeaderStyle-Width="74px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridNumericColumn DataField="DiscountTypeMappingID" UniqueName="DiscountTypeMappingID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                              <telerik:GridNumericColumn DataField="DiscountTypeID" UniqueName="DiscountTypeID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridDropDownColumn DataField="DiscountTypeID" HeaderText="Discount Type" UniqueName="DiscountTypeID#"
                                                DataType="System.String" HeaderStyle-Width="180px" ListTextField="Description"
                                                ListValueField="DiscountTypeID" DataSourceID="dsType" HeaderStyle-Font-Bold="true" />
                                              <telerik:GridNumericColumn DataField="CustomerDiscount" UniqueName="CustomerDiscount"
                                                HeaderText="Customer Discount %"
                                                ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                                                HeaderStyle-Width="145px" DataFormatString="{0:#####0.00}"
                                                HeaderStyle-Font-Bold="true"   />

                                            <telerik:GridDateTimeColumn DataField="FromDate" UniqueName="FromDate#"
                                                HeaderText="From Date" HeaderStyle-Width="120px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridDateTimeColumn DataField="ToDate" UniqueName="ToDate#" HeaderText="To Date"
                                                HeaderStyle-Width="120px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true"  />
                                           
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />

                                            <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt }"
                                                ReadOnly="true" HeaderText="Modification Date" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings EnablePostBackOnRowClick="true">
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true"></Scrolling>
                                        <Selecting AllowRowSelect="True" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                    </td>
                    <td align="center" valign="middle">
                        <asp:Panel ID="Panel5" runat="server">
                            <asp:Button ID="btnSaveDiscountType" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                ValidationGroup="SavingValidation" OnClick="btnSaveDiscountType_Click" CommandName="Save"
                                TabIndex="6" />
                            <asp:Button ID="Button5" runat="server" Text="Clear" CssClass="Operation_Button"
                                Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" Visible="false" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </div>

        <%-- Discount Type Mapping--%>


        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="Panel6" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                        </tr>
                        <tr style="display:none;">
                            <td>
                                <asp:Label ID="lblCustomerDiscountType" runat="server" Text="Customer Discount Type" SkinID="RequiredField"></asp:Label></td>
                            <td colspan="6" style="display:none;">

                                <asp:RadioButtonList ID="rblistDiscounttype" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblistDiscounttype_SelectedIndexChanged">
                                    <%--   <asp:ListItem Value="0"></asp:ListItem>--%>
                                    <asp:ListItem Value="0">Customer Wise</asp:ListItem>
                                    <asp:ListItem Value="1">Product Wise</asp:ListItem>
                                    <asp:ListItem Value="2">Product And Customer Wise</asp:ListItem>
                                </asp:RadioButtonList>

                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <%--//Bill Grid ID=1 end--%>



        <%--//Discount Product Grid ID=2 start--%>
          
        <div class="Control_Holder_Head" id="divCustomer_ProductDiscountTypeMappingDetail" runat="server">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="ProductWise Discount Mapping" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label>
                      <asp:Label ID="ProductWiseDiscount" runat="server" Text="ProductWise Discount Mapping" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label>
                   
                </a>
            </h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeInformation" runat="server">
                 
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdCustomer_ProductDiscountTypeMappingDetail" runat="server" SkinID="Pages_Grid_Without_Height"
                                    Height="300px" OnPreRender="grdCustomer_ProductDiscountTypeMappingDetail_PreRender" OnNeedDataSource="grdCustomer_ProductDiscountTypeMappingDetail_NeedDataSource"
                                    OnItemCreated="grdCustomer_ProductDiscountTypeMappingDetail_ItemCreated" OnItemDataBound="grdCustomer_ProductDiscountTypeMappingDetail_ItemDataBound"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdCustomer_ProductDiscountTypeMappingDetail_ItemCommand">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdCustomer_ProductDiscountTypeMappingDetail)" TabIndex="5">
                                            </asp:LinkButton>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                           <asp:Label ID="lblFixedColumnTextProductWise"  runat="server" SkinID="No_Skin"></asp:Label>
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
                                             <telerik:GridCheckBoxColumn DataField="IsDeactivate" UniqueName="IsDeactivate" HeaderText="Deactivate"
                                                DataType="System.Boolean" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="false" />
                                            <telerik:GridNumericColumn DataField="ProductDiscountID" UniqueName="ProductDiscountID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID#"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Code"
                                                HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="Product" HeaderText="Product" HeaderStyle-Width="200px"
                                                DataType="System.String" UniqueName="Product" HeaderStyle-Font-Italic="true" />

                                            <telerik:GridBoundColumn DataField="ProductDiscount" UniqueName="ProductDiscount#" HeaderText="Product Discount %" ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" HeaderStyle-Width="165px" DataFormatString="{0:0.##}" 
                                                HeaderStyle-Font-Bold="true" />
                                            <telerik:GridDateTimeColumn DataField="FromDate" UniqueName="FromDate#"
                                                HeaderText="From Date" HeaderStyle-Width="120px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" Visible="false" />
                                            <telerik:GridDateTimeColumn DataField="ToDate" UniqueName="ToDate#" HeaderText="To Date"
                                                HeaderStyle-Width="120px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />

                                            <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt }"
                                                ReadOnly="true" HeaderText="Modification Date" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                    </td>
                    <td align="center" valign="middle">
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
        </div>

        <%--//Discount Product Grid  ID=2 end--%>





     


        <div id="DivProductAndBill" runat="server" visible="false">
            <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                    </td>
                    <td align="center" valign="middle">
                        <asp:Panel ID="Panel3" runat="server">
                            <asp:Button ID="btnSaveBillProduct" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                                TabIndex="6" />
                            <asp:Button ID="Button4" runat="server" Text="Clear" CssClass="Operation_Button"
                                Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" Visible="false" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </div>


        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="Auto">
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
            <table class="PanelTable">

                <tr align="center">
                    <th>Validation</th>
                </tr>
                <tr align="center">
                    <td>MaxPercentageDiscount</td>

                </tr>
                <tr align="center">
                    <td>From Date Mandatrory</td>
                </tr>
                <tr align="center">
                    <td>Select on Type of Discount</td>
                </tr>
            </table>
        </telerik:RadToolTip>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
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
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:SqlDataSource ID="dsType" runat="server" OnInit="dsType_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    </form>
</body>
</html>

