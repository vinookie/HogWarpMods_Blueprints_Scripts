using HogWarpSdk.Game;
using HogWarpSdk.Systems;

namespace HogWarp.Replicated
{
    public partial class BP_FastTravelEditModActor
    {
        public partial void widgetStatus(Player player, bool status)
        {
            var logger = new Logger("FastTravelEditMod");

            logger.Info($"[Server] Spieler {player.Username} hat Widget-Status geändert: {status}");

            // Hier kommt deine eigentliche Logik hin:
            // Zum Beispiel: Wenn das Widget aktiv ist (status == true), Charakterwerte übernehmen, etc.

            // (Optional) Feedback an den Client schicken:
            clientStatus(player, status); // Du kannst das Statusflag (oder ein anderes, z.B. für Fehler/Erfolg) zurücksenden.
        }
    }
}
