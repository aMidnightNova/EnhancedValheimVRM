using HarmonyLib;
using UnityEngine;

namespace EnhancedValheimVRM
{
    // the forge hammer isnt equipped, the crafting animation puts it in your hand. this places it like any other
    // held item. only things put in a hand get moved, spell effects on other bones are left alone
    [HarmonyPatch(typeof(AnimationEffect), nameof(AnimationEffect.Attach))]
    internal static class PatchAnimationEffectAttach
    {
        private static void Postfix(AnimationEffect __instance, AnimationEvent e)
        {
            var prefab = e.objectReferenceParameter as GameObject;
            if (prefab == null) return;
            var player = __instance.GetComponentInParent<Player>();
            var vrm = player != null ? player.GetVrmInstance() : null;
            if (vrm == null || vrm.GetGameObject() == null ||
                !player.TryGetComponent<VisEquipment>(out var equipment))
                return;

            var right = equipment.m_rightHand != null && e.stringParameter == equipment.m_rightHand.name;
            if (!right && (equipment.m_leftHand == null || e.stringParameter != equipment.m_leftHand.name)) return;
            var socket = right ? equipment.m_rightHand : equipment.m_leftHand;
            // the new hammer is always the last child, the old one is still there until the end of the frame
            if (socket.childCount == 0) return;
            var prop = socket.GetChild(socket.childCount - 1);
            if (prop.name != prefab.name + "(Clone)") return;

            var settings = vrm.GetSettings();
            PatchVisEquipmentUpdateLodgroup.PlaceHandItem(prop,
                prefab.name,
                right ? settings.RightHandItemPos : settings.LeftHandItemPos,
                right ? settings.RightHandItemRot : settings.LeftHandItemRot,
                settings);
        }
    }
}
