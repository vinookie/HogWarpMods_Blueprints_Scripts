using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using MySqlConnector;
using System;

namespace HogWarp.Replicated
{
    public partial class BP_AdminMenu
    {
        public partial void askServerisAdmin(Player player, int isAdmin)
        {
            var logger = new Logger("BP_AdminMenu");
            bool isAdminUser = false;

            try
            {
                // Hole die Email zu player.Id wie vorher (z.B. aus online_sessions)
                string? email = GetEmailByPlayerId(player.Id);
                if (!string.IsNullOrEmpty(email))
                {
                    using var conn = new MySqlConnection("Server="IP:XXXX";Port=XXX;Database=DATABASE_;User=username;Password=pass;");
                    conn.Open();
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = "SELECT admin FROM accounts WHERE email = @userName";
                    cmd.Parameters.AddWithValue("@userName", email);

                    var result = cmd.ExecuteScalar();
                    if (result != null && Convert.ToInt32(result) == 1)
                    {
                        isAdminUser = true;
                        logger.Info($"[AdminMenu] Spieler {player.Username} ist Admin!");
                    }
                    else
                    {
                        logger.Info($"[AdminMenu] Spieler {player.Username} ist KEIN Admin!");
                    }
                }
                else
                {
                    logger.Warn($"[AdminMenu] Keine Email zu Player-ID {player.Id} gefunden.");
                }
            }
            catch (Exception ex)
            {
                logger.Error("Fehler bei isAdmin-Check: " + ex.Message);
            }

            // Wenn Admin, dann ClientRpc triggern!
            if (isAdminUser)
            {
                setAdminStatusClient(player);
            }
        }

        // Email über playerId aus online_sessions holen (wie bekannt)
        public string? GetEmailByPlayerId(ulong playerId)
        {
            try
            {
                using var conn = new MySqlConnection("Server="IP:XXXX";Port=XXX;Database=DATABASE_;User=username;Password=pass;");
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT account_email FROM online_sessions WHERE player_id = @playerId";
                cmd.Parameters.AddWithValue("@playerId", playerId);
                var result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : null;
            }
            catch (Exception ex)
            {
                new Logger("BP_AdminMenu").Error("Fehler beim E-Mail-Lookup: " + ex.Message);
                return null;
            }
        }
    }
}
