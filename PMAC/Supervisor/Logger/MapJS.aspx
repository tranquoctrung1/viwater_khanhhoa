<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MapJS.aspx.cs" Inherits="Supervisor_Logger_MapJS" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Công ty cổ phần cấp thoát nước Khánh Hòa</title>
    <style>
            html, body, form, #map_canvas {
                padding: 0;
                margin: 0;
                height: 100%;
            }
        .label {
        }
        </style>
    <link href="../../App_Themes/common.css" rel="stylesheet" />
    
</head>
<body>
    <form id="form1" runat="server">
        <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
    <script src="../../js/date.format.js"></script>
    <script src="../../js/jquery-1.2.3.min.js"></script>
    <script type="text/javascript"
      src="https://maps.googleapis.com/maps/api/js?key=AIzaSyDuGpAhCXz4igU2klwQqRmGVNC-b1Kc_ic&sensor=false">
    </script>
    <script src="../../js/arcgislink.js"></script>
    <script src="../../js/markerwithlabel.js"></script>
    
        
    
    <script type="text/javascript">
        var map;
        var ls;
        var is;
        var lastTime;
        var lastTime1;
        var yyyy;
        var MM;
        var dd;
        var HH;
        var mm;

        $.ajaxSetup({ async: false });
        function callSvcGetLs(loggerId) {
            $.ajax({
                type: "POST",
                url: "../../Map.asmx/GetChannelConfigurationsByLoggerID",
                data: "{'loggerId':'" + loggerId + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg1) {
                    getLs(msg1.d);
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    //alert(errorThrown);
                }
            });
        }

        function getLs(msg1) {
            ls = '<div>';
            ls += '<table cellpadding=\'0\' cellspacing=\'0\' style=\"border: solid gray 2px; width:auto; height:auto;\">';
            is = '<table cellpadding=\'3\' cellspacing=\'3\'>';
            
            is += "<tr>"
                    //+ "<td class=\"tblHeader\">"
                    //+ "Kênh"
                    //+ "</td>"
                    + "<td class=\"tblHeader\">"
                    + "Mô tả"
                    + "</td><td class=\"tblHeader\">"
                    + "Ngày giờ"
                    + "</td><td class=\"tblHeader\">"
                    + "Giá trị"
                    + "</td><td class=\"tblHeader\">"
                    + "Chỉ số"
                    + "</td><td class=\"tblHeader\">"
                    + "Đơn vị"
                    + "</td></tr>";
            for (var post1 in msg1) {

                var lastValue;
                lastValue = msg1[post1].LastValue;
                if (msg1[post1].Unit == "BIT") {
                    if (msg1[post1].LastValue == "1.00") {
                        lastValue = "ON"
                    }
                    else {
                        lastValue = "OFF"
                    }
                }

                if (msg1[post1].DisplayOnLabel == true)
                ls += '<tr><td class=\'cellCenterLbl\'>' + lastValue + ' (' + msg1[post1].Unit + ')' + '</td><tr>';
                is += "<tr>"
                        //+ "<td class=\"cellCenter\">"
                        //+ msg1[post1].ChannelId
                        //+ "</td>"
                        + "<td class=\"cellCenter\">"
                        + msg1[post1].ChannelName
                        + "</td><td class=\"cellCenter imp\">"
                        
                        + msg1[post1].TimeStamp
                        + "</td><td class=\"cellRight imp\">"

                        + lastValue
                        + "</td><td class=\"cellRight imp\" style=\"color:red\">"
                        + msg1[post1].LastIndex
                        + "</td><td class=\"cellLeft\">"
                        + msg1[post1].Unit
                        + "</td></tr>";
                if (msg1[post1].TimeStamp != "NO DATA") {
                    lastTime = msg1[post1].dd + "/" + msg1[post1].MM + "/" + msg1[post1].yyyy + " " + msg1[post1].HH + ":" + msg1[post1].mm;
                    yyyy = msg1[post1].yyyy;
                    MM = msg1[post1].MM;
                    dd = msg1[post1].dd;
                    HH = msg1[post1].HH;
                    mm = msg1[post1].mm;
                    lastTime1 = msg1[post1].TimeStamp;
                }
            }
            ls += '<tr><td colspan=\"2\" class=\"lblSiteName\">' + msg1[post1].TimeStamp + '</td></tr>'
            ls += '</table></div>';
            is += '</table>';
            //alert(ls);
        }

        function callSvcs() {
            $.ajax({
                type: "POST",
                url: "../../Map.asmx/GetSitesForMap",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    createWin(msg.d);
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    //alert(errorThrown);
                }
            });
        }

        var flag = false;
        var labelMarkers = [];
        var displayGroup = [];
        var infowindow = new google.maps.InfoWindow({
            content: ''
        });
        var image_nor = {
            url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/nor_zpsc9fce0dc.png',
            //url:'#',
            size: new google.maps.Size(20, 20),
            origin: new google.maps.Point(0, 0),
            //anchor: new google.maps.Point(-6, 45)
        };
        var image_err = {
            url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/err_zps6d9e1aee.png',
            //url:'#',
            size: new google.maps.Size(20, 20),
            origin: new google.maps.Point(0, 0),
            //anchor: new google.maps.Point(-6, 45)
        };
        //var image_cello_nor = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/cello-nor_zps8c99256b.png',
        //    //url:'#',
        //    size: new google.maps.Size(20, 20),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};
        //var image_cello_err = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/cello-err_zpsa1691928.png',
        //    //url:'#',
        //    size: new google.maps.Size(20, 20),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};

        //var image_1_pu_err_cello_nor = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/1-pu-err-cello-nor_zps3a36da41.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 20),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};
        //var image_1_pu_err_cello_err = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/1-pu-err-cello-err_zpsdcf46072.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 20),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};

        //var image_1_pu_nor_cello_nor = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/1-pu-nor-cello-nor_zpsf737b518.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 20),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};
        //var image_1_pu_nor_cello_err = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/1-pu-nor-cello-err_zps52ab0ec8.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 20),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};

        //var image_2_pu_err_cello_nor = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/2-pu-err-cello-nor_zps2023be2b.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 40),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};
        //var image_2_pu_err_cello_err = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/2-pu-err-cello-err_zpsfbc236f0.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 40),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};

        //var image_2_pu_nor_cello_nor = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/2-pu-nor-cello-nor_zps335b7f50.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 40),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};
        //var image_2_pu_nor_cello_err = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/2-pu-nor-cello-err_zpsb0cc07e7.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 40),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};

        //var image_2_pu_err_1_cello_nor = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/2-pu-err-cello-nor_zps2023be2b.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 40),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};
        //var image_2_pu_err_1_cello_err = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/2-pu-err-1-cello-err_zpsaf1c1256.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 40),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};

        //var image_2_pu_err_2_cello_nor = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/2-pu-err-2-cello-nor_zps93ed5596.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 40),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};
        //var image_2_pu_err_2_cello_err = {
        //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/2-pu-err-2-cello-err_zpsaaea8665.png',
        //    //url:'#',
        //    size: new google.maps.Size(40, 40),
        //    origin: new google.maps.Point(0, 0),
        //    //anchor: new google.maps.Point(-6, 45)
        //};

        function createWin(msg) {
            if (flag == true) {
                for (var i = 0; i < labelMarkers.length; i++) {
                    labelMarkers[i].setMap(null);
                }
                labelMarkers = [];
            }
            var bounds = new google.maps.LatLngBounds();
            for (var post in msg) {
                var myLatlng = new google.maps.LatLng(msg[post].Latitude, msg[post].Longitude);
                bounds.extend(myLatlng);
                callSvcGetLs(msg[post].LoggerId);
                var labelString = '<div class=\'lblSiteName\'>' + msg[post].SiteAliasName + '</div>' + ls;
                var infoWindowsString = '<table cellpadding=\'0\' cellspacing=\'0\'>'
                    //+ '<tr><td>SiteId: </td><td>' + msg[post].SiteId + '</td></tr>'
                    + '<tr><td>SiteAliasName: </td><td>' + msg[post].SiteAliasName + '</td></tr>'
                    //+ '<tr><td>Location: </td><td>' + msg[post].Location + '</td></tr>'
                    //+ '<tr><td>LoggerId: </td><td>' + msg[post].LoggerId + '</td></tr>'
                    + '</table>'
                    + is;
                var cello_err;
                cello_err = false;
                
                if (lastTime != "" & lastTime != null) {


                    var res = lastTime.split(" ");
                    var mday = res[0];
                    var mtime = res[1];
                    var res1 = mday.split("/");
                    var res2 = mtime.split(":");
                    var mday1 = res1[2] + "-" + res1[1] + "-" + res1[0];
                    var today = new Date();

                    var dataTime = new Date(yyyy, MM - 1, dd, HH, mm, 0);
                    //alert(dataTime);
                   

                    if ((today.getTime() - dataTime.getTime()) / (60 * 1000) >= msg[post].TimeDelayAlarm)
                        cello_err = true;
                }
                else {
                    cello_err = false;
                }
                
                var myIcon;

                if (msg[post].Status1 == false || msg[post].Status2 == false || cello_err == true) {
                    myIcon = image_err;
                }
                else {
                    myIcon = image_nor;
                }
                //if (msg[post].Status1 == null && msg[post].Status2 == null && cello_err == false) {
                //    //myIcon = image_cello_nor;
                //    myIcon = image_nor;
                //}
                //if (msg[post].Status1 == null && msg[post].Status2 == null && cello_err == true) {
                //    //myIcon = image_cello_err;
                //    myIcon = image_err;
                //}

                //if ((msg[post].Status1 == false && msg[post].Status2 == null || msg[post].Status1 == null && msg[post].Status2 == false) && cello_err == false) {
                //    //myIcon= image_1_pu_err_cello_nor;
                //    myIcon = image_err;
                //}

                //if ((msg[post].Status1 == false && msg[post].Status2 == null || msg[post].Status1 == null && msg[post].Status2 == false) && cello_err == true) {
                //    //myIcon= image_1_pu_err_cello_err;
                //    myIcon = image_err;
                //}

                //if ((msg[post].Status1 == true && msg[post].Status2 == null || msg[post].Status1 == null && msg[post].Status2 == true) && cello_err == false) {
                //    //myIcon= image_1_pu_nor_cello_nor;
                //    myIcon = image_nor;
                //}

                //if ((msg[post].Status1 == true && msg[post].Status2 == null || msg[post].Status1 == null && msg[post].Status2 == true) && cello_err == true) {
                //    //myIcon= image_1_pu_nor_cello_err;
                //    myIcon = image_err;
                //}

                //if (msg[post].Status1 == false && msg[post].Status2 == false && cello_err == false) {
                //    //myIcon= image_2_pu_err_cello_nor;
                //    myIcon = image_err;
                //}

                //if (msg[post].Status1 == false && msg[post].Status2 == false && cello_err == true) {
                //    //myIcon= image_2_pu_err_cello_err;
                //    myIcon = image_err;
                //}

                //if (msg[post].Status1 == true && msg[post].Status2 == true && cello_err == false) {
                //    //myIcon= image_2_pu_nor_cello_nor;
                //    myIcon = image_nor;
                //}

                //if (msg[post].Status1 == true && msg[post].Status2 == true && cello_err == true) {
                //    //myIcon = image_2_pu_nor_cello_err;
                //    myIcon = image_err;
                //}

                //if (msg[post].Status1 == false && msg[post].Status2 == true && cello_err == false) {
                //    //myIcon= image_2_pu_err_1_cello_nor;
                //    myIcon = image_err;
                //}

                //if (msg[post].Status1 == false && msg[post].Status2 == true && cello_err == true) {
                //    //myIcon= image_2_pu_err_1_cello_err;
                //    myIcon = image_err;
                //}

                //if (msg[post].Status1 == true && msg[post].Status2 == false && cello_err == false) {
                //    //myIcon= image_2_pu_err_2_cello_nor;
                //    myIcon = image_err;
                //}
                //if (msg[post].Status1 == true && msg[post].Status2 == false && cello_err == true) {
                //    //myIcon= image_2_pu_err_2_cello_err;
                //    myIcon = image_err;
                //}

                var marker = new MarkerWithLabel({
                    position: myLatlng,
                    map: map,
                    icon: myIcon,
                    draggable: false,
                    raiseOnDrag: true,
                    labelContent: labelString,
                    labelAnchor: new google.maps.Point(msg[post].LabelAnchorX = null ? 100 : msg[post].LabelAnchorX, msg[post].LabelAnchorY = null ? 0 : msg[post].LabelAnchorY),
                    labelClass: "labels", // the CSS class for the label
                    labelInBackground: false,
                    html: infoWindowsString
                });

                google.maps.event.addListener(marker, 'click', function () {
                    infowindow.setContent(this.html);
                    infowindow.open(map, this);
                });
                labelMarkers.push(marker);
                //if (flag == false) {
                //    map.fitBounds(bounds);
                //}
            }
            if (flag == false) {
                flag = true;
                var treeView = $find("<%= trvSites.ClientID %>");
                var parent = treeView.get_selectedNode() || treeView;
                for (var i = 0; i < labelMarkers.length; i++) {
                    if (displayGroup.indexOf(msg[i].DisplayGroup) == -1) {
                        displayGroup.push(msg[i].DisplayGroup);
                        var pNode = new Telerik.Web.UI.RadTreeNode();
                        pNode.set_text(msg[i].DisplayGroup);
                        pNode.set_value(msg[i].DisplayGroup);
                        pNode.set_expanded(true);
                        parent.get_nodes().add(pNode);
                    }

                    var node = new Telerik.Web.UI.RadTreeNode();
                    node.set_text(msg[i].SiteAliasName);
                    node.set_value(msg[i].SiteAliasName);
                    node.set_expanded(true);
                    node.set_navigateUrl('javascript:openWin(' + i + ');');
                    var mpNode = treeView.findNodeByText(msg[i].DisplayGroup);
                    if (mpNode != null) {
                        mpNode.get_nodes().add(node);
                    }

                }
                treeView.commitChanges();
            }
            
        }
        function openWin(i) {
            map.panTo(labelMarkers[i].getPosition());
            google.maps.event.trigger(labelMarkers[i], 'click');
        }
        var zoom;
        var center;

        function init() {
            zoom = 13;
            center  =new google.maps.LatLng(12.236561, 109.195686);
            var myOptions = {
                zoom: zoom,
                center: center,//35.23, -80.84),
                mapTypeId: google.maps.MapTypeId.ROADMAP,
                streetViewControl: true //my favorite feature in V3!
            };
            map = new google.maps.Map(document.getElementById("map_canvas"), myOptions);
            var url = 'http://113.161.76.112:6080/arcgis/rest/services/KHAWASSCOMapService/MapServer';
            var cpc = new gmaps.ags.CopyrightControl(map);
            var dynamap = new gmaps.ags.MapOverlay(url, {});
           dynamap.setMap(map);

            var treeView = $find("<%= RadTreeView1.ClientID %>");
            var nodes = treeView.get_allNodes();
            for (var i = 0; i < nodes.length; i++) {
                if (nodes[i].get_nodes() != null) {
                    nodes[i].expand();
                }
            }

            callSvcs();
        }
        window.onload = init;
        setInterval(callSvcs, 60000);
    </script>
        </telerik:RadCodeBlock>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <telerik:RadSplitter ID="RadSplitter1" runat="server" Width="100%" Height="100%">
            <telerik:RadPane ID="RadPane1" Runat="server" Width="22px" Scrolling="None">
                <telerik:RadSlidingZone ID="RadSlidingZone1" Runat="server" SlideDuration="0" ExpandedPaneId="RadSlidingPane1" DockedPaneId="RadSlidingPane1">
                    <telerik:RadSlidingPane ID="RadSlidingPane1" Runat="server" Title="Sites" Width="250px" >
                        <asp:Button ID="Button1" runat="server" Text="Center Map" OnClientClick="map.setZoom(13); map.setCenter(center);return false;" />
                        <telerik:RadTreeView ID="trvSites" Runat="server">
                        </telerik:RadTreeView>
                        <ul id="sideContainer" style="list-style:square"></ul>
                    </telerik:RadSlidingPane>
                    <telerik:RadSlidingPane ID="RadSlidingPane2" runat="server" Title="Menu" Width="250px" >

                        <telerik:RadTreeView ID="RadTreeView1" Runat="server" 
                            DataSourceID="SiteMapDataSource">
                            
                            <ExpandAnimation Duration="0" Type="None" />
                            <CollapseAnimation Duration="0" Type="None" />
                            
                        </telerik:RadTreeView>
                        <asp:SiteMapDataSource ID="SiteMapDataSource" runat="server" 
                            ShowStartingNode="False"  />
                            <asp:LoginStatus ID="LoginStatus1" runat="server" style="margin-left:5px" 
                                        LogoutPageUrl="~/Login.aspx" />
                        
                    </telerik:RadSlidingPane>
                </telerik:RadSlidingZone>
            </telerik:RadPane>
            <telerik:RadPane ID="RadPane2" Runat="server" >
                <div id="map_canvas">
                </div>
            </telerik:RadPane>
        </telerik:RadSplitter>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Timer ID="Timer1" runat="server" Interval="1000" OnTick="Timer1_Tick">
                </asp:Timer>
            </ContentTemplate>
        </asp:UpdatePanel>
        <telerik:RadWindow ID="winAlarm" runat="server" Height="100px" Width="940px" VisibleOnPageLoad="true" VisibleStatusbar="false" 
            Title="Alarm Bar" NavigateUrl="~/Supervisor/Logger/Alarming.aspx" OnClientBeforeClose="OnClientBeforeClose" >
        </telerik:RadWindow>
        <script type="text/javascript">
            function OnClientBeforeClose(sender, args) {
                args.set_cancel(!confirm("Are you sure you want to close alarm bar?"));
            }
        </script>
    </form>
</body>
</html>
