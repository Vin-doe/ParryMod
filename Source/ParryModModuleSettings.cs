using Microsoft.Xna.Framework.Input;

namespace Celeste.Mod.ParryMod;

public class ParryModModuleSettings : EverestModuleSettings {
    [DefaultButtonBinding(button: Buttons.A, key: Keys.N)]
    public ButtonBinding ParryButton { get; set; } = new ButtonBinding(Buttons.A, Keys.N);
}