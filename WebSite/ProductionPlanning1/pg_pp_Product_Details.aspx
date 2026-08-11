<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Product_Details.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning1.pg_pp_Product_Details" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN   " "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            //function Open_Coupon(varCouponID) {
            //    //var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning1/pg_pp_MCoupon_AddAdditionalInformation.aspx?CouponID=" + varCouponID, "rdWinLinkPage");
            //    var oWnd = radopen("../ProductionPlanning1/pg_pp_MCoupon_AddAdditionalInformation.aspx?CouponID=" + varCouponID, "RadWindow1");
            //   // ClientShow(oWnd);
            //    oWnd.Center();
            //}

            function Open_Coupon(varCouponID) {

                var oWnd = radopen("../ProductionPlanning1/pg_pp_MCoupon_AddAdditionalInformation.aspx?CouponID=" + varCouponID, "RadWindow1");
                oWnd.Center();
            }


        </script>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmWarrantyCardConfiguration" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="grdProductDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProductDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDiscountName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkUsePercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkCouponRequired" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartdate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEnddate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPreUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbEvents" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountFlatCharge" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkUsePercentage">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblDiscountPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDiscountAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDiscountAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Label3" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProductDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProductDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbEvents">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbEvents" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="PRODUCT DETAIL"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Detail Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1"></td>
                    <td class="TD2"></td>
                    <td class="TD3"></td>
                    <td class="TD4"></td>
                    <td class="TD5"></td>
                    <td class="TD6"></td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblDiscountName" runat="server" Text="Discount Name" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtDiscountName" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            TabIndex="1">
                        </telerik:RadTextBox>
                    </td>

                    <td>
                        <asp:Label ID="lblDiscounType" runat="server" Text="Discount type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDiscountName" runat="server" TabIndex="5">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="" />
                                <telerik:RadComboBoxItem Value="1" Text="Discount" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:CheckBox ID="chkUsePercentage" runat="server" Text="Use Percentage"
                            OnCheckedChanged="chkUsePercentage_Clicked" AutoPostBack="true"></asp:CheckBox>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td>
                        <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadNumericTextBox ID="txtDiscountAmt" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            TabIndex="1" MinValue="0">
                            <NumberFormat DecimalDigits="2" />
                        </telerik:RadNumericTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblDiscountPercentage" runat="server" Text="Discount Percentage" Visible="false"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadNumericTextBox ID="txtDiscountPercentage" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            TabIndex="1" Visible="false" MaxValue="100" MinValue="0" MaxLength="5" Type="Percent">
                            <NumberFormat DecimalDigits="2" PositivePattern="n %" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblStartDate" runat="server" Text="Start Date" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartdate" runat="server">
                        </telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Label ID="lblEndDate" runat="server" Text="End Date"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEnddate" runat="server">
                        </telerik:RadDatePicker>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:CheckBox ID="chkCouponRequired" runat="server" Text="Coupon Required"></asp:CheckBox>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td>
                        <asp:Label ID="lblPreUnits" runat="server" Text="Discount Per Units" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadNumericTextBox ID="txtPreUnits" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            TabIndex="1">
                            <NumberFormat DecimalDigits="2" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblEvents" runat="server" Text="Events" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbEvents" runat="server" TabIndex="5">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblDiscountFlatAmt" runat="server" Text="Discount Flat Charge "></asp:Label>
                    </td>
                    <td>
                        <telerik:RadNumericTextBox ID="txtDiscountFlatCharge" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            TabIndex="10" MinValue="0">
                            <NumberFormat DecimalDigits="2" />
                        </telerik:RadNumericTextBox>
                    </td>

                </tr>
            </table>
            </telerik:RadPageView>


            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdProductDetails" runat="server" OnNeedDataSource="grdProductDetails_NeedDataSource"
                                SkinID="Pages_Grid_Without_Height" OnPreRender="grdProductDetails_PreRender" OnItemCommand="grdProductDetails_ItemCommand"
                                OnItemDataBound="grdProductDetails_ItemDataBound" OnItemCreated="grdProductDetails_ItemCreated"
                                Height="300px">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdProductDetails)" TabIndex="18">
                                        </asp:LinkButton>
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
                                        <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID#"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode"
                                            HeaderText="Product Code" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Product" UniqueName="Product"
                                            HeaderText="Product" HeaderStyle-Width="250px" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remarks" UniqueName="Remarks"
                                            HeaderText="Remarks" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="false"
                                            DataType="System.String" />
                                        <telerik:GridNumericColumn DataField="ApplicableProductsID" UniqueName="ApplicableProductsID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OldProductID" UniqueName="OldProductID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" Visible="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label4" runat="server" Text="Coupon Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlLinkButton" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnAddAdditionalInformation" runat="server" Text="Add Additional Remark"
                                    CssClass="Operation_Button" TabIndex="48" OnClick="lnkbtnAddAdditionalInformation_Click"/>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button" Visible="false"
                            Width="45px" CommandName="Print" TabIndex="21" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="22" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button" Visible="false"
                            Width="50px" CommandName="Search" TabIndex="23" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="24" Visible="false" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Visible="false"
                            Width="45px" CommandName="Delete" TabIndex="25" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="26" Visible="false" />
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
                            <asp:ValidationSummary ID="VGetSummary" runat="server" ValidationGroup="GetValidation"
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
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">

            <asp:RequiredFieldValidator ID="rqfvStartdate" runat="server" ControlToValidate="dtpStartdate"
                Display="None" ErrorMessage="Please Provide Start Date." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvEvents" runat="server" ControlToValidate="cmbEvents"
                Display="None" ErrorMessage="Please Select Events." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>

