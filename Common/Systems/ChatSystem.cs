using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;

namespace SkipEvent.Common.Systems
{
  public class ChatSystem
  {
    public static void BroadcastMessage(string message, Color color)
    {
      if (Main.netMode == NetmodeID.SinglePlayer)
      {
        Main.NewText(message, color);
      }
      else if (Main.netMode == NetmodeID.Server)
      {
        ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(message), color);
      }
    }
  }
}