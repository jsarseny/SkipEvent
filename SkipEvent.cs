using System.IO;
using Terraria.ModLoader;
using SkipEvent.Common.Systems;

namespace SkipEvent
{
  public class SkipEvent : Mod
  {
    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
      byte messageType = reader.ReadByte();

      switch (messageType)
      {
        case 1:
          double targetHour = reader.ReadDouble();
          string finalText = reader.ReadString();
          GlobalTimeSystem.HandleTimeRewindRequest(targetHour, finalText);
          break;
        case 2:
          GlobalEventSystem.HandleSkipAllRequest();
          break;
        case 3:
          short knownEvent = reader.ReadInt16();
          bool flag = reader.ReadBoolean();
          GlobalEventSystem.HandleSetEventRequest(knownEvent, flag);
          break;
      }
    }
  }
}
