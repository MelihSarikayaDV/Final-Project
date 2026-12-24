# Leave At The Door

> A night-shift courier memory game: remember where the doors are, then deliver before the timer runs out.

Name: Melih Sarıkaya · Student No: 240404027 · GitHub: MelihSarikayaDV
Unity version: 6000.6.8f1
Figma board: https://www.figma.com/design/BnwnVLbZXsRbM4lHLgWMTO/Untitled?node-id=0-1&t=rTq9YW3mcNjP940n-1
Gameplay video: `Video/Melih-Sarikaya-Gameplay.mp4`

## 1. Concept
You are a late-night courier in a dim apartment building. Each round names two apartments (rounds 1–2) or three (rounds 3–4). The door numbers show for six seconds and then hide, and you deliver to those doors from memory. Clear four rounds to finish your shift without losing all three lives.

## 2. Core Mechanic
- **The player:** studies the 3 × 3 door grid for 6 seconds, then clicks the ordered doors, left to right on the order card, after the numbers hide. A wrong door shows its number for a moment. Numbers are shuffled every round.
- **Win when:** all 4 rounds (10 deliveries) are done.
- **Lose when:** lives reach 0. A wrong door or an expired round timer costs one life; after a timeout the round restarts with new numbers.
- The delivery timer is 20 seconds in round 1 and gets 2 s shorter each round, down to 14 s. Time left over is added to the score.

## 3. Controls
| Key / Input | Action |
|---|---|
| Left mouse click | Choose a door, press buttons |
| ESC | Pause / resume, close Settings |
| F4 | Switch between full screen and a 4:3 window (build only) |

## 4. UI Vision
- **Feel:** dark and tense, with quick, snappy feedback.
- **Inspirations:** *Papers, Please* (one clear order to check against the world), *Five Nights at Freddy's* (time pressure in a dim place), *Firewatch* (flat warm colours and clean type).
- **At a glance:** the order card shows the round and its orders (done in green, next in amber), the bottom bar shows remaining time, hearts show lives, and the top-right card shows score and progress.

## 5. Style Guide
| Item | Value |
|---|---|
| Font | Space Grotesk (Bold for titles, Regular for body), Caveat (handwritten title note), Special Elite (typewriter, buttons and subtitle) |
| Colours | `#0E0F12` background, `#181B20` panels, `#E09F3E` buttons and highlights, `#B8332A` alerts, `#EAE6DF` text |
| Button style | Small rounded corners, 9-sliced. Primary is amber with dark text, secondary is dark slate with light text |
| Reference resolution | 1920 × 1080, Match 0.5 |

## 6. Project Structure
```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Fonts/
  Prefabs/
  Audio/
  Plugins/   DOTween
Video/       Melih-Sarikaya-Gameplay.mp4
```
- **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Icon_Heart.png`, `PauseMenu.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Title, Play, Settings, Quit | Game Play, Settings | Done |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game Play | Order, score, delivery count, time, lives, Pause button | Pause, Game Over / Win | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game Play, Settings, Main Menu | Done |
| 6 | Game Over / Win | Result, score, deliveries, Restart, Main Menu | Game Play, Main Menu | Done |

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | All buttons | Hover grow, punch scale | Hover / click | DOScale, DOPunchScale | Done |
| 2 | Delivery note title | Slapped on and breathing slowly; an eye peeks through the peephole "o" | On open, then every few seconds | Sequence + DOScale + DOPunchScale | Done |
| 3 | Splash | Door appears, parcel drops, note is slapped on; door creaks open while the bar fills, then slams | Scene start | Sequence + DOAnchorPos, DOFade, DOFillAmount, DOPunchScale, DOShakeAnchorPos | Done |
| 4 | Scene changes | Fade in and out | Load scene | DOFade | Done |
| 5 | Settings, Pause | Pop in, faster close | Open / close | DOScale, DOFade | Done |
| 6 | Order card, score, door count, volume value | Pop | Value changes | DOPunchScale | Done |
| 7 | Wrong door | Shake and red flash | Wrong click | DOShakeAnchorPos, DOColor | Done |
| 8 | Hearts | Shrink away | Life lost | DOScale | Done |
| 9 | Game Over / Win | Scale in, fade, score count-up | Game ends | DOScale, DOFade, DOVirtual.Int | Done |

## 9. Playtest
- **Tester:** Enes Taha
- **What confused them:** Nothing specific was noted.
- **What they liked:** The background image and the opening animation.
- **What I changed after the test:** Based on his feedback, I replaced the simple breathing "Leave At The Door" title with the animated delivery note (slapped on, breathing, an eye in the peephole).

## 10. AI Use
Claude Code helped with the code, scenes, UI sprites, sounds, Figma board, README and the 4:3 part of the video.

## 11. Credits & Licences
| Asset | Source | Licence |
|---|---|---|
| Caveat font (title note) | https://github.com/google/fonts/tree/main/ofl/caveat | SIL Open Font License 1.1 |
| Special Elite font (buttons, subtitle) | https://github.com/google/fonts/tree/main/apache/specialelite | Apache License 2.0 |
| Space Grotesk font | https://github.com/floriankarsten/space-grotesk | SIL Open Font License 1.1 |
| DOTween 1.3.045 | https://dotween.demigiant.com | https://dotween.demigiant.com/license.php |
| Corridor background (`UI_Background_Corridor.jpg`) | Downloaded from the internet, original source not recorded | Unknown |
| UI sprites and audio | Generated for this project | Own work with AI assistance |
