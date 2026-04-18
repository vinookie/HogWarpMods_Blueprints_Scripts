using HogWarpSdk.Game;
using HogWarpSdk.Systems;

namespace HogWarp.Replicated
{
    public partial class BP_PingWidget
    {
        public partial void PingRecieved(Player player, long pingValueServ)
        {
            // Hier kannst du machen, was du willst – z.B. Wert speichern, ans UI geben etc.
            var logger = new Logger("PingWidget");
            logger.Info($"PingRecieved: Spieler {player.Username} hat Ping {pingValueServ} ms");

            // Beispiel: Wert speichern, an Widget/UI geben etc.
        }
    }
}
