using HogWarp.Replicated;
using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using System;

namespace SpawnItemMod
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        public string Author => "Vinookie";
        public string Name => "SpawnItemPlugin";
        public Version Version => new(1, 0, 0, 0);

        private BP_SpawnItem? spawnActor;

        public Plugin()
        {
            var logger = new Logger(Name);
            logger.Info("SpawnItemPlugin geladen!");
        }

        public void PostLoad()
        {
            // Spawnt den Actor beim Server-Start
            spawnActor = HogWarpSdk.Server.World.Spawn<BP_SpawnItem>();
            if (spawnActor == null)
            {
                new Logger(Name).Error("BP_SpawnItem konnte nicht gespawnt werden!");
            }
        }

        public void Shutdown()
        {
            // Hier könntest du beim Beenden noch aufräumen, falls nötig
        }
    }
}
