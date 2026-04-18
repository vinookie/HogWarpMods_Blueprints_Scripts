using HogWarpSdk.Game;
using HogWarpSdk.Systems;

namespace HogWarp.Replicated
{
    public partial class BP_deleteFTload
    {
        public partial void keypressed(Player player, bool status)
        {
            var logger = new Logger("BP_deleteFTload");
            logger.Info($"[Server] keypressed von {player.Username}: status = {status}");

            // Danach Client-RPC aufrufen:
            cpressedkey(player, status);
        }
    }
}
