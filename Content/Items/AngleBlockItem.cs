using AngleBlockMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AngleBlockMod.Content.Items;

public class AngleBlockItem : ModItem {
    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 100;
    }

    public override void SetDefaults() {
        Item.DefaultToPlaceableTile(ModContent.TileType<AngleBlock>()); // w, h: 14, 14
        Item.width = 16;
        Item.height = 16;
    }

    public override void AddRecipes() {
        CreateRecipe()
            .AddIngredient(ItemID.Cloud, 4)
            .AddTile(TileID.SkyMill)
            .Register();
    }
}
