using AngleBlockMod.Content.BuilderToggles;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace AngleBlockMod.Common.ModPlayers;

[LegacyName("AngleDataPlayer")]
public class AngelDataPlayer : ModPlayer {
    public bool AngleBlockUnlocked { get; set; }

    #region IO
    private const string SAVE_KEY = "Unlocked";
    public override void SaveData(TagCompound tag) {
        tag[SAVE_KEY] = AngleBlockUnlocked;
    }
    public override void LoadData(TagCompound tag) {
        AngleBlockUnlocked = tag.TryGet(SAVE_KEY, out bool value) && value;
    }
    #endregion

    #region Network
    // AngleBlockUnlocked is not needed to sync
    public override void SyncPlayer(int toWho, int fromWho, bool newPlayer) {
        AngleBlockMod.SendAnglePlayerSyncPacket(Main.player[fromWho], toWho);
    }

    public override void CopyClientState(ModPlayer targetCopy) {
        targetCopy.Player.AngleToggleState = Player.AngleToggleState;
    }

    public override void SendClientChanges(ModPlayer clientPlayer) {
        if (clientPlayer.Player.AngleToggleState != Player.AngleToggleState) {
            AngleBlockMod.SendAnglePlayerSyncPacket(Main.LocalPlayer);
        }
    }
    #endregion
}
