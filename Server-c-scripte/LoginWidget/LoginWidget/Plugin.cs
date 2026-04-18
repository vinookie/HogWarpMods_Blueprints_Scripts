using HogWarpSdk;
using HogWarpSdk.Systems;
using HogWarp.Replicated;
using CharCreator;
using HNKStundenplanManager;

namespace LoginWidget
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        public string Author => "Vinookie";
        public string Name => "LoginPlugin";
        public Version Version => new(1, 0, 0, 0);

        private BP_Login? loginActor;

        public Plugin()
        {
            var logger = new Logger(Name);
            logger.Info("LoginPlugin geladen!");
        }

        public void PostLoad()
        {
            var pluginA = HogWarpSdk.Server.PluginManager.Get<CharCreator.Plugin>();
            var pluginB = HogWarpSdk.Server.PluginManager.Get<HNKStundenplanManager.Plugin>();
            loginActor = HogWarpSdk.Server.World.Spawn<BP_Login>();
            if (loginActor == null)
            {
                new Logger(Name).Error("BP_Login konnte nicht gespawnt werden!");
            }

        }

        public void Shutdown()
        {
            // Optional: Cleanup
        }
    }
}
