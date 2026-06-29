<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" CodeFile="ReportSumCompany.aspx.cs" Inherits="Supervisor_Report_ReportSumCompany" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
    
    </telerik:RadCodeBlock>
    <h2>Thất thoát toàn mạng lưới theo tháng</h2>
    
    <table class="auto-style1">
        <tr>
           
            <td>Tháng bắt đầu:</td>
            <td>
                        <telerik:RadMonthYearPicker ID="myStart" runat="server" Culture="en-GB">
<DateInput DisplayDateFormat="MMMM yyyy" DateFormat="MMMM yyyy" LabelWidth="40%"></DateInput>

<DatePopupButton ImageUrl="" HoverImageUrl="" BackColor="White"></DatePopupButton>
                        </telerik:RadMonthYearPicker>
                    </td>
            <td>
                        <telerik:RadButton ID="btnView" runat="server" Text="Xem" 
                            onclick="btnView_Click" Width="60px">
                        </telerik:RadButton>
                    </td>
        </tr>
        <tr>
          
            <td>Tháng kết thúc:</td>
            <td>
                        <telerik:RadMonthYearPicker ID="myEnd" runat="server" Culture="en-GB">
<DateInput DisplayDateFormat="MMMM yyyy" DateFormat="MMMM yyyy" LabelWidth="40%"></DateInput>

<DatePopupButton ImageUrl="" HoverImageUrl="" BackColor="White"></DatePopupButton>
                        </telerik:RadMonthYearPicker>
                    </td>
            <td>
                <telerik:RadButton ID="btnExport" runat="server" onclick="btnExport_Click" Text="Export" Width="60px">
                </telerik:RadButton>
                
            </td>
        </tr>
    </table>
    
  
    <br />
              
               
    <telerik:RadGrid ID="grv" runat="server" AutoGenerateColumns="False" ShowFooter="true"
                            CellSpacing="0" GridLines="None" >
                            <ClientSettings>
                                <Selecting CellSelectionMode="None" />
                            </ClientSettings>
                            <AlternatingItemStyle HorizontalAlign="Center" />
                            <MasterTableView >
                                <CommandItemSettings ExportToPdfText="Export to PDF" />
                                <RowIndicatorColumn FilterControlAltText="Filter RowIndicator column" 
                                    Visible="True">
                                    <HeaderStyle Width="20px" />
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn FilterControlAltText="Filter ExpandColumn column" 
                                    Visible="True">
                                    <HeaderStyle Width="20px" />
                                </ExpandCollapseColumn>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="TimeStamp" DataFormatString="{0:MM-yyyy}"
                                        FilterControlAltText="Filter column3 column" HeaderText="Tháng"  FooterText="Tổng sản lượng"
                                        UniqueName="Time">
                                    </telerik:GridBoundColumn>
                                   
                                   
                                   
                                    <telerik:GridBoundColumn
                                        FilterControlAltText="Filter column column" HeaderText="Sản lượng" DataFormatString="{0:0.00}"
                                        UniqueName="column" DataField="Value" Aggregate="Sum" FooterAggregateFormatString="{0:0.00} [m3]" >
                                    </telerik:GridBoundColumn>

                                     <telerik:GridBoundColumn
                                        FilterControlAltText="Filter column column" HeaderText="Tiêu thụ KH" DataFormatString="{0:0.00}"
                                        UniqueName="column" DataField="Billing" Aggregate="Sum" FooterAggregateFormatString="{0:0.00} [m3]" >
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn
                                        FilterControlAltText="Filter column column" HeaderText="Thất thoát" DataFormatString="{0:0.00}"
                                        UniqueName="column" DataField="exp" Aggregate="Sum" FooterAggregateFormatString="{0:0.00} [m3]" >
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn
                                        FilterControlAltText="Filter column column" HeaderText="Tỷ lệ thất thoát" DataFormatString="{0:0.00}"
                                        UniqueName="column" DataField="score" Aggregate="avg" FooterAggregateFormatString="{0:0.00} [%]" >
                                    </telerik:GridBoundColumn>
                                </Columns>
                                <EditFormSettings>
                                    <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                                    </EditColumn>
                                </EditFormSettings>
                            </MasterTableView>
                            <HeaderStyle BackColor="#25A0DA" ForeColor="White" HorizontalAlign="Center" />
                            <FooterStyle BackColor="#25A0DA" ForeColor="White" HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />
                            <FilterMenu EnableImageSprites="False">
                            </FilterMenu>
                        </telerik:RadGrid>
   
    <telerik:RadNotification ID="ntf" runat="server" >
    </telerik:RadNotification>
    <telerik:RadWindowManager ID="RadWindowManager1" runat="server">
        <Windows>
            <telerik:RadWindow ID="winChart" runat="server"  Height="581px" 
                Modal="True" ReloadOnShow="True" style="display:none;z-index:7001" 
                Title="Đồ thị" VisibleStatusbar="False" Width="1000px" ShowContentDuringLoad="False">
            </telerik:RadWindow>
            <telerik:RadWindow ID="winMail" runat="server"  Height="540px" 
                Modal="True" ReloadOnShow="True" style="display:none;z-index:7001" Title="Send mail" 
                VisibleStatusbar="False" Width="960px">
            </telerik:RadWindow>
        </Windows>
        
    </telerik:RadWindowManager>
   <telerik:RadAjaxManagerProxy ID="RadAjaxManagerProxy1" runat="server">
        <AjaxSettings>
            
            <telerik:AjaxSetting AjaxControlID="btnView">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grv"/>
                    <telerik:AjaxUpdatedControl ControlID="ntf" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="mnuDisplayGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cboSites" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grv">
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManagerProxy>
</asp:Content>
