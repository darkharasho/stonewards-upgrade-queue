using System.Collections.Generic;
using HarmonyLib;
using Mirror;
using UnityEngine;

namespace UpgradeQueue.Patches
{
    /// <summary>
    /// Host side: ends a level-up phase that some player never answered.
    ///
    /// The server keeps the session blocked in RogueUpgrade until every participant reports a pick, and
    /// queued upgrades can't open while it's blocked. If one player's game never reports (an older or
    /// missing mod, a draft lost to a closing menu, a dropped message), everyone is stuck until that player
    /// picks or leaves. The vanilla screen auto-picks after 10 seconds, so a phase still running after
    /// <see cref="Timeout"/> seconds of real time has a player who isn't going to answer. The host then
    /// counts the missing players as done and lets the game complete the phase as usual.
    /// </summary>
    [HarmonyPatch]
    internal static class StuckPhaseWatchdog
    {
        private const float Timeout = 20f;

        private static readonly AccessTools.FieldRef<NetworkHelper, bool> PhaseActive =
            AccessTools.FieldRefAccess<NetworkHelper, bool>("isRogueUpgradePhaseActive");

        private static readonly AccessTools.FieldRef<NetworkHelper, List<ulong>> Answered =
            AccessTools.FieldRefAccess<NetworkHelper, List<ulong>>("playersID");

        private static readonly AccessTools.FieldRef<NetworkHelper, HashSet<ulong>> Participants =
            AccessTools.FieldRefAccess<NetworkHelper, HashSet<ulong>>("roguePhaseParticipants");

        private static float _phaseStartedAt = float.NegativeInfinity;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(NetworkHelper), nameof(NetworkHelper.StartRogueUpgradePhase))]
        private static void RecordStart(NetworkHelper __instance)
        {
            if (NetworkServer.active && PhaseActive(__instance))
                _phaseStartedAt = Time.realtimeSinceStartup;
        }

        /// <summary>Called every frame from <see cref="Plugin"/>.</summary>
        internal static void Update()
        {
            if (!NetworkServer.active)
                return;
            var helper = NetworkHelper.Instance;
            if (helper == null || !PhaseActive(helper))
                return;
            if (Time.realtimeSinceStartup - _phaseStartedAt < Timeout)
                return;

            var participants = Participants(helper);
            var answered = Answered(helper);
            Plugin.Log.LogWarning(
                $"Upgrade phase stuck for {Timeout:0}s ({answered.Count}/{participants.Count} players answered); ending it");
            _phaseStartedAt = Time.realtimeSinceStartup;

            if (participants.Count == 0)
            {
                // Everyone left mid-phase; the game's completion check never passes with no players.
                PhaseActive(helper) = false;
                helper.NetworkblockingState = NetworkHelper.BlockingState.None;
                return;
            }

            foreach (var id in participants)
            {
                if (!answered.Contains(id))
                    answered.Add(id);
            }
            helper.CheckRogueUpgradeCompletion();
        }
    }
}
