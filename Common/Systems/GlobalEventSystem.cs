using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SkipEvent.Common.Systems
{
  public enum KnownEvent
  {
    BLOOD_MOON = 100,
    GOBLIN_ARMY = InvasionID.GoblinArmy,
    SLIME_RAIN = 101,
    SNOW_LEGION = InvasionID.SnowLegion,
    ECLIPSE = 102,
    PIRATE_INVASION = InvasionID.PirateInvasion,
    PUMPKIN_MOON = 103,
    FROST_MOON = 104,
    MARTIAN_MADNESS = InvasionID.MartianMadness
  }

  public class GlobalEventSystem : ModSystem
  {
    public static KnownEvent[] GetKnownEvents()
    {
      return (KnownEvent[])Enum.GetValues(typeof(KnownEvent));
    }

    public static string GetKnownEventName(KnownEvent knownEvent)
    {
      return $"Event_{(short)knownEvent}";
    }

    public static void SkipAll()
    {
      if (Main.netMode == NetmodeID.MultiplayerClient)
      {
        ModPacket packet = ModContent.GetInstance<SkipEvent>().GetPacket();
        packet.Write((byte)2);
        packet.Send();
        return;
      }

      var values = GetKnownEvents();

      foreach (var value in values)
        SetEvent(value, false);

      ChatSystem.BroadcastMessage(
        Language.GetTextValue("Mods.SkipEvent.Chat.SkippedAll"),
        Color.LimeGreen
      );
    }

    public static void SetEvent(KnownEvent knownEvent, bool flag)
    {
      if (Main.netMode == NetmodeID.MultiplayerClient)
      {
        ModPacket packet = ModContent.GetInstance<SkipEvent>().GetPacket();
        packet.Write((byte)3);
        packet.Write((short)knownEvent);
        packet.Write(flag);
        packet.Send();
        return;
      }

      switch (knownEvent)
      {
        case KnownEvent.GOBLIN_ARMY:
        case KnownEvent.SNOW_LEGION:
        case KnownEvent.PIRATE_INVASION:
        case KnownEvent.MARTIAN_MADNESS:
          SetInvasion((short)knownEvent, flag);
          break;
        case KnownEvent.BLOOD_MOON:
          Main.bloodMoon = flag;
          break;
        case KnownEvent.SLIME_RAIN:
          if (flag) Main.StartSlimeRain();
          else Main.StopSlimeRain();
          break;
        case KnownEvent.ECLIPSE:
          Main.eclipse = flag;
          break;
        case KnownEvent.PUMPKIN_MOON:
          if (flag) Main.startPumpkinMoon();
          else Main.pumpkinMoon = false;
          break;
        case KnownEvent.FROST_MOON:
          if (flag) Main.startSnowMoon();
          else Main.snowMoon = false;
          break;
      }
      
      if (flag) {
        var eventName = GetKnownEventName(knownEvent); 
        ChatSystem.BroadcastMessage(
          Language.GetTextValue("Mods.SkipEvent.Chat.EventStarted", 
            Language.GetTextValue($"Mods.SkipEvent.Event.{eventName}")),
          Color.Yellow
        );
      }
    }

    private static void SetInvasion(short invasionID, bool flag)
    {
      if (flag && Main.invasionType == InvasionID.None)
        Main.StartInvasion(invasionID);
      else
        Main.invasionType = InvasionID.None;
    }

    public static void HandleSkipAllRequest()
    {
      if (Main.netMode != NetmodeID.Server) return;

      SkipAll();
    }

    public static void HandleSetEventRequest(short knownEvent, bool flag)
    {
      if (Main.netMode != NetmodeID.Server) 
        return;

      SetEvent((KnownEvent)knownEvent, flag);
    }
  }
}