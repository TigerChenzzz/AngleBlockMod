using AngleBlockMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AngleBlockMod.Content.Items;

[LegacyName("AngleBlockItem")]
public class AngelBlockItem : ModItem {
    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 100;
    }

    public override void SetDefaults() {
        Item.DefaultToPlaceableTile(ModContent.TileType<AngelBlock>()); // w, h: 14, 14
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
