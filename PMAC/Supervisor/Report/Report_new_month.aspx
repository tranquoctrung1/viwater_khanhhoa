<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" CodeFile="Report_new_month.aspx.cs" Inherits="Supervisor_Report_Report_new_month" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <style type="text/css">
        .style3
    {
        width: 100%;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div id="main-content">
    <div id="main-content-title">
            <h2>Sản lượng theo DMA</h2>
            <hr class="line" />
        </div>
        <div id="main-content-text">

            <table class="style3">
                <tr>
                    <td>
                        Chọn DMA cần xem:</td>
                    <td>
                            <telerik:RadComboBox ID="cboCompanies" Runat="server" AllowCustomText="True" 
                                EnableLoadOnDemand="True" Filter="StartsWith" 
                                HighlightTemplatedItems="True" DataSourceID="DisplayGroupsDataSource"
                                DataTextField="CodeDma" DataValueField="CodeDma" DropDownWidth="275px" 
                                TabIndex="1">
                                <HeaderTemplate>
                                    <table cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td style="width:70px">DMA</td>
                                            <td style="width:200px">Tên DMA</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <table cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td style="width:70px"><%#DataBinder.Eval(Container.DataItem,"CodeDma") %></td>
                                            <td style="width:200px"><%#DataBinder.Eval(Container.DataItem,"CodeDma") %></td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        <asp:ObjectDataSource ID="ConsumersDataSource" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="GetConsumers" TypeName="PMAC.BLL.ConsumerBL"></asp:ObjectDataSource>
           <asp:ObjectDataSource ID="DisplayGroupsDataSource" runat="server" 
                    OldValuesParameterFormatString="original_{0}" SelectMethod="GetDisplayGroups" 
                    TypeName="PMAC.BLL.DisplayGroupDmaBL"></asp:ObjectDataSource>
                       
                        </td>
                    <td>Tháng bắt đầu:</td>
                <td>
                        <telerik:RadMonthYearPicker ID="myStart" runat="server" Culture="en-GB">
                <DateInput DisplayDateFormat="MMMM yyyy" DateFormat="MMMM yyyy" LabelWidth="40%"></DateInput>

                <DatePopupButton ImageUrl="" HoverImageUrl="" BackColor="White"></DatePopupButton>
                        </telerik:RadMonthYearPicker>
                    </td>
                    <td>
                            Hiển thị ngang:</td>
                    <td>
                            <asp:RadioButton ID="rdoHorizontal" runat="server" Checked="True" 
                                GroupName="Display" TabIndex="-1" />
                        </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                            &nbsp;</td>
                    <td>Tháng kết thúc:</td>
            <td>
                        <telerik:RadMonthYearPicker ID="myEnd" runat="server" Culture="en-GB">
<DateInput DisplayDateFormat="MMMM yyyy" DateFormat="MMMM yyyy" LabelWidth="40%"></DateInput>

<DatePopupButton ImageUrl="" HoverImageUrl="" BackColor="White"></DatePopupButton>
                        </telerik:RadMonthYearPicker>
                    </td>
                    <td>
                            Hiển thị dọc:</td>
                    <td>
                            <asp:RadioButton ID="rdoVertical" runat="server" GroupName="Display" 
                                TabIndex="-1" />
                        </td>
                </tr>
                <tr>
                    <td align="center" colspan="6">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="center" colspan="6">
                        <telerik:RadButton ID="btnOutput" runat="server" Text="Sản lượng" onclick="btnOutput_Click"
                            TabIndex="4">
                        </telerik:RadButton>
                        
                    </td>
                </tr>
            </table>

            
            <telerik:RadNotification ID="ntf" runat="server" Title="Message">
                </telerik:RadNotification>
                 <rsweb:ReportViewer ID="rpt" runat="server" AsyncRendering="False" 
                            SizeToReportContent="True">
                    </rsweb:ReportViewer> 
               
        </div>
    </div>
</asp:Content>
