<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MHrInformation.aspx.cs" Inherits="MetaCube.HR.pg_hr_MHrInformation" Theme="MetaCubeSkin" StylesheetTheme ="HRSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
<script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/Script.js" type="text/javascript"></script>
     
</head>
<body id="body1" runat="server">
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxPanel ID="ajxpnl" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Image">
                    <img src ="../Image/HR_Screen_Image.gif" />
                </td>
                <td  class ="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="[HR DETAIL] : "></asp:Label>
                </td>
                <td class ="Screen_Help" align ="center">
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt = "" src ="../Image/HR_Screen_Help.gif" vspace="-20px" />  
                </td>
            </tr>
        </table>
        <br />
        
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true">
                            
                                
                        </telerik:RadNumericTextBox>
                        <%--                            <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                            Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                            CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_Top" runat="server">
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation"
                            OnClick="btnSave_Click" CommandName="Save" />
                        <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnCancel_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <br/>
        
        <div class="Control_Holder_Head"> 
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="HR Details" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
            <div class="Control_Holder">
                <table class ="PanelTable">
                    <tr>
                        <td style="width:150px" align = "right" >
                            <asp:Label ID="lblEmployeeCode" runat="server" Text="Employee" SkinID="RequiredField"></asp:Label>
                        </td> 
                        <td style="width:270px">
                            <telerik:RadTextBox SkinID="HR_Mid_Text" ID="txtEmployeeCode" runat="server" AutoPostBack="true" OnTextChanged="txtEmployeeCode_TextChanged" >
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnEmployeeCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation" ></asp:RequiredFieldValidator>
                        </td>
                        <td  style="width:120px" align = "right">
                        <asp:Label ID="lblEmployeeDescription" runat="server" Text="Description"></asp:Label>
                            
                        </td> 
                        <td>
                            <telerik:RadTextBox SkinID="HR_Description_Text" ID="txtEmployeeDescription" runat="server">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        </td>
                    </tr>  
                    <tr>
                        <td align = "right" >
                            <asp:Label ID="lblBloodGroup" runat="server" Text="Blood group"></asp:Label>    
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="HR_Mid_Combo" ID="cmbBloodGroup" runat="server">
                            </telerik:RadComboBox> 
                        </td>
                         <td align = "right" >
                            <asp:Label ID="lblCasteCategory" runat="server" Text="Caste category"></asp:Label>
                        </td> 
                        <td>
                            <telerik:RadComboBox SkinID="HR_Mid_Combo" ID="txtCasteCategory" runat="server">
                            </telerik:RadComboBox> 
                        </td>
                    </tr>
                    <tr>
                       <td align = "right" >
                            <asp:Label ID="lblNationality" runat="server" Text="Nationality"></asp:Label>
                        </td> 
                        <td>
                            <telerik:RadComboBox SkinID="HR_Mid_Combo" ID="cmbNationality" runat="server">
                            </telerik:RadComboBox> 
                        </td>
                        <td align = "right" >
                            &nbsp;
                        </td> 
                        <td>
                            &nbsp;
                        </td>
                        
                    </tr>
                    <tr>
                        <td align = "right" valign="top" >
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td> 
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="HR_Mid_Remark_Text" ID="txtRemark" runat="server">
                            </telerik:RadTextBox> 
                        </td>
                    </tr>
                </table>
                <table class ="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadTabStrip 
                                ID="RadTabStrip1" 
                                runat="server" 
                                MultiPageID ="RadMultiPage1"
                                >       
                                <Tabs>
                                    <telerik:RadTab Text="Identification Detail" PageViewID = "RadPageViewIdentificationDetail" > 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Images" PageViewID = "RadPageViewImages"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Reference" PageViewID = "RadPageViewReference"> 
                                    </telerik:RadTab>
                                </Tabs>                                             
                            </telerik:RadTabStrip >
                            <telerik:RadMultiPage ID="RadMultiPage1" runat="server" Width="100%" BorderWidth="1px">
                                <telerik:RadPageView ID="RadPageViewIdentificationDetail" runat="server" Selected="true">
                                    <table>
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdIdentification" runat="server"
                                                         SkinID="HR_Grid" 
                                                        AutoGenerateColumns="false"
                                                        AllowPaging = "true" 
                                                        Width="880px"
                                                        PageSize="10"
                                                        OnPreRender="grdIdentification_PreRender" 
                                                        GridLines="Both" 
                                                        OnNeedDataSource="grdIdentification_NeedDataSource"
                                                        OnItemDataBound="grdIdentification_ItemDataBound"
                                                        OnItemCommand="grdIdentification_ItemCommand"
                                                    >
                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
		                                                    <Columns >
                                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
                                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                                            <%--<telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true" HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" />--%>
                                                            <telerik:GridNumericColumn DataField = "IdentificationDetailID" UniqueName="IdentificationDetailID" Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32"/>
                                                            <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" DataType="System.Int32"/>
                                                            <telerik:GridDropDownColumn DataField = "IdentificationUserDefineTypeID" UniqueName="IdentificationUserDefineTypeID#" HeaderText="Identification"  HeaderStyle-Width="200px" DataType="System.Int32" ListTextField="Description" ListValueField="UserDefineTypeID" DataSourceID="dsIdentification"></telerik:GridDropDownColumn>
                                                            <telerik:GridBoundColumn DataField = "DocumentNumber" UniqueName = "DocumentNumber#" HeaderText="Document Number"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "DocumentNumber1" UniqueName = "DocumentNumber1" HeaderText="Document Number1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField = "PlaceOfIssue" UniqueName = "PlaceOfIssue#" HeaderText="Place Of Issue"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "PlaceOfIssue1" UniqueName = "PlaceOfIssue1" HeaderText="Place Of Issue1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField = "IssuingAuthority" UniqueName = "IssuingAuthority#" HeaderText="Issuing Authority"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "IssuingAuthority1" UniqueName = "IssuingAuthority1" HeaderText="Issuing Authority1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridDateTimeColumn DataField = "DateOfIssue" UniqueName="DateOfIssue#" HeaderText="Date Of Issue" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
                                                            <telerik:GridDateTimeColumn DataField = "ValidFrom" UniqueName="ValidFrom#" HeaderText="Valid From" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
                                                            <telerik:GridDateTimeColumn DataField = "ValidTill" UniqueName="ValidTill#" HeaderText="Valid Till" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
                                                            <telerik:GridBoundColumn DataField = "Remark" UniqueName = "Remark" HeaderText="Remark"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Remark1" UniqueName = "Remark1" HeaderText="Remark1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
                                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
	                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                                        </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings AllowKeyboardNavigation="true" >
	                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
	                                                    <Selecting AllowRowSelect="true" />
	                                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
	                                                    </ClientSettings>
	                                                    </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>   
                                <telerik:RadPageView ID="RadPageViewImages" runat="server">
                                    <table class ="PanelTable">
                                            <tr>
                                                <td align = "right" style = "width:145px;" >
                                                    <asp:Label ID="lblScanDocumentClass" runat="server" Text="Scan document class"></asp:Label>
                                                </td> 
                                                <td style = "width:230px">
                                                    <telerik:RadComboBox SkinID="HR_Mid_Combo" ID="cmbScanDocumentClass" runat="server">
                                                    </telerik:RadComboBox>
                                                </td>
                                                <td style = "width:145px;" align = "right" >
                                                    <asp:Label ID="lblTaxClass" runat="server" Text="Tax class"></asp:Label>
                                                </td> 
                                                <td>
                                                    <telerik:RadComboBox SkinID="HR_Mid_Combo" ID="cmbTaxClass" runat="server">
                                                    </telerik:RadComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <telerik:RadGrid SkinID="HR_Grid"  
                                                        ID ="grdScanDocument" 
                                                        runat ="server" 
                                                        AutoGenerateColumns="false" 
                                                        GridLines="Both"
                                                        Width="400px" Height="150px">
                                                        <MasterTableView Width="100%">
                                                            <Columns >
                                                                <telerik:GridBoundColumn DataField = "Attribute" HeaderText="Attribute" DataType="System.Int16" HeaderStyle-Width="50px" />
                                                                <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.Int16" HeaderStyle-Width="100px" />
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings>
                                                            <Scrolling AllowScroll="true" UseStaticHeaders="true">
                                                            </Scrolling>
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </td>
                                                <td colspan="2">
                                                    <telerik:RadGrid SkinID="HR_Grid"  
                                                        ID ="grdTexInformation" 
                                                        runat ="server" 
                                                        AutoGenerateColumns="false" 
                                                        GridLines="Both"
                                                        Width="400px"
                                                        Height="150px">
                                                        <MasterTableView Width="100%">
                                                            <Columns >
                                                                <telerik:GridBoundColumn DataField = "Attribute" HeaderText="Attribute" DataType="System.Int16" HeaderStyle-Width="50px" />
                                                                <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.Int16" HeaderStyle-Width="100px" />
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings>
                                                            <Scrolling AllowScroll="true" UseStaticHeaders="true">
                                                            </Scrolling>
                                                        </ClientSettings>
                                                        <PagerStyle AlwaysVisible="true" />
                                                    </telerik:RadGrid>
                                                </td>
                                            </tr>
                                      </table>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewReference" runat="server">
                                    <table class ="PanelTable">
                                        <tr>
                                            <td>
                                                <telerik:RadTextBox SkinID="HR_Max_x_Text" ID="txtReference" runat="server"  TextMode="MultiLine"></telerik:RadTextBox>
                                            </td>
                                         </tr> 
                                    </table>                               
                                </telerik:RadPageView>
                            </telerik:RadMultiPage>
                        </td>
                    </tr>
                </table>
                <table class ="PanelTable">
                        <tr>
                            <td>
                            <telerik:RadTabStrip 
                                ID="RadTabStrip2" 
                                runat="server" 
                                MultiPageID ="RadMultiPage2"
                                >       
                                <Tabs>
                                    <telerik:RadTab Text="Training Dtl" PageViewID = "RadPageViewTrainingAttended" Width="90px"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Displinary Actions" PageViewID = "RadPageDisciplinaryActions" Width="110px"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Accidents" PageViewID = "RadPageViewAccidents" Width="75px"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Extra Curricular" PageViewID = "RadPageViewExtraCurricular" Width="110px"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Family Dtl" PageViewID = "RadPageViewFamilyDetails" Width="80px"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Other Dtl" PageViewID = "RadPageViewOtherDetails" Visible="false"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Special Date" PageViewID = "RadPageViewSpecialDate" Width="90px"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Qualification Dtl" PageViewID = "RadPageViewQualificationDetails" Width="110px"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Work Exp" PageViewID = "RadPageViewWorkExp" Width="75px"> 
                                    </telerik:RadTab>
                                    <telerik:RadTab Text="Lang Known" PageViewID = "RadPageViewLanguagesKnown" Width="95px"> 
                                    </telerik:RadTab>
                                </Tabs>                                             
                            </telerik:RadTabStrip >
                            <telerik:RadMultiPage ID="RadMultiPage2" runat="server" Width="950" BorderWidth="1px">
                                <telerik:RadPageView ID="RadPageViewTrainingAttended" runat="server" Selected="true">
                                     <table>
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdTrainingAttended" runat="server"
                                                         SkinID="HR_Grid" 
                                                        AutoGenerateColumns="false"
                                                        AllowPaging = "true" 
                                                        Width="880px"
                                                        PageSize="10"
                                                        OnPreRender="grdTrainingAttended_PreRender" 
                                                        GridLines="Both" 
                                                        OnNeedDataSource="grdTrainingAttended_NeedDataSource"
                                                        OnItemDataBound="grdTrainingAttended_ItemDataBound"
                                                        OnItemCommand="grdTrainingAttended_ItemCommand"
                                                    >
                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
		                                                    <Columns >
                                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
                                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                                            <%--<telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true" HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" />--%>
                                                            <telerik:GridNumericColumn DataField = "TrainingDetailID" UniqueName="TrainingDetailID" Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32"/>
                                                            <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" DataType="System.Int32"/>
                                                            <telerik:GridBoundColumn DataField = "TrainingName" UniqueName = "TrainingName#" HeaderText="TrainingName"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "TrainingName1" UniqueName = "TrainingName1" HeaderText="TrainingName1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField = "Location" UniqueName = "Location#" HeaderText="Location"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Location1" UniqueName = "Location1" HeaderText="Location1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField = "Comments" UniqueName = "Comments" HeaderText="Comments"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Comments1" UniqueName = "Comments1" HeaderText="Comments1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridDateTimeColumn DataField = "FromDate" UniqueName="FromDate#" HeaderText="FromDate" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
		                                                    <telerik:GridDateTimeColumn DataField = "ToDate" UniqueName="ToDate#" HeaderText="ToDate" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
		                                                    <telerik:GridBoundColumn DataField = "Remark" UniqueName = "Remark" HeaderText="Remark"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Remark1" UniqueName = "Remark1" HeaderText="Remark1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
                                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
	                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                                        </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings AllowKeyboardNavigation="true" >
	                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
	                                                    <Selecting AllowRowSelect="true" />
	                                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
	                                                    </ClientSettings>
	                                                    </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageDisciplinaryActions" runat="server">
                                     <table>
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdDisciplinaryActions" runat="server"
                                                         SkinID="HR_Grid" 
                                                        AutoGenerateColumns="false"
                                                        AllowPaging = "true" 
                                                        Width="880px"
                                                        PageSize="10"
                                                        OnPreRender="grdDisciplinaryActions_PreRender" 
                                                        GridLines="Both" 
                                                        OnNeedDataSource="grdDisciplinaryActions_NeedDataSource"
                                                        OnItemDataBound="grdDisciplinaryActions_ItemDataBound"                                                       
                                                        OnItemCommand="grdDisciplinaryActions_ItemCommand"
                                                        OnItemCreated ="grdDisciplinaryActions_ItemCreated"
                                                    >
                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
		                                                    <Columns >
                                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
                                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                                            <%--<telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true" HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" />--%>
                                                            <telerik:GridNumericColumn DataField = "DisciplinaryActionID" UniqueName="DisciplinaryActionID" Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32"/>
                                                            <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" DataType="System.Int32"/>
                                                            <telerik:GridBoundColumn DataField = "Memo" UniqueName = "Memo#" HeaderText="Memo"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Memo1" UniqueName = "Memo1" HeaderText="Memo1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridNumericColumn DataField = "IssueByEmployeeID" UniqueName="IssueByEmployeeID#" Visible="false" NumericType = "Number" DataType="System.Int32"/>
                                                            <telerik:GridBoundColumn DataField = "IssueByEmployeeCode" UniqueName = "IssueByEmployeeCode" HeaderText="Issue By Employee Code"  HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "IssueByEmployee" UniqueName = "IssueByEmployee" HeaderText="IssueByEmployee"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridDateTimeColumn DataField = "IssueDate" UniqueName="IssueDate#" HeaderText="IssueDate" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
		                                                    <telerik:GridBoundColumn DataField = "Comment" UniqueName = "Comment" HeaderText="Comments"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Comment1" UniqueName = "Comment1" HeaderText="Comments1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
                                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
	                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                                        </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings AllowKeyboardNavigation="true" >
	                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
	                                                    <Selecting AllowRowSelect="true" />
	                                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
	                                                    </ClientSettings>
	                                                    </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewAccidents" runat="server">
                                    <table>
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdAccident" runat="server"
                                                         SkinID="HR_Grid" 
                                                        AutoGenerateColumns="false"
                                                        AllowPaging = "true" 
                                                        Width="880px"
                                                        PageSize="10"
                                                        OnPreRender="grdAccident_PreRender" 
                                                        GridLines="Both" 
                                                        OnNeedDataSource="grdAccident_NeedDataSource"
                                                        OnItemDataBound="grdAccident_ItemDataBound"
                                                        OnItemCommand="grdAccident_ItemCommand"
                                                    >
                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
		                                                    <Columns >
                                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
                                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                                            <%--<telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true" HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" />--%>
                                                            <telerik:GridNumericColumn DataField = "AccidentID" UniqueName="AccidentID" Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32"/>
                                                            <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" DataType="System.Int32"/>
                                                            <telerik:GridBoundColumn DataField = "Accident" UniqueName = "Accident#" HeaderText="Accident"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Accident1" UniqueName = "Accident1" HeaderText="Accident1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                             <telerik:GridBoundColumn DataField = "Location" UniqueName = "Location#" HeaderText="Location"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Location1" UniqueName = "Location1" HeaderText="Location1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridNumericColumn DataField = "Compensation" UniqueName="Compensation#"  HeaderText="Compensation" NumericType = "Number" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
                                                            <telerik:GridDateTimeColumn DataField = "Date" UniqueName="Date#" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
		                                                    <telerik:GridBoundColumn DataField = "Remark" UniqueName = "Remark" HeaderText="Remark"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Remark1" UniqueName = "Remark1" HeaderText="Remark1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
                                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
	                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                                        </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings AllowKeyboardNavigation="true" >
	                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
	                                                    <Selecting AllowRowSelect="true" />
	                                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
	                                                    </ClientSettings>
	                                                    </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewExtraCurricular" runat="server">
                                    <table class="PanelTable">
                                            <tr>
                                                <td>
                                                    <telerik:RadGrid SkinID="HR_Grid"  
                                                    ID ="grdExtraCurricularParticipatedDetails" 
                                                    runat ="server" 
                                                    AllowPaging = "true" 
                                                    AutoGenerateColumns="false" 
                                                    GridLines="None"
                                                    PageSize = "10"
                                                    >
                                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                                        <Columns >
                                                            <telerik:GridBoundColumn DataField = "GameActivity" HeaderText="Game / Activity" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "Event" HeaderText="Event" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "Remarks" HeaderText="Remarks" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "FromDate" HeaderText="From Date" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "ToDate" HeaderText="To Date" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                        </Columns>
                                                    </MasterTableView>
                                                    
                                                    <ClientSettings EnableRowHoverStyle="true">
                                                        <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                                    </ClientSettings>
                                                    <PagerStyle AlwaysVisible="true" />
                                                </telerik:RadGrid>
                                                </td>
                                             </tr>
                                             <tr>
                                                <td>
                                                    &nbsp;
                                                </td>
                                             </tr>
                                             <tr>
                                                <td>
                                                    <telerik:RadGrid SkinID="HR_Grid"  
                                                    ID ="grdExtracurricularAwardDetails" 
                                                    runat ="server" 
                                                    AllowPaging = "true" 
                                                    AutoGenerateColumns="false" 
                                                    GridLines="None"
                                                    
                                                    PageSize = "10"
                                                    >
                                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                                        <Columns >
                                                            <telerik:GridBoundColumn DataField = "EventActivity" HeaderText="Event / Activity" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "Award" HeaderText="Award" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "Remarks" HeaderText="Remarks" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "Date" HeaderText="Date" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                        </Columns>
                                                    </MasterTableView>
                                                    
                                                    <ClientSettings EnableRowHoverStyle="true">
                                                        <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                                    </ClientSettings>
                                                    <PagerStyle AlwaysVisible="true" />
                                                </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewFamilyDetails" runat="server">
                                    <table>
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdFamilyDetail" runat="server"
                                                         SkinID="HR_Grid" 
                                                        AutoGenerateColumns="false"
                                                        AllowPaging = "true" 
                                                        Width="880px"
                                                        PageSize="10"
                                                        OnPreRender="grdFamilyDetail_PreRender" 
                                                        GridLines="Both" 
                                                        OnNeedDataSource="grdFamilyDetail_NeedDataSource"
                                                        OnItemDataBound="grdFamilyDetail_ItemDataBound"
                                                        OnItemCommand="grdFamilyDetail_ItemCommand"
                                                    >
                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
		                                                    <Columns >
                                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
                                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                                            <%--<telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true" HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" />--%>
                                                            <telerik:GridNumericColumn DataField = "FamilyDetailID" UniqueName="FamilyDetailID" Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32"/>
                                                            <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" DataType="System.Int32"/>
                                                            <telerik:GridBoundColumn DataField = "Name" UniqueName = "Name#" HeaderText="Name"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Name1" UniqueName = "Name1" HeaderText="Name1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="False"/>
                                                            <telerik:GridDropDownColumn DataField = "RelationUserDefineTypeID" UniqueName="RelationUserDefineTypeID#" HeaderText="Relation"  HeaderStyle-Width="200px" DataType="System.Int32" ListTextField="Description" ListValueField="UserDefineTypeID" DataSourceID="dsRelationUserDefineType"></telerik:GridDropDownColumn>
                                                            <telerik:GridDropDownColumn DataField = "GenderID" UniqueName="GenderID#" HeaderText="Gender"  HeaderStyle-Width="200px" DataType="System.Int32" ListTextField="Description" ListValueField="GenderID" DataSourceID="dsGender"></telerik:GridDropDownColumn>
                                                            <telerik:GridDateTimeColumn DataField = "DateOfBirth" UniqueName="DateOfBirth#" HeaderText="Date Of Birth" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
                                                            <telerik:GridCheckBoxColumn DataField = "Dependent" HeaderText="Dependent" DataType="System.Boolean" ItemStyle-Width = "75px" HeaderStyle-Width = "75px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UniqueName="Dependent#"/>
                                                            <telerik:GridBoundColumn DataField = "Remark" UniqueName = "Remark" HeaderText="Remark"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Remark1" UniqueName = "Remark1" HeaderText="Remark1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="False"/>
                                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
                                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
	                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                                        </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings AllowKeyboardNavigation="true" >
	                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
	                                                    <Selecting AllowRowSelect="true" />
	                                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
	                                                    </ClientSettings>
	                                                    </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewOtherDetails" runat="server">
                                    <table class="PanelTable">
                                            <tr>
                                                <td>
                                                    <telerik:RadGrid SkinID="HR_Grid"  
                                                    ID ="grdOtherDetails" 
                                                    runat ="server" 
                                                    AllowPaging = "true" 
                                                    AutoGenerateColumns="false" 
                                                    GridLines="None"
                                                    PageSize = "10"
                                                    >
                                                    <MasterTableView Width="100%" HeaderStyle-HorizontalAlign = "Center" HeaderStyle-VerticalAlign = "Middle">
                                                        <Columns >
                                                            <telerik:GridBoundColumn DataField = "Description" HeaderText="Description" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "Comment" HeaderText="Comment" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                            <telerik:GridBoundColumn DataField = "Date" HeaderText="Date" DataType="System.String" HeaderStyle-Width = "200px"/>
                                                        </Columns>
                                                    </MasterTableView>
                                                    
                                                    <ClientSettings EnableRowHoverStyle="true">
                                                        <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                                    </ClientSettings>
                                                    <PagerStyle AlwaysVisible="true" />
                                                </telerik:RadGrid>
                                            </td>
                                         </tr>
                                    </table>                               
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewSpecialDate" runat="server">
                                     <table>
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdSpecialDate" runat="server"
                                                         SkinID="HR_Grid" 
                                                        AutoGenerateColumns="false"
                                                        AllowPaging = "true" 
                                                        Width="880px"
                                                        PageSize="10"
                                                        OnPreRender="grdSpecialDate_PreRender" 
                                                        GridLines="Both" 
                                                        OnNeedDataSource="grdSpecialDate_NeedDataSource"
                                                        OnItemDataBound="grdSpecialDate_ItemDataBound"
                                                        OnItemCommand="grdSpecialDate_ItemCommand"
                                                    >
                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
		                                                    <Columns >
                                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
                                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                                            <%--<telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true" HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" />--%>
                                                            <telerik:GridNumericColumn DataField = "SpecialDateID" UniqueName="SpecialDateID" Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32"/>
                                                            <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" DataType="System.Int32"/>
                                                            <telerik:GridBoundColumn DataField = "Description" UniqueName = "Description#" HeaderText="Description"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Description1" UniqueName = "Description1" HeaderText="Description1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridDateTimeColumn DataField = "Date" UniqueName="Date#" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
		                                                    <telerik:GridCheckBoxColumn DataField = "Yearly" HeaderText="Yearly" DataType="System.Boolean" ItemStyle-Width = "50px" HeaderStyle-Width = "50px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UniqueName="Yearly"/>
                                                            <telerik:GridCheckBoxColumn DataField = "ShowinPriviousMonth" HeaderText="Show In Prev. Month" DataType="System.Boolean" ItemStyle-Width = "200px" HeaderStyle-Width = "200px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UniqueName="ShowinPriviousMonth"/>
                                                            <telerik:GridBoundColumn DataField = "Remark" UniqueName = "Remark" HeaderText="Remark"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                                            <telerik:GridBoundColumn DataField = "Remark1" UniqueName = "Remark1" HeaderText="Remark1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
                                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
	                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                                        </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings AllowKeyboardNavigation="true" >
	                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
	                                                    <Selecting AllowRowSelect="true" />
	                                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
	                                                    </ClientSettings>
	                                                    </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewQualificationDetails" runat="server">
                                    <table class="PanelTable">
                                            <tr>
                                                <td>
                                                    <telerik:RadGrid
	                                                    ID ="grdQualification" 
	                                                    runat ="server" 
	                                                    SkinID="HR_Grid" 
	                                                    AutoGenerateColumns="false"
	                                                    AllowPaging = "true" 
	                                                    Width="880px"
	                                                    PageSize="10"
	                                                    OnPreRender="grdQualification_PreRender" 
	                                                    GridLines="Both" 
	                                                    OnNeedDataSource="grdQualification_NeedDataSource"
	                                                    OnItemDataBound="grdQualification_ItemDataBound"
	                                                    OnItemCommand="grdQualification_ItemCommand"
	                                                    AllowCustomPaging="true" 
	                                                    >
	                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
		                                                    <Columns>
			                                                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
			                                                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
			                                                    <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true" HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" />
			                                                    <telerik:GridNumericColumn DataField = "QualificationID" UniqueName="QualificationID" Visible="false" ReadOnly="true" NumericType = "Number" DataType="System.Int32"/>
			                                                    <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" DataType="System.Int32"/>
			                                                    <telerik:GridDropDownColumn DataField = "QualificationUserDefineTypeID" UniqueName="QualificationUserDefineTypeID#" HeaderText="Qualification"  HeaderStyle-Width="200px" DataType="System.Int32" ListTextField="Description" ListValueField="UserDefineTypeID" DataSourceID="dsQualification"/>
			                                                    <telerik:GridDropDownColumn DataField = "InstitutionUserDefineTypeID" UniqueName="InstitutionUserDefineTypeID#" HeaderText="Institution"  HeaderStyle-Width="200px" DataType="System.Int32" ListTextField="Description" ListValueField="UserDefineTypeID" DataSourceID="dsInstitution"/>
			                                                    <telerik:GridDropDownColumn DataField = "QualificationNatureID" UniqueName = "QualificationNatureID#" HeaderText="Qualification Nature"  HeaderStyle-Width="200px" DataType="System.Byte" ListTextField="Description" ListValueField="QualificationNatureID" DataSourceID="dsQualificationNature"></telerik:GridDropDownColumn>
			                                                    <telerik:GridNumericColumn DataField = "Percentage" UniqueName = "Percentage#" HeaderText="Percentage" DataType="System.Decimal" HeaderStyle-Width="150px"/>
			                                                    <telerik:GridDropDownColumn DataField = "QualificationClassID" UniqueName = "QualificationClassID#" HeaderText="Qualification Class"  HeaderStyle-Width="200px" DataType="System.Byte" ListTextField="Description" ListValueField="QualificationClassID" DataSourceID="dsQualificationClass"></telerik:GridDropDownColumn>
			                                                    <telerik:GridDateTimeColumn DataField = "FromDate" UniqueName="FromDate#" HeaderText="FromDate" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
			                                                    <telerik:GridDateTimeColumn DataField = "ToDate" UniqueName="ToDate#" HeaderText="ToDate" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
			                                                    <telerik:GridBoundColumn DataField = "Remark" UniqueName = "Remark" HeaderText="Remark"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
			                                                    <telerik:GridBoundColumn DataField = "Remark1" UniqueName = "Remark1" HeaderText="Remark1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
			                                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
			                                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
			                                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
			                                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px" />
                                                             </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings AllowKeyboardNavigation="true" >
	                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
	                                                    <Selecting AllowRowSelect="true" />
	                                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
	                                                    </ClientSettings>
	                                                    </telerik:RadGrid>
                                                </td>
                                             </tr>
                                        </table>                                   
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewWorkExp" runat="server">
                                    <table>
                                        <tr>
                                            <td>
                                                <telerik:RadGrid ID="grdWorkExp" runat="server"
                                                         SkinID="HR_Grid" 
                                                        AutoGenerateColumns="false"
                                                        AllowPaging = "true" 
                                                        Width="880px"
                                                        PageSize="10"
                                                        OnPreRender="grdWorkExp_PreRender" 
                                                        GridLines="Both" 
                                                        OnNeedDataSource="grdWorkExp_NeedDataSource"
                                                        OnItemDataBound="grdWorkExp_ItemDataBound"
                                                        OnItemCommand="grdWorkExp_ItemCommand"
                                                    >
                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView TableLayout="Fixed" Width="880px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" EditMode="InPlace" CommandItemDisplay="Top">
		                                                    <Columns >
                                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif" InsertImageUrl="../Image/AddRecord.gif"></telerik:GridEditCommandColumn>
                                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ></telerik:GridButtonColumn>
                                                            <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true" HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" />
                                                            <telerik:GridNumericColumn DataField = "WorkExperienceID" UniqueName="WorkExpID" Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32"/>
                                                            <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" DataType="System.Int32"/>
                                                            <telerik:GridBoundColumn DataField = "Organization" UniqueName = "Organization#" HeaderText="Organization"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "Organization1" UniqueName = "Organization1" HeaderText="Organization1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridDateTimeColumn DataField = "FromDate" UniqueName="FromDate#" HeaderText="From Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
                                                            <telerik:GridDateTimeColumn DataField = "ToDate" UniqueName="ToDate#" HeaderText="To Date" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px"></telerik:GridDateTimeColumn>
                                                            <telerik:GridDropDownColumn DataField = "IndustryTypeUserDefineTypeID" UniqueName="IndustryTypeUserDefineTypeID#" HeaderText="Industry Type"  HeaderStyle-Width="200px" DataType="System.Int32" ListTextField="Description" ListValueField="UserDefineTypeID" DataSourceID="dsIndustryType"></telerik:GridDropDownColumn>
                                                            <telerik:GridNumericColumn DataField = "GrossAnnualRemuneration" UniqueName = "GrossAnnualRemuneration#" HeaderText="Gross Annual Remuneration" DataType="System.Decimal" HeaderStyle-Width="200px" NumericType="Currency"/>
                                                            <telerik:GridDropDownColumn DataField = "CurrencyID" UniqueName = "CurrencyID#" HeaderText="Currency"  HeaderStyle-Width="200px" DataType="System.Byte" ListTextField="Description" ListValueField="CurrencyID" DataSourceID="dsCurrency"></telerik:GridDropDownColumn>
                                                            <telerik:GridBoundColumn DataField = "ReasonForChange" UniqueName = "ReasonForChange" HeaderText="Reason For Change"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String"/>
                                                            <telerik:GridBoundColumn DataField = "ReasonForChange1" UniqueName = "ReasonForChange1" HeaderText="Reason For Change1"  HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false"/>
                                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By" ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px"/>
                                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"/>
                                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By" ReadOnly="true"  DataType="System.String" HeaderStyle-Width="250px" />
	                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                                        </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings AllowKeyboardNavigation="true" >
	                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
	                                                    <Selecting AllowRowSelect="true" />
	                                                    <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
	                                                    </ClientSettings>
	                                                    </telerik:RadGrid>
                                            </td>
                                        </tr>
                                    </table>
                                </telerik:RadPageView>
                                <telerik:RadPageView ID="RadPageViewLanguagesKnown" runat="server">
                                    <table class="PanelTable">
                                            <tr>
                                                <td>
                                                    <telerik:RadGrid
	                                                    ID ="grdLanguagesKnown" 
	                                                    runat ="server" 
	                                                    SkinID="HR_Grid" 
	                                                    AutoGenerateColumns="false"
	                                                    AllowMultiRowEdit="true"
	                                                    AllowPaging = "true" 
	                                                    Width="880px"
	                                                    PageSize="10"
	                                                    OnPreRender="grdLanguagesKnown_PreRender" 
	                                                    GridLines="Both" 
	                                                    AllowCustomPaging="true" 
	                                                    >
	                                                    <PagerStyle Mode="NumericPages" Visible="false"/>
	                                                    <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
		                                                    <Columns>
			                                                    <telerik:GridCheckBoxColumn DataField = "Select" HeaderText="Select" DataType="System.Boolean" ItemStyle-Width = "40px" HeaderStyle-Width = "40px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" UniqueName="Select"/>
                                                                <telerik:GridNumericColumn DataField = "EmployeeID" UniqueName="EmployeeID" Visible="false" NumericType = "Number" ReadOnly="true"/>
                                                                <telerik:GridNumericColumn DataField = "LanguageID" UniqueName="LanguageID" Visible="false" NumericType = "Number" ReadOnly="true"/>
                                                                <telerik:GridBoundColumn DataField = "Language" UniqueName = "Language" HeaderText="Language"  HeaderStyle-Width="800px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true"/>
	                                                        </Columns>
	                                                    </MasterTableView>
	                                                    <ClientSettings>
                                                            <Scrolling AllowScroll="true" UseStaticHeaders="true" EnableVirtualScrollPaging="true" SaveScrollPosition="true"/>
                                                        </ClientSettings>
	                                                    </telerik:RadGrid>
                                                </td>
                                             </tr>
                                        </table>                                   
                                </telerik:RadPageView>
                            </telerik:RadMultiPage>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head"> 
            <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Data History" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
            <div class="Control_Holder"> 
		        <table class ="PanelTable">
                    <tr>
                        <td align="right" style="width:20%" > 
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : " ></asp:Label>
                        </td>
                        <td align = "left">
                            <asp:Label ID="lblCreatedBy" runat="server" ></asp:Label>
                        </td>
                        <td align="right" style="width:35%">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : " ></asp:Label>
                        </td>
                        <td align = "left">
                            <asp:Label ID="lblCreationDate" runat="server"  ></asp:Label>
                        </td>
                     </tr>
                     <tr>
                        <td align="right">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : " ></asp:Label>
                        </td>
                        <td align = "left">
                            <asp:Label ID="lblModifyBy" runat="server"  ></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : " ></asp:Label>
                        </td>
                        <td align = "left">
                            <asp:Label ID="lblModificationDate" runat="server"  ></asp:Label>
                        </td>
                     </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
                <tr>
                    <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                        <asp:Panel ID="pnlNavigationButton" runat="server">
                            <asp:LinkButton ID="lnkbtnPrevious" runat="server" onclick="lnkbtnPrevious_Click" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                            <telerik:RadNumericTextBox  ID="txtRecord" runat="server" 
                                SkinID="HR_Tiny_TextBox_For_RecordCount" DataType="System.Int32">
                                    </telerik:RadNumericTextBox>
                            <asp:Label ID="Label1" Height = "16px" runat="server" Text="/"></asp:Label>
                            <asp:Label ID="lblRecord" Height = "16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                            <asp:LinkButton ID="lnkbtnNext" runat="server" onclick="lnkbtnNext_Click" Text =">" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                            <asp:LinkButton ID="lnkbtnGo" runat="server" onclick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton> 
                        </asp:Panel>
                    </td>
                    <td align="right" valign="middle">
                        <asp:Panel ID="pnlOperationButton" runat="server">
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button" Width="55px" CommandName = "Refresh" onclick="btnRefresh_Click"/>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button" Width="50px" CommandName = "Search" onclick="btnSearch_Click"/> <%--OnClientClick="ShowConfirmation()"--%>
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px" ValidationGroup="SavingValidation" OnClick ="btnSave_Click" CommandName = "Save"/>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Width="45px" onclick="btnDelete_Click" CommandName="Delete"/>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button" Width="45px" onclick="btnClear_Click" CommandName="Clear"/>
                            <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                            <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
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
    </telerik:RadAjaxPanel>
        <asp:SqlDataSource ID="dsQualification" runat="server" OnInit= "dsQualification_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsInstitution" runat="server" OnInit= "dsInstitution_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsQualificationNature" runat="server" OnInit= "dsQualificationNature_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsQualificationClass" runat="server" OnInit= "dsQualificationClass_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsCurrency" runat="server" OnInit= "dsCurrency_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsIndustryType" runat="server" OnInit= "dsIndustryType_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsRelationUserDefineType" runat="server" OnInit= "dsRelationUserDefineType_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsIdentification" runat="server" OnInit= "dsIdentification_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsGender" runat="server" OnInit= "dsGender_Init"></asp:SqlDataSource>
       </form>
</body>
</html>
