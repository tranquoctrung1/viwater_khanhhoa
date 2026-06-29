<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" CodeFile="MontlyDma.aspx.cs" Inherits="Supervisor_Report_MontlyDma" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
    <script type="text/javascript">
        function btnMail_Click() {
            var win = $find('<%= winMail.ClientID %>');
            var siteID = $find('<%= cboSites.ClientID %>').get_value();
        
            try {
                var startDate = $find('<%= myStart.ClientID %>').get_selectedDate().format("yyyy-MM");
            } catch (e) {
                alert("Chưa nhập ngày bắt đầu.");
                return;
            }
            try {
                var endDate = $find('<%= myEnd.ClientID %>').get_selectedDate().format("yyyy-MM");
            } catch (e) {
                alert("Chưa nhập ngày kết thúc.");
                return;
            }
           // win.setUrl("Mail.aspx?si=" + siteID + "&co=" + consumerID + "&st=" + startDate + "&en=" + endDate);
            win.show();
        }
    </script>
    </telerik:RadCodeBlock>
    <h2>Báo cáo sản lượng tháng theo DMA</h2>
    
    <table class="auto-style1">
        <tr>
            <td>Mã DMA (DMA name):</td>
            <td>
                        <telerik:RadComboBox ID="cboSites" runat="server" AutoPostBack="True" OnDataBound="cboSites_DataBound"
                            DataSourceID="DisplayGroupsDataSource" DataTextField="NameDma" DataValueField="CodeDma" 
                            onselectedindexchanged="cboSites_SelectedIndexChanged" DropDownWidth="685px" HighlightTemplatedItems="True">
                            <HeaderTemplate>
                                <table cellpadding="0" cellspacing="0" style="width:660px">
                                    <tr>
                                        <%--<td style="width:160px">Mã vị trí (tag name)</td>--%>
                                        <td style="width:160px">Code DMA</td>
                                        <td style="width:340px">Tên DMA</td>
                                    </tr>
                                </table>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <table cellpadding="0" cellspacing="0" style="width:660px">
                                    <tr>
                                        <%--<td style="width:160px"><%#DataBinder.Eval(Container.DataItem,"SiteId") %></td>--%>
                                        <td style="width:160px"><%#DataBinder.Eval(Container.DataItem,"CodeDma") %></td>
                                        <td style="width:340px"><%#DataBinder.Eval(Container.DataItem,"NameDma") %></td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </telerik:RadComboBox>
                        <asp:ObjectDataSource ID="SitesDataSource" runat="server" 
                            OldValuesParameterFormatString="original_{0}" 
                            SelectMethod="GetSitesByDisplayGroup" TypeName="PMAC.BLL.SiteBL">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="mnuDisplayGroup" Name="displayGroup" 
                                    PropertyName="SelectedValue" Type="String" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </td>
            <td>Period Từ:</td>
            <td>
                        <telerik:RadDatePicker ID="myStart" runat="server" Culture="en-GB">
<Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x"></Calendar>

<DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" LabelWidth="40%"></DateInput>

<DatePopupButton ImageUrl="" HoverImageUrl="" BackColor="White"></DatePopupButton>
                        </telerik:RadDatePicker>
                    </td>
            <td>
                        <telerik:RadButton ID="btnView" runat="server" Text="Xem" 
                            onclick="btnView_Click" Width="60px">
                        </telerik:RadButton>
                    </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                &nbsp;</td>
            <td>Period đến:</td>
            <td>
                        <telerik:RadDatePicker ID="myEnd" runat="server" Culture="en-GB">
<Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x"></Calendar>

<DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" LabelWidth="40%"></DateInput>
<DatePopupButton ImageUrl="" HoverImageUrl="" BackColor="White"></DatePopupButton>
                        </telerik:RadDatePicker>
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
                    TypeName="PMAC.BLL.DisplayGroupDmaBL"></asp:ObjectDataSource>
    <telerik:RadGrid ID="grv" runat="server" AutoGenerateColumns="False" 
                            CellSpacing="0" GridLines="None" ShowFooter="True">
                            <ClientSettings>
                                <Selecting CellSelectionMode="None" />
                            </ClientSettings>
                            <ExportSettings ExportOnlyData="True" HideStructureColumns="True" IgnorePaging="True" OpenInNewWindow="True">
                                <Csv ColumnDelimiter="VerticalBar" />
                            </ExportSettings>
                            <AlternatingItemStyle HorizontalAlign="Center" />
                            <MasterTableView DataKeyNames="SiteId" ClientDataKeyNames="SiteId">
                                <CommandItemSettings ExportToPdfText="Export to PDF" ShowAddNewRecordButton="False" ShowExportToExcelButton="True" ShowRefreshButton="False" />
                                <RowIndicatorColumn FilterControlAltText="Filter RowIndicator column">
                                    <HeaderStyle Width="20px" />
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn FilterControlAltText="Filter ExpandColumn column" 
                                    Visible="True" Created="True">
                                    <HeaderStyle Width="20px" />
                                </ExpandCollapseColumn>
                                <Columns>
                                   <%-- <telerik:GridBoundColumn DataField="TimeStamp" DataFormatString="{0:dd/MM/yyyy}"
                                        FilterControlAltText="Filter column3 column" HeaderText="Ngày" FooterText="Tổng sản lượng" 
                                        UniqueName="Time">
                                    </telerik:GridBoundColumn>--%>
                                    <telerik:GridBoundColumn DataField="SiteAliasName" 
                                        FilterControlAltText="Filter column13 column" HeaderText="Mã vị trí (alias name)" FooterText="Tổng sản lượng" 
                                        UniqueName="column13">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </telerik:GridBoundColumn>
                                    <%--<telerik:GridBoundColumn DataField="Location" 
                                        FilterControlAltText="Filter column1 column" HeaderText="Vị trí" 
                                        UniqueName="column1">
                                        <ItemStyle HorizontalAlign="Left" />
                                    </telerik:GridBoundColumn>--%>
                                   <%-- <telerik:GridTemplateColumn FilterControlAltText="Filter TemplateColumn column"
                                        HeaderText="Lưu lượng (m3/h)" UniqueName="TemplateColumn">
                                        <HeaderTemplate>
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td colspan="2">
                                                        Lưu lượng (m3/h)
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="50%">
                                                        Max
                                                    </td>
                                                    <td width="50%">
                                                        Min
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td width="50%">
                                                        <%# DataBinder.Eval(Container.DataItem,"MaxFlowRate", "{0:0.00}") %>
                                                    </td>
                                                    <td width="50%">
                                                        <%# DataBinder.Eval(Container.DataItem, "MinFlowRate", "{0:0.00}")%>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                    <telerik:GridBoundColumn DataField="Output" DataFormatString="{0:0.00}"
                                        FilterControlAltText="Filter column2 column" HeaderText="Sản lượng (m3)"  
                                        UniqueName="Output" Aggregate="Sum" FooterAggregateFormatString="{0:0.00} [m3]">
                                    </telerik:GridBoundColumn>
                                   <%-- <telerik:GridTemplateColumn FilterControlAltText="Filter TemplateColumn1 column"
                                        HeaderText="Áp lực (m)" UniqueName="TemplateColumn1">
                                        <HeaderTemplate>
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td colspan="2">
                                                        Áp lực (m)
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="50%">
                                                        Max
                                                    </td>
                                                    <td width="50%">
                                                        Min
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td width="50%">
                                                        <%# DataBinder.Eval(Container.DataItem, "MaxPressure", "{0:0.00}")%>
                                                    </td>
                                                    <td width="50%">
                                                        <%# DataBinder.Eval(Container.DataItem, "MinPressure", "{0:0.00}")%>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                    <%--<telerik:GridTemplateColumn FilterControlAltText="Filter TemplateColumn2 column" 
                                        HeaderText="Trending" UniqueName="lnkColumn">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkChart" runat="server" 
                                                >Đồ thị</asp:HyperLink>
                                            |
                                            <asp:HyperLink ID="lnkTable" runat="server" 
                                                >Bảng</asp:HyperLink>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                   <%-- <telerik:GridBoundColumn DataField="SiteId" 
                                        FilterControlAltText="Filter SiteId column" HeaderText="SiteId" 
                                        UniqueName="SiteId" Visible="False">
                                    </telerik:GridBoundColumn>--%>
                                </Columns>
                              <%--  <EditFormSettings>
                                    <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                                    </EditColumn>
                                </EditFormSettings>--%>

<PagerStyle PageSizeControlType="RadComboBox"></PagerStyle>
                            </MasterTableView>
                            <HeaderStyle BackColor="#25A0DA" ForeColor="White" HorizontalAlign="Center" />
                            <FooterStyle BackColor="#25A0DA" ForeColor="White" HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />

<PagerStyle PageSizeControlType="RadComboBox"></PagerStyle>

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
            <telerik:AjaxSetting AjaxControlID="cboSites">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cboConsumers" />
                </UpdatedControls>
            </telerik:AjaxSetting>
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