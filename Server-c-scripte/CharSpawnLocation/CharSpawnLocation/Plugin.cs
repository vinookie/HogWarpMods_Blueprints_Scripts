using HogWarp.Replicated;
using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using System;

namespace SpawnActorLocation
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        public string Author => "Vinookie";
        public string Name => "CharCreatorSpawnMod";
        public Version Version => new(1, 0, 0, 0);

        private BP_CharCreatorSpawnActor? spawnActor;

        public Plugin()
        {
            var logger = new Logger(Name);
            logger.Info("CharCreatorSpawnMod geladen!");
        }

        public void PostLoad()
        {
            // Spawnt den Actor beim Server-Start
            spawnActor = HogWarpSdk.Server.World.Spawn<BP_CharCreatorSpawnActor>();
            if (spawnActor == null)
            {
                new Logger(Name).Error("BP_CharCreatorSpawnActor konnte nicht gespawnt werden!");
            }
        }

        public void Shutdown()
        {
            // Hier ggf. Aufräumarbeiten
        }
    }
}
