using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace AetharNet.Mods.ZumbiBlocks2.EquipmentScrolling;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
public class EquipmentScrolling : BaseUnityPlugin
{
    public const string PluginGUID = "AetharNet.Mods.ZumbiBlocks2.EquipmentScrolling";
    public const string PluginAuthor = "wowi";
    public const string PluginName = "EquipmentScrolling";
    public const string PluginVersion = "0.1.0";

    internal new static ManualLogSource Logger;

    public static bool InvertScroll => configInvertScroll.Value;
    private static ConfigEntry<bool> configInvertScroll;
    
    public static bool DisableLooping => configDisableLooping.Value;
    private static ConfigEntry<bool> configDisableLooping;

    private void Awake()
    {
        Logger = base.Logger;

        configInvertScroll = Config.Bind(
            section: "General",
            key: "Invert Scroll Direction",
            defaultValue: false,
            description: "Inverts the direction in which equipment is scrolled through");

        configDisableLooping = Config.Bind(
            section: "General",
            key: "Disable Looping",
            defaultValue: false,
            description: "Disables equipment from wrapping around when scrolling on the top or bottom item");
        
        Harmony.CreateAndPatchAll(typeof(EquipmentScrolling).Assembly, PluginGUID);
    }
}
