using AngleBlockMod.Content.BuilderToggles;
using AngleBlockMod.Content.Items;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AngleBlockMod.Common.ModSystems;

public class AngleSystem : ModSystem {
    public override void Load() {
        On_Player.PlaceThing_Tiles += PlacingThing_Tiles;
        On_Player.PlaceThing_Walls += PlacingThing_Walls;
    }

    private void PlacingThing_Tiles(On_Player.orig_PlaceThing_Tiles orig, Player self) {
        var item = self.inventory[self.selectedItem];
        if ((item == null || item.type != ModContent.ItemType<AngleBlockItem>())
            && self.AngleToggleState == 0) {
            orig(self);
            return;
        }
        Tile tile = Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY);
        var wallType = tile.WallType;
        tile.WallType = WallID.Wood;
        orig(self);
        tile.WallType = wallType;
    }
    
    private void PlacingThing_Walls(On_Player.orig_PlaceThing_Walls orig, Player self) {
        if (self.AngleToggleState == 0) {
            orig(self);
            return;
        }
        Tile tile = Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY);
        var hasTile = tile.HasTile;
        tile.HasTile = true;
        orig.Invoke(self);
        tile.HasTile = hasTile;
    }
}
