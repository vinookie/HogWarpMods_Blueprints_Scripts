using System;
using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;
using HogWarp.Replicated;

namespace HNKStundenplanManager;

public class Plugin : IPlugin
{
    public string Author => "Hank";
    public string Name => "HNK Stundenplan";
    public Version Version => new(1, 0);

    private StundenPlan? stundenPlanActor;
    private HNKStundenplanSpawn? spawnActor;
    private int lastHour = -1;

    public Plugin()
    {
        new Logger(Name).Info("Stundenplan Plugin geladen.");
    }

    public void PostLoad()
    {
        stundenPlanActor = HogWarpSdk.Server.World.Spawn<StundenPlan>()!;
        spawnActor = HogWarpSdk.Server.World.Spawn<HNKStundenplanSpawn>()!;

        HogWarpSdk.Server.Timer.Add(UpdateHourly, 60f);
    }

    private void UpdateHourly(float delta)
    {
        int currentHour = DateTime.Now.Hour;

        if (currentHour != lastHour)
        {
            lastHour = currentHour;

            foreach (var player in HogWarpSdk.Server.PlayerSystem.Players)
            {
                stundenPlanActor?.askserver(player, currentHour, true);
                spawnActor?.client(player);
            }
        }
    }

    public void Shutdown() { }
    // Methode, die vom LoginPlugin gerufen wird!
    public void LoadWidgetAfterLoginForPlayerHNKStundenplan(Player player)
    {
        var logger = new Logger(Name);
        if (stundenPlanActor == null)
        {
            logger.Error("stundenPlanActor ist null!");
            return;
        }
        if (player == null)
        {
            logger.Error("player ist null!");
            return;
        }
        if (player.InternalPlayer == null)
        {
            logger.Error("player.InternalPlayer ist null!");
            return;
        }
        int currentHour = 0;
        try
        {
            logger.Info($"Rufe askserver für {player.Username}, hour={currentHour}");
            stundenPlanActor.askserver(player, currentHour, true); // true = logged in
        }
        catch (Exception ex)
        {
            logger.Error("Crash bei askserver: " + ex);
        }
    }

}
