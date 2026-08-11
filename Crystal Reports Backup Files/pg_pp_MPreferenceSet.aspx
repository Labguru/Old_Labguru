<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MPreferenceSet.aspx.cs" Inherits="DentaSoft.Pages.pg_pp_MPreferenceSet" Theme="DentaSoftSkin" StylesheetTheme = "PagesSkin" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script> 
</head>
<body>
    <form id="frmTPriceList" runat="server">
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
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        
        <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" width="100%">
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
                <tr>
                    <%--<td class="Screen_Image">
                        <img src="../Image/Pages_Screen_Image.gif" />
                    </td>--%>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="DOCTOR PREFERENCE SET></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center" valign="middle">
                        <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" ></asp:HyperLink>
                        <img alt="" src="../Image/Pages_Screen_Help.gif" />
                    </td>
                </tr>
            </table>
            <br />
            <%--<div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Doctor Preference Set Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">--%>
                    <table class ="PanelTable" style = "width:99%;">
                        
                        <tr >
                            <td align = "right" class="trWidth">
                                <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Mid_Text" ID="txtCode" runat="server" ></telerik:RadTextBox>
                                &nbsp;
                                <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"/>
                                <asp:RequiredFieldValidator ID="rqfvCode" runat="server" 
                                    ControlToValidate="txtCode" Display="None"
                                    SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td  align = "right" >
                                <asp:Label ID="lblDescription" runat="server" Text="Description"  SkinID="RequiredAndUniqueField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Max_Text" ID="txtDescription" runat="server" ></telerik:RadTextBox>
                                 <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" 
                                    ControlToValidate="txtDescription" Display="None"
                                    SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        
                    </table>
                <%--</div>
            </div>--%>
           
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Item Price Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder">
                    <table class="PanelTable">
                        <tr>
                            <td >
                            <telerik:RadGrid ID="grdPreferenceHeadingInformation"
                                runat="server" 
                                AutoGenerateColumns="false"
                                AllowPaging="true"
                                Width="880px"                            
                                SkinID="Pages_Grid"
                                PageSize="10"
                                GridLines="Both" 
                                OnNeedDataSource="grdPreferenceHeadingInformation_NeedDataSource"
                                AllowMultiRowSelection="true" 
                             ><%--
                                OnPreRender="grdItemInformation_PreRender"
                                OnItemCreated="grdItemInformation_ItemCreated"
                                OnItemDataBound="grdItemInformation_ItemDataBound"
                                OnPageIndexChanged="grdItemInformation_PageIndexChanged"
                                OnItemCommand="grdItemInformation_ItemCommand"--%>
                              
                                 <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                            <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" 
                                                DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" >
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" 
                                                DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "50px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" >
                                            </telerik:GridCheckBoxColumn><telerik:GridDropDownColumn DataField = "PreferenceHeadingID" UniqueName="PreferenceHeading#"  HeaderText="Preference Heading" DataType="System.String" HeaderStyle-Width="200px"  ListTextField="Description" ListValueField="RoundTypeID"></telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px"/>
                                            <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                            <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                            </Columns>
                                    </MasterTableView>
                                     <ClientSettings>
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                    <PagerStyle AlwaysVisible="true" />
                                </telerik:RadGrid>
                                 <%--<asp:CompareValidator ID="cvRate" runat="server"  Display="None" SetFocusOnError="True"></asp:CompareValidator>--%>
                                 <%--<asp:CompareValidator ID="cvQuantity" runat="server" Display="None" SetFocusOnError="True" ErrorMessage="qty" ControlToCompare="tx"></asp:CompareValidator>--%>
                            </td>
                        </tr>
                    </table>
                    
                    <table class="PanelTable">
                        <tr>
                            <td >
                             <telerik:RadGrid 
                                    ID ="grdPreferenceQuestions" 
                                    runat ="server" 
                                    AutoGenerateColumns="false" 
                                    AllowPaging = "true" 
                                    OnNeedDataSource="grdPreferenceQuestions_NeedDataSource"
                                    GridLines="Both"
                                    Width="880px"
                                    AllowMultiRowSelection="true" SkinID="Pages_Grid"
                                    >
                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                        <Columns >
                                        <telerik:GridCheckBoxColumn DataField = "Edit" HeaderText="Edit" 
                                                DataType="System.Boolean" ItemStyle-Width = "30px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" >
                                            </telerik:GridCheckBoxColumn>
                                            <telerik:GridCheckBoxColumn DataField = "Delete" HeaderText="Delete" 
                                                DataType="System.Boolean" ItemStyle-Width = "30px" HeaderStyle-Width = "30px" ItemStyle-HorizontalAlign = "Center" ItemStyle-VerticalAlign = "Middle" >
                                            </telerik:GridCheckBoxColumn><telerik:GridBoundColumn DataField = "SrNo" HeaderText="Sr.No." DataType="System.String" HeaderStyle-Width="30px"/>
                                        <telerik:GridBoundColumn DataField = "PreferenceQuestions" HeaderText="Preference Questions" DataType="System.String" HeaderStyle-Width="250px"/>
                                        <telerik:GridTemplateColumn UniqueName="TemplateColumn" 
                                        InitializeTemplatesFirst="false" >
                                        <FooterStyle VerticalAlign="Middle" HorizontalAlign="Center" />
                                        <HeaderTemplate>
                                            <table id="Table1" cellspacing="0" style="width:220px;" class="myTable">
                                                <tr>
                                                    <td colspan="2" align="center">
                                                        <b>Question Type</b></td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 50%">
                                                        <b>Description</b>
                                                    </td>
                                                    <td style="width: 50%">
                                                        <b>Choices</b></td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                        <%--<ItemTemplate>
                            <table cellspacing="0" width="100%" class="myTable">
                                <tr>
                                    <td style="width: 50%">
                                        <%# Eval("ContactName") %>
                                    </td>
                                    <td style="width: 50%">
                                        <%# Eval("ContactTitle") %>
                                    </td>
                                </tr>
                            </table>
                        </ItemTemplate>--%>
                                    <ItemStyle HorizontalAlign="Center" />
                                </telerik:GridTemplateColumn>

                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px"/>
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                    <PagerStyle AlwaysVisible="true" />
                                    
                                </telerik:RadGrid>
                                 <%--<asp:CompareValidator ID="cvRate" runat="server"  Display="None" SetFocusOnError="True"></asp:CompareValidator>--%>
                                 <%--<asp:CompareValidator ID="cvQuantity" runat="server" Display="None" SetFocusOnError="True" ErrorMessage="qty" ControlToCompare="tx"></asp:CompareValidator>--%>
                            </td>
                        </tr>
                    </table>
                    
                    
                    
                    <table class="PanelTable" border="0">
                    <tr>
                        <td>
                        </td>
                        <td align="right" style="width: 200px;">
                            
                        </td>
                        <td style="width: 270px">
                            
                        </td>
                        <td style="width: 200px;" align="right">
                            <asp:CheckBox ID="chkGeneralPreference" runat="server" Text="General preference"/>
                        </td>
                        <td>
                            
                        </td>
                    </tr>
                </table>
                
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdQuestionChoices" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdQuestionChoices_NeedDataSource" GridLines="Both" Width="400px"
                                Height="200px" SkinID="Pages_Grid" AllowMultiRowSelection="true" >
                                <MasterTableView Width="100%">
                                    <Columns>
                                        <telerik:GridClientSelectColumn ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="30px"/>
                                        <telerik:GridBoundColumn DataField="QuestionChoices" HeaderText="Question Choices" DataType="System.Int16"/>
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true"></Scrolling>
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                        <td>
                            <telerik:RadGrid ID="grdApplicableProductInformation" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdApplicableProductInformation_NeedDataSource" GridLines="Both" Width="400px"
                                Height="200px" SkinID="Pages_Grid" AllowMultiRowSelection="true" >
                                <MasterTableView Width="100%">
                                    <Columns>
                                        <telerik:GridClientSelectColumn ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="30px"/>
                                        <telerik:GridBoundColumn DataField="ApplicableProduct" HeaderText="Applicable Product" DataType="System.Int16" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true"></Scrolling>
                                </ClientSettings>
                                <PagerStyle AlwaysVisible="true" />
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
                </div>
            </div>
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
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" SkinID="QualityManagement_Navigate_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox ID="txtRecord" runat="server" 
                                SkinID="Pages_Tiny_Text" DataType="System.Int32"></telerik:RadNumericTextBox>
<%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                            <asp:Label ID="Label1" Height = "16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height = "16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server" onclick="lnkbtnNext_Click" Text =">" SkinID="QualityManagement_Navigate_Button" CommandName="Next"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server" onclick="lnkbtnGo_Click" Text="Go" SkinID="QualityManagement_Navigate_Button" CommandName="GoToRecord"></asp:LinkButton> 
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
                            <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetDetailValidation" />
                        </td>
                    </tr>
                </table>
            </div>
        </telerik:RadAjaxPanel>
        <%--<asp:SqlDataSource ID="dsRoundType" runat="server" OnInit="dsRoundType_Init">
            </asp:SqlDataSource>--%>
    </form>
</body>
</html>
