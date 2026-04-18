using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using MySqlConnector;

namespace HogWarp.Replicated
{
    public partial class BP_CharCreator
    {
        // Callback für das Erstellen im Character-Editor
        public partial void createPressed(Player player, bool ispressed)
        {
            var logger = new Logger("BP_CharCreator");
            logger.Info($"[Server] createPressed von {player.Username}: {ispressed}");

            if (ispressed)
            {
                // Email über player.Id aus online_sessions holen!
                string? email = GetEmailByPlayerId(player.Id);
                if (!string.IsNullOrEmpty(email))
                {
                    SetCharCreatedTrue(email); // <-- Hier wie gehabt!
                    logger.Info($"Setze char_created=1 für {email}!");
                }
                else
                {
                    logger.Warn($"Keine Email zu Player-ID {player.Id} in online_sessions gefunden – char_created nicht gesetzt!");
                }

                // Widget schließen
                removeWidgetAftercreatePressed(player, true);
            }
            else
            {
                removeWidgetAftercreatePressed(player, false); // Optional: Fehlerhandling
            }
        }

        // Hilfsfunktion: Email zu Player-Id aus online_sessions lesen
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
                new Logger("BP_CharCreator").Error("Fehler beim E-Mail-Lookup: " + ex.Message);
                return null;
            }
        }

        // Setzt das char_created-Feld in der accounts-Tabelle auf 1 (Charakter ist erstellt)
        public void SetCharCreatedTrue(string email)
        {
            try
            {
                using var conn = new MySqlConnection("Server="IP:XXXX";Port=XXX;Database=DATABASE_;User=username;Password=pass;");
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE accounts SET char_created=1 WHERE email=@userName";
                cmd.Parameters.AddWithValue("@userName", email);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                new Logger("BP_CharCreator").Error("Fehler beim Setzen von char_created: " + ex.Message);
            }
        }
    }
}
