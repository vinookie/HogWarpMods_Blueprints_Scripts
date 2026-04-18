using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using HogWarp.Replicated;

namespace DeleteFloo
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        public string Author => "Vinookie";
        public string Name => "FastTravelEditMod";
        public Version Version => new(1, 0, 0, 0);

        private BP_FastTravelEditModActor? fastTravelEditActor;

        public Plugin()
        {
            var logger = new Logger(Name);
            logger.Info("FastTravelEditMod geladen!");
        }

        public void PostLoad()
        {
            fastTravelEditActor = HogWarpSdk.Server.World.Spawn<BP_FastTravelEditModActor>();
            if (fastTravelEditActor == null)
            {
                new Logger(Name).Error("BP_FastTravelEditModActor konnte nicht gespawnt werden!");
            }
            else
            {
                new Logger(Name).Info("BP_FastTravelEditModActor wurde erfolgreich gespawnt.");
            }
        }

        public void Shutdown()
        {
            // Optional: Ressourcen aufräumen
        }
    }
}
