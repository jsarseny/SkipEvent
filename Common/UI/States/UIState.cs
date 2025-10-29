using System;
using Terraria;
using Terraria.ID;
using Terraria.UI;
using Terraria.Audio;
using Terraria.Localization;
using Microsoft.Xna.Framework;
using SkipEvent.Common.Systems;
using SkipEvent.Common.UI.Elements;
using Terraria.GameContent.UI.Elements;

namespace SkipEvent.Common.UI.States
{
  public class SkipEventUIState : UIState
  {
    public SkipEventUIPanel mainPanel;
    public bool IsVisible { get; private set; }

    public override void OnInitialize()
    {
      mainPanel = new SkipEventUIPanel();
      mainPanel.SetPadding(0);

      mainPanel.Width.Set(300f, 0f);
      mainPanel.Height.Set(392f, 0f);

      mainPanel.Left.Set(Main.screenWidth / 2 - 200, 0f);
      mainPanel.Top.Set(Main.screenHeight / 2 - 150, 0f);

      mainPanel.BackgroundColor = new Color(40, 19, 109) * 0.8f;
      mainPanel.BorderColor = new Color(25, 25, 50);

      var title = new UIText(Language.GetText("Mods.SkipEvent.UI.Title"), 0.4375f, true);
      title.Top.Set(16f, 0f);
      title.Left.Set(16f, 0f);
      mainPanel.Append(title);

      var closeButton = new UITextPanel<string>("X");
      closeButton.Width.Set(30f, 0f);
      closeButton.Height.Set(30f, 0f);
      closeButton.BackgroundColor = new Color(0, 0, 0, 0) * 0f;
      closeButton.BorderColor = new Color(0, 0, 0, 0) * 0f;
      closeButton.Left.Set(mainPanel.Width.Pixels - 45f, 0f);
      closeButton.Top.Set(4f, 0f);
      closeButton.OnLeftClick += (evt, element) => ToggleUI();
      mainPanel.Append(closeButton);

      var skipAllBtn = new UIButton(
        Language.GetText("Mods.SkipEvent.UI.SkipAll"),
        tooltip: Language.GetText("Mods.SkipEvent.UI.SkipAllHint"),
        width: 268
      );

      skipAllBtn.Left.Set(16f, 0f);
      skipAllBtn.Top.Set(48f, 0f);
      skipAllBtn.OnLeftClick += (evt, element) => GlobalEventSystem.SkipAll();
      mainPanel.Append(skipAllBtn);

      var jumpDayBtn = new UIButton(
        Language.GetText("Mods.SkipEvent.UI.JumpDay"),
        icon: IconSystem.RequestItemTexture(ItemID.CelestialStone),
        tooltip: Language.GetText("Mods.SkipEvent.UI.JumpDayHint"),
        width: 130
      );

      jumpDayBtn.Left.Set(16f, 0f);
      jumpDayBtn.Top.Set(104f, 0f);
      jumpDayBtn.OnLeftClick += (evt, element) => GlobalTimeSystem.ForwardToMorning();
      mainPanel.Append(jumpDayBtn);

      var jumpNightBtn = new UIButton(
        Language.GetText("Mods.SkipEvent.UI.JumpNight"),
        icon: IconSystem.RequestItemTexture(ItemID.MoonShell),
        tooltip: Language.GetText("Mods.SkipEvent.UI.JumpNightHint"),
        width: 130
      );

      jumpNightBtn.Left.Set(154f, 0f);
      jumpNightBtn.Top.Set(104f, 0f);
      jumpNightBtn.OnLeftClick += (evt, element) => GlobalTimeSystem.ForwardToEvening();
      mainPanel.Append(jumpNightBtn);

      var startEventTitle = new UIText(Language.GetText("Mods.SkipEvent.UI.StartEvent"), 0.4375f, true);
      startEventTitle.Top.Set(168f, 0f);
      startEventTitle.Left.Set(16f, 0f);
      mainPanel.Append(startEventTitle);

      var allEvents = GlobalEventSystem.GetKnownEvents();
      float[] eventMarginLeft = [16f, 108f, 200f];

      for (ushort i = 0; i < allEvents.Length; i++)
      {
        var currentEvent = allEvents[i];
        var eventName = GlobalEventSystem.GetKnownEventName(currentEvent);
        var eventLocaleName = Language.GetText($"Mods.SkipEvent.Event.{eventName}");
        var eventButton = new UIButton(
          icon: IconSystem.GetEventIcon(currentEvent),
          width: 84,
          height: 56,
          tooltip: eventLocaleName
        );

        eventButton.Icon.HAlign = 0.5f;
        eventButton.Icon.Width.Set(32f, 0f);
        eventButton.Icon.Height.Set(32f, 0f);

        var left = eventMarginLeft[i % 3];
        var top = 192f + 64 * (float)Math.Floor(i / 3f);

        eventButton.Left.Set(left, 0f);
        eventButton.Top.Set(top, 0f);

        eventButton.OnLeftClick += (evt, element) => GlobalEventSystem.SetEvent(currentEvent, true);
        
        mainPanel.Append(eventButton);
      }

      Append(mainPanel);
    }

    public void ToggleUI()
    {
      IsVisible = !IsVisible;

      if (IsVisible)
        SoundEngine.PlaySound(SoundID.MenuOpen);
      else
        SoundEngine.PlaySound(SoundID.MenuClose);
    }
  }
}