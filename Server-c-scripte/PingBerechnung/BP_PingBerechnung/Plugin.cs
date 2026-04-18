using HogWarp.Replicated;
using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using System;

namespace Tutorial
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        public string Author => "Vinookie";
        public string Name => "PingBerechnung1.0";
        public Version Version => new(1, 0, 0, 0);

        BP_PingBerechnung? MyActor;

        public Plugin()
        {
            var logger = new Logger(Name);
            logger.Info("Plugin geladen!");
        }

        void SendPings(float Delta)
        {
            foreach (var player in HogWarpSdk.Server.PlayerSystem.Players)
            {
                MyActor?.Ping(player, DateTime.Now.Ticks);
            }
        }

        public void PostLoad()
        {
            MyActor = HogWarpSdk.Server.World.Spawn<BP_PingBerechnung>()!;
            HogWarpSdk.Server.Timer.Add(SendPings, 5.0f); // alle 5 Sekunden
        }

        public void Shutdown() { }
    }
}
