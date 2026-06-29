<%@ Page Title="" Language="C#" MasterPageFile="~/Supervisor/MasterPage.master" AutoEventWireup="true" enableEventValidation ="false" CodeFile="Dmainput.aspx.cs" Inherits="Supervisor_Logger_Dmainput" %>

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
           

           
            function btnDelete_Click() {
                var win = $find('<%= winConfirmDelete.ClientID %>');
                win.show();
            }

            function btnCancel_Click() {
                var win = $find('<%= winConfirmDelete.ClientID %>');
                win.close();
            }
            function myFunction_kdh_chd() {
                //var x = document.getElementById("txttieuthukcdhchd").value;
                //document.getElementById("hpchd").innerHTML = x * 2;
            }
    
        function myFunction() {
            // alert("You pressed a key inside the input field");
            //  var x = document.getElementById("txttieuthukcdhchd").value;
           // document.getElementById("hpchd").innerHTML = 12;
        }
        </script>
    </telerik:RadCodeBlock>
     
    <h2>Dữ liệu DMA theo Period</h2>
   <table class="auto-style1">
            <tr>
                <td>Mã vị trí (alias name):</td>
                <td>
                        <telerik:RadComboBox ID="cboSites" runat="server" AutoPostBack="True" OnDataBound="cboSites_DataBound"
                            DataSourceID="DisplayGroupsDataSource" DataTextField="NameDma" DataValueField="CodeDma" 
                            onselectedindexchanged="cboSites_SelectedIndexChanged" DropDownWidth="685px" HighlightTemplatedItems="True">
                            <HeaderTemplate>
                                <table cellpadding="0" cellspacing="0" style="width:660px">
                                    <tr>
                                        <%--<td style="width:160px">Mã vị trí (tag name)</td>--%>
                                        <td style="width:160px">Code DMA</td>
                                        <td style="width:340px">Name DMA</td>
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
                <td>Period bắt đầu:</td>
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
                 <td> Ngày bắt đầu chu kỳ ghi:</td>
                <td><telerik:RadTextBox ID="txtngaychukyghi" Text="0" runat="server"></telerik:RadTextBox> </td>
                <td>Period kết thúc:</td>
                <td>
                        <telerik:RadDatePicker ID="myEnd" runat="server" Culture="en-GB">
 <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x"></Calendar>
<DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" LabelWidth="40%"></DateInput>

<DatePopupButton ImageUrl="" HoverImageUrl="" BackColor="White"></DatePopupButton>
                        </telerik:RadDatePicker>
                    </td>
                <td>
                    <telerik:RadButton ID="btnExport" runat="server" Text="Export" Width="60px">
                    </telerik:RadButton>
                    <%--<asp:Button ID="bntExp" runat="server" Text="Exp" OnClick="btnExport_Click" />--%>
                   
                </td>
            </tr>
        </table>
   

                <telerik:RadMenu ID="mnuDisplayGroup" runat="server" DataFieldID="Group" 
                    DataSourceID="DisplayGroupsDataSource" DataTextField="Description" 
                    DataValueField="Group" Flow="Vertical" Visible="False">
                </telerik:RadMenu>
                <asp:ObjectDataSource ID="DisplayGroupsDataSource" runat="server" 
                    OldValuesParameterFormatString="original_{0}" SelectMethod="GetDisplayGroups" 
                    TypeName="PMAC.BLL.DisplayGroupDmaBL"></asp:ObjectDataSource>

    <div>
        <%--<div id="main_left">
            <div style="padding:10px;color:White">
                Nhóm hiển thị
            </div>
            <div>
            </div>
        </div>--%>
        <br />
       
        <%--<div id="main_right">
            
        </div>--%>
    </div>

   <div  style="width:100%; margin-top:10px; font-size:larger; ">
       
       <div style="width:99.4%; height:30px; float:left;border:1px solid blue; text-align:center; background-color:#CCC;">Cân bằng nước tính theo m3 theo Period DMA</div>
       
       <div style="width:15%; height:600px; text-align:center; float:left;border:1px solid blue; background-color:#0CF; ">
          <div style="margin-top:150px;">
            Lưu lượng đầu vào</br> <span style="color:red">(Dữ liệu Logger m3)</span> </br>
           <telerik:RadTextBox ID="test2" runat="server" ReadOnly="true"></telerik:RadTextBox></br></br>
          <%--<telerik:RadTextBox ID="txtinputbilling" runat="server" ReadOnly="true" Text="biiling m3"></telerik:RadTextBox>
              <telerik:RadTextBox ID="txtinputgis" runat="server" ReadOnly="true" Text="gis m3"></telerik:RadTextBox>--%>
            Chiều dài đường ống</br> <span style="color:red">(Dữ liệu Gis Km)</span> </br>
            <telerik:RadTextBox ID="txtinputgis" runat="server" ReadOnly="true" ></telerik:RadTextBox>

            
          </div>
       </div>
       <div style="width:70%; height:600px; float:left;border:1px solid blue;">
           <div style="width:100%; height:300px; float:left;"> 
               <div style="width:25%; height:300px; float:left;background-color:#0CF;"> Tiêu thụ hợp pháp </br>
                   <telerik:RadTextBox ID="txttieuthuhp" runat="server" ReadOnly="true" ></telerik:RadTextBox>
               </div>
               <div style="width:25%; height:300px; float:left;border-left:1px solid blue; border-right:1px solid blue;background-color:#C9C; "> 
                   <div style="width:100%; height:150px; float:left;background-color:#0CF; ">Tiêu thụ hợp pháp có hóa đơn </br><span style="color:red">(Dữ liệu tính toán từ Billing m3)</span> </br>
                       <telerik:RadTextBox ID="txttieuhuhpchd" runat="server" ReadOnly="true" ></telerik:RadTextBox>
                       
                   </div>
                   <div style="width:100%; height:149px; float:left; border-top:1px solid blue; background-color:#C9C;">Tiêu thụ hợp pháp không có hóa đơn </br><span style="color:red">(Dữ liệu tính toán)</span></br>
                       <telerik:RadTextBox ID="txttieuhuhpkchd" runat="server" ReadOnly="true" ></telerik:RadTextBox>

                   </div>
               </div>
               <div style="width:49.7%; height:300px; float:left;"> 
                    <div style="width:100%; height:74px; float:left;background-color:#0CF; ">Tiêu thụ có đồng hồ đo, có hóa đơn</br> <span style="color:red">(Dữ liệu từ Billing m3)</span></br> 
                        <telerik:RadTextBox ID="txttieuthucdhchd" runat="server" ReadOnly="true" ></telerik:RadTextBox>
                      
                        m3</div>
                    <div style="width:100%; height:75px; float:left; border-bottom:1px solid blue; border-top:1px solid blue;background-color:#0CF; ">Tiêu thụ không có đồng hồ đo, có hóa đơn </br><span style="color:red"> (Dữ liệu nhập tay, Default=0)</span></br> 
                        <telerik:RadTextBox ID="txttieuthukcdhchd" runat="server" ></telerik:RadTextBox>m3
                    </div>
                    <div style="width:100%; height:74px; float:left;background-color:#C9C; ">Tiêu thụ có đồng hồ đo, không có hóa đơn</br> <span style="color:red">(Dữ liệu nhập tay, Default=0)</span></br> 
                        <telerik:RadTextBox ID="txttieuthucdhkchd" runat="server"  ></telerik:RadTextBox>
                        m3</div>
                    <div style="width:100%; height:74px; float:left;border-top:1px solid blue;background-color:#C9C; ">Tiêu thụ&nbsp; không ĐH, không có HĐ </br><span style="color:red">(Dữ liệu nhập tay, Default=0)</span></br> 
                        <telerik:RadTextBox ID="txttieuthukcdhkchd" runat="server"  ></telerik:RadTextBox>
                        m3</div>
               </div>
           </div>
           <div style="width:100%; height:299px; float:left;border-top:1px solid blue;"> 
               <div style="width:25%; height:300px; float:left;border-right:1px solid blue;background-color:#C9C;">Thất thoát nước</br> <span style="color:red">(input - tiêu thụ HP)</span> </br>
                    <telerik:RadTextBox ID="txtthatthoatnuoc" runat="server" ReadOnly="true" ></telerik:RadTextBox>
               </div>
               <div style="width:74.8%; height:300px; float:left;">
                   <div style="width:100%; height:150px; float:left; ">
                       <div style="width:33.5%; height:150px; float:left;border-right:1px solid blue;background-color:#C9C;">
                           <div style="margin-top:50px;">
                           Thất thoát thương mại </br>
                           <telerik:RadTextBox ID="txtthatthoatthuongmai" runat="server" ReadOnly="true" Width="130px" ></telerik:RadTextBox>m3
                            </div>
                       </div>
                       <div style="width:66.30%; height:150px; float:left;">
                           <div style="width:100%; height:75px; float:left;background-color:#C9C;">Tiêu thụ bất hợp pháp</br> <span style="color:red"> (Ước tính từ phòng Mạng lưới)</span></br>
                               <telerik:RadTextBox ID="txttieuthubhp" runat="server" ></telerik:RadTextBox>
                               m3</div>
                           <div style="width:100%; height:74px; float:left; border-top:1px solid blue;background-color:#C9C;">Sai số đồng hồ và lỗi xử lý dữ liệu</br> <span style="color:red">(Ước tính từ phòng Mạng lưới)</span></br>
                               <telerik:RadTextBox ID="txtsaisodh" runat="server" ></telerik:RadTextBox>
                               m3</div>
                       </div>
                   </div>
                   <div style="width:100%; height:149px; float:left; border-top:1px solid blue;background-color:#C9C; ">
                       <div style="width:33.5%; height:148px;float:left; border-right:1px solid blue;">
                           <div style="margin-top:50px;">
                                Thất thoát cơ học</br> 
                                <telerik:RadTextBox ID="txtthatthoatcohoc" runat="server" ReadOnly="true" ></telerik:RadTextBox>
                            </div>
                        </div>
                        <div style="width:66.30%; height:148px; float:left;">
                           <div style="width:100%; height:74px; float:left;">Thất thoát đã phát hiện và khắc phục</br> <span style="color:red"> (Ước tính từ phòng Mạng lưới)</span></br>
                               <telerik:RadTextBox ID="txtthatthoatdakhacphuc" runat="server" ></telerik:RadTextBox>
                               m3</div>
                           <div style="width:100%; height:73px; float:left; border-top:1px solid blue;">Thất thoát chưa khắc phục</br>
                               <telerik:RadTextBox ID="txtthatthoatchuakhacphuc" runat="server" ></telerik:RadTextBox>
                               m3</div>
                       </div>

                   </div>
               </div>
           </div>
       </div>
       
       <div style="width:14%; height:600px; float:left;border:1px solid blue;">
            <div style="width:100%; height:150px; float:left;border:1px solid blue;background-color:#0CF;">Nước có doanh thu</br> <span style="color:red">(Tiêu thụ HP có HĐ m3)</span></br>
                 <telerik:RadTextBox ID="txtnuoccodoanhthu" runat="server" ReadOnly="true" Width=130px ></telerik:RadTextBox>
            </div>
            <div style="width:100%; height:448px; float:left;border:1px solid blue;background-color:#C9C;">Nước không có doanh thu</br> </br>
                 <telerik:RadTextBox ID="txtnuockhongdoanhthu" runat="server" ReadOnly="true" Width=130px ></telerik:RadTextBox>
            </div>
       </div>
        <div style="width:99.4%; height:75px; float:left;border:1px solid blue; text-align:center; background-color:#0FF;">
            <div style="width:48%; float:left; border-right-color:aqua; text-align:center">
                Tỷ số nước thất thoát/ Nước đầu vào </br>
            <telerik:RadTextBox ID="txttysodoanhthu" runat="server" ReadOnly="true" ></telerik:RadTextBox> 
             </div>
            <div style="width:48%; float:left; border-right-color:aqua; text-align:center">
            Tỷ số thất thoát cơ học/ Chiều dài ống <span style="color:red">( Data Gis)</span></br>
            <telerik:RadTextBox ID="txttyso" runat="server" ReadOnly="true" ></telerik:RadTextBox>

            </div>
        </div>
        <div class="div_center">
        <telerik:RadButton ID="btnAdd" runat="server" Text="Lưu/Sửa [A]" AccessKey="A" 
            onclick="btnAdd_Click">
        </telerik:RadButton>
       
            <telerik:RadButton ID="btnUpdateinput" runat="server" Text="Update input" 
                            onclick="btnupdateinput_Click" Width="150px">
                        </telerik:RadButton>
              <telerik:RadButton ID="btnDelete" runat="server" Text="Xóa" 
            AutoPostBack="False" onclientclicked="btnDelete_Click">
        </telerik:RadButton>
         </div>
   </div>
    
     <telerik:RadNotification ID="ntf" runat="server" >
    </telerik:RadNotification>

   <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server">
       
       <asp:Image ID="img1" runat="server" ImageUrl="~/App_Themes/khawassco.JPG" />
        </telerik:RadAjaxLoadingPanel>

    <telerik:RadWindowManager ID="RadWindowManager1" runat="server">
        <Windows>
            
             <telerik:RadWindow ID="winConfirmDelete" runat="server"  
                Modal="True" ReloadOnShow="True" style="display:none;" Title="Confirm" 
                VisibleStatusbar="False" Height="165px" Width="400px">
                <ContentTemplate>
                    <div style="text-align:center;padding:10px;">
                        Bạn có chắc chắn muốn xóa chu kỳ DMA này?
                    </div>
                    <div style="text-align:center;padding:10px;">
                        <telerik:RadButton ID="btnOK" runat="server" Text="Confirm" onclick="btnConfirmDelete_Click">
                        </telerik:RadButton>
                        <telerik:RadButton ID="btnCancel" runat="server" Text="Cancel" AutoPostBack="False" OnClientClicked="btnCancel_Click">
                        </telerik:RadButton>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
        
    </telerik:RadWindowManager>

    <telerik:RadAjaxManagerProxy ID="RadAjaxManagerProxy1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="txttieuthukcdhchd">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txttieuhuhpchd" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cboSites">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cboConsumers" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnUpdateinput">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtinput"/>
                    <telerik:AjaxUpdatedControl ControlID="ntf" />
                   
                    <telerik:AjaxUpdatedControl ControlID="txtinputgis" />
                     <telerik:AjaxUpdatedControl ControlID="test2" />
                     <telerik:AjaxUpdatedControl ControlID="txttieuthuhp" />
                    <telerik:AjaxUpdatedControl ControlID="txtthatthoatnuoc" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuhuhpchd" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuhuhpkchd" />
                     <telerik:AjaxUpdatedControl ControlID="txttieuthubhp" />
                    <telerik:AjaxUpdatedControl ControlID="txtsaisodh" />
                    <telerik:AjaxUpdatedControl ControlID="txtthatthoatthuongmai" />
                     <telerik:AjaxUpdatedControl ControlID="txtthatthoatcohoc" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuthucdhchd" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuthukcdhchd" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuthucdhkchd" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuthukcdhkchd" />
                    <telerik:AjaxUpdatedControl ControlID="txtnuoccodoanhthu" />
                    <telerik:AjaxUpdatedControl ControlID="txtnuockhongdoanhthu" />
                    <telerik:AjaxUpdatedControl ControlID="txttyso" />
                    <telerik:AjaxUpdatedControl ControlID="txttysodoanhthu" />
                     <telerik:AjaxUpdatedControl ControlID="txtthatthoatchuakhacphuc" />
                     <telerik:AjaxUpdatedControl ControlID="txtthatthoatdakhacphuc" />
                    <telerik:AjaxUpdatedControl ControlID="myStart" />
                    <telerik:AjaxUpdatedControl ControlID="myEnd" />


                </UpdatedControls>

            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnView">
                <UpdatedControls>
                   
                        <telerik:AjaxUpdatedControl ControlID="RadAjaxLoadingPanel1"/>
                  
                    <telerik:AjaxUpdatedControl ControlID="txtinput"/>
                    <telerik:AjaxUpdatedControl ControlID="ntf" />
                   <telerik:AjaxUpdatedControl ControlID="txtngaychukyghi"/>
                    <telerik:AjaxUpdatedControl ControlID="txtinputgis" />
                     <telerik:AjaxUpdatedControl ControlID="test2" />
                     <telerik:AjaxUpdatedControl ControlID="txttieuthuhp" />
                    <telerik:AjaxUpdatedControl ControlID="txtthatthoatnuoc" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuhuhpchd" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuhuhpkchd" />
                     <telerik:AjaxUpdatedControl ControlID="txttieuthubhp" />
                    <telerik:AjaxUpdatedControl ControlID="txtsaisodh" />
                    <telerik:AjaxUpdatedControl ControlID="txtthatthoatthuongmai" />
                     <telerik:AjaxUpdatedControl ControlID="txtthatthoatcohoc" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuthucdhchd" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuthukcdhchd" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuthucdhkchd" />
                    <telerik:AjaxUpdatedControl ControlID="txttieuthukcdhkchd" />
                    <telerik:AjaxUpdatedControl ControlID="txtnuoccodoanhthu" />
                    <telerik:AjaxUpdatedControl ControlID="txtnuockhongdoanhthu" />
                    <telerik:AjaxUpdatedControl ControlID="txttyso" />
                      <telerik:AjaxUpdatedControl ControlID="txttysodoanhthu" />
                     <telerik:AjaxUpdatedControl ControlID="txtthatthoatchuakhacphuc" />
                     <telerik:AjaxUpdatedControl ControlID="txtthatthoatdakhacphuc" />
                    <telerik:AjaxUpdatedControl ControlID="myStart" />
                    <telerik:AjaxUpdatedControl ControlID="myEnd" />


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
