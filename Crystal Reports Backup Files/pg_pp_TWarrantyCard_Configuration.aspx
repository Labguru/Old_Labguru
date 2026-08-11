<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TWarrantyCard_Configuration.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning1.pg_pp_TWarrantyCard_Configuration" Theme="DentaSoftSkin"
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
                        <telerik:AjaxUpdatedControl ControlID="grdWarrantyCardConfg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdWarrantyCardConfg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdWarrantyCardConfg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdWarrantyCardConfg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdWarrantyCardConfg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="grdWarrantyCardConfg">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpADDRemark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                  <telerik:AjaxSetting AjaxControlID="btnSaveRemark">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdWarrantyCardConfg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="WARRANTY CARD CONFIGURATION"></asp:Label>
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
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdWarrantyCardConfg" runat="server" OnNeedDataSource="grdWarrantyCardConfg_NeedDataSource"
                                SkinID="Pages_Grid_Without_Height" OnPreRender="grdWarrantyCardConfg_PreRender" OnItemCommand="grdWarrantyCardConfg_ItemCommand"
                                OnItemDataBound="grdWarrantyCardConfg_ItemDataBound" OnItemCreated="grdWarrantyCardConfg_ItemCreated"
                                Height="450px">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdWarrantyCardConfg)" TabIndex="18">
                                        </asp:LinkButton>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                            EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridNumericColumn DataField="WarrantyCardDetailID" UniqueName="WarrantyCardDetailID"
                                            Visible="false" ReadOnly="true" NumericType="Number" HeaderStyle-Width="150px" />

                                         <telerik:GridDropDownColumn DataField="Template" UniqueName="Template#"
                                            HeaderText="Template" DataType="System.Byte" HeaderStyle-Width="60px"
                                            DataSourceID="dsTemplate" ListTextField="Description" ListValueField="WarrantyCardTemplateID"
                                            HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>

                                         <telerik:GridDropDownColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID#"
                                            HeaderText="OU" DataType="System.Byte" HeaderStyle-Width="90px"
                                            DataSourceID="dsOU" ListTextField="Description" ListValueField="OrganizationUnitID"
                                            HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>

                                         <telerik:GridCheckBoxColumn DataField="IsLifeTimeWarranty" UniqueName="IsLifeTimeWarranty" HeaderText="Life Time Warranty"
                                                DataType="System.Boolean" HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridCheckBoxColumn>

                                        <telerik:GridNumericColumn DataField="Warranty" UniqueName="Warranty" HeaderText="Warranty(Years)"
                                        HeaderStyle-Width="75px" Visible="true" DataType="System.Int32" NumericType="Number" HeaderStyle-Font-Bold="true" >
                                        </telerik:GridNumericColumn>

                                        <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName#" HeaderText="Print File Name"
                                            HeaderStyle-Width="80px" DataType="System.String" Visible="true" HeaderStyle-Font-Bold="true"/>

                                         <telerik:GridBoundColumn DataField="EFileName" UniqueName="EFileName#" HeaderText="E File Name"
                                            HeaderStyle-Width="80px" DataType="System.String" Visible="true" HeaderStyle-Font-Bold="true"/>

                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode"
                                            HeaderText="Customer Code" HeaderStyle-Width="40px" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer"
                                            HeaderText="Customer" HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />

                                         <telerik:GridBoundColumn DataField="LegacyCode" UniqueName="LegacyCode"
                                            HeaderText="LegacyCode" HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false" />

                                         <telerik:GridBoundColumn DataField="TemplateText" UniqueName="TemplateText"
                                            HeaderText="TemplateText" HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false" />

                                          <telerik:GridTemplateColumn UniqueName="AddRemark" HeaderStyle-Width="80px" HeaderText="Add Remark"
                                                    HeaderStyle-Font-Bold="false"  ItemStyle-HorizontalAlign="Center"
                                                    ItemStyle-VerticalAlign="Middle" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton Text='<%# Eval("RemarksCount")%>' ID="lnkbtnADDRemark" runat="server" OnClick="lnkbtnADDRemark_Click"
                                                            ForeColor="Blue"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>

                                         <telerik:GridBoundColumn DataField="LastRemark" UniqueName="LastRemark"
                                            HeaderText="Last Remark" HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" ReadOnly="true" />    
                                       <%-- tet--%>
                                        <telerik:GridBoundColumn DataField="LastRemarkDatetime" UniqueName="Last Remark Datetime" HeaderText="Last Remark DateTime" 
                                            DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            DataType="System.DateTime" HeaderStyle-Width="130px" Visible="true" ReadOnly="true" />

                                   

                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>


            <telerik:RadToolTip ID="tltpADDRemark" Position="TopCenter" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto">
            <div class="Control_Holder">
                <asp:Panel ID="pnlAddRemark" runat="server">
                    <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 40px; margin-right: 40px;width: 680px;margin-top:5px;">
                    <table>
                        <tr align="center">
                            <asp:Label ID="tltpAddRemrk" runat="server" Text="AddRemrk" style="font-family: revert; font-size: 15px;font-weight: 500;color: blue;"></asp:Label>
                        </tr>
                    </table>
                </div> 
                    <br />
                    <asp:Table runat="server">
                        <asp:TableRow>
                            <asp:TableCell VerticalAlign="Middle">
                              &nbsp; &nbsp; &nbsp;
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle">
                          <label>Remark</label>
                            </asp:TableCell>
                              <asp:TableCell VerticalAlign="Middle">
                              &nbsp; &nbsp; &nbsp;
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle" >
                             <telerik:RadTextBox SkinID="Pages_Text_Remark_WithoutWidth" Width="600px" ID="txtRemark" runat="server"
                                                TabIndex="107" TextMode="MultiLine" MaxLength="500">
                                            </telerik:RadTextBox>

                         <%--  <telerik:RadTextBox SkinID="Pages_Text" ID="txtRemark" runat="server"  TabIndex="27"  Columns="30"  >  </telerik:RadTextBox>--%>
                            </asp:TableCell>
                             <asp:TableCell VerticalAlign="Middle">
                             <asp:Button ID="btnSaveRemark" runat="server" Text="Save" CssClass=btn_TurGreen TabIndex="30" OnClick="btnSaveRemark_Click" />
                            </asp:TableCell>
                        </asp:TableRow>
                        
                        
                    </asp:Table>
                    <%--  <table>
                        <tr>
                            <td colspan="4"></td>
                            <td style="padding-left:362px;">
                                 <asp:Button ID="btnSaveRemark" runat="server" Text="Save" CssClass=btn_TurGreen TabIndex="30" />
                            </td>
                        </tr>
                    </table>--%>
                    <div style="height:20px;"> </div>
                    

                      
                        <telerik:RadGrid ID="grdWarrantyCardConfgRemark" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Without_Height"
                        TabIndex="-1" AllowMultiRowEdit="true" >
                        <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="WarrantyCardDetailRemark">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="None">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                    runat="server" />
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridNumericColumn DataField="WarrantyCardDetailID" UniqueName="WarrantyCardDetailID"
                                            Visible="false" ReadOnly="true" NumericType="Number" HeaderStyle-Width="150px" />

                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark"
                                            HeaderText="Remark" HeaderStyle-Width="200px" DataType="System.String" />

                                          <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />

                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" 
                                            DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />

                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>

                   
                  
                   
                </asp:Panel>
            </div>
        </telerik:RadToolTip>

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
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="24" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Visible="false"
                            Width="45px" CommandName="Delete" TabIndex="25" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="26" />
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
         <asp:SqlDataSource ID="dsTemplate" runat="server" OnInit="dsTemplate_Init"></asp:SqlDataSource>
         <asp:SqlDataSource ID="dsOU" runat="server" OnInit="dsOU_Init"></asp:SqlDataSource>
    </form>
</body>
</html>

