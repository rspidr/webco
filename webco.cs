using HarmonyLib;
using UnityEngine;

namespace webco
{
    public static class DodgeballPatches
    {
        const int playerBodyMask = 0x101200;
        const int toolMask = 0x1DA62400;

        [HarmonyPatch(typeof(Dodgeball), "DNEKICCMLGH")]
        [HarmonyPrefix]
        static bool playerHitPrefix(Dodgeball __instance) => __instance.IOPHKOPICMO == null;

        [HarmonyPatch(typeof(Dodgeball), nameof(Dodgeball.OnCollisionEnter))]
        [HarmonyPrefix]
        static bool collisionPrefix(Dodgeball __instance, Collision __0)
        {
            var go = __0 != null ? __0.gameObject : null;
            if (go == null) return false;
            if (PEBMKMIFCIM.JLAFGIHDIBH(go, playerBodyMask))
            {
                var player = MLGGCOMHLMD.HNNAECJJDJC(__0, out _);
                if (player != null)
                {
                    __instance.DNEKICCMLGH(player, __0);
                    return false;
                }
            }
            if (PEBMKMIFCIM.JLAFGIHDIBH(go, toolMask) && go.GetComponent<Dodgeball>() != null)
                return false;
            if (__instance.BHOINJDFLLH)
                __instance.EIGLOMPGNNK = false;
            return false;
        }

        [HarmonyPatch(typeof(Dodgeball), "LOALMBIHPKL")]
        [HarmonyPostfix]
        static void isAliveWatchPostfix(Dodgeball __instance)
        {
            if (__instance.EIGLOMPGNNK || !__instance.BHOINJDFLLH) return;
            var victim = __instance.IOPHKOPICMO;
            if (victim == null) return;
            var outEvent = __instance.DodgeballPlayerOutEvent;
            if (outEvent == null) return;
            outEvent.Invoke(__instance.POMBIDPGIPB, victim, __instance.BGFMFPPMPLM);
        }

        [HarmonyPatch(typeof(Dodgeball), "EFNJNDLKHMH")]
        [HarmonyPrefix]
        static bool deferredOutAPrefix(Dodgeball __instance)
        {
            if (__instance.BHOINJDFLLH && __instance.IOPHKOPICMO != null)
                __instance.EIGLOMPGNNK = false;
            return false;
        }

        [HarmonyPatch(typeof(Dodgeball), "EMKPKKLGJOM")]
        [HarmonyPrefix]
        static bool deferredOutBPrefix(Dodgeball __instance)
        {
            if (__instance.BHOINJDFLLH && __instance.EIGLOMPGNNK && __instance.IOPHKOPICMO != null)
                __instance.EIGLOMPGNNK = false;
            return false;
        }
    }
}
