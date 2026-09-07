using AngleBlockMod.Common.ModPlayers;
using AngleBlockMod.Content.BuilderToggles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AngleBlockMod.Content.Items;

[LegacyName("AngleCore")]
public class AngelCore : ModItem {
    public override void SetStaticDefaults() {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults() {
        Item.maxStack = Item.CommonMaxStack;
        Item.consumable = true;
        Item.rare = ItemRarityID.Green;
        Item.width = 16;
        Item.height = 16;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useTime = 30;
        Item.useAnimation = 30;
        Item.useTurn = true;
        Item.UseSound = SoundID.Item4;
        Item.value = 15000;
    }

    public override void AddRecipes() {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<AngelBlockItem>(), 4)
            .AddIngredient(ItemID.Diamond, 1)
            .AddTile(TileID.WorkBenches)
            .Register();
    }

    public override bool CanUseItem(Player player) {
        return player.TryGetModPlayer(out AngelDataPlayer modPlayer) && !modPlayer.AngleBlockUnlocked;
    }

    public override bool? UseItem(Player player) {
        if (!player.TryGetModPlayer(out AngelDataPlayer modPlayer) || modPlayer.AngleBlockUnlocked) {
            return false;
        }
        modPlayer.AngleBlockUnlocked = true;
        modPlayer.Player.AngleToggleState = 1;
        return true;
    }
}
