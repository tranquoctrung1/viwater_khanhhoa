<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ucMonthlyReportDma.ascx.cs" Inherits="Controls_ucMonthlyReportDma" %>
<telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
    <script type="text/javascript">
        function btnMail_Click() {
            var win = $find('<%= winMail.ClientID %>');
            var siteID = $find('<%= cboConsumers.ClientID %>').get_value();
            var consumerID = $find('<%= cboConsumers.ClientID %>').get_text();
            try {
                var startDate = $find('<%= myStart.ClientID %>').get_selectedDate().format("yyyy-MM");
            } catch (e) {
                alert("Chưa nhập tháng bắt đầu.");
                return;
            }
            try {
                var endDate = $find('<%= myEnd.ClientID %>').get_selectedDate().format("yyyy-MM");
            } catch (e) {
                alert("Chưa nhập tháng kết thúc.");
                return;
            }
            win.setUrl("Mail.aspx?si=" + siteID + "&co=" + consumerID + "&st=" + startDate + "&en=" + endDate);
            win.show();
        }
    </script>
    </telerik:RadCodeBlock>
    <h2>Báo cáo sản lượng tháng theo DMA</h2>
    
    <table class="auto-style1">
        <tr>
            <td></td>
            <td>
                       
                    </td>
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
            <td>Chọn DMA:</td>
            <td>
                <telerik:RadComboBox ID="cboConsumers" runat="server" DataSourceID="DisplayGroupDma" DataTextField="CodeDma" DataValueField="CodeDma" DropDownWidth="325px" HighlightTemplatedItems="True">
                    <HeaderTemplate>
                        <table cellpadding="0" cellspacing="0">
                            <tr>
                                <td style="width:100px">Mã DMA
                                </td>
                                <td style="width:200px">Tên DMA
                                </td>
                            </tr>
                        </table>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <table cellpadding="0" cellspacing="0">
                            <tr>
                                <td style="width:100px"><%#DataBinder.Eval(Container.DataItem,"CodeDma") %>
                                </td>
                                <td style="width:200px"><%#DataBinder.Eval(Container.DataItem,"CodeDma") %>
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </telerik:RadComboBox>
                <asp:ObjectDataSource ID="ConsumersDataSource" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="GetConsumers" TypeName="PMAC.BLL.ConsumerBL"></asp:ObjectDataSource>
             <asp:ObjectDataSource ID="DisplayGroupDma" runat="server" 
                    OldValuesParameterFormatString="original_{0}" SelectMethod="GetDisplayGroups" 
                    TypeName="PMAC.BLL.DisplayGroupDmaBL"></asp:ObjectDataSource> 
            </td>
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
                <telerik:RadButton ID="btnMail" runat="server" AutoPostBack="False" onclientclicked="btnMail_Click" Text="Mail">
                </telerik:RadButton>
            </td>
        </tr>
    </table>
    
   
    <br />
                <telerik:RadMenu ID="mnuDisplayGroup" runat="server" DataFieldID="Group" 
                    DataSourceID="DisplayGroupsDataSource" DataTextField="Description" 
                    DataValueField="Group" Flow="Vertical" 
                    onitemclick="mnuDisplayGroup_ItemClick" Visible="False">
                </telerik:RadMenu>
                <asp:ObjectDataSource ID="DisplayGroupsDataSource" runat="server" 
                    OldValuesParameterFormatString="original_{0}" SelectMethod="GetDisplayGroups" 
                    TypeName="PMAC.BLL.DisplayGroupBL"></asp:ObjectDataSource>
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
                                     <%--  <telerik:GridBoundColumn DataField="SiteId" 
                                        FilterControlAltText="Filter SiteId column" HeaderText="SiteId" 
                                        UniqueName="SiteId" >
                                    </telerik:GridBoundColumn>--%>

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
    <%--<div style="clear:left;">
        <div id="main_left">
            <div style="padding:10px;color:White">
                Nhóm hiển thị
            </div>
            <div>
            </div>
        </div>
        <div id="main_right">
            
        </div>
    </div>--%>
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
           
            <telerik:AjaxSetting AjaxControlID="grv">
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManagerProxy>