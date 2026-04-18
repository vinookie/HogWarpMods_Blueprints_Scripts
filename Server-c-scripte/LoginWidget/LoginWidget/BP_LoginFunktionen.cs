using CharCreator; // Namespace aus deinem CharCreator-Plugin
using HNKStundenplanManager;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using MySqlConnector;
using System;
using System.Data;

namespace HogWarp.Replicated
{
    public partial class BP_Login
    {
        public partial void sendLogin(Player player, string userName, string userPass)
        {
            var logger = new Logger("BP_Login_Debug");
            bool loginOk = false;
            bool isAdmin = false;
            bool charCreated = false;
            double? dbPosX = null, dbPosY = null, dbPosZ = null;
            DateTime now = DateTime.UtcNow;

            try
            {
                string passHash = userPass;
                using var conn = new MySqlConnection("Server="IP:XXXX";Port=XXX;Database=DATABASE_;User=username;Password=pass;");
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"SELECT admin, char_created, last_pos_x, last_pos_y, last_pos_z FROM accounts WHERE email=@userName AND password_hash=@passHash";
                cmd.Parameters.AddWithValue("@userName", userName);
                cmd.Parameters.AddWithValue("@passHash", passHash);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    loginOk = true;
                    // TINYINT als bool abfragen (0/1)
                    isAdmin = reader.GetByte("admin") == 1;
                    charCreated = reader.GetByte("char_created") == 1;
                    dbPosX = reader.IsDBNull("last_pos_x") ? null : (double?)reader.GetDouble("last_pos_x");
                    dbPosY = reader.IsDBNull("last_pos_y") ? null : (double?)reader.GetDouble("last_pos_y");
                    dbPosZ = reader.IsDBNull("last_pos_z") ? null : (double?)reader.GetDouble("last_pos_z");
                }
            }
            catch (Exception ex)
            {
                logger.Error("DB Error: " + ex.Message);
                loginOk = false;
            }

            // 2. Schreibe Loginzeitpunkt & aktuelle Position in die DB (nur wenn Login erfolgreich)
            if (loginOk)
            {
                try
                {
                    using var conn = new MySqlConnection("Server="IP:XXXX";Port=XXX;Database=DATABASE_;User=username;Password=pass;");
                    conn.Open();
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = @"UPDATE accounts SET last_login=@now, last_pos_x=@x, last_pos_y=@y, last_pos_z=@z WHERE email=@userName";
                    cmd.Parameters.AddWithValue("@now", now);
                    cmd.Parameters.AddWithValue("@x", player.Position.X);
                    cmd.Parameters.AddWithValue("@y", player.Position.Y);
                    cmd.Parameters.AddWithValue("@z", player.Position.Z);
                    cmd.Parameters.AddWithValue("@userName", userName);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    logger.Error("Fehler beim Update von Loginzeitpunkt/Position: " + ex.Message);
                }
            }

            // 3. Status an Client senden (Widget schließen/Fehler anzeigen)
            loginStatus(player, loginOk);

            // 4. ADMIN-Status loggen
            if (isAdmin)
            {
                logger.Info($"{userName} ist ein Admin.");
                // TODO: Setze Adminrechte im Game
            }

            // 5. Charaktereditor oder Position zurücksetzen
            if (loginOk)
            {
                if (!charCreated)
                {
                    var pluginA = HogWarpSdk.Server.PluginManager.Get<CharCreator.Plugin>();
                    if (pluginA is CharCreator.Plugin charPlugin)
                    {
                        logger.Info($"Charaktereditor für {player.Username} wird geladen (char_created==0)");
                        charPlugin.LoadWidgetAfterLoginForPlayer(player);
                    }
                }
                else
                {
                    // Nur wenn letzte Position vorhanden
                    if (dbPosX.HasValue && dbPosY.HasValue && dbPosZ.HasValue)
                    {
                        float diff = (float)Math.Sqrt(
                            Math.Pow(player.Position.X - dbPosX.Value, 2) +
                            Math.Pow(player.Position.Y - dbPosY.Value, 2) +
                            Math.Pow(player.Position.Z - dbPosZ.Value, 2)
                        );
                        if (diff > 1.0f) // Beispiel-Toleranz
                        {
                            // Hier eine ClientRpc , z. B. SetPlayerPosition(x, y, z)
                            SetPlayerPosition(player, (float)dbPosX.Value, (float)dbPosY.Value, (float)dbPosZ.Value); // <-- Hier aufrufen!
                            logger.Info($"Spieler {player.Username} erhält alte DB-Position: {dbPosX}, {dbPosY}, {dbPosZ}");
                        }
                    }
                }
                var playerId = player.Id; // meistens ein int oder long
                var email = userName; // oder Account-ID, wie du willst
                using var conn = new MySqlConnection("Server="IP:XXXX";Port=XXX;Database=DATABASE_;User=username;Password=pass;");
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"INSERT INTO online_sessions (account_email, player_id, login_time) VALUES (@email, @playerId, NOW())";
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                cmd.ExecuteNonQuery();
                // STUNDENPLAN-PLUGIN AUFRUFEN
                var pluginB = HogWarpSdk.Server.PluginManager.Get<HNKStundenplanManager.Plugin>();
                if (pluginB is HNKStundenplanManager.Plugin hnksPlugin)
                {
                    logger.Info($"[Server] Rufe hnksPlugin.LoadWidgetAfterLoginForPlayerHNKStundenplan für Spieler {player.Username}");
                    hnksPlugin.LoadWidgetAfterLoginForPlayerHNKStundenplan(player);
                }
                else
                {
                    logger.Warn("pluginB-HNKSBOOK ist nicht vom Typ HNKStundenplanManager.Plugin!");
                }
            }
        }
        }
    }

