<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MapJS.aspx.cs" Inherits="Consumer_Logger_MapJS" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
   <%-- <script type="text/javascript" src="https://www.google.com/jsapi"></script>
    <script type="text/javascript" src="https://maps.googleapis.com/maps/api/js?key=AIzaSyA_g_l8px0DA5AV-ul2l1OvblcsagazbhU"></script>
    <script src="../../js/markerwithlabel.js"></script>
    <script src="../../js/ContextMenu.js"></script>--%>

     <link href="../../css/leaflet/leaflet.1.6.0.css" rel="stylesheet" />
     <link href="../../css/leaflet/context-menu.min.css" rel="stylesheet" />

     <script src="../../js/leaflet/leaflet.1.6.0.js"></script>
     <script src="../../js/leaflet/context-menu.js"></script>
     <script src="../../js/leaflet/leaflet-kmz.js"></script>
     <script src="../../js/leaflet/L.KML.js"></script>
     <script src="../../js/leaflet/kmllayer.js"></script>
     <script src="../../js/leaflet/esri-leaflet.js"></script>

    <script src="../../js/jquery-1.7.2.min.js"></script>
    <%-- SignalR real-time map: jQuery plugin + auto-generated hub proxy --%>
    <script src="../../Scripts/jquery.signalR-2.4.3.min.js"></script>
    <script src="../../signalr/hubs"></script>
    <script src="../../js/amcharts/amcharts.js"></script>
    <script src="../../js/amcharts/serial.js"></script>
    <script src="../../js/amcharts/exporting/amexport.js"></script>
    <script src="../../js/amcharts/exporting/canvg.js"></script>
    <script src="../../js/amcharts/exporting/filesaver.js"></script>
    <script src="../../js/amcharts/exporting/jspdf.js"></script>
    <script src="../../js/amcharts/exporting/jspdf.plugin.addimage.js"></script>
    <script src="../../js/amcharts/exporting/rgbcolor.js"></script>
    <script src="../../js/randomColor.js"></script>
<%--    <script src="../../js/arcgislink.js"></script>--%>

    <style type="text/css">
        .NB {
            color: #f20abc !important;
        }

        .Q4 {
            color: green !important;
        }

        .Q7 {
            color: red !important;
        }

        .XN-TD {
            color: #9d9a9a;
        }
    </style>
    <link href="../../App_Themes/common.css" rel="stylesheet" />
    <style type="text/css">
        html, body, form, #content, #map_canvas {
            padding: 0;
            margin: 0;
            height: 100%;
        }

        .auto-style1 {
            width: 50%;
        }

        .auto-style2 {
            width: 18px;
        }

        .tCenter {
            text-align: center
        }

        .tBold {
            font-weight: bold
        }

        .myRadWindow {
            position: fixed !important;
            top: auto !important;
            bottom: 0;
            margin: 0 auto;
        }
    </style>


</head>
<body>
    <script type="text/javascript" id="click">
        function click(sender, eventArgs) {

            var node = eventArgs.get_node();
            var item = eventArgs.get_menuItem();

            //manage_root_public
            if (item.get_text() == "Edit_Note") {
                var win = $find('<%= winAddMenuRoot.ClientID %>');
                var SiteId = node.get_value();
                var Location = node.get_text();
                //alert(Location);
                win.setUrl("EditNote.aspx?siteID=" + SiteId + "&Location=" + Location);
                win.show();
            }

            //cancel
            if (item.get_text() == "Cancel") {
                $telerik.cancelRawEvent(eventArgs.get_domEvent());
                //eventArgs.set_cancel(true);                  
            }

        }
        //close win
        function winAddMenuRoot_Close(sender, eventArgs) {
            var m = $find("<%=RadAjaxManager.GetCurrent(Page).ClientID %>");
            m.ajaxRequest("winAddMenuRoot_Close");
        }

    </script>
    <form id="form1" runat="server">
        <div id="content">

            <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
            </telerik:RadScriptManager>
            <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" UpdatePanelsRenderMode="Inline">
            </telerik:RadAjaxManager>
            <telerik:RadSplitter ID="RadSplitter1" runat="server" Height="100%" Width="100%">
                <telerik:RadPane ID="RadPane1" runat="server" Width="22px" Height="100%">
                    <telerik:RadSlidingZone ID="RadSlidingZone1" runat="server" DockedPaneId="RadSlidingPane1" ExpandedPaneId="RadSlidingPane1">
                        <telerik:RadSlidingPane ID="RadSlidingPane1" runat="server" Width="250px" Title="Sites">
                            <telerik:RadTreeView ID="radTreeViewSite" runat="server" EnableDragAndDrop="true" EnableDragAndDropBetweenNodes="false" OnClientNodeDropping="radTreeViewSite_NodeDropping" OnClientNodeClicked="radTreeViewSite_NodeClicked" OnPreRender="RadTreeView1_PreRender">

                                <%--<ContextMenus>
                            <telerik:RadTreeViewContextMenu ID="MyContextMenu1" runat="server">
                                   <Items>
                                     
                                        <telerik:RadMenuItem runat="server" ImageUrl="../../App_Themes/manage.png" Text="Edit_Note">
                                        </telerik:RadMenuItem>
                                        <telerik:RadMenuItem runat="server" ImageUrl="../../App_Themes/cancel.png" Text="Cancel">
                                        </telerik:RadMenuItem>
                                                                             
                                    </Items>
                                </telerik:RadTreeViewContextMenu>
                        </ContextMenus>--%>
                            </telerik:RadTreeView>
                        </telerik:RadSlidingPane>
                        <telerik:RadSlidingPane ID="RadSlidingPane2" runat="server" Width="250px" Title="Menu">
                            <telerik:RadTreeView ID="radTreeViewSiteMap" runat="server" DataSourceID="SiteMapDataSource1" OnClientLoad="radTreeViewSiteMap_Load">
                            </telerik:RadTreeView>
                            <asp:SiteMapDataSource ID="SiteMapDataSource1" runat="server" ShowStartingNode="False" SiteMapProvider="Consumer" />
                            <asp:LoginName ID="LoginName1" runat="server" Width="0" ForeColor="White" />
                            <asp:LoginStatus ID="LoginStatus1" runat="server" />
                            <asp:Literal ID="litUsername" runat="server" Visible="false"></asp:Literal>
                        </telerik:RadSlidingPane>
                    </telerik:RadSlidingZone>
                </telerik:RadPane>
                <telerik:RadPane ID="RadPane2" runat="server" Height="100%">
                    <div id="map_canvas">
                    </div>
                </telerik:RadPane>
            </telerik:RadSplitter>


            <telerik:RadWindow ID="winAddMenuRoot" runat="server" Height="310px" OnClientClose="winAddMenuRoot_Close" Modal="True" ReloadOnShow="True" Style="display: none;"
                VisibleStatusbar="False" Width="400px" Title="Edit Note">
            </telerik:RadWindow>

            <telerik:RadWindow ID="radWindowChart" runat="server" Height="540px" VisibleStatusbar="False" Width="960px" Title="Đồ thị">

                <ContentTemplate>
                    <div>
                        <table class="auto-style1">
                            <tr>
                                <td>Start Date</td>
                                <td class="auto-style2">End Date</td>
                                <td>
                                    <input id="btnUpdateChart" type="button" value="Update" onclick="btnUpdateChart_Clicked(); return false;" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <telerik:RadDateTimePicker ID="radDateTimePickerStart" runat="server" Culture="en-GB" Height="25px">
                                        <TimeView CellSpacing="-1" Culture="en-GB">
                                        </TimeView>
                                        <TimePopupButton HoverImageUrl="" ImageUrl="" />
                                        <Calendar EnableWeekends="True" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False">
                                        </Calendar>
                                        <DateInput DateFormat="dd/MM/yyyy" DisplayDateFormat="dd/MM/yyyy" Height="25px" LabelWidth="40%">
                                            <EmptyMessageStyle Resize="None" />
                                            <ReadOnlyStyle Resize="None" />
                                            <FocusedStyle Resize="None" />
                                            <DisabledStyle Resize="None" />
                                            <InvalidStyle Resize="None" />
                                            <HoveredStyle Resize="None" />
                                            <EnabledStyle Resize="None" />
                                        </DateInput>
                                        <DatePopupButton HoverImageUrl="" ImageUrl="" />
                                    </telerik:RadDateTimePicker>
                                </td>
                                <td class="auto-style2">
                                    <telerik:RadDateTimePicker ID="radDateTimePickerEnd" runat="server" Culture="en-GB" Height="25px">
                                        <TimeView CellSpacing="-1" Culture="en-GB">
                                        </TimeView>
                                        <TimePopupButton HoverImageUrl="" ImageUrl="" />
                                        <Calendar EnableWeekends="True" UseColumnHeadersAsSelectors="False" UseRowHeadersAsSelectors="False">
                                        </Calendar>
                                        <DateInput DateFormat="dd/MM/yyyy" DisplayDateFormat="dd/MM/yyyy" Height="25px" LabelWidth="40%">
                                            <EmptyMessageStyle Resize="None" />
                                            <ReadOnlyStyle Resize="None" />
                                            <FocusedStyle Resize="None" />
                                            <DisabledStyle Resize="None" />
                                            <InvalidStyle Resize="None" />
                                            <HoveredStyle Resize="None" />
                                            <EnabledStyle Resize="None" />
                                        </DateInput>
                                        <DatePopupButton HoverImageUrl="" ImageUrl="" />
                                    </telerik:RadDateTimePicker>
                                </td>
                                <td>

                                    <input id="btnClearChart" type="button" value="Clear" onclick="btnClearChart_Clicked(); return false;" />

                                </td>
                            </tr>
                        </table>
                    </div>
                    <div id="chart_canvas" style="width: 100%; height: 100%"></div>

                </ContentTemplate>
            </telerik:RadWindow>


            <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
                <script type="text/javascript">
                    function OnClientBeforeClose(sender, args) {
                        args.set_cancel(!confirm("Are you sure that you want to close alarm bar?"));
                    }
                </script>
                <script type="text/javascript" id="telerikClientEvents1">
                    //<![CDATA[

                    function radTreeViewSite_NodeDropping(sender, args) {
                        //Add JavaScript handler code here
                        if (args.get_htmlElement().toString() == "[object SVGPathElement]") {
                            //alert()
                            var channelInfo = args.get_sourceNode().get_value();
                            var cDtStart = $find("<%=radDateTimePickerStart.ClientID %>");
                            var cDtEnd = $find("<%=radDateTimePickerEnd.ClientID %>");
                            var treeViewSite = $find("<%= radTreeViewSite.ClientID %>");
                            var flag = false;
                            var info = channelInfo.split('|');
                            var channel = { id: info[0], namePath: (info[1] + " | " + info[2]), unit: info[3] }
                            for (var i = 0; i < channels.length; i++) {
                                if (channels[i].id == channel.id) {
                                    flag = true;
                                }
                            }
                            if (flag == false) channels.push(channel);
                            if (cDtStart.get_selectedDate() == null || cDtStart.get_selectedDate() == 'undefined') {
                                end = new Date();
                                start = new Date();
                                start = new Date(start.setDate(start.getDate() - 1));
                                start = toOADate(start);
                                end = toOADate(end);
                                start = start.toString().replace('.', '_');
                                end = end.toString().replace('.', '_');
                                updateChart(start, end);
                            }
                            else {
                                updateChart(toOADate(new Date(cDtStart.get_selectedDate())).toString().replace('.', '_'), toOADate(new Date(cDtEnd.get_selectedDate())).toString().replace('.', '_'));
                            }
                        }
                    }
                    //]]>
                </script>
                <script type="text/javascript" id="telerikClientEvents2">
                    //<![CDATA[

                    function btnUpdateChart_Clicked(sender, args) {
                        var cDtStart = $find("<%=radDateTimePickerStart.ClientID %>");
                        var cDtEnd = $find("<%=radDateTimePickerEnd.ClientID %>");
                        if (cDtStart.get_selectedDate() == null || cDtEnd.get_selectedDate() == null) {
                            alert("Chưa nhập ngày!");
                            return false;
                        }
                        updateChart(toOADate(new Date(cDtStart.get_selectedDate())).toString().replace('.', '_'), toOADate(new Date(cDtEnd.get_selectedDate())).toString().replace('.', '_'));
                        return false;
                    }

                    function btnClearChart_Clicked(sender, args) {
                        while (chart.graphs.length != 0) {
                            chart.removeGraph(chart.graphs[0]);
                        }
                        colors = [];
                        mreds = [];
                        mblues = [];
                        channels = [];
                        chartData = [];
                        chart.dataProvider = chartData;
                        chart.validateData();
                        chart.validateNow();
                        return false;
                    }
                    //]]>
                </script>
                <script type="text/javascript" id="telerikClientEvents3">
                    //<![CDATA[

                    function radTreeViewSiteMap_Load(sender, args) {
                        var treeViewSiteMap = $find("<%= radTreeViewSiteMap.ClientID %>");
                        var nodes = treeViewSiteMap.get_allNodes();
                        for (var i = 0; i < nodes.length; i++) {
                            if (nodes[i].get_nodes() != null) {
                                nodes[i].expand();
                            }
                        }
                    }

                //]]>
                </script>
                <script type="text/javascript" id="telerikClientEvents4">
                    //<![CDATA[

                    function radTreeViewSite_NodeClicked(sender, args) {
                        //Add JavaScript handler code here
                        var node = args.get_node();
                        openWin(node.get_value());
                    }
                //]]>
                </script>
                <script type="text/javascript">
                    var hostname = window.location.origin;
                    if (hostname.indexOf("localhost") < 0)
                        hostname = hostname + "/VivaServices/api/";
                    else
                        hostname = "https://localhost:44363/api/";

                    var url;
                    var urlGetSites = `${hostname}/GetSites`;
                    var urlGetSitesByUid = `${hostname}/GetSitesByUid/`;
                    var urlGetChannels = `${hostname}/GetChannels/`;
                    var urlGetChannelData = `${hostname}/GetChannelData/`;
                    var urlGetMultipleChannelsData = `${hostname}/GetMultipleChannelsData/`;


                    //var urlMRed = 'http://i748.photobucket.com/albums/xx123/bttrung1988/mRed_zpscf7a64f6.png';
                    //var urlMGreen = 'http://i748.photobucket.com/albums/xx123/bttrung1988/mGreen_zpsf28ed33c.png';
                    //var urlMYellow = 'http://i748.photobucket.com/albums/xx123/bttrung1988/mYellow_zps26e7a5c5.png';
                    //var urlMOrange = 'http://i748.photobucket.com/albums/xx123/bttrung1988/mOrange_zpsacadba43.png';
                    var map;
                    var markers = [];
                    var omarkers = [];
                    // Real-time map: markers indexed by SiteId for differential updates
                    var markerMap = {};
                    var currentUsername = "<%= litUsername.Text %>";
                    //var infowindow = new google.maps.InfoWindow({
                    //    content: ''
                    //});

                    var infoHtml;
                    var dInfoHtml;
                    var labelHtml;
                    var dLabelHtml;
                    var index;
                    var strDate;
                    var show;
                    var val;
                    var parsedDate;
                    var jsDate;

                    var reds = ['orange', 'deeppink', 'darkviolet', 'brown', 'magenta'];
                    var blues = ['green', 'cyan', 'darkblue', 'limegreen', 'teal'];
                    var mreds = [];
                    var mblues = [];

                    var image_nor = '../../App_Themes/green.png';
                    var image_err_low_press = '../../App_Themes/red.png';
                    var image_err_sig_delay = '../../App_Themes/oranges.png';
                    var image_err_previous = '../../App_Themes/yellow.png';

                    //var image_nor = {
                    //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/nor_zpsc9fce0dc.png',
                    //    //url:'#',
                    //    size: new google.maps.Size(20, 20),
                    //    origin: new google.maps.Point(0, 0),
                    //    //anchor: new google.maps.Point(-6, 45)
                    //};

                    //var image_err_low_press = {
                    //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/bvt-cello/CELLO/err_zps6d9e1aee.png',
                    //    //url:'#',
                    //    size: new google.maps.Size(20, 20),
                    //    origin: new google.maps.Point(0, 0),
                    //    //anchor: new google.maps.Point(-6, 45)
                    //};

                    //var image_err_sig_delay = {
                    //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/oranges_zps36a0b032.png',
                    //    //url:'#',
                    //    size: new google.maps.Size(20, 20),
                    //    origin: new google.maps.Point(0, 0),
                    //    //anchor: new google.maps.Point(-6, 45)
                    //};

                    //var image_err_previous = {
                    //    url: 'http://i748.photobucket.com/albums/xx123/bttrung1988/yellow_zpse531f608.png',
                    //    //url:'#',
                    //    size: new google.maps.Size(20, 20),
                    //    origin: new google.maps.Point(0, 0),
                    //    //anchor: new google.maps.Point(-6, 45)
                    //};

                    var chart;
                    var end;
                    var start;
                    var channels = [];
                    var chartData = [];
                    var sites = [];
                    var valueAxisPress;
                    var valueAxisFlow;
                    var colorRed = [];
                    var colorBlue = [];
                    var img = image_nor;
                    var colors = [];

                    function getQueryStrings() {
                        var assoc = {};
                        var decode = function (s) { return decodeURIComponent(s.replace(/\+/g, " ")); };
                        var queryString = location.search.substring(1);
                        var keyValues = queryString.split('&');

                        for (var i in keyValues) {
                            var key = keyValues[i].split('=');
                            if (key.length > 1) {
                                assoc[decode(key[0])] = decode(key[1]);
                            }
                        }

                        return assoc;
                    }


                    function hideLable(e) {
                        map.eachLayer(function (layer) {
                            layer.closeTooltip()
                        })
                    }
                    function showLable(e) {
                        map.eachLayer(function (layer) {
                            layer.openTooltip(layer._latlng);
                        })
                    }
                    function zoomIn(e) {
                        map.zoomIn();
                    }
                    function zoomOut(e) {
                        map.zoomOut();
                    }



                    function window_init() {
                        //MAP
                        var qs = getQueryStrings();
                        var uid = qs["uid"];
                        if (uid === null || uid === undefined || uid === "") {
                            uid = localStorage.getItem('uid')
                        }
                        else {
                            localStorage.setItem('uid', uid);
                        }



                        zoom = 13;
                        //center = new google.maps.LatLng(12.236561, 109.195686);

                        //var myOptions = {
                        //    zoom: zoom,
                        //    center: center,
                        //    mapTypeId: google.maps.MapTypeId.ROADMAP,
                        //    streetViewControl: true
                        //};
                        //map = new google.maps.Map(document.getElementById("map_canvas"), myOptions);

                        map = L.map('map_canvas', {
                            contextmenu: true,
                            contextmenuWidth: 140,
                            contextmenuItems: [{
                                text: 'Hide Lable',
                                callback: hideLable
                            }, {
                                text: 'Show Lable',
                                callback: showLable
                            }, '-', {
                                text: 'Zoom in',
                                callback: zoomIn
                            }, {
                                text: 'Zoom out',
                                callback: zoomOut
                            }]
                        }).setView([12.236561, 109.195686], zoom);

                        L.tileLayer('http://{s}.tile.osm.org/{z}/{x}/{y}.png', {
                            attribution: '<a href="https://www.mapbox.com/about/maps/">Mapbox</a> © <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a> <strong><a href="https://www.mapbox.com/map-feedback/" target="_blank">Improve this map</a></strong>',
                            maxZoom: 18,
                        }).addTo(map);

                        //var url = 'http://khawassco.vn:8182/ArcGIS/rest/services/khawassco_wwms/NhaTrang/MapServer';

                        // var cpc = new gmaps.ags.CopyrightControl(map);
                        // var dynamap = new gmaps.ags.MapOverlay(url, {});
                        // dynamap.setMap(map);
                        //TREEVIEW & MAP CONTENT
                        var treeViewSite = $find("<%= radTreeViewSite.ClientID %>");
                        url = `${urlGetSitesByUid}?uid=${uid}`;
                        $.getJSON(url, function (ds) {
                            var displayGroup;
                            $.each(ds, function (i, s) {

                                
                                //TREEVIEW SITE NODE
                                sites.push(s);
                                if (s.Availability == 'Public' || s.Availability == 'SPD') {
                                    var gpNode = treeViewSite.findNodeByText(s.DisplayGroup);
                                    if (gpNode == 'undefined' || gpNode == null) {
                                        var gNode = new Telerik.Web.UI.RadTreeNode();
                                        gNode.set_text(s.DisplayGroup);
                                        gNode.set_allowDrag(false);
                                        gNode.set_allowDrop(false);
                                        gNode.expand();
                                        treeViewSite.get_nodes().add(gNode);
                                    }
                                    var sNode = new Telerik.Web.UI.RadTreeNode();
                                    sNode.set_text(s.Location);
                                    sNode.set_value(s.SiteId);

                                    // sNode.set_cssClass("SelectedT");
                                    sNode.set_cssClass(s.DisplayGroup);

                                    // var a = s.Descriptions;
                                    //console.log(a);

                                    sNode.set_allowDrag(false);
                                    sNode.set_allowDrop(false);
                                    sNode.set_contextMenuID('MyContextMenu1');
                                    //alert(i);
                                    var gpNode = treeViewSite.findNodeByText(s.DisplayGroup);
                                    gpNode.get_nodes().add(sNode);
                                    if (s.LoggerId != '') url = `${urlGetChannels}?loggerid=${s.LoggerId}`;
                                    else url = `${urlGetChannels}?loggerid=nothing`;
                                    $.getJSON(url, function (dc) {

                                        //MAP CONTENT
                                        if (s.DisplayGroup != 'undefined' || s.DisplayGroup != null) {
                                            var colorbg = 'green';
                                            if (s.DisplayGroup == 'Q4') {
                                                colorbg = 'green';
                                            }
                                            if (s.DisplayGroup == 'Q7') {
                                                colorbg = 'red';
                                            }
                                            if (s.DisplayGroup == 'NB') {
                                                colorbg = '#f20abc';
                                            }
                                        }
                                        //console.log(s.DisplayGroup.toString());
                                        labelHtml = '<table cellspacing="0" cellpadding="0" style="border: solid ' + colorbg + ' 2px;font-size:1em;border-width:2px"><tr><td colspan="2" style="text-align:center;font-weight:bold;color:' + colorbg + ';background-color:white"><span>' + s.Location + '</span></td></tr>';

                                        infoHtml = '<span style="font-weight:bold">Vị trí: ' + s.Location + '</span>'
                                            + '<br/><span>Logger Id: ' + s.LoggerId + '</span>'
                                            //+ "<br/><span style='color:red'><a href=\"#\" onclick=\"openEdit('" + s.SiteId + "','" + s.Location + "');\">" + s.SiteId + "</a></span>"
                                            + '</br><span>Index: ';
                                        index = 0;
                                        dLabelHtml = '';
                                        dInfoHtml = '';
                                        strDate = '';
                                        show = 1;
                                        $.each(dc, function (j, c) {
                                            //ICON
                                            if (c.Press1 == true || c.Press2 == true) {
                                                switch (c.Status) {
                                                    case 1:
                                                        img = image_nor;
                                                        break;
                                                    case 2:
                                                        img = image_err_previous;
                                                        break;
                                                    case 3:
                                                        img = image_err_sig_delay;
                                                        break;
                                                    case 4:
                                                        img = image_err_low_press;
                                                        break;
                                                    default:
                                                        img = image_nor;
                                                        break;
                                                }
                                            }

                                            //TREEVIEW CHANNEL NODE
                                            var cNode = new Telerik.Web.UI.RadTreeNode();
                                            cNode.set_text(c.ChannelName);
                                            cNode.set_value(c.ChannelId + '|' + s.Location + '|' + c.ChannelName + '|' + c.Unit);
                                            cNode.set_allowDrag(true);
                                            cNode.set_allowDrop(true);
                                            var spNode = treeViewSite.findNodeByText(s.Location);
                                            spNode.get_nodes().add(cNode);
                                            //MAP INFOWINDOW CONTENT
                                            if (c.LastIndex != null && c.LastIndex != 'undefined') {
                                                index -= c.LastIndex;
                                            }
                                            if (c.Timestamp != null && c.Timestamp != 'undefined') {
                                                parsedDate = new Date(convertDateFromApi(c.Timestamp));
                                                jsDate = new Date(parsedDate);
                                                strDate = jsDate.getDate() + "/" + (jsDate.getMonth() + 1) + "/" + jsDate.getFullYear() + " " + jsDate.getHours() + ":" + jsDate.getMinutes();
                                            }
                                            else {
                                                strDate = 'NO DATA';
                                            }
                                            if (c.Value != null && c.Value != 'undefined') {
                                                val = c.Value;
                                            }
                                            else {
                                                val = 'NO DATA';
                                            }
                                            dInfoHtml += "<tr><td><a href=\"#\" onclick=\"openChart('" + c.ChannelId + "','" + s.Location + " | " + c.ChannelName + "','" + c.Unit + "');\">" + c.ChannelName + "</a></td>"
                                                + "<td>" + strDate + "</td>"
                                                + '<td style="text-align:right;font-weight:bold;color:blue">' + val + "</td>"
                                                + '<td style="font-weight:bold;color:blue">' + c.Unit + "</td></tr>";
                                            //MAP LABEL CONTENT
                                            //if (c.Press1 == true || c.Press2 == true) {
                                            //    var htmlImg = "";
                                            //    if (c.Status2 == true && img != image_err_sig_delay) {
                                            //        htmlImg += '<img alt="" border="0" src="' + urlMOrange + '"></img>';
                                            //    }
                                            //    if (c.Status3 == true && img != image_err_previous) {
                                            //        htmlImg += '<img alt="" border="0" src="' + urlMYellow + '"></img>';
                                            //    }
                                            //    if (c.Status4 == true && img != image_err_low_press) {
                                            //        htmlImg += '<img alt="" border="0" src="' + urlMRed + '"></img>';
                                            //    }

                                            //   // dLabelHtml = '<tr style="background-color:black"><td style="text-align:center;font-weight:bold;color:yellow;"><span>' + val + ' (' + c.Unit + ')' + '</span></td><td style="text-align:right">' + htmlImg + '</td></tr>';
                                            //}
                                            if (c.DisplayOnLabel == true) {
                                                dLabelHtml += '<tr style="background-color:black"><td colspan="2" style="text-align:center;font-weight:bold;color:yellow;"><span>' + Math.round(val * 100) / 100 + ' (' + c.Unit + ')' + '</span></td></tr>';
                                                show += 1;
                                            }

                                        });
                                        if (show != 1) {
                                            labelHtml += dLabelHtml;
                                            labelHtml += '<tr style="background-color:White"><td colspan="2" style="text-align:center;font-weight:bold;color:green;"><span>' + strDate + '</span></td></tr>';

                                            labelHtml += '</table>';
                                        }
                                        else {
                                            labelHtml = '';
                                            dLabelHtml = '';
                                        }
                                        infoHtml += '<span style="font-weight:bold;color:blue;">' + Math.round(Math.abs(index)) + '</span></span>';
                                        infoHtml += '<br/><table cellpadding="5" cellspacing="5">';
                                        infoHtml += dInfoHtml;
                                        //infoHtml += "<tr><td colspan='4'><span><a style='color:red' href=\"#\" onclick=\"openEdit('" + s.SiteId + "','" + s.Location + "','" + s.Description + "');\">Ghi chú: </a></span>" + s.Description + "</td></tr>"

                                        infoHtml += '</table>';
                                        //LOAD TO MAP
                                        //var latlng = new google.maps.LatLng(s.Latitude, s.Longitude);
                                        //var anchor = new google.maps.Point(s.LabelAnchorX = null ? 40 : s.LabelAnchorX, s.LabelAnchorY = null ? 0 : s.LabelAnchorY);
                                        //var omarker = new google.maps.Marker({
                                        //    id: 'om_' + s.SiteId,
                                        //    position: latlng,
                                        //    map: map,
                                        //    icon: img,
                                        //    html: infoHtml
                                        //});
                                        //var marker = new MarkerWithLabel({
                                        //    id: 'm_' + s.SiteId,
                                        //    position: latlng,
                                        //    map: map,
                                        //    icon: img,
                                        //    draggable: false,
                                        //    raiseOnDrag: true,
                                        //    labelContent: labelHtml,
                                        //    labelAnchor: anchor,
                                        //    labelClass: "labels", // the CSS class for the label
                                        //    labelInBackground: false,
                                        //    html: infoHtml,
                                        //    visible: true
                                        //});
                                        //google.maps.event.addListener(marker, 'click', function () {
                                        //    infowindow.setContent(this.html);
                                        //    infowindow.open(map, this);
                                        //});
                                        //google.maps.event.addListener(omarker, 'click', function () {
                                        //    infowindow.setContent(this.html);
                                        //    infowindow.open(map, this);
                                        //});
                                        //markers.push(marker);
                                        //omarkers.push(omarker);

                                        var greenIcon = new L.Icon({
                                            iconUrl: img,
                                            iconSize: [15, 15],
                                            //iconAnchor: [s.LabelAnchorX = null ? 40 : s.LabelAnchorX, s.LabelAnchorY = null ? 0 : s.LabelAnchorY],
                                        });
                                        let marker = new L.marker([parseFloat(s.Latitude), parseFloat(s.Longitude)], { icon: greenIcon, id: `m_${s.SiteId}` }).addTo(map).bindTooltip(labelHtml, {
                                            interactive: true,
                                            direction: 'bottom',
                                            permanent: true,
                                            offset: [0, 5]
                                        }).on('click', onMarkerClick);

                                        let popUp = new L.Popup({ autoClose: false, closeOnClick: false, offset: [0, 0] })
                                            .setContent(infoHtml)
                                            .setLatLng([parseFloat(s.Latitude), parseFloat(s.Longitude)]);

                                        marker.bindPopup(popUp);

                                        markers.push(marker);
                                        markerMap[s.SiteId] = marker;
                                    });
                                }//end if avaibility
                            })
                        });

                        treeViewSite.commitChanges();
                        //CONTEXT MENU
                        //var contextMenuOptions = {};
                        //contextMenuOptions.classNames = { menu: 'context_menu', menuSeparator: 'context_menu_separator' };
                        //var menuItems = [];
                        //menuItems.push({ className: 'context_menu_item', eventName: 'hide_click', label: 'Hide labels' });
                        //menuItems.push({ className: 'context_menu_item', eventName: 'show_click', label: 'Show labels' });
                        //contextMenuOptions.menuItems = menuItems;
                        //var contextMenu = new ContextMenu(map, contextMenuOptions);
                        //google.maps.event.addListener(map, 'rightclick', function (mouseEvent) {
                        //    contextMenu.show(mouseEvent.latLng);
                        //});
                        //google.maps.event.addListener(contextMenu, 'menu_item_selected', function (latLng, eventName) {
                        //    switch (eventName) {
                        //        case 'hide_click':
                        //            for (var i = 0; i < markers.length; i++) {
                        //                markers[i].setVisible(false);
                        //            }
                        //            break;
                        //        case 'show_click':
                        //            for (var i = 0; i < markers.length; i++) {
                        //                markers[i].setVisible(true);
                        //            }
                        //            break;
                        //    }
                        //});
                    }

                    let prevMarker;
                    function onMarkerClick(e) {
                        if (prevMarker != null && prevMarker != undefined) {
                            prevMarker.closePopup();
                        }
                        prevMarker = this;
                    }

                    function updateMap() {
                        $.each(sites, function (i, s) {
                            if (s.LoggerId != '') url = `${urlGetChannels}?loggerid=${s.LoggerId}`;
                            else url = `${urlGetChannels}?loggerid=nothing`;
                            $.getJSON(url, function (dc) {

                                //MAP CONTENT
                                if (s.DisplayGroup != 'undefined' || s.DisplayGroup != null) {
                                    var colorbg = 'green';
                                    if (s.DisplayGroup == 'Q4') {
                                        colorbg = 'green';
                                    }
                                    if (s.DisplayGroup == 'Q7') {
                                        colorbg = 'red';
                                    }
                                    if (s.DisplayGroup == 'NB') {
                                        colorbg = '#f20abc';
                                    }
                                }
                                //console.log(s.DisplayGroup.toString());
                                labelHtml = '<table cellspacing="0" cellpadding="0" style="border: solid ' + colorbg + ' 2px;font-size:1em;border-width:2px"><tr><td colspan="2" style="text-align:center;font-weight:bold;color:' + colorbg + ';background-color:white"><span>' + s.Location + '</span></td></tr>';

                                infoHtml = '<span style="font-weight:bold">Vị trí: ' + s.Location + '</span>'
                                    + '<br/><span>Logger Id: ' + s.LoggerId + '</span>'
                                    //+ "<br/><span style='color:red'><a href=\"#\" onclick=\"openEdit('" + s.SiteId + "','" + s.Location + "');\">" + s.SiteId + "</a></span>"
                                    + '</br><span>Index: ';
                                index = 0;
                                dLabelHtml = '';
                                dInfoHtml = '';
                                strDate = '';
                                show = 1;
                                $.each(dc, function (j, c) {
                                    //ICON
                                    if (c.Press1 == true || c.Press2 == true) {
                                        switch (c.Status) {
                                            case 1:
                                                img = image_nor;
                                                break;
                                            case 2:
                                                img = image_err_previous;
                                                break;
                                            case 3:
                                                img = image_err_sig_delay;
                                                break;
                                            case 4:
                                                img = image_err_low_press;
                                                break;
                                            default:
                                                img = image_nor;
                                                break;
                                        }
                                    }
                                    //MAP INFOWINDOW CONTENT

                                    if (c.LastIndex != null && c.LastIndex != 'undefined') {
                                        index -= c.LastIndex;
                                    }
                                    if (c.Timestamp != null && c.Timestamp != 'undefined') {
                                        parsedDate = new Date(convertDateFromApi(c.Timestamp));
                                        jsDate = new Date(parsedDate);
                                        strDate = jsDate.getDate() + "/" + (jsDate.getMonth() + 1) + "/" + jsDate.getFullYear() + " " + jsDate.getHours() + ":" + jsDate.getMinutes();
                                    }
                                    else {
                                        strDate = 'NO DATA';
                                    }
                                    if (c.Value != null && c.Value != 'undefined') {
                                        val = c.Value;
                                    }
                                    else {
                                        val = 'NO DATA';
                                    }
                                    dInfoHtml += "<tr><td><a href=\"#\" onclick=\"openChart('" + c.ChannelId + "','" + s.Location + " | " + c.ChannelName + "','" + c.Unit + "');\">" + c.ChannelName + "</a></td>"
                                        + "<td>" + strDate + "</td>"
                                        + '<td style="text-align:right;font-weight:bold;color:blue">' + val + "</td>"
                                        + '<td style="font-weight:bold;color:blue">' + c.Unit + "</td></tr>";
                                    //MAP LABEL CONTENT
                                    //if (c.Press1 == true || c.Press2 == true) {

                                    //    var htmlImg = "";
                                    //    if (c.Status2 == true && img != image_err_sig_delay) {
                                    //        htmlImg += '<img alt="" border="0" src="' + urlMOrange + '"></img>';
                                    //    }
                                    //    if (c.Status3 == true && img != image_err_previous) {
                                    //        htmlImg += '<img alt="" border="0" src="' + urlMYellow + '"></img>';
                                    //    }
                                    //    if (c.Status4 == true && img != image_err_low_press) {
                                    //        htmlImg += '<img alt="" border="0" src="' + urlMRed + '"></img>';
                                    //    }

                                    //  // dLabelHtml = '<tr style="background-color:black"><td style="text-align:center;font-weight:bold;color:yellow;"><span>' + val + ' (' + c.Unit + ')' + '</span></td><td style="text-align:right">' + htmlImg + '</td></tr>';

                                    //}
                                    if (c.DisplayOnLabel == true) {
                                        dLabelHtml += '<tr style="background-color:black"><td colspan="2" style="text-align:center;font-weight:bold;color:yellow;"><span>' + Math.round(val * 100) / 100 + ' (' + c.Unit + ')' + '</span></td></tr>';
                                        show += 1;
                                    }

                                });
                                if (show != 1) {
                                    labelHtml += dLabelHtml;
                                    labelHtml += '<tr style="background-color:white"><td colspan="2" style="text-align:center;font-weight:bold;color:green;"><span>' + strDate + '</span></td></tr>';

                                    labelHtml += '</table>';
                                }
                                else {
                                    labelHtml = '';
                                    dLabelHtml = '';
                                }
                                infoHtml += '<span style="font-weight:bold;color:blue;">' + Math.round(Math.abs(index)) + '</span></span>';
                                infoHtml += '<br/><table cellpadding="5" cellspacing="5">';
                                infoHtml += dInfoHtml;
                                //infoHtml += "<tr><td colspan='4'><span ><a style='color:red' href=\"#\" onclick=\"openEdit('" + s.SiteId + "','" + s.Location + "','" + s.Description + "');\">Ghi chú: </a></span>" + s.Description + "</td></tr>"

                                infoHtml += '</table>';
                                //LOAD TO MAP
                                //loop_m:
                                //for (var k = 0; k < markers.length; k++) {
                                //    if (markers[k].id == ('m_' + s.SiteId)) {

                                //        markers[k].setIcon(img);
                                //        markers[k].html = infoHtml;
                                //        markers[k].labelContent = labelHtml;
                                //        markers[k].label.setContent();
                                //        break loop_m;
                                //    }
                                //}
                                //loop_om:
                                //for (var k = 0; k < omarkers.length; k++) {
                                //    if (omarkers[k].id == ('om_' + s.SiteId)) {
                                //        omarkers[k].setIcon(img);
                                //        break loop_om;
                                //    }
                                //}

                                var greenIcon = new L.Icon({
                                    iconUrl: img,
                                    iconSize: [15, 15],
                                    //iconAnchor: [s.LabelAnchorX = null ? 40 : s.LabelAnchorX, s.LabelAnchorY = null ? 0 : s.LabelAnchorY],
                                });
                                markers.forEach(function (marker) {
                                    if (marker.options.id == `m_${s.SiteId}`) {
                                        marker.setIcon(greenIcon);
                                        marker.getPopup().setContent(infoHtml);
                                        marker.getPopup().update();
                                        marker.getTooltip().setContent(labelHtml);
                                        marker.getTooltip().update();
                                    }
                                })
                            });
                        });

                    }

                    function openWin(id) {
                        //loop_ow:
                        //for (var i = 0; i < markers.length; i++) {
                        //    if (markers[i].id == ('m_' + id)) {
                        //        map.panTo(markers[i].getPosition());
                        //        google.maps.event.trigger(markers[i], 'click');
                        //        break loop_ow;
                        //    }
                        //}
                        map.eachLayer(function (layer) {
                            if (layer.options.id == `m_${id}`) {
                                layer.fire('click');
                                map.panTo(layer._latlng);
                            }
                        });
                    };

                    function convertDateFromApi(date) {
                        let stringSplit = date.toString().split("-");
                        let year = parseInt(stringSplit[0]);
                        let month = parseInt(stringSplit[1]) < 10 ? `0${parseInt(stringSplit[1])}` : parseInt(stringSplit[1]);
                        let stringSplit2 = stringSplit[2].split("T");
                        let day = parseInt(stringSplit2[0]) < 10 ? `0${parseInt(stringSplit2[0])}` : parseInt(stringSplit2[0]);
                        let stringSplit3 = stringSplit2[1].split(":");
                        let hours = parseInt(stringSplit3[0]) < 10 ? `0${parseInt(stringSplit3[0])}` : parseInt(stringSplit3[0]);
                        let minutes = parseInt(stringSplit3[1]) < 10 ? `0${parseInt(stringSplit3[1])}` : parseInt(stringSplit3[1]);
                        let seconds = parseInt(stringSplit3[2]) < 10 ? `0${parseInt(stringSplit3[2])}` : parseInt(stringSplit3[2]);
                        let result = `${year}/${month}/${day} ${hours}:${minutes}:${seconds}`;
                        return result;
                    }

                    function dtToString(d) {
                        var u = d.getFullYear() + "|" + (d.getMonth() + 1) + "|" + d.getDate() + "|" + d.getHours() + "|" + d.getMinutes() + "|" + d.getSeconds();
                        return u;
                    }

                    var toOADate = (function () {
                        var epoch = new Date(1899, 11, 30);
                        var msPerDay = 8.64e7;

                        return function (d) {
                            var v = -1 * (epoch - d) / msPerDay;

                            // Deal with dates prior to 1899-12-30 00:00:00
                            var dec = v - Math.floor(v);

                            if (v < 0 && dec) {
                                v = Math.floor(v) - dec;
                            }

                            return v;
                        }
                    }());


                    var fromOADate = (function () {
                        var epoch = new Date(1899, 11, 30);
                        var msPerDay = 8.64e7;

                        return function (n) {
                            // Deal with -ve values
                            var dec = n - Math.floor(n);

                            if (n < 0 && dec) {
                                n = Math.floor(n) - dec;
                            }

                            return new Date(n * msPerDay + +epoch);
                        }
                    }());

                    function openChart(channelId, namePath, unit) {

                        var window = $find("<%= radWindowChart.ClientID %>");
                    window.show();
                    window.center();
                    end = new Date();
                    // end = new Date(end.setDate(end.getDate() - 9));
                    start = new Date();
                    start = new Date(start.setDate(start.getDate() - 2));
                    var cDtStart = $find("<%=radDateTimePickerStart.ClientID %>");
                    var cDtEnd = $find("<%=radDateTimePickerEnd.ClientID %>");
                        cDtStart.set_selectedDate(start);
                        cDtEnd.set_selectedDate(end);
                        start = toOADate(start);
                        end = toOADate(end);
                        start = start.toString().replace('.', '_');
                        end = end.toString().replace('.', '_');
                        var channel = { id: channelId, namePath: namePath, unit: unit };
                        channels = [];
                        channels.push(channel);
                        colors = [];
                        mreds = [];
                        mblues = [];

                        drawChart(channels[0], start, end);
                    };
                    function openEdit(SiteId, Location, Description) {
                        var window = $find("<%= winAddMenuRoot.ClientID %>");
                        window.setUrl("EditNote.aspx?siteID=" + SiteId + "&Location=" + Location + "&Description=" + Description);
                        window.show();
                        // window.center();    
                        //alert(Location);
                    };


                    // this method is called when chart is first inited as we listen for "dataUpdated" event
                    function zoomChart() {
                        // different zoom methods can be used - zoomToIndexes, zoomToDates, zoomToCategoryValues
                        chart.zoomToIndexes(chartData.length - chartData.length, chartData.length - 1);
                    }

                    // changes cursor mode from pan to select
                    function setPanSelect() {
                        if (document.getElementById("rb1").checked) {
                            chartCursor.pan = false;
                            chartCursor.zoomable = true;
                        } else {
                            data
                            chartCursor.pan = true;
                        }
                        chart.validateNow();
                    }

                    function drawChart(channel, start, end) {
                        var url = `${urlGetChannelData}?channelId=${channel.id}&start=${start}&end=${end}`;
                        // alert(url);
                        $.getJSON(url, function (d) {

                            chartData = [];

                            $.each(d, function (i, val) {
                                var parsedDate = new Date(convertDateFromApi(val.Timestamp));
                                var jsDate = new Date(parsedDate);
                                chartData.push({
                                    Timestamp: jsDate
                                });
                                if (val.Value != null && val.Value != 'undefined')
                                    chartData[i]["'" + channel.id + "'"] = val.Value;
                                chartData[i]["test"] = val.Value;
                            });

                            //SERIAL CHART
                            chart = new AmCharts.AmSerialChart();
                            chart.pathToImages = "../../js/amcharts/images/";
                            chart.dataProvider = chartData;
                            chart.categoryField = "Timestamp";
                            chart.balloon.bulletSize = 5;
                            //ZOOM
                            chart.addListener("dataUpdated", zoomChart);
                            //AXES
                            //X
                            var categoryAxis = chart.categoryAxis;
                            categoryAxis.parseDates = true;
                            categoryAxis.minPeriod = "mm";
                            categoryAxis.dashLength = 1;
                            categoryAxis.minorGridEnabled = true;
                            categoryAxis.twoLineMode = true;
                            categoryAxis.dateFormats = [{
                                period: 'fff',
                                format: 'JJ:NN:SS'
                            }, {
                                period: 'ss',
                                format: 'JJ:NN:SS'
                            }, {
                                period: 'mm',
                                format: 'JJ:NN'
                            }, {
                                period: 'hh',
                                format: 'JJ:NN'
                            }, {
                                period: 'DD',
                                format: 'DD'
                            }, {
                                period: 'WW',
                                format: 'DD'
                            }, {
                                period: 'MM',
                                format: 'YYYY'
                            }, {
                                period: 'YYYY',
                                format: 'YYYY'
                            }];

                            categoryAxis.axisColor = "#DADADA";
                            categoryAxis.gridAlpha = 0.15;
                            //AXE
                            //Y1
                            valueAxisPress = new AmCharts.ValueAxis();
                            valueAxisPress.axisColor = 'red';
                            valueAxisPress.axisThickness = 1;
                            valueAxisPress.title = 'm';
                            valueAxisPress.titleColor = 'red';
                            chart.addValueAxis(valueAxisPress);
                            //Y2 
                            valueAxisFlow = new AmCharts.ValueAxis();
                            valueAxisFlow.axisColor = 'blue';
                            valueAxisFlow.axisThickness = 1;
                            valueAxisFlow.position = 'right';
                            valueAxisFlow.title = 'm3/h';
                            valueAxisFlow.titleColor = 'blue';
                            chart.addValueAxis(valueAxisFlow);
                            //GRAPH COLOR
                            var type;
                            var color;
                            switch (channel.unit) {
                                case "m":
                                    type = valueAxisPress;
                                    color = '#ff0000';
                                    colors.push(color);
                                    break;
                                case "m3/h":
                                    type = valueAxisFlow;
                                    color = '#0000ff';
                                    colors.push(color);
                                    break;
                                default:
                                    type = valueAxisPress;
                                    break;
                            }
                            // GRAPH
                            var graph = new AmCharts.AmGraph();
                            graph.id = channel.namePath;
                            graph.valueAxis = type;
                            graph.title = channel.namePath;
                            graph.valueField = "'" + channel.id + "'";
                            graph.bullet = "round";
                            graph.bulletBorderColor = "#FFFFFF";
                            graph.bulletBorderThickness = 2;
                            graph.bulletBorderAlpha = 1;
                            graph.bulletSize = 8;
                            graph.lineThickness = 1;
                            graph.lineColor = color;
                            graph.hideBulletsCount = 50;
                            //graph.balloonText = "[[Timestamp]]<br><b><span style='font-size:12px;'>Value: [[value]][[test]]</span></b>";
                            chart.addGraph(graph);
                            // CURSOR
                            var chartCursor = new AmCharts.ChartCursor();
                            chartCursor.categoryBalloonDateFormat = "MMM DD, YYYY JJ:NN";
                            chart.addChartCursor(chartCursor);
                            // SCROLLBAR
                            var chartScrollbar = new AmCharts.ChartScrollbar();
                            chartScrollbar.autoGridCount = true;
                            chartScrollbar.scrollbarHeight = 20;
                            chart.addChartScrollbar(chartScrollbar);
                            // LEGEND
                            var legend = new AmCharts.AmLegend();
                            legend.marginLeft = 110;
                            legend.useGraphSettings = true;
                            chart.addLegend(legend);
                            //MOUSE
                            chart.mouseWheelZoomEnabled = true;
                            chart.mouseWheelScrollEnabled = true;
                            chart.creditsPosition = "bottom-right";
                            //EXPORT
                            chart.amExport = {
                                top: 21,
                                right: 21,
                                buttonColor: '#EFEFEF',
                                buttonRollOverColor: '#DDDDDD',
                                exportPNG: true,
                                exportJPG: true,
                                exportPDF: true,
                                exportSVG: true
                            }
                            // WRITE
                            chart.write("chart_canvas");
                        });
                    };

                    function updateChart(start, end) {
                        var multipleChannelId = "";
                        for (var i = 0; i < channels.length; i++) {
                            if (i != channels.length - 1)
                                multipleChannelId += channels[i].id + "|";
                            else multipleChannelId += channels[i].id;
                        }
                        var url = `${urlGetMultipleChannelsData}?listChannelId=${multipleChannelId}&start=${start}&end=${end}`;
                        //alert(url);
                        $.getJSON(url, function (d) {
                            chartData = [];
                            $.each(d, function (i, val) {
                                var parsedDate = new Date(convertDateFromApi(val.Timestamp));
                                var jsDate = new Date(parsedDate);

                                chartData.push({
                                    Timestamp: jsDate
                                });

                                for (var j = 0; j < channels.length; j++) {
                                    if (val.Values[j] != null && val.Values[j] != 'undefined')
                                        chartData[i]["'" + channels[j].id + "'"] = val.Values[j];
                                    chartData[i]["test"] = val.Values[j];

                                }
                            });

                            $.each(channels, function (k, c) {
                                var m_f = false;
                                for (var i = 0; i < chart.graphs.length; i++) {
                                    if (chart.graphs[i].valueField == ("'" + c.id + "'")) {
                                        m_f = true;
                                    }
                                }
                                if (m_f == false) {
                                    var type;
                                    var color = "";
                                    switch (c.unit) {
                                        case "m":
                                            type = valueAxisPress;
                                            var fr = false;
                                            for (var i = 0; i < colors.length; i++) {
                                                if (colors[i] == '#ff0000') fr = true;
                                            }
                                            if (fr == true) {
                                                if (mreds.length == 0) {
                                                    mreds.push(reds[0]);
                                                    color = mreds[0];
                                                }
                                                else if (mreds.length != reds.length) {
                                                    mreds.push(reds[mreds.length]);
                                                    color = mreds[mreds.length - 1];
                                                }
                                                else {
                                                    color = randomColor();
                                                }
                                                //color = randomColor({
                                                //    luminosity: 'bright',
                                                //    hue: 'orange'
                                                //});
                                            }
                                            else color = '#ff0000';
                                            colors.push(color);
                                            break;
                                        case "m3/h":
                                            type = valueAxisFlow;
                                            var fb = false;
                                            for (var i = 0; i < colors.length; i++) {
                                                if (colors[i] == '#0000ff') fb = true;
                                            }
                                            if (fb == true) {
                                                if (mblues.length == 0) {
                                                    mblues.push(blues[0]);
                                                    color = mblues[0];
                                                }
                                                else if (mblues.length != blues.length) {
                                                    mblues.push(blues[mblues.length]);
                                                    color = mblues[mblues.length - 1];
                                                }
                                                else {
                                                    color = randomColor();
                                                }
                                                //color = randomColor({
                                                //    luminosity: 'bright',
                                                //    hue: 'purple'
                                                //});
                                            }
                                            else color = '#0000ff';
                                            colors.push(color);
                                            break;
                                        default:
                                            type = valueAxisPress;

                                            break;
                                    }
                                    // GRAPH
                                    var graph = new AmCharts.AmGraph();
                                    graph.id = c.namePath;
                                    graph.valueAxis = type;
                                    graph.title = c.namePath;
                                    graph.valueField = "'" + c.id + "'";
                                    graph.bullet = "round";
                                    graph.bulletBorderColor = "#FFFFFF";
                                    graph.bulletBorderThickness = 2;
                                    graph.bulletBorderAlpha = 1;
                                    graph.bulletSize = 8;
                                    graph.lineThickness = 1;
                                    graph.lineColor = color;
                                    graph.hideBulletsCount = 50;
                                    // graph.balloonText = "[[Timestamp]]<br><b><span style='font-size:12px;'>Value: [[value]][[test]]</span></b>";
                                    chart.addGraph(graph);
                                }
                            });
                            chart.dataProvider = chartData;
                            chart.validateData();
                            chart.validateNow();

                        <%--var tableView = $find("<%= grvTable.ClientID %>").get_masterTableView();
                        tableView.set_dataSource(chartData);
                        tableView.dataBind();--%>
                        });
                    }
                    // ---- SignalR real-time update ----
                    // Differential marker update driven by the MapHub payload
                    // (MapPayload: { Sites:[...], Channels:{ siteId:[...] } }).
                    function updateMarkersFromHub(payload) {
                        if (!payload || !payload.Sites) return;
                        $.each(payload.Sites, function (i, s) {
                            var channels = (payload.Channels && payload.Channels[s.SiteId]) ? payload.Channels[s.SiteId] : [];

                            var colorbg = 'green';
                            if (s.DisplayGroup == 'Q7') colorbg = 'red';
                            else if (s.DisplayGroup == 'NB') colorbg = '#f20abc';

                            var loc = s.Location || s.SiteAliasName || '';
                            var lHtml = '<table cellspacing="0" cellpadding="0" style="border: solid ' + colorbg + ' 2px;font-size:1em;border-width:2px"><tr><td colspan="2" style="text-align:center;font-weight:bold;color:' + colorbg + ';background-color:white"><span>' + loc + '</span></td></tr>';
                            var dLabel = '';
                            var iRows = '';
                            var idx = 0;
                            var lastDate = '';
                            var shown = 1;
                            var iconUrl = image_nor;

                            $.each(channels, function (j, c) {
                                if (c.Press1 || c.Press2) {
                                    switch (c.Status) {
                                        case 1: iconUrl = image_nor; break;
                                        case 2: iconUrl = image_err_previous; break;
                                        case 3: iconUrl = image_err_sig_delay; break;
                                        case 4: iconUrl = image_err_low_press; break;
                                        default: iconUrl = image_nor; break;
                                    }
                                }
                                var strDate = c.TimeStamp || 'NO DATA';
                                lastDate = strDate;
                                var val = (c.LastValue == null) ? 'NO DATA' : c.LastValue;
                                if (c.LastIndex) {
                                    var li = parseFloat(('' + c.LastIndex).replace(/,/g, ''));
                                    if (!isNaN(li)) idx -= li;
                                }
                                iRows += "<tr><td><a href=\"#\" onclick=\"openChart('" + c.ChannelId + "','" + loc + " | " + c.ChannelName + "','" + c.Unit + "');\">" + c.ChannelName + "</a></td>"
                                    + "<td>" + strDate + "</td>"
                                    + '<td style="text-align:right;font-weight:bold;color:blue">' + val + "</td>"
                                    + '<td style="font-weight:bold;color:blue">' + c.Unit + "</td></tr>";
                                if (c.DisplayOnLabel == true) {
                                    dLabel += '<tr style="background-color:black"><td colspan="2" style="text-align:center;font-weight:bold;color:yellow;"><span>' + val + ' (' + c.Unit + ')</span></td></tr>';
                                    shown += 1;
                                }
                            });

                            if (shown != 1) {
                                lHtml += dLabel;
                                lHtml += '<tr style="background-color:White"><td colspan="2" style="text-align:center;font-weight:bold;color:green;"><span>' + lastDate + '</span></td></tr>';
                                lHtml += '</table>';
                            } else {
                                lHtml = '';
                            }

                            var iHtml = '<span style="font-weight:bold">Vị trí: ' + loc + '</span>'
                                + '<br/><span>Logger Id: ' + s.LoggerId + '</span>'
                                + '</br><span>Index: '
                                + '<span style="font-weight:bold;color:blue;">' + Math.round(Math.abs(idx)) + '</span></span>'
                                + '<br/><table cellpadding="5" cellspacing="5">' + iRows + '</table>';

                            var marker = markerMap[s.SiteId];
                            if (marker) {
                                marker.setIcon(new L.Icon({ iconUrl: iconUrl, iconSize: [15, 15] }));
                                if (marker.getPopup()) {
                                    marker.getPopup().setContent(iHtml);
                                    marker.getPopup().update();
                                }
                                if (lHtml && marker.getTooltip()) {
                                    marker.getTooltip().setContent(lHtml);
                                    marker.getTooltip().update();
                                }
                            }
                        });
                    }

                    var _pollInterval = null;
                    function startFallbackPoll() {
                        if (!_pollInterval) {
                            _pollInterval = setInterval(updateMap, 1000 * 60);
                        }
                    }
                    function stopFallbackPoll() {
                        if (_pollInterval) {
                            clearInterval(_pollInterval);
                            _pollInterval = null;
                        }
                    }

                    function startMapRealtime() {
                        if (typeof $ !== 'undefined' && $.connection && $.connection.mapHub) {
                            var mapHub = $.connection.mapHub;
                            mapHub.client.receiveMapData = function (data) {
                                updateMarkersFromHub(data);
                            };
                            mapHub.client.onDataChanged = function () {
                                mapHub.server.requestMapData(currentUsername);
                            };
                            $.connection.hub.disconnected(function () {
                                startFallbackPoll();
                            });
                            $.connection.hub.reconnected(function () {
                                stopFallbackPoll();
                                mapHub.server.requestMapData(currentUsername);
                            });
                            $.connection.hub.start().done(function () {
                                stopFallbackPoll();
                                mapHub.server.requestMapData(currentUsername);
                            }).fail(function () {
                                startFallbackPoll();
                            });
                        } else {
                            startFallbackPoll();
                        }
                    }

                    window.onload = window_init;
                    startMapRealtime();
                </script>
            </telerik:RadScriptBlock>
        </div>

    </form>
</body>
</html>
