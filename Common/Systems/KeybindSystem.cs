using Terraria;
using Terraria.ModLoader;

namespace SkipEvent.Common.Systems
{
	public class KeybindSystem : ModSystem
	{
		public static ModKeybind SkipEventKeybind { get; private set; }

		public override void Load() {
			if (!Main.dedServ)
				SkipEventKeybind = KeybindLoader.RegisterKeybind(Mod, "SkipEvent", "P");
		}

		public override void Unload() {
			SkipEventKeybind = null;
		}
	}
}