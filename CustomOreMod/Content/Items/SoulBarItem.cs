using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CustomOreMod.Content.Items
{
    public class SoulBarItem : ModItem
    {
        public override void SetDefaults() {
            Item.width = 12;
            Item.height = 12;
            Item.maxStack = 9999; 
            Item.value = Item.sellPrice(silver: 2); 
            Item.rare = ItemRarityID.Green; 
            
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.autoReuse = true;
            Item.consumable = true;
            
            Item.createTile = ModContent.TileType<Tiles.SoulBar>(); 
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SoulOreItem>(3)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}