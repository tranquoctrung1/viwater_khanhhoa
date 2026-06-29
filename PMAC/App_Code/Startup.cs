using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(Startup))]
public class Startup
{
    public void Configuration(IAppBuilder app)
    {
        // Registers the SignalR hub route at "/signalr" and the
        // auto-generated proxy at "/signalr/hubs".
        app.MapSignalR();
    }
}
