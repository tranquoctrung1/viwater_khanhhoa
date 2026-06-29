<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" CodeFile="ReportDma.aspx.cs" Inherits="Supervisor_Report_ReportDma" %>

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
            <td>&nbsp;</td>
            <td>
                        &nbsp;</td>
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
            <td>&nbsp;</td>
            <td>
                        &nbsp;</td>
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
    
    <telerik:RadGrid ID="grv" runat="server" CellSpacing="0" GridLines="None" AutoGenerateColumns="false" ShowFooter="True"  >
                            <ClientSettings>
                                <Selecting CellSelectionMode="None" />
                            </ClientSettings>
                            <ExportSettings ExportOnlyData="True" HideStructureColumns="True" IgnorePaging="True" OpenInNewWindow="True">
                                <Csv ColumnDelimiter="VerticalBar" />
                            </ExportSettings>
                            <AlternatingItemStyle HorizontalAlign="Center" />
                            <MasterTableView DataKeyNames="ma_chu_ky" ClientDataKeyNames="ma_chu_ky">
                                <CommandItemSettings ExportToPdfText="Export to PDF" ShowAddNewRecordButton="False" ShowExportToExcelButton="True" ShowRefreshButton="False" />
                                <RowIndicatorColumn FilterControlAltText="Filter RowIndicator column">
                                    <HeaderStyle Width="20px" />
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn FilterControlAltText="Filter ExpandColumn column" 
                                    Visible="True" Created="True">
                                    <HeaderStyle Width="20px" />
                                </ExpandCollapseColumn>
                              <Columns>
                                  <telerik:GridBoundColumn DataField="ma_chu_ky" 
                                        FilterControlAltText="Filter column3 column" HeaderText="Chu kỳ" >
                                    </telerik:GridBoundColumn>
                                  <telerik:GridBoundColumn DataField="datainput" 
                                        FilterControlAltText="Filter column3 column" HeaderText="LL đầu vào" >
                                    </telerik:GridBoundColumn>
                                   <telerik:GridBoundColumn DataField="data_chieu_dai_ong" 
                                        FilterControlAltText="Filter column3 column" HeaderText="Chiều dài ống" >
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="data_tieu_thu_hop_phap" 
                                        FilterControlAltText="Filter column3 column" HeaderText="Tiêu thụ HP" >
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="data_that_thoat_nuoc" 
                                        FilterControlAltText="Filter column3 column" HeaderText="Thất thoát" >
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="data_that_thoat_co_hoc" 
                                        FilterControlAltText="Filter column3 column" HeaderText="Thất thoát cơ học" >
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="data_ty_so_doanh_thu" 
                                        FilterControlAltText="Filter column3 column" HeaderText="Tỷ lệ thất thoát" >
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="data_ty_so_that_thoat" 
                                        FilterControlAltText="Filter column3 column" HeaderText="Tỷ lệ đường ống" >
                                    </telerik:GridBoundColumn>
                                    
                                </Columns>
                                <EditFormSettings>
                                    <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                                    </EditColumn>
                                </EditFormSettings>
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