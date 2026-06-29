<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" CodeFile="Daily_Monthly_Dma.aspx.cs" Inherits="Supervisor_Report_Daily_Monthly_Dma" %>
<%@ Register Src="~/Controls/ucDailyReportDma.ascx" TagPrefix="uc1" TagName="ucDailyReportDma" %>
<%@ Register Src="~/Controls/ucMonthlyReportDma.ascx" TagPrefix="uc1" TagName="ucMonthlyReportDma" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>Sản lượng thất thoát DMA</h2>
    <telerik:RadTabStrip ID="RadTabStrip1" runat="server" MultiPageID="RadMultiPage1" SelectedIndex="0">
        <Tabs>
            <telerik:RadTab runat="server" Text="Sản lượng ngày">
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="Sản lượng thất thoát theo tháng">
            </telerik:RadTab>
             <%--<telerik:RadTab runat="server" Text="Dữ liệu ngày rev1">
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="Dữ liệu tháng rev1">
            </telerik:RadTab>--%>
        </Tabs>
    </telerik:RadTabStrip>
    <telerik:RadMultiPage ID="RadMultiPage1" runat="server">
        <%--<telerik:RadPageView ID="RadPageView1" runat="server" Selected="true">
            <br />
            <uc1:ucDailyReport runat="server" ID="ucDailyReport" />
        </telerik:RadPageView>
        <telerik:RadPageView ID="RadPageView2" runat="server">
            <br />
            <uc1:ucMonthlyReport runat="server" ID="ucMonthlyReport" />
        </telerik:RadPageView>--%>
        <telerik:RadPageView ID="RadPageView3" runat="server" Selected="true">
            <br />
            <uc1:ucDailyReportDma runat="server" ID="ucDailyReportDma" />
            
        </telerik:RadPageView>
        <telerik:RadPageView ID="RadPageView4" runat="server">
            <br />
            <uc1:ucMonthlyReportDma runat="server" id="ucMonthlyReportDma" />
        </telerik:RadPageView>
    </telerik:RadMultiPage>
</asp:Content>
