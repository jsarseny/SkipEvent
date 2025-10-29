using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace SkipEvent.Common.Systems
{
  class IconSystem : ModSystem
  {
    public static Asset<Texture2D> GetEventIcon(KnownEvent knownEvent)
    {
      var eventsPath = "SkipEvent/Assets/Icons/";
      var eventName = GlobalEventSystem.GetKnownEventName(knownEvent);
      return ModContent.Request<Texture2D>($"{eventsPath}{eventName}");
    }

    public static Asset<Texture2D> RequestItemTexture(int itemId)
    {
      string texturePath = $"Images/Item_{itemId}";
      return Main.Assets.Request<Texture2D>(texturePath);
    }
  }
}