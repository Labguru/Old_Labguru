<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobEntry_MultipleShades.aspx.cs" Inherits="DentaSoft.ProductionPlanning.pg_pp_TJobEntry_MultipleShades" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin"%>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script type="text/javascript">
        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow) oWindow = window.radWindow;
            else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
            return oWindow;
        }        

        function CloseWin() {
            if (event.keyCode == 27) {
                var oWindow = GetRadWindow();
                oWindow.Close();
            }
        }
        function SaveAndClose() {
            var oWindow = GetRadWindow();

            oWindow.Close();
        }
        function CloseForm() {
            var oWindow = GetRadWindow();
            oWindow.Close();
        }
        
    </script>
  <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Scripts/KeyDownEvent.js"></script>
     <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server" onkeydown="CloseWin()">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" DefaultLoadingPanelID="ajxLoadingpanel"
            ClientEvents-OnRequestStart="OnRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="grdShadeInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShadeInformation" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"/>
                    </UpdatedControls>
                </telerik:AjaxSetting>              
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShadeInformation" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"/>
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
         <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                     <telerik:AjaxUpdatedControl ControlID="grdShadeInformation" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline"/>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
             <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID"/>
                    <telerik:AjaxUpdatedControl ControlID="grdShadeInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="ComponentSearch"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
    </AjaxSettings>
    </telerik:RadAjaxManager>
         <telerik:RadGrid ID="grdShadeInformation" runat="server" SkinID="Pages_Grid_Without_Height"
        ShowHeader="true" OnPreRender="grdShadeInformation_PreRender" OnNeedDataSource="grdShadeInformation_NeedDataSource"
        OnItemCreated="grdShadeInformation_ItemCreated" OnItemDataBound="grdShadeInformation_ItemDataBound"
       OnItemCommand="grdShadeInformation_ItemCommand"
                                >
                                <MasterTableView CommandItemDisplay="Top">
                                  <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"  onkeydown="AddNewRow(grdShadeInformation)" TabIndex="1">
                                        </asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                         <asp:Label ID="lblFixedColumnText" text="Selected Shade. : " runat="server" SkinID ="No_Skin"></asp:Label>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID ="No_Skin" ></asp:Label>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" DataType="System.Boolean"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" 
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" DataType="System.Boolean"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                            <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID"    Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ToothShadeDetailID" UniqueName="ToothShadeDetailID" Visible="false"  NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"   Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ShadeID" UniqueName="ShadeID#"   Visible="false" NumericType="Number" DataType="System.Int32" /> 
                                            <telerik:GridBoundColumn DataField="ShadeCode" UniqueName="ShadeCode@" HeaderStyle-Font-Bold="true"   HeaderText="Shade Code" HeaderStyle-Width="150px" DataType="System.String"> </telerik:GridBoundColumn>                                        
                                            <telerik:GridBoundColumn DataField="Shade" UniqueName="Shade$" HeaderText="Shade" HeaderStyle-Width="250px" DataType="System.String" />  
                                            <telerik:GridNumericColumn NumericType="Number" DataField="ToothNumberSequenceID" UniqueName="ToothNumberSequenceID" Visible="false"    DataType="System.Byte" /> 
                                            <telerik:GridNumericColumn NumericType="Number" DataField="ToothDetailID" UniqueName="ToothDetailID" Visible="false"    DataType="System.Byte" />                                             
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"   ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="Modification Date" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px" />
                                            <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"    NumericType="Number" DataType="System.Int32" ></telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"    NumericType="Number" DataType="System.Int32" ></telerik:GridNumericColumn>
                                            <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"    NumericType="Number" DataType="System.Int32" ></telerik:GridNumericColumn>
                                            
                                    </Columns>
                                </MasterTableView>
                                   <ClientSettings   AllowExpandCollapse="true"  >
                                    <Selecting AllowRowSelect="true"   />
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true"  />
                                    <ClientEvents     />
                                </ClientSettings>
                            </telerik:RadGrid> 
       <table class="OperationButton_Table" border="0">
            <tr>
                <td align ="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" 
                            Width="55px" CommandName = "Save" 
                            onclick="btnSave_Click"/>
                    </asp:Panel>                        
                </td>
            </tr>
        </table>   
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>   
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window" OnClientShow="ClientShow"
        InitialBehaviors="Maximize" Behaviors="None" Modal="true" VisibleStatusbar="false" DestroyOnClose="true"
        Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    </form>
</body>
</html>
