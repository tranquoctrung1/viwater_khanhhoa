<%@ Page Title="" Language="C#" MasterPageFile="~/Consumer/MasterPage.master" AutoEventWireup="true" CodeFile="Complex.aspx.cs" Inherits="Consumer_Logger_Complex" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .bb {
            font-weight:bold;
            color: #0A5BC4;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>Bảng giá trị</h2>
    <telerik:RadGrid ID="Grid1" runat="server" AutoGenerateColumns="False" CellSpacing="0" GridLines="None" OnItemDataBound="Grid1_ItemDataBound">
        <MasterTableView HeaderStyle-HorizontalAlign="Center" DataKeyNames="SiteId">
            <Columns>
                <telerik:GridBoundColumn DataField="Nr" FilterControlAltText="Filter column column" HeaderText="STT" ItemStyle-HorizontalAlign="Center" UniqueName="column">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="SiteAliasName" FilterControlAltText="Filter column1 column" HeaderText="Alias Name" UniqueName="column1">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Location" FilterControlAltText="Filter column2 column" HeaderText="Vị trí" UniqueName="column2">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="TimeStamp" FilterControlAltText="Filter column8 column" HeaderText="Ngày giờ" UniqueName="column8" DataFormatString="{0:dd/MM/yyyy HH:mm}">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Pressure2" DataFormatString="{0:0.0}" FilterControlAltText="Filter column3 column" HeaderText="Áp lực (m)" ItemStyle-HorizontalAlign="Right" UniqueName="column3">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ForwardFlow" DataFormatString="{0:0.0}" FilterControlAltText="Filter column4 column" HeaderText="Lưu lượng thuận (m3/h)" ItemStyle-HorizontalAlign="Right" UniqueName="column4">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ReverseFlow" DataFormatString="{0:0.0}" FilterControlAltText="Filter column5 column" HeaderText="Lưu lượng nghịch (m3/h)" ItemStyle-HorizontalAlign="Right" UniqueName="column5">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ForwardIndex" DataFormatString="{0:0,0}" FilterControlAltText="Filter column6 column" HeaderText="Chỉ số thuận (m3)" ItemStyle-HorizontalAlign="Right" UniqueName="column6">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ReverseIndex" DataFormatString="{0:0,0}" FilterControlAltText="Filter column7 column" HeaderText="Chỉ số ngược (m3)" ItemStyle-HorizontalAlign="Right" UniqueName="column7">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Alarm"  FilterControlAltText="Filter column8 column" HeaderText="Alarm" UniqueName="Alarm">
                </telerik:GridBoundColumn>
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
    
    <asp:ObjectDataSource ID="DataSource1" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="GetCustomComplexDataForStaff" TypeName="PMAC.BLL.ComplexDataBL" OnSelecting="DataSource1_Selecting">
        <SelectParameters>
            <asp:Parameter Name="staffId" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="DataSource2" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="GetCustomComplexDataForConsumer" TypeName="PMAC.BLL.ComplexDataBL" OnSelecting="DataSource2_Selecting">
        <SelectParameters>
            <asp:Parameter Name="consumerId" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:Timer ID="Timer1" runat="server" Interval="600000" OnTick="Timer1_Tick">
    </asp:Timer>
    <telerik:RadAjaxManagerProxy ID="RadAjaxManagerProxy1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="Timer1">
                <UpdatedControls>
              
                    <telerik:AjaxUpdatedControl ControlID="Grid1" UpdatePanelCssClass="" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManagerProxy>
</asp:Content>

