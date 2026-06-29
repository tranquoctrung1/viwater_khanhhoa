<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" CodeFile="Press.aspx.cs" Inherits="Supervisor_Report_Press" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>Báo cáo áp lực</h2>
    <table class="auto-style1">
        <tr>
            <td>Ngày bắt đầu:</td>
            <td>
                <telerik:RadDatePicker  ID="dtStart" Runat="server" Culture="en-GB">
<Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" EnableWeekends="True"></Calendar>

<DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" LabelWidth="40%">
<EmptyMessageStyle Resize="None"></EmptyMessageStyle>

<ReadOnlyStyle Resize="None"></ReadOnlyStyle>

<FocusedStyle Resize="None"></FocusedStyle>

<DisabledStyle Resize="None"></DisabledStyle>

<InvalidStyle Resize="None"></InvalidStyle>

<HoveredStyle Resize="None"></HoveredStyle>

<EnabledStyle Resize="None"></EnabledStyle>
</DateInput>

<DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                </telerik:RadDatePicker>
            </td>
            <td>Chọn mã DMA:</td>
            <td>
                 <telerik:RadComboBox ID="cboConsumers"  runat="server" DataSourceID="DisplayGroupsDataSource" DataTextField="CodeDma" DataValueField="CodeDma" DropDownWidth="325px" HighlightTemplatedItems="True">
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
           <asp:ObjectDataSource ID="DisplayGroupsDataSource" runat="server" 
                    OldValuesParameterFormatString="original_{0}" SelectMethod="GetDisplayGroups" 
                    TypeName="PMAC.BLL.DisplayGroupDmaBL"></asp:ObjectDataSource>
            </td>
            <td>
                <asp:Button ID="btnRefresh" runat="server" Text="Xem" />
            </td>
        </tr>
        <tr>
            <td>Ngày kết thúc:</td>
            <td>
                <telerik:RadDatePicker ID="dtEnd" Runat="server" Culture="en-GB">
<Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" EnableWeekends="True"></Calendar>

<DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" LabelWidth="40%">
<EmptyMessageStyle Resize="None"></EmptyMessageStyle>

<ReadOnlyStyle Resize="None"></ReadOnlyStyle>

<FocusedStyle Resize="None"></FocusedStyle>

<DisabledStyle Resize="None"></DisabledStyle>

<InvalidStyle Resize="None"></InvalidStyle>

<HoveredStyle Resize="None"></HoveredStyle>

<EnabledStyle Resize="None"></EnabledStyle>
</DateInput>

<DatePopupButton ImageUrl="" HoverImageUrl=""></DatePopupButton>
                </telerik:RadDatePicker>
            </td>
            <td></td><td></td>
            <td>
                <asp:Button ID="btnExport" runat="server" OnClick="btnExport_Click" Text="Export" />
            </td>
        </tr>
    </table>
    <br />
    <telerik:RadPivotGrid ID="RadPivotGrid1" runat="server" DataSourceID="SqlDataSource1" FilterHeaderZoneText="" OnPivotGridCellExporting="RadPivotGrid1_PivotGridCellExporting" EnableZoneContextMenu="True" AllowPaging="True" PageSize="20">
<PagerStyle ChangePageSizeButtonToolTip="Change Page Size" PageSizeControlType="RadComboBox" AlwaysVisible="True"></PagerStyle>

<OlapSettings>



</OlapSettings>

        <Fields>
            <telerik:PivotGridRowField DataField="Location" UniqueName="column" Caption="Vị trí">
            </telerik:PivotGridRowField>
            <telerik:PivotGridRowField DataField="Type" UniqueName="column1" Caption="Áp lực">
            </telerik:PivotGridRowField>
            <telerik:PivotGridColumnField DataField="TimeStamp" UniqueName="column2" Caption="Ngày" DataFormatString="{0:dd/MM/yyyy}">
            </telerik:PivotGridColumnField>
            <telerik:PivotGridAggregateField DataField="Value" GrandTotalAggregateFormatString="" UniqueName="column3" CellStyle-BackColor="#ccffff">
                <TotalFormat Axis="Rows" Level="0" SortOrder="Ascending" TotalFunction="NoCalculation" />

<CellStyle BackColor="#CCFFFF"></CellStyle>
            </telerik:PivotGridAggregateField>
        </Fields>

        <TotalsSettings ColumnGrandTotalsPosition="None" ColumnsSubTotalsPosition="None" GrandTotalsVisibility="None" RowGrandTotalsPosition="None" RowsSubTotalsPosition="None" />

<ConfigurationPanelSettings EnableOlapTreeViewLoadOnDemand="True"></ConfigurationPanelSettings>
    </telerik:RadPivotGrid>
<asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:DbConnectionString %>" SelectCommand="p_Press_Getw" SelectCommandType="StoredProcedure">
    <SelectParameters>
        <asp:ControlParameter ControlID="dtStart" Name="Start" PropertyName="SelectedDate" Type="DateTime" />
        <asp:ControlParameter ControlID="dtEnd" Name="End" PropertyName="SelectedDate" Type="DateTime" />
        <asp:ControlParameter ControlID="cboConsumers" Name="cboConsumers" PropertyName="SelectedValue" Type="String" />
        
         </SelectParameters>
    </asp:SqlDataSource>
    <telerik:RadAjaxManagerProxy ID="RadAjaxManagerProxy1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RadPivotGrid1" UpdatePanelCssClass=""  LoadingPanelID="RadAjaxLoadingPanel1"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="RadPivotGrid1">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RadPivotGrid1" UpdatePanelCssClass="" LoadingPanelID="RadAjaxLoadingPanel1"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManagerProxy>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" Skin="Metro"></telerik:RadAjaxLoadingPanel>
</asp:Content>


