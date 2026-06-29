<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" CodeFile="ComplexTable.aspx.cs" Inherits="Supervisor_Logger_ComplexTable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .bb {
            font-weight:bold;
            color: #0A5BC4;
        }
        .cc {
            text-align:center;
        }
        .cf {
            text-align: left;
        }
        .cr {
            text-align: right;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>Bảng giá trị</h2>
    <%--<asp:ListView ID="ListView2" runat="server" DataSourceID="DataSource1">
        <AlternatingItemTemplate>
            <tr style="background-color: #FFFFFF;color: #284775; width:100%;">
                <td class="cc">
                    <asp:Label ID="NrLabel" runat="server" Text='<%# Eval("Nr") %>' />
                </td>
                <td>
                    <asp:Label ID="SiteAliasNameLabel" runat="server" Text='<%# Eval("SiteAliasName") %>' />
                </td>
                <td>
                    <asp:Label ID="LocationLabel" runat="server" Text='<%# Eval("Location") %>' />
                </td>
                <td class="cc">
                    <asp:Label ID="TimeStampLabel" runat="server" Text='<%# Eval("TimeStamp", "{0:dd/MM/yyyy HH:mm}") %>' />
                </td>
                <td class="cr">
                    <asp:Label ID="Pressure2Label" runat="server" Text='<%# Eval("Pressure2", "{0:0.0}") %>' /> (m)
                </td>
                <td class="cr">
                    <asp:Label ID="ForwardFlowLabel" runat="server" Text='<%# Eval("ForwardFlow", "{0:0.0}") %>' /> (m3/h)
                </td>
                <td class="cr">
                    <asp:Label ID="ReverseFlowLabel" runat="server" Text='<%# Eval("ReverseFlow", "{0:0.0}") %>' /> (m3/h)
                </td>
                <td class="cr">
                    <asp:Label ID="ForwardIndexLabel" runat="server" Text='<%# Eval("ForwardIndex", "{0:0,0}") %>' /> (m3)
                </td>
                <td class="cr">
                    <asp:Label ID="ReverseIndexLabel" runat="server" Text='<%# Eval("ReverseIndex", "{0:0,0}") %>' /> (m3)
                </td>
                <td>
                    <asp:Label ID="AlarmLabel" runat="server" Text='<%#Eval("Alarm") %>' />
                </td>
            </tr>
        </AlternatingItemTemplate>
        <EmptyDataTemplate>
            <table runat="server" style="background-color: #FFFFFF;border-collapse: collapse;border-color: #999999;border-style:none;border-width:1px;">
                <tr>
                    <td>No data was returned.</td>
                </tr>
            </table>
        </EmptyDataTemplate>
        <ItemTemplate>
            <tr style="background-color: #E0FFFF;color: #333333;width:100%;">
                <td class="cc">
                    <asp:Label ID="NrLabel" runat="server" Text='<%# Eval("Nr") %>' />
                </td>
                <td>
                    <asp:Label ID="SiteAliasNameLabel" runat="server" Text='<%# Eval("SiteAliasName") %>' />
                </td>
                <td>
                    <asp:Label ID="LocationLabel" runat="server" Text='<%# Eval("Location") %>' />
                </td>
                <td class="cc">
                    <asp:Label ID="TimeStampLabel" runat="server" Text='<%# Eval("TimeStamp", "{0:dd/MM/yyyy HH:mm}") %>' />
                </td>
                <td class="cr">
                    <asp:Label ID="Pressure2Label" runat="server" Text='<%# Eval("Pressure2","{0:0.0}") %>' /> (m)
                </td>
                <td class="cr">
                    <asp:Label ID="ForwardFlowLabel" runat="server" Text='<%# Eval("ForwardFlow","{0:0.0}") %>' /> (m3/h)
                </td>
                <td class="cr">
                    <asp:Label ID="ReverseFlowLabel" runat="server" Text='<%# Eval("ReverseFlow","{0:0.0}") %>' /> (m3/h)
                </td>
                <td class="cr">
                    <asp:Label ID="ForwardIndexLabel" runat="server" Text='<%# Eval("ForwardIndex","{0:0,0}") %>' /> (m3)
                </td>
                <td class="cr">
                    <asp:Label ID="ReverseIndexLabel" runat="server" Text='<%# Eval("ReverseIndex","{0:0,0}") %>' /> (m3)
                </td>
                <td>
                    <asp:Label ID="AlarmLabel" runat="server" Text='<%#Eval("Alarm") %>' />
                </td>
            </tr>
        </ItemTemplate>
        <LayoutTemplate>
            <table runat="server">
                <tr runat="server">
                    <td runat="server">
                        <table id="itemPlaceholderContainer" runat="server" border="1" style="background-color: #FFFFFF;border-collapse: collapse;border-color: #999999;border-style:none;border-width:1px;font-family: Verdana, Arial, Helvetica, sans-serif;">
                            <tr runat="server" style="background-color: #E0FFFF;color: #333333;">
                                <th runat="server" class="cc">STT</th>
                                <th runat="server" class="cc">Alias Name</th>
                                <th runat="server" class="cc">Vị trí</th>
                                <th runat="server" class="cc">Thời gian update</th>
                                <th runat="server" class="cc">Áp lực</th>
                                <th runat="server" class="cc">Lưu lượng thuận</th>
                                <th runat="server" class="cc">Lưu lượng nghịch</th>
                                <th runat="server" class="cc">Chỉ số thuận</th>
                                <th runat="server" class="cc">Chỉ số nghịch</th>
                                <th runat="server" class="cc">Alarm</th>
                            </tr>
                            <tr id="itemPlaceholder" runat="server">
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr runat="server">
                    <td runat="server" style="text-align: center;background-color: #5D7B9D;font-family: Verdana, Arial, Helvetica, sans-serif;color: #FFFFFF"></td>
                </tr>
            </table>
        </LayoutTemplate>
        
    </asp:ListView>--%>
    <telerik:RadGrid ID="Grid1" runat="server" AutoGenerateColumns="False" CellSpacing="0" DataSourceID="DataSource1" GridLines="None" OnItemDataBound="Grid1_ItemDataBound">
        <MasterTableView DataSourceID="DataSource1" HeaderStyle-HorizontalAlign="Center" DataKeyNames="LoggerId">
            <Columns>
                <telerik:GridBoundColumn DataField="Nr" FilterControlAltText="Filter column column" HeaderText="STT" ItemStyle-HorizontalAlign="Center" UniqueName="column">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="SiteAliasName" FilterControlAltText="Filter column1 column" HeaderText="Alias Name" UniqueName="column1">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Location" FilterControlAltText="Filter column2 column" HeaderText="Vị trí" UniqueName="column2">
                </telerik:GridBoundColumn>
                 <telerik:GridBoundColumn DataField="TimeStamp" FilterControlAltText="Filter column8 column" HeaderText="Ngày giờ" UniqueName="column8" DataFormatString="{0:dd/MM/yyyy HH:mm}">
                </telerik:GridBoundColumn>
                 <telerik:GridBoundColumn DataField="Pressure1" DataFormatString="{0:0.0}" FilterControlAltText="Filter column3 column" HeaderText="AL trước" ItemStyle-HorizontalAlign="Right" UniqueName="column3">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Pressure2" DataFormatString="{0:0.0}" FilterControlAltText="Filter column3 column" HeaderText="AL sau " ItemStyle-HorizontalAlign="Right" UniqueName="column3">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ForwardFlow" DataFormatString="{0:0.0}" FilterControlAltText="Filter column4 column" HeaderText="LL thuận (m3/h)" ItemStyle-HorizontalAlign="Right" UniqueName="column4">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ReverseFlow" DataFormatString="{0:0.0}" FilterControlAltText="Filter column5 column" HeaderText="LL nghịch (m3/h)" ItemStyle-HorizontalAlign="Right" UniqueName="column5">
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
    <%--<asp:ListView ID="ListView1" runat="server" DataSourceID="DataSource1" GroupItemCount="4" Visible="false">
        <AlternatingItemTemplate>
            <td id="Td1" runat="server" style="background-color: #FFFFFF; color: #284775;">
                <table class="auto-style1">
                    <tr>
                        <td >Alias Name:</td>
                        <td>
                            <asp:Label ID="SiteAliasNameLabel" runat="server" Text='<%# Eval("SiteAliasName") %>' class="bb"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Site Id:</td>
                        <td>
                            <asp:Label ID="SiteIdLabel" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>TimeStamp:</td>
                        <td>
                            <asp:Label ID="TimeStampLabel" runat="server" Text='<%# Eval("TimeStamp", "{0:dd/MM/yyyy HH:mm tt}") %>'></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Pressure 1:</td>
                        <td>
                            <asp:Label ID="Pressure1Label" runat="server" Text='<%# Eval("Pressure1", "{0:0.0}") %>' class="bb"></asp:Label>
                            (<asp:Label ID="Pressure1UnitLabel" runat="server" Text='<%# Eval("Pressure1Unit") %>'></asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>Pressure 2:</td>
                        <td>
                            <asp:Label ID="Pressure2Label" runat="server" Text='<%# Eval("Pressure2", "{0:0.0}") %>' class="bb"></asp:Label>
                            (<asp:Label ID="Pressure2UnitLabel" runat="server" Text='<%# Eval("Pressure2Unit") %>'></asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>Forward Flow:</td>
                        <td>
                            <asp:Label ID="ForwardFlowLabel" runat="server" Text='<%# Eval("ForwardFlow", "{0:0.0}") %>' class="bb"></asp:Label>
                            (<asp:Label ID="ForwardFlowUnitLabel" runat="server" Text='<%# Eval("ForwardFlowUnit") %>'></asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>Reverse Flow:</td>
                        <td>
                            <asp:Label ID="ReverseFlowLabel" runat="server" Text='<%# Eval("ReverseFlow", "{0:0.0}") %>' class="bb"></asp:Label>
                            (<asp:Label ID="ReverseFlowUnitLabel" runat="server" Text='<%# Eval("ReverseFlowUnit") %>'></asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>Forwar Index:</td>
                        <td>
                            <asp:Label ID="ForwardIndexLabel" runat="server" Text='<%# Eval("ForwardIndex", "{0:,0.0}") %>'></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Reverse Index:</td>
                        <td>
                            <asp:Label ID="ReverseIndexLabel" runat="server" Text='<%# Eval("ReverseIndex", "{0:,0.0}") %>'></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Net Index:</td>
                        <td>
                            <asp:Label ID="NetIndexLabel" runat="server" Text='<%#Eval("NetIndex", "{0:,0.0}") %>'></asp:Label>
                        </td>
                    </tr>
                </table>
                </td>
        </AlternatingItemTemplate>
        <EditItemTemplate>
            
        </EditItemTemplate>
        <EmptyDataTemplate>
            <table id="Table1" runat="server" style="background-color: #FFFFFF;border-collapse: collapse;border-color: #999999;border-style:none;border-width:1px;">
                <tr>
                    <td>No data was returned.</td>
                </tr>
            </table>
        </EmptyDataTemplate>
        <EmptyItemTemplate>
<td id="Td2" runat="server" />
        </EmptyItemTemplate>
        <GroupTemplate>
            <tr id="itemPlaceholderContainer" runat="server">
                <td id="itemPlaceholder" runat="server"></td>
            </tr>
        </GroupTemplate>
        <InsertItemTemplate>
            
        </InsertItemTemplate>
        <ItemTemplate>
            <td id="Td3" runat="server" style="background-color: #E0FFFF;color: #333333;">
                <table class="auto-style1">
                    <tr>
                        <td>Alias Name:</td>
                        <td>
                            <asp:Label ID="SiteAliasNameLabel" runat="server" Text='<%# Eval("SiteAliasName") %>' class="bb"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Site Id:</td>
                        <td>
                            <asp:Label ID="SiteIdLabel" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>TimeStamp:</td>
                        <td>
                            <asp:Label ID="TimeStampLabel" runat="server" Text='<%# Eval("TimeStamp", "{0:dd/MM/yyyy HH:mm tt}") %>'></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Pressure 1:</td>
                        <td>
                            <asp:Label ID="Pressure1Label" runat="server" Text='<%# Eval("Pressure1", "{0:0.0}") %>' class="bb"></asp:Label>
                            (<asp:Label ID="Pressure1UnitLabel" runat="server" Text='<%# Eval("Pressure1Unit") %>'></asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>Pressure 2:</td>
                        <td>
                            <asp:Label ID="Pressure2Label" runat="server" Text='<%# Eval("Pressure2", "{0:0.0}") %>' class="bb"></asp:Label>
                            (<asp:Label ID="Pressure2UnitLabel" runat="server" Text='<%# Eval("Pressure2Unit") %>'></asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>Forward Flow:</td>
                        <td>
                            <asp:Label ID="ForwardFlowLabel" runat="server" Text='<%# Eval("ForwardFlow", "{0:0.0}") %>' class="bb"></asp:Label>
                            (<asp:Label ID="ForwardFlowUnitLabel" runat="server" Text='<%# Eval("ForwardFlowUnit") %>'></asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>Reverse Flow:</td>
                        <td>
                            <asp:Label ID="ReverseFlowLabel" runat="server" Text='<%# Eval("ReverseFlow", "{0:0.0}") %>' class="bb"></asp:Label>
                            (<asp:Label ID="ReverseFlowUnitLabel" runat="server" Text='<%# Eval("ReverseFlowUnit") %>'></asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>Forward Index:</td>
                        <td>
                            <asp:Label ID="ForwardIndexLabel" runat="server" Text='<%# Eval("ForwardIndex", "{0:,0.0}") %>'></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Reverse Index:</td>
                        <td>
                            <asp:Label ID="ReverseIndexLabel" runat="server" Text='<%# Eval("ReverseIndex", "{0:,0.0}") %>'></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Net Index:</td>
                        <td>
                            <asp:Label ID="NetIndexLabel" runat="server" Text='<%#Eval("NetIndex", "{0:,0.0}") %>'></asp:Label>
                        </td>
                    </tr>
                </table>
                </td>
        </ItemTemplate>
        <LayoutTemplate>
            <table id="Table2" runat="server">
                <tr id="Tr1" runat="server">
                    <td id="Td4" runat="server">
                        <table id="groupPlaceholderContainer" runat="server" border="1" style="background-color: #FFFFFF;border-collapse: collapse;border-color: #999999;border-style:none;border-width:1px;font-family: Verdana, Arial, Helvetica, sans-serif;">
                            <tr id="groupPlaceholder" runat="server">
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr id="Tr2" runat="server">
                    <td id="Td5" runat="server" style="text-align: center;background-color: #5D7B9D;font-family: Verdana, Arial, Helvetica, sans-serif;color: #FFFFFF"></td>
                </tr>
            </table>
        </LayoutTemplate>
        <SelectedItemTemplate>
            
        </SelectedItemTemplate>
    </asp:ListView>--%>
    <asp:ObjectDataSource ID="DataSource1" runat="server" SelectMethod="GetCustomComplexData" TypeName="PMAC.BLL.ComplexDataBL"></asp:ObjectDataSource>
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

