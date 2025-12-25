using HarmonyLib;
using UnityEngine;

namespace AetharNet.Mods.ZumbiBlocks2.EquipmentScrolling.Patches;

[HarmonyPatch(typeof(PlayerArms))]
public static class PlayerArmsPatch
{
    private static int EquipmentSlotMax;
    private const  int EquipmentSlotMin = 0;

    [HarmonyPostfix]
    [HarmonyPatch(nameof(PlayerArms.UpdateSelectedWeapon))]
    public static void AddEquipmentScrolling(PlayerArms __instance, ref bool __result)
    {
        if (__result
            || __instance.targetEquipment == -1
            || __instance.GetEffectiveState() is PlayerArms.State.WeaponHolster or PlayerArms.State.WeaponPick) return;
        
        var step = Input.GetAxis("Mouse ScrollWheel") switch
        {
            > 0 => +1,
            < 0 => -1,
            _   =>  0
        };

        if (step == 0) return;
        if (EquipmentScrolling.InvertScroll) step *= -1;
        
        var spawnedEquipment = __instance.playerMain.inventory.spawnedEquipment;
        var newTargetSlot = __instance.targetEquipment;

        EquipmentSlotMax = spawnedEquipment.Length - 1;
        
        do
        {
            newTargetSlot += step;

            if (newTargetSlot > EquipmentSlotMax)
            {
                if (EquipmentScrolling.DisableLooping) return;
                newTargetSlot = EquipmentSlotMin;
            }
            else if (newTargetSlot < EquipmentSlotMin)
            {
                if (EquipmentScrolling.DisableLooping) return;
                newTargetSlot = EquipmentSlotMax;
            }
            
            if (spawnedEquipment[newTargetSlot] != null) break;
        } while (newTargetSlot != __instance.targetEquipment);

        if (newTargetSlot == __instance.targetEquipment) return;
        
        __instance.targetEquipment = newTargetSlot;
        __result = true;
    }
}
