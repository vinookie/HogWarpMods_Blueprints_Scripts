using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using System;
using System.Numerics;

namespace HogWarp.Replicated
{
    public partial class BP_PingBerechnung
    {
        public partial void Pong(Player player, long time)
        {
            long elapsedTicks = DateTime.Now.Ticks - time;
            long pingValue = elapsedTicks / 10000;
            var logger = new Logger("PingBerechnung");
            logger.Info($"Player {player.Id} has a latency of {pingValue} ms");
            PingManager.SetPing(player.Id, pingValue);

        }
    }
}
// In BP_PingBerechnung.PongImpl.cs oder einer eigenen Klasse:
public static class PingManager
{
    private static Dictionary<ulong, long> _pingValues = new();

    public static void SetPing(ulong playerId, long ping)
    {
        _pingValues[playerId] = ping;
    }

    public static long? GetPing(ulong playerId)
    {
        if (_pingValues.TryGetValue(playerId, out var ping))
            return ping;
        return null;
    }
}
