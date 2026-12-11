using System.Collections.Generic;
using HarmonyLib;
using Mirror;
using UnityEngine;

namespace UpgradeQueue.Patches
{
    /// <summary>
    /// Host side: votes for a player who hasn't picked on the end-of-wave upgrade screen.
    ///
    /// The vote only ends once every player has voted. The screen picks a random card when its own
    /// timer runs out, but that timer is long and runs in each player's own game, so an AFK, tabbed-out
    /// or frozen player holds everyone up. After <see cref="Plugin.AfkVoteSeconds"/> of real time the host
    /// casts the same random vote the screen would have, then lets the game resolve the vote as usual.
    /// </summary>
    [HarmonyPatch]
    internal static class AfkEndOfWaveVote
    {
        private static readonly AccessTools.FieldRef<NetworkHelper, bool> PhaseActive =
            AccessTools.FieldRefAccess<NetworkHelper, bool>("isEndOfWaveUpgradePhaseActive");

        private static readonly AccessTools.FieldRef<NetworkHelper, SyncDictionary<ulong, string>> Votes =
            AccessTools.FieldRefAccess<NetworkHelper, SyncDictionary<ulong, string>>("endOfWaveVotes");

        private static readonly AccessTools.FieldRef<NetworkHelper, HashSet<ulong>> Participants =
            AccessTools.FieldRefAccess<NetworkHelper, HashSet<ulong>>("endOfWavePhaseParticipants");

        private static float _phaseStartedAt = float.PositiveInfinity;
        private static List<string> _choices;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(NetworkHelper), nameof(NetworkHelper.StartEndOfWaveUpgradePhase))]
        private static void RecordStart(NetworkHelper __instance, List<string> _Choices)
        {
            if (!NetworkServer.active || !PhaseActive(__instance))
                return;
            _phaseStartedAt = Time.realtimeSinceStartup;
            _choices = _Choices != null ? new List<string>(_Choices) : null;
        }

        /// <summary>Called every frame from <see cref="Plugin"/>.</summary>
        internal static void Update()
        {
            if (!NetworkServer.active || Plugin.AfkVoteSeconds.Value <= 0f)
                return;
            var helper = NetworkHelper.Instance;
            if (helper == null || !PhaseActive(helper))
                return;
            if (Time.realtimeSinceStartup - _phaseStartedAt < Plugin.AfkVoteSeconds.Value)
                return;
            _phaseStartedAt = float.PositiveInfinity;

            if (_choices == null || _choices.Count == 0)
            {
                Plugin.Log.LogWarning("End-of-wave vote is waiting on a player, but the choices are unknown; can't vote for them");
                return;
            }

            var votes = Votes(helper);
            var voted = 0;
            foreach (var id in Participants(helper))
            {
                if (votes.ContainsKey(id))
                    continue;
                var choice = _choices[Random.Range(0, _choices.Count)];
                votes[id] = choice;
                voted++;
            }
            if (voted == 0)
                return;

            Plugin.Log.LogInfo($"End-of-wave vote: {voted} player(s) didn't pick within {Plugin.AfkVoteSeconds.Value:0}s; voted at random for them");
            helper.CheckEndOfWaveCompletion();
        }
    }
}
