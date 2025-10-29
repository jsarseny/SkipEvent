using Terraria.ModLoader;
using Terraria.Localization;
using SkipEvent.Common.Systems;

namespace SkipEvent.Common.Commands
{
  public class SkipEventCommand : ModCommand
  {
    private static LocalizedText DescriptionText { get; set; }

    public override void SetStaticDefaults()
    {
      DescriptionText = Language.GetText("Keybinds.SkipEvent.DisplayName");
    }

    public override CommandType Type => CommandType.Chat;

    public override string Command => "se";

    public override string Description => DescriptionText.Value;

    public override void Action(CommandCaller caller, string input, string[] args)
    {
      ModContent.GetInstance<UISystem>().ToggleUI();
    }
  }
}