using HarmonyLib;

namespace OssieCustomColors
{
    [HarmonyPatch(typeof(InventoryBook), "TurnOffScreens")]
    static class Patch_InventoryBook_TurnOffScreens
    {
        static void Postfix(bool ShowBook)
        {
            var ui = ColorPickerUI.Instance;
            if (ui == null) return;
            if (ShowBook && GameSettings.GetInstance().GameMode == GameState.GameMode.FREEPLAY)
                ui.OnBookShown();
            else if (!ShowBook)
                ui.OnBookHidden();
        }
    }

    [HarmonyPatch(typeof(PiecePlacementCursor), "OnAccept")]
    static class Patch_PiecePlacementCursor_OnAccept
    {
        static bool Prefix(PiecePlacementCursor __instance)
        {
            var ui = ColorPickerUI.Instance;
            if (ui == null) return true;
            return !ui.HandleEyedropperWorldAccept(__instance);
        }
    }
}
