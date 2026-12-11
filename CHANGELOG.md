# Changelog

## 0.1.12

- The open-queue hotkey now works while another level-up is waiting on other players. Before, it did nothing until everyone had picked. It still waits for the end-of-wave vote and the end screen.
- New host option, `AfkVoteSeconds` (default 10): if a player hasn't voted on the end-of-wave upgrade screen by then, the host votes for them at random, as the screen does when its own (much longer) timer runs out. An AFK or tabbed-out player no longer holds everyone up. Set it to 0 to turn it off. Only the host needs it.

## 0.1.11

- If a player's game never answers a level-up, nobody can open their queued upgrades until that player picks or leaves. Now the host ends a level-up that's been waiting for over 20 seconds, so the queue opens again. The normal upgrade screen picks on its own after 10 seconds, so nobody gets cut off. Only the host needs this version.

## 0.1.10

- Fixed for Stonewards 0.4.4: the mod loads again (the game replaced its Steam lobby class, which the mod used to restore your queue when you rejoin a run).

## 0.1.9

- The open-queue hotkey now works while you're moving or holding other keys. Before, pressing it while holding W, Shift or any other key did nothing.
- When a queued upgrade can't open yet, the log now says why.

## 0.1.8

- The `IdlePing` reminder now pulses every 1.5 seconds instead of every 4, and is a little brighter, so it reads as a steady pulse rather than an occasional flicker.

## 0.1.7

- Fixed upgrade cards showing old stat values, such as `20.2x > 20.5x` twice in a row, when you picked the same upgrade again while going through the queue in multiplayer. The cards and stats panel now update once the host applies your previous pick.

## 0.1.6

- New `IdlePing` setting, on by default: while upgrades are queued, a faint ping repeats around the counter every few seconds as a reminder. Turn it off in the HUD settings.

## 0.1.5

- Queued upgrades now survive a crash or disconnect. When you rejoin the same run, they come back with the choices you had rolled. The queue is saved to `BepInEx/config/UpgradeQueue.rejoin.txt` and is only restored if it matches the run you rejoined.

## 0.1.4

- Fixed losing control of your character when the end-of-wave upgrade vote opened while a queued upgrade was on screen. The queued upgrade now closes first: a pick you already made is applied, otherwise it goes back in the queue with the same choices.

## 0.1.3

- Closing a queued upgrade without picking keeps its choices, so reopening it is no longer a free reroll.

## 0.1.2

- `PingIntensity` setting (0.25–2) scales how far, bright and thick the level-up ping is.

## 0.1.1

- Queued upgrades open one after another until the queue is empty (`PickAllInARow`, on by default).
- Pressing the open key before picking closes the screen and keeps the upgrade queued.
- The counter gives a sonar ping when a new level-up is queued (`PingOnLevelUp`).

## 0.1.0

- Level-up upgrade popups are queued instead of opening, without holding up the upgrade phase for other players.
- Open queued upgrades with a rebindable hotkey (default `U`), or a button while the inventory is open.
- HUD counter of queued upgrades, with configurable corner.
- Optional pause while picking in single player.
- The queue is cleared when a run starts or ends.
