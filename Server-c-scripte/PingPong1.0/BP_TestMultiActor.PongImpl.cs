using System;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;

namespace HogWarp.Replicated
{
    public partial class BP_TestMultiActor
    {
        public partial void Pong(Player player, long time)
        {
            long elapsedTicks = DateTime.Now.Ticks - time;
            long pingValue = elapsedTicks / 10000; 
            var logger = new Logger("TestMultiActor");
            logger.Info($"Player {player.Id} has a latency of {pingValue} ms");
            ShowPing(player, pingValue);
        }
    }
}
