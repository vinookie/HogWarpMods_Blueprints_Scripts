using HogWarp.Replicated;
using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using System;

namespace AdminMenu
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        public string Author => "Vinookie";
        public string Name => "AdminMenuPlugin";
        public Version Version => new(1, 0, 0, 0);

        private BP_AdminMenu? adminMenuActor;

        public Plugin()
        {
            var logger = new Logger(Name);
            logger.Info("AdminMenuPlugin geladen!");
        }

        public void PostLoad()
        {
            // Spawn des AdminMenu-Actors
            adminMenuActor = HogWarpSdk.Server.World.Spawn<BP_AdminMenu>();
            if (adminMenuActor == null)
            {
                new Logger(Name).Error("BP_AdminMenu konnte nicht gespawnt werden!");
            }
        }

        public void Shutdown()
        {
            // Optional: Aufräumen, falls nötig
        }
    }
}
