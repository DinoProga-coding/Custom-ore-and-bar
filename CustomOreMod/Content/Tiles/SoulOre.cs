using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CustomOreMod.Content.Tiles
{
	public class SoulOre : ModTile
	{
		public override void SetStaticDefaults() {
			TileID.Sets.Ore[Type] = true;
			TileID.Sets.FriendlyFairyCanLureTo[Type] = true;
			Main.tileSpelunker[Type] = true; 
			Main.tileOreFinderPriority[Type] = 410; 
			Main.tileShine2[Type] = true; 
			Main.tileShine[Type] = 975; 
			Main.tileMergeDirt[Type] = true;
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;

			LocalizedText name = CreateMapEntryName();
			AddMapEntry(new Color(12, 12, 255), name);

			DustType = DustID.Chlorophyte;
			VanillaFallbackOnModDeletion = TileID.Silver;
			HitSound = SoundID.Tink;
		}

		
		public override bool IsTileBiomeSightable(int i, int j, ref Color sightColor) {
			sightColor = Color.Blue;
			return true;
		}
	}
}
