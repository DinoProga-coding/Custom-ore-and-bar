using CustomOreMod.Content.Tiles;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Threading;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace CustomOreMod.Common.Systems
{
	public class OreSystem : ModSystem
	{
		public static LocalizedText ExampleOrePassMessage { get; private set; }
		public static LocalizedText BlessedWithExampleOreMessage { get; private set; }

		public override void SetStaticDefaults() {
			ExampleOrePassMessage = Mod.GetLocalization($"WorldGen.{nameof(ExampleOrePassMessage)}");
			BlessedWithExampleOreMessage = Mod.GetLocalization($"WorldGen.{nameof(BlessedWithExampleOreMessage)}");
		}

		public void BlessWorldWithOre() {
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return; 
			}

			ThreadPool.QueueUserWorkItem(_ => {
				if (Main.netMode == NetmodeID.SinglePlayer) {
					Main.NewText(BlessedWithExampleOreMessage.Value, 50, 255, 130);
				}
				else if (Main.netMode == NetmodeID.Server) {
					ChatHelper.BroadcastChatMessage(BlessedWithExampleOreMessage.ToNetworkText(), new Color(50, 255, 130));
				}

				int splotches = (int)(100 * (Main.maxTilesX / 4200f));
				int highestY = (int)Utils.Lerp(Main.rockLayer, Main.UnderworldLayer, 0.5);
				for (int iteration = 0; iteration < splotches; iteration++) {
					int i = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
					int j = WorldGen.genRand.Next(highestY, Main.UnderworldLayer);

					WorldGen.OreRunner(i, j, WorldGen.genRand.Next(5, 9), WorldGen.genRand.Next(5, 9), (ushort)ModContent.TileType<SoulOre>());
				}
			});
		}

		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			int ShiniesIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Shinies"));

			if (ShiniesIndex != -1) {
				tasks.Insert(ShiniesIndex + 1, new OrePass("Custom mod ores", 237.4298f));
			}
		}
	}

	public class OrePass : GenPass
	{
		public OrePass(string name, float loadWeight) : base(name, loadWeight) { }

		protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = OreSystem.ExampleOrePassMessage.Value;
			for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 2E-04); k++) {
				int x = WorldGen.genRand.Next(0, Main.maxTilesX);

				int y = WorldGen.genRand.Next((int)GenVars.worldSurfaceLow, Main.maxTilesY);
				WorldGen.TileRunner(x, y, WorldGen.genRand.Next(3, 6), WorldGen.genRand.Next(2, 6), ModContent.TileType<SoulOre>());
			}
		}
	}
}
