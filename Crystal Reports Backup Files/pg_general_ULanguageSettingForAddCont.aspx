<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_general_ULanguageSettingForAddCont.aspx.cs" Inherits="DentaSoft.General.pg_general_ULanguageSettingForAddCont" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin"%>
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
        
    </script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
</head>
<body oncontextmenu="return false">
    <form id="form1" runat="server" onkeydown="CloseWin()">
    
     <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
            </telerik:RadScriptManager>
            
            <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingpnlDelete" runat="server" Transparency="10" BackgroundPosition="Center" Height="100%" Width="100%">
                <img alt="" src="../Image/LoadingProgressBar.gif" style="border:0;"/>
            </telerik:RadAjaxLoadingPanel>
                        
            <telerik:RadAjaxPanel ID="ajxmngr" runat="server" Width="100%" LoadingPanelID="RadAjaxLoadingpnlDelete">
            <div>    
    
             <table class ="PanelTable">
                <tr>
                    <td>
                      
                        <asp:HiddenField ID="hdfHideField" runat="server" />
                        <asp:HiddenField ID="hdfSessionName" runat="server" />
                    </td>
                </tr>
            </table>        
   
             <table class="PanelTable">
            <tr>
                <td>
                    <telerik:RadGrid ID="grdLanguageInfo" runat="server" AllowCustomPaging="true" 
                        AllowMultiRowEdit="true" AllowPaging="true" AutoGenerateColumns="false" 
                        OnItemDataBound="grdLanguageInfo_ItemDataBound" 
                        OnNeedDataSource="grdLanguageInfo_NeedDataSource" 
                        OnPreRender="grdLanguageInfo_PreRender" 
                        PageSize="15" SkinID="Pages_Grid_Without_Height"
                        OnPageIndexChanged="grdLanguageInfo_PageIndexChanged" 
                        Width="700px">
                        <PagerStyle Mode="NumericPages" Visible="false" />
                        <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" TableLayout="Fixed" Width="700px"
                            HeaderStyle-VerticalAlign="Middle">
                            <Columns>
                                <telerik:GridBoundColumn DataField="Language" HeaderStyle-Width="50px" 
                                    HeaderText="Language" ReadOnly="true" UniqueName="Language" />
                                     <telerik:GridBoundColumn DataField="Code" HeaderStyle-Width="50px" 
                                    HeaderText="Code" ReadOnly="true" UniqueName="Code" />
                                     <telerik:GridBoundColumn DataField="Attribute" HeaderStyle-Width="150px" 
                                    HeaderText="Attribute" ReadOnly="true" UniqueName="Attribute" />
                                <telerik:GridBoundColumn DataField="CharValue" HeaderStyle-Width="500px" 
                                    HeaderText="CharValue" UniqueName="CharValue" />                               
                                <telerik:GridBoundColumn DataField="LanguageID" 
                                    HeaderStyle-Width="150px" HeaderText="LanguageID" 
                                    UniqueName="LanguageID" visible="false"/>
                                    <telerik:GridBoundColumn DataField="ModuleID" 
                                    HeaderStyle-Width="150px" HeaderText="ModuleID" 
                                    UniqueName="ModuleID" visible="false"/>
                                    <telerik:GridBoundColumn DataField="ModuleID" 
                                    HeaderStyle-Width="150px" HeaderText="ModuleReferenceID" 
                                    UniqueName="ModuleReferenceID" visible="false"/>
                                    <telerik:GridBoundColumn DataField="ClassAttributeID" 
                                    HeaderStyle-Width="150px" HeaderText="ClassAttributeID" 
                                    UniqueName="ClassAttributeID" visible="false"/>
                            </Columns>
                        </MasterTableView>
                        <ClientSettings>
                            <Scrolling AllowScroll="true"
                                SaveScrollPosition="true" UseStaticHeaders="true" />
                        </ClientSettings>
                    </telerik:RadGrid>
                </td>
            </tr>
        </table>
        
             <table class="OperationButton_Table" border="0">
            <tr>
                <td>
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
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
            </div>   
            
            </div>
            
            </telerik:RadAjaxPanel>
   
    </form>
</body>
</html>
