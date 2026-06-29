<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<%@ Register src="Controls/ucLogin.ascx" tagname="ucLogin" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
.RadNotification_Metro{border:1px solid #25a0da;background-color:#8C0095 !important}
.RadNotification_Metro .rnTitleBar{background-color:#8C0095 !important;}
.RadNotification_Metro .rnCommands a{
opacity:0;}

</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/khawassco_00.png" style="margin:20px 0 0 20px" />
    <div style="text-align:right; margin-top:-160px;margin-right:20px;">
    <asp:Image ID="Image2" runat="server" ImageUrl="~/App_Themes/Bavitech02.png"  />
    
    </div>
    <div style="color:#007FFF; font-size:40px; font-weight:bold; text-align:center;margin-top:20px; ">CÔNG TY CỔ PHẦN CẤP THOÁT NƯỚC KHÁNH HÒA<br />HỆ THỐNG SCADA QUẢN LÝ MẠNG LƯỚI - GIẢM THẤT THOÁT <br /> VIWATER</div>
    <div class="box">
        <uc1:ucLogin ID="ucLogin1" runat="server" />
    </div>
</asp:Content>

