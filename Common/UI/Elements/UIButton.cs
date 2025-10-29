using Terraria;
using Terraria.UI;
using ReLogic.Content;
using Terraria.Localization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.UI.Elements;

namespace SkipEvent.Common.UI.Elements
{
  public class UIButton : UIPanel
  {
    private readonly UIText buttonText;
    private readonly LocalizedText Tooltip;

    private readonly Asset<Texture2D> IconAsset;

    public UIImage Icon;

    public UIButton(
      LocalizedText text = null,
      Asset<Texture2D> icon = null,
      LocalizedText tooltip = null,
      float width = 120f,
      float height = 48f
    ) {
      IconAsset = icon;
      Tooltip = tooltip;

      Width.Set(width, 0f);
      Height.Set(height, 0f);

      BackgroundColor = new Color(73, 94, 171);
      BorderColor = new Color(25, 25, 50);

      if (text != null)
      {
        buttonText = new UIText(text)
        {
          VAlign = 0.5f,
          HAlign = 0.5f,
          TextColor = Color.LightGray
        };

        Append(buttonText);
      }

      if (IconAsset != null)
      {
        Icon = new UIImage(IconAsset)
        {
          HAlign = 0.1f,
          VAlign = 0.5f,
          Width = new StyleDimension(24f, 0f),
          Height = new StyleDimension(24f, 0f),
          ScaleToFit = true
        };

        Append(Icon);

        if (buttonText != null)
        {
          buttonText.HAlign = 0.25f;
          buttonText.Left = new StyleDimension(32f, 0f);
        }
      }
    }

    public override void MouseOver(UIMouseEvent evt)
    {
      base.MouseOver(evt);
      BackgroundColor = new Color(73, 94, 171);
      BorderColor = new Color(237, 215, 67);
    }

    public override void MouseOut(UIMouseEvent evt)
    {
      base.MouseOut(evt);
      BackgroundColor = new Color(73, 94, 171);
      BorderColor = new Color(25, 25, 50);
    }

    public override void Update(GameTime gameTime)
    {
      base.Update(gameTime);
            
      if (Tooltip != null && IsMouseHovering)
        Main.instance.MouseText(Tooltip.Value);
    }
  }
}