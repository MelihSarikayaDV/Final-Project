# \# Leave At The Door

# 

# \*\*Figma Board:\*\* https://www.figma.com/design/BnwnVLbZXsRbM4lHLgWMTO/Untitled?node-id=0-1\&t=rTq9YW3mcNjP940n-1

# 

# \---

# 

# \## 1. Game Overview

# \*\*Leave At The Door\*\* is a first-person psychological horror game set in a dimly lit apartment building. You play as a late-night courier starting at the building's entrance, tasked with delivering packages to different apartments while avoiding strange threats in the hallways.

# 

# \## 2. Core Gameplay Loop

# 1\. Check the delivery label to see which apartment number needs the next package.

# 2\. Walk through the dark corridors and stairs to find the right door.

# 3\. Leave the package at the door and head back or move to the next delivery.

# 4\. Survive the shift until all deliveries are done, or fail if you get caught.

# 

# \## 3. Target Experience \& Atmosphere

# \- \*\*Genre:\*\* First-Person Horror / Delivery Simulation

# \- \*\*Atmosphere:\*\* Claustrophobic hallways, flickering lights, footsteps behind doors, and minimal UI so the screen stays focused on the environment.

# 

# \## 4. Screen Flow

# \- \*\*Splash -> Main Menu:\*\* Loads into the main menu after startup.

# \- \*\*Main Menu -> Game HUD:\*\* Clicking \*\*Play\*\* starts the delivery shift.

# \- \*\*Main Menu -> Settings:\*\* Opens audio and mouse sensitivity settings (\*\*Back\*\* returns to Main Menu).

# \- \*\*Main Menu -> Quit:\*\* Closes the game.

# \- \*\*Game HUD <-> Pause:\*\* Pressing `Esc` pauses the game (\*\*Resume\*\* continues, \*\*Settings\*\* opens options, \*\*Main Menu\*\* exits the run).

# \- \*\*Game HUD -> Game Over / Win:\*\* Completing all deliveries opens the \*\*Win\*\* screen; getting caught opens \*\*Game Over\*\* (both allow \*\*Retry\*\* or returning to \*\*Main Menu\*\*).

# 

# \## 5. Screens (6 Total)

# 1\. \*\*Splash:\*\* Dark background with the game title and a simple loading indicator.

# 2\. \*\*Main Menu:\*\* Title with a slow breathing animation, plus \*\*Play\*\*, \*\*Settings\*\*, and \*\*Quit\*\* buttons with click punch feedback.

# 3\. \*\*Settings:\*\* Master/SFX volume sliders, mouse sensitivity slider, and a \*\*Back\*\* button.

# 4\. \*\*Game HUD:\*\* Minimal corner UI showing current target apartment (e.g., \*Apt 4B\*), delivery counter, stamina bar, and interaction prompt (\*\[E] Leave Package\*).

# 5\. \*\*Pause:\*\* Dimmed overlay with \*\*Resume\*\*, \*\*Settings\*\*, and \*\*Main Menu\*\* buttons.

# 6\. \*\*Game Over / Win:\*\* Displays the run result (\*Shift Complete\* or \*You Didn't Make It Out\*), completed deliveries count, \*\*Retry\*\*, and \*\*Main Menu\*\* buttons.

# 

# \## 6. Visual \& Audio Direction

# \- \*\*Color Palette:\*\* Deep charcoal (`#0E0F12`), dark slate panels (`#181B20`), warm amber highlights (`#E09F3E`), crimson alert (`#B8332A`), and off-white text (`#EAE6DF`).

# \- \*\*Typography:\*\* Clean geometric sans-serif via TextMeshPro.

# \- \*\*Audio:\*\* Subtle building ambience, heavy footsteps, door knocks, and crisp UI click sounds.

# 

# \## 7. Project Structure (Unity)

# \- `Assets/Scenes/` — `Splash`, `MainMenu`, `Game`

# \- `Assets/Scripts/` — One C# script per class using `PascalCase`

# \- `Assets/Art/UI/` — UI sprites (`UI\_Button\_\*`, `UI\_Panel\_\*`, `UI\_Icon\_\*`)

# \- `Assets/Fonts/` — Font files and TMP Font Assets

# \- `Assets/Prefabs/` — Reusable UI elements

# \- `Assets/Audio/` — Sound effects and ambient loops

# 

