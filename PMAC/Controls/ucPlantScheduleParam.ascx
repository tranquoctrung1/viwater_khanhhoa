<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ucPlantScheduleParam.ascx.cs" Inherits="Controls_ucPlantScheduleParam" %>
<h2>
    <asp:Literal ID="Literal1" runat="server" Text="Kế Hoạch"></asp:Literal></h2>
<telerik:RadGrid ID="grvParams" runat="server" CellSpacing="0" DataSourceID="ParamsDataSource1" GridLines="None" AutoGenerateColumns="False" AllowAutomaticUpdates="True">
    <MasterTableView DataKeyNames="PlantId" DataSourceID="ParamsDataSource1" EditMode="Batch" CommandItemDisplay="TopAndBottom">
        <CommandItemSettings ShowAddNewRecordButton="False" />
        <Columns>
            <telerik:GridBoundColumn DataField="PlantId" DataType="System.Int32" FilterControlAltText="Filter PlantId column" HeaderText="STT" ReadOnly="True" SortExpression="PlantId" UniqueName="PlantId">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn DataField="Plant" FilterControlAltText="Filter Plant column" HeaderText="Nhà máy" ReadOnly="true" SortExpression="Plant" UniqueName="Plant">
            </telerik:GridBoundColumn>
            <telerik:GridBoundColumn Visible="false" DataField="Desc" FilterControlAltText="Filter Desc column" HeaderText="Desc" SortExpression="Desc" UniqueName="Desc">
            </telerik:GridBoundColumn>
            <telerik:GridTemplateColumn DataField="HourParam" DataType="System.Double" FilterControlAltText="Filter HourParam column" HeaderText="KH Giờ" SortExpression="HourParam" UniqueName="HourParam">
                <ItemTemplate>
                    <asp:Literal runat="server" Text='<%#Eval("HourParam", "{0:0,0}") %>'></asp:Literal>
                </ItemTemplate>
                <EditItemTemplate>
                    <telerik:RadNumericTextBox ID="txtHourParam" runat="server" Value='<%#Bind("HourParam") %>'>
                        <NegativeStyle Resize="None" />
                        <NumberFormat DecimalDigits="0" ZeroPattern="n" />
                        <EmptyMessageStyle Resize="None" />
                        <ReadOnlyStyle Resize="None" />
                        <FocusedStyle Resize="None" />
                        <DisabledStyle Resize="None" />
                        <InvalidStyle Resize="None" />
                        <HoveredStyle Resize="None" />
                        <EnabledStyle Resize="None" />
                    </telerik:RadNumericTextBox>
                </EditItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn DataField="DayParam" DataType="System.Double" FilterControlAltText="Filter DayParam column" HeaderText="KH ngày" SortExpression="DayParam" UniqueName="DayParam">
                <ItemTemplate>
                    <asp:Literal runat="server" Text='<%#Eval("DayParam") %>'></asp:Literal>
                </ItemTemplate>
                <EditItemTemplate>
                    <telerik:RadNumericTextBox ID="txtDayParam" runat="server" Value='<%#Bind("DayParam") %>'>
                        <NegativeStyle Resize="None" />
                        <NumberFormat DecimalDigits="0" ZeroPattern="n" />
                        <EmptyMessageStyle Resize="None" />
                        <ReadOnlyStyle Resize="None" />
                        <FocusedStyle Resize="None" />
                        <DisabledStyle Resize="None" />
                        <InvalidStyle Resize="None" />
                        <HoveredStyle Resize="None" />
                        <EnabledStyle Resize="None" />
                    </telerik:RadNumericTextBox>
                </EditItemTemplate>
            </telerik:GridTemplateColumn>
            <telerik:GridTemplateColumn DataField="MonthParam" DataType="System.Double" FilterControlAltText="Filter MonthParam column" HeaderText="KH Tháng" SortExpression="MonthParam" UniqueName="MonthParam">
                <ItemTemplate>
                    <asp:Literal runat="server" Text='<%#Eval("MonthParam") %>'></asp:Literal>
                </ItemTemplate>
                <EditItemTemplate>
                    <telerik:RadNumericTextBox ID="txtMonthParam" runat="server" Value='<%#Bind("MonthParam") %>'>
                        <NegativeStyle Resize="None" />
                        <NumberFormat DecimalDigits="0" ZeroPattern="n" />
                        <EmptyMessageStyle Resize="None" />
                        <ReadOnlyStyle Resize="None" />
                        <FocusedStyle Resize="None" />
                        <DisabledStyle Resize="None" />
                        <InvalidStyle Resize="None" />
                        <HoveredStyle Resize="None" />
                        <EnabledStyle Resize="None" />
                    </telerik:RadNumericTextBox>
                </EditItemTemplate>
            </telerik:GridTemplateColumn>
        </Columns>
    </MasterTableView>
</telerik:RadGrid>
<telerik:RadAjaxManagerProxy ID="RadAjaxManagerProxy1" runat="server">
    <AjaxSettings>
        <telerik:AjaxSetting AjaxControlID="grvParams">
            <UpdatedControls>
                <telerik:AjaxUpdatedControl ControlID="grvParams" UpdatePanelCssClass="" />
            </UpdatedControls>
        </telerik:AjaxSetting>
    </AjaxSettings>
</telerik:RadAjaxManagerProxy>
<asp:SqlDataSource ID="ParamsDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:DBConnectionString %>" SelectCommand="SELECT * FROM [vw_PlantScheduleParams] ORDER BY [PlantId]" UpdateCommand="update t_Plant_Schedules 
set HourParam=@HourParam, DayParam=@DayParam, MonthParam=@MonthParam
where PlantId=@PlantId">
    <UpdateParameters>
        <asp:Parameter Name="HourParam" />
        <asp:Parameter Name="DayParam" />
        <asp:Parameter Name="MonthParam" />
        <asp:Parameter Name="PlantId" />
    </UpdateParameters>
</asp:SqlDataSource>
<asp:SqlDataSource ID="SqlDataSource1" runat="server"></asp:SqlDataSource>

