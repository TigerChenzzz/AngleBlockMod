using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AngleBlockMod.Content.Tiles;

[LegacyName("AngleBlock")]
public class AngelBlock : ModTile {
    public override void SetStaticDefaults() {
        Main.tileSolid[Type] = true;
        DustType = DustID.Frost;
        AddMapEntry(new(255, 255, 255, 178));
        Main.tileBrick[Type] = true;
        TileID.Sets.ForcedDirtMerging[Type] = true;
    }

    public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) {
        Framing.SelfFrame8Way(i, j, Main.tile[i, j], resetFrame);
        return false;
    }
}
