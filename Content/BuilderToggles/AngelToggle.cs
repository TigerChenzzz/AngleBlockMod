using AngleBlockMod.Common.ModPlayers;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AngleBlockMod.Content.BuilderToggles;

[LegacyName("AngleToggle")]
public class AngelToggle : BuilderToggle {
    public override string HoverTexture => Texture + "_Hover";

    public override bool Active() => Main.LocalPlayer.TryGetModPlayer(out AngelDataPlayer modPlayer) && modPlayer.AngleBlockUnlocked;

    #region Display Value
    private static LocalizedText? DisplayValueOn;
    private static LocalizedText? DisplayValueOff;
    public override string DisplayValue() {
        return (CurrentState == 0 ? DisplayValueOff?.Value : DisplayValueOn?.Value) ?? string.Empty;
    }
    public override void SetStaticDefaults() {
        DisplayValueOn = this.GetLocalization("On");
        DisplayValueOff = this.GetLocalization("Off");
    }
    #endregion

    public override bool Draw(SpriteBatch spriteBatch, ref BuilderToggleDrawParams drawParams) {
        if (CurrentState == 0) {
            drawParams.Color *= 0.5f;
        }
        return true;
    }
}

public static class AngleToggleExtensions {
    extension(Player player) {
        public int AngleToggleState {
            get => ModContent.GetInstance<AngelToggle>() is { } toggle ? player.builderAccStatus[toggle.Type] : 0;
            set {
                if (ModContent.GetInstance<AngelToggle>() is { } toggle) {
                    player.builderAccStatus[toggle.Type] = value;
                }
            }
        }
    }
}
