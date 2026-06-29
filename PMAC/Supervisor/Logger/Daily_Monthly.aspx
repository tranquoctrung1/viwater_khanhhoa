<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" CodeFile="Daily_Monthly.aspx.cs" Inherits="Supervisor_Logger_Daily_Monthly" %>

<%@ Register Src="~/Controls/ucHourlyReport.ascx" TagPrefix="uc1" TagName="ucHourlyReport" %>
<%@ Register Src="~/Controls/ucDailyReport_rev1.ascx" TagPrefix="uc1" TagName="ucDailyReport_rev1" %>
<%@ Register Src="~/Controls/ucMonthlyReport_rev1.ascx" TagPrefix="uc1" TagName="ucMonthlyReport_rev1" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>Dữ liệu logger</h2>
    <telerik:RadTabStrip ID="RadTabStrip1" runat="server" MultiPageID="RadMultiPage1" SelectedIndex="0">
        <Tabs>
             <telerik:RadTab runat="server" Text="Dữ liệu giờ">
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="Dữ liệu ngày">
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="Dữ liệu tháng">
            </telerik:RadTab>
             <%--<telerik:RadTab runat="server" Text="Dữ liệu ngày rev1">
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="Dữ liệu tháng rev1">
            </telerik:RadTab>--%>
        </Tabs>
    </telerik:RadTabStrip>
    <telerik:RadMultiPage ID="RadMultiPage1" runat="server">
        <telerik:RadPageView ID="RadPageView1" runat="server" Selected="true">
            <br />
            <uc1:ucHourlyReport runat="server" ID="ucHourlyReport" />
        </telerik:RadPageView>
        <%--<telerik:RadPageView ID="RadPageView2" runat="server">
            <br />
            <uc1:ucMonthlyReport runat="server" ID="ucMonthlyReport" />
        </telerik:RadPageView>--%>
        <telerik:RadPageView ID="RadPageView3" runat="server" >
            <br />
            <uc1:ucDailyReport_rev1 runat="server" ID="ucDailyReport_rev1" />
        </telerik:RadPageView>
        <telerik:RadPageView ID="RadPageView4" runat="server">
            <br />
            <uc1:ucMonthlyReport_rev1 runat="server" id="ucMonthlyReport_rev1" />
        </telerik:RadPageView>
    </telerik:RadMultiPage>
</asp:Content>

