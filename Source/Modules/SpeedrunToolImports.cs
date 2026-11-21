using System;
using MonoMod.ModInterop;

[ModImportName("SpeedrunTool.SaveLoad")]
public static class SpeedrunToolImports
{
    public static Action<Type, string> RegisterStatic;
}