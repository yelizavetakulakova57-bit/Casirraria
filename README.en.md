# 🎰 Casirraria

[Русский](README.md) | **English**

A Terraria mod (tModLoader, Terraria 1.4.4) that adds five slot machines and a boss. Bet in-game coins, spin the reels, hit the jackpot.

| Crimson Fuss | Bony Slots |
|:-:|:-:|
| ![](Content/Systems/SlotFrames/CrimsonFrame.png) | ![](Content/Systems/SlotFrames/SkeletronFrame.png) |
| **Holy Zeus Machine** | **Lunar Slot Machine** |
| ![](Content/Systems/SlotFrames/HallowedFrame.png) | ![](Content/Systems/SlotFrames/LuminiteFrame.png) |

<p align="center"><b>Slot Machine</b><br><img src="Content/Systems/SlotFrames/FruitFrame.png" width="450"></p>

## Machines

| Machine | Temper | Winning spins | Recipe |
|---|---|:-:|---|
| Slot Machine | the classic from the first version | ~20% | 10 Iron or Lead Bars, 10 Wire |
| Crimson Fuss | small, but often | ~61% | 10 Crimtane or Demonite Bars, 10 of any Wood |
| Bony Slots | the golden mean | ~23% | 20 Bones, 15 Wire |
| Holy Zeus Machine | rarely, but well | ~16% | 10 Hallowed Bars, 15 Wire |
| Lunar Slot Machine | almost never, but then a mountain of coins | ~9% | 10 Luminite Bars, 15 Wire |

On average the themed machines return about 200% of the bet and the classic one about 173%: this casino is on the player's side.

## Mellboy, the boss

<p align="center"><img src=".github/mellboy.png" width="700"></p>

An early hardmode boss: a head in a cap with a money gun in one hand and a hookah in the other.

- **Summon:** a Stream Invite, made of 5 Casino Chips, 5 Gold or Platinum Bars, 3 Souls of Light and 3 Souls of Night at an Anvil. Chips sometimes come with a win on the slot machines.
- **First phase:** bursts of banknotes, clouds of steam, dashes.
- **Second phase:** he spins the reels and attacks with whatever lands: a rain of coins, lucky sevens or a ring of steam. V V V hits him instead.
- **Reward:** the Mellboy's Luck accessory, which makes jackpots about twice as frequent, chips and sometimes a Slot Machine.

## Rules

- 6 reels (5 on the classic machine), 3 rows, 5 lines: three straight and two zigzag.
- A run of equal symbols starting from the left reel wins: 3 or more in a row, or 2 or more on Crimson Fuss.
- Every themed machine has its own symbols, and each has the golden letter V among the rarest and most valuable ones: greetings from vatrushki_world.
- Auto spin: the Auto button keeps spinning until you turn it off or run out of coins.
- Bets go from 1 to 99 silver, gold or platinum coins. Right-clicking plus or minus changes the bet by 10.

## Installation

- [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3693216980): subscribe and enable the mod in the game.
- Or download `Casirraria.tmod` from [Releases](https://github.com/yelizavetakulakova57-bit/Casirraria/releases) and put it into `Documents/My Games/Terraria/tModLoader/Mods`.

What's new: [changelog.txt](changelog.txt).

## Building from source

1. Put the repository into `Documents/My Games/Terraria/tModLoader/ModSources/Casirraria`.
2. In the game: Workshop → Develop Mods → Build + Reload.

## Code

- `Content/Machines`: rules and odds. Independent of the game, so they can be tested separately.
- `Content/Systems`: the machine window, reels and coins.
- `Content/Items`, `Content/Tiles`: items and tiles.
- `Content/Mellboy`: the boss, his projectiles, voice and items.
- `Localization`: Russian and English texts.

Author: Vatrushki. Music and sounds belong to their authors. Terraria belongs to Re-Logic; this is an unofficial fan mod.
