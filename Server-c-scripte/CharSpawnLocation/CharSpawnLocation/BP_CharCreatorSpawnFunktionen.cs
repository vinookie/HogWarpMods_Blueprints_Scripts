using HogWarpSdk.Game;
using HogWarpSdk.Systems;

namespace HogWarp.Replicated
{
    public partial class BP_CharCreatorSpawnActor
    {
        public partial void characterSpawnServer(Player player, bool status)
        {
            var logger = new Logger("BP_CharCreatorSpawnActor");
            if (status)
            {
                logger.Info($"[Server] Charakter wurde für Spieler {player.Username} gespawnt!");
                // Hier weitere Logik ergänzen, z.B. zusätzliche Actor spawnen, Werte setzen, etc.
            }
            else
            {
                logger.Info($"[Server] Charakter-Spawning für Spieler {player.Username} abgebrochen oder deaktiviert.");
            }
        }
    }
}
