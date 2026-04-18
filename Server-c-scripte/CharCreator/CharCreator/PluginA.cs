using HogWarp.Replicated; // Falls BP_CharCreator im gleichen Namespace
using HogWarpSdk;
using HogWarpSdk.Game;
using HogWarpSdk.Systems;

namespace CharCreator
{
    public class Plugin : HogWarpSdk.IPlugin
    {
        public string Author => "Vinookie";
        public string Name => "CharCreatorPlugin";
        public Version Version => new(1, 0, 0, 0);

        private BP_CharCreator? charCreatorActor;

        public Plugin() { }

        public void PostLoad()
        {
            charCreatorActor = HogWarpSdk.Server.World.Spawn<BP_CharCreator>();
            if (charCreatorActor == null)
            {
                new Logger(Name).Error("BP_CharCreator konnte nicht gespawnt werden!");
            }
        }

        public void Shutdown() { }

        // Methode, die vom LoginPlugin gerufen wird!
        public void LoadWidgetAfterLoginForPlayer(Player player)
        {
            if (charCreatorActor != null)
            {
                charCreatorActor.LoadWidgetAfterLogin(player, true); // true = logged in
            }
            else
            {
                new Logger(Name).Error("charCreatorActor ist null!");
            }
        }
    }
}
