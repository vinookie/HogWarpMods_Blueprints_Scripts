using HogWarp.Replicated;
using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using System;

namespace PingWidget
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        private BP_PingWidget? pingWidget;

        public string Author => "Vinookie";
        public string Name => "PingWidgetPlugin";
        public Version Version => new(1, 0, 0, 0);

        public Plugin()
        {
            var logger = new Logger(Name);
            logger.Info("PingWidgetPlugin geladen!");
        }

        public void PostLoad()
        {
            // Widget auf dem Server spawnen
            pingWidget = HogWarpSdk.Server.World.Spawn<BP_PingWidget>();
            if (pingWidget == null)
            {
                new Logger(Name).Error("PingWidget konnte nicht gespawnt werden!");
                return;
            }

            // Timer einrichten, der zyklisch die aktuellen Pings an die Clients schickt
            HogWarpSdk.Server.Timer.Add(SendPingToClients, 5.0f); // alle 5 Sekunden
        }

        public void Shutdown() { }

        // Wird zyklisch aufgerufen, z.B. alle 5 Sekunden
        private void SendPingToClients(float delta)
        {
            if (pingWidget == null)
                return;

            foreach (var player in HogWarpSdk.Server.PlayerSystem.Players)
            {
                // Hole den letzten Ping für den Spieler
                long? pingValue = PingManager.GetPing(player.Id);

                if (pingValue.HasValue)
                {
                    // Schicke Ping an den Client dieses Spielers
                    pingWidget.RecievePing(player, pingValue.Value);
                }
            }
        }
    }
}
