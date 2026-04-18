using HogWarpSdk.Game;
using HogWarpSdk.Systems;

namespace HogWarp.Replicated
{
    public partial class BP_SpawnItem
    {
        public partial void Doorstatus(Player player, bool status)
        {
            if (status)
            {
                var logger = new Logger("BP_SpawnItem");
                logger.Info($"[Server] Die Tür wurde für Spieler {player.Username} gespawned!");
            }
        }
    }
}
