using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ID;

namespace SkipEvent.Common.Systems
{
  public class GlobalTimeSystem : ModSystem
  {
    private static bool IsFastForwarding { get; set; }
    private static double SpeedMultiplier { get; set; }
    private static double TargetHour { get; set; }
    private static int StartTick { get; set; }
    private static string FinalText { get; set; }
    private static int SyncCounter { get; set; }

    public override void Load()
    {
      IsFastForwarding = false;
      SpeedMultiplier = 1.0;
      TargetHour = 0.0;
      StartTick = 0;
      SyncCounter = 0;
    }

    public override void ModifyTimeRate(ref double timeRate, ref double tileUpdateRate, ref double eventUpdateRate)
    {
      if (Main.netMode == NetmodeID.MultiplayerClient) return;
      if (!IsFastForwarding) return;
        
      timeRate = System.Math.Abs(timeRate) * SpeedMultiplier;
      
      SyncCounter++;
      if (SyncCounter >= 2)
      {
        SyncTime();
        SyncCounter = 0;
      }
        
      if (StartTick > 0 && Main.GameUpdateCount - StartTick >= 5)
      {
        CheckForTargetTimeStop();
      }
    }

    public override void PreUpdateTime()
    {
      if (Main.netMode == NetmodeID.MultiplayerClient)
        return;
        
      if (!IsFastForwarding) 
        return;
        
      if (Main.dayTime && Main.time >= 54000.0)
      {
        Main.dayTime = false;
        Main.time = 0.0;
        SyncTime();
      }
      else if (!Main.dayTime && Main.time >= 32400.0)
      {
        Main.dayTime = true;
        Main.time = 0.0;
        SyncTime();
      }
    }

    private static void CheckForTargetTimeStop()
    {
      var currentHour = GetCurrentHour();
      var targetHourNormalized = TargetHour % 24;
      var distance = CalculateHourDistance(currentHour, targetHourNormalized);

      if (distance < 1.0 / 60.0)
      {
        SetExactTime(TargetHour);
        StopFastForward();
        return;
      }
    }

    private static void SetExactTime(double targetHour)
    {
      double normalizedHour = targetHour % 24;

      if (normalizedHour >= 4.5 && normalizedHour < 19.5)
      {
        Main.dayTime = true;
        Main.time = (normalizedHour - 4.5) * 3600.0;
      }
      else
      {
        Main.dayTime = false;
        double nightHour = normalizedHour < 4.5 ? normalizedHour + 24 : normalizedHour;
        Main.time = (nightHour - 19.5) * 3600.0;
      }
      
      SyncTime();
    }

    private static void SyncTime()
    {
      if (Main.netMode == NetmodeID.Server)
        NetMessage.SendData(MessageID.WorldData);
    }

    public static void StartFastForwardTo(double targetHour, string finalText)
    {
      if (Main.netMode == NetmodeID.MultiplayerClient)
      {
        ModPacket packet = ModContent.GetInstance<SkipEvent>().GetPacket();
        packet.Write((byte)1);
        packet.Write(targetHour);
        packet.Write(finalText);
        packet.Send();
        return;
      }

      if (IsFastForwarding)
      {
        ChatSystem.BroadcastMessage(
          Language.GetTextValue("Mods.SkipEvent.Chat.RewindActive"),
          Color.Yellow
        );
        return;
      }

      IsFastForwarding = true;
      SpeedMultiplier = 240;
      TargetHour = targetHour % 24;
      StartTick = (int)Main.GameUpdateCount;
      FinalText = finalText;
      SyncCounter = 0;

      ChatSystem.BroadcastMessage(
        Language.GetTextValue("Mods.SkipEvent.Chat.Rewinding"),
        Color.LightGreen
      );
      
      SyncTime();
    }

    public static void HandleTimeRewindRequest(double targetHour, string finalText)
    {
      if (Main.netMode != NetmodeID.Server) return;

      StartFastForwardTo(targetHour, finalText);
    }

    public static void ForwardToMorning()
    {
      StartFastForwardTo(
        4.5,
        Language.GetTextValue("Mods.SkipEvent.Chat.RewoundTo", 
          Language.GetTextValue("Mods.SkipEvent.Chat.Morning"))
      );
    }

    public static void ForwardToEvening()
    {
      StartFastForwardTo(
        19.5,
        Language.GetTextValue("Mods.SkipEvent.Chat.RewoundTo", 
          Language.GetTextValue("Mods.SkipEvent.Chat.Evening"))
      );
    }

    public override void OnWorldUnload()
    {
      if (IsFastForwarding) 
        StopFastForward(false);
    }

    public static void StopFastForward(bool announce=true)
    {
      IsFastForwarding = false;
      SpeedMultiplier = 1.0;
      StartTick = 0;
      SyncCounter = 0;

      if (announce) 
        ChatSystem.BroadcastMessage(FinalText, Color.LightGreen);
      
      SyncTime();
    }

    public static double GetCurrentHour()
    {
      if (Main.dayTime)
        return 4.5 + (Main.time / 3600.0);
      else
      {
        double hour = 19.5 + (Main.time / 3600.0);
        return hour >= 24 ? hour - 24 : hour;
      }
    }

    private static double CalculateHourDistance(double hour1, double hour2)
    {
      double diff = System.Math.Abs(hour1 - hour2);
      return System.Math.Min(diff, 24 - diff);
    }
  }
}