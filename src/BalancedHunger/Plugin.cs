using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Photon.Pun;

namespace BalancedHunger;

[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    private const int TARGET_PLAYER_COUNT = 4;

    internal static ManualLogSource Log { get; private set; } = null!;

    private void Awake()
    {
        Log = Logger;

        Harmony harmony = new("NachoToast.BalancedHunger");

        harmony.Patch(
            original: AccessTools.PropertyGetter(
                type: typeof(Ascents),
                name: nameof(Ascents.hungerRateMultiplier)),
            postfix: new HarmonyMethod(
                methodType: typeof(Plugin),
                methodName: nameof(GetHungerRateMultiplier_Postfix)));
    }

    private static void GetHungerRateMultiplier_Postfix(ref float __result)
    {
        int playerCount = PhotonNetwork.PlayerList.Length;

#if DEBUG
        float old = __result;
#endif

	if (playerCount <= 4)
	{
		return;
	}
	__result *= ((playerCount <= 8) ? (1f / ((float)playerCount * 0.25f)) : (4f / (float)playerCount));

#if DEBUG
        Log.LogInfo($"[Balanced Hunger] Changed from {old:F3} to {__result:F3}");
#endif
    }
}
