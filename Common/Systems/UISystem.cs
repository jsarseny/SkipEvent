using Terraria;
using Terraria.UI;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using SkipEvent.Common.UI.States;

namespace SkipEvent.Common.Systems
{
  public class UISystem : ModSystem
  {
    public UserInterface ui;
    public SkipEventUIState uiState;

    public override void Load()
    {
      if (!Main.dedServ) {
        uiState = new SkipEventUIState();
        uiState.Activate();
            
        ui = new UserInterface();
        ui.SetState(uiState);
      }
    }

    public override void UpdateUI(GameTime gameTime)
    {
      if (uiState.IsVisible) 
        ui?.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
      int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
      if (mouseTextIndex != -1) {
        layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
          "MyMod: My UI",
          delegate {
            if (uiState.IsVisible) {
              ui.Draw(Main.spriteBatch, new GameTime());
            }
            
            return true;
          },
          InterfaceScaleType.UI)
        );
      }
    }

    public override void PreUpdateEntities()
    {
      if (!Main.dedServ && KeybindSystem.SkipEventKeybind != null && KeybindSystem.SkipEventKeybind.JustPressed)
        ToggleUI();
    }
    
    public void ToggleUI()
    {
      uiState.ToggleUI();
    }
  }
}