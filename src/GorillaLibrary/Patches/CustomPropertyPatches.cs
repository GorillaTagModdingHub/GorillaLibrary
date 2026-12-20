using HarmonyLib;
using ExitGames.Client.Photon;
using Photon.Realtime;

namespace GorillaLibrary.Patches
{
    [HarmonyPatch(typeof(Player)), HarmonyPriority(Priority.First), HarmonyWrapSafe]
    internal class CustomPropertyPatches
    {
        [HarmonyPatch("CustomProperties", MethodType.Setter)]
        public static bool SetterPatch(ref Hashtable value) => MethodPatch(ref value);

        [HarmonyPatch("SetCustomProperties", MethodType.Normal)]
        public static bool MethodPatch(ref Hashtable propertiesToSet)
        {
            foreach (var prop in propertiesToSet)
            {
                string key = (string)prop.Key;
                if (key != "didTutorial")
                {
                    Plugin.Logger.LogWarning("Cannot set property that isn't implemented by the game");
                    Plugin.Logger.LogInfo($"Relevant property: {key}");
                    return false;
                }
            }

            return true;
        }
    }
}
