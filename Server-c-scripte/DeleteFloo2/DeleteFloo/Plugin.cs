using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using HogWarp.Replicated;

namespace DeleteFloo
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        public string Author => "Vinookie";
        public string Name => "DeleteFTMod";
        public Version Version => new(1, 0, 0, 0);

        private BP_deleteFTload? keyActor;

        public Plugin()
        {
            var logger = new Logger(Name);
            logger.Info("DeleteFTMod geladen!");
        }

        public void PostLoad()
        {
            keyActor = HogWarpSdk.Server.World.Spawn<BP_deleteFTload>();
            if (keyActor == null)
            {
                new Logger(Name).Error("BP_deleteFTload konnte nicht gespawnt werden!");
            }
            else
            {
                new Logger(Name).Info("BP_deleteFTload Actor erfolgreich gespawnt.");
            }
        }

        public void Shutdown()
        {
            // Optional: Aufräumen
        }
    }
}
