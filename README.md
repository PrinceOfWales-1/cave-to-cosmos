# Cave to Cosmos

**A pixel-art idle world for a vertical monitor.** Put it on your portrait second screen and watch six small tribes grow from the Stone Age to wars between the stars. It plays itself. Free, for Windows.

### [Download CaveToCosmos.exe](https://github.com/PrinceOfWales-1/cave-to-cosmos/releases/latest/download/CaveToCosmos.exe)

<p>
<img src="screenshots/bronze-age.png" width="32%" alt="Bronze Age: six small capitals above a map of the world, on a vertical monitor">
<img src="screenshots/steam-age.png" width="32%" alt="Age of Steam: factories, trains and several wars at night">
<img src="screenshots/star-wars.png" width="32%" alt="Stellar Age: rival empires hold the stars while a giant ship is built">
</p>

## What you see

The picture is one tall slice of a world, made for a 1080 x 1920 portrait screen:

- **The stars.** Cave people name the constellations. Centuries later their descendants settle and fight over the same stars.
- **Six capitals.** They rebuild themselves through 12 ages, with sieges, riots, funerals, festivals, wonders and rocket launches.
- **The world map.** Borders, trade, armies, rivers and roaming beasts.
- **The chronicle.** A running account of what just happened and whose fault it was.
- **The soil.** Lost objects sink into layers. You can click on them.

## What is simulated

- **An economy** of 11 goods, with supply, demand, trade, companies, bubbles and shortages.
- **Wars** with causes, generals, sieges, peace terms, nuclear weapons and star fleets.
- **Royal families** with inherited faces and traits, marriages, plots and different laws of succession.
- **Science, faiths, prophecies, plagues, climate** and one ginger cat that never seems to die.

When a people finish the Worldseed, a ship big enough for everyone, history starts again on a new planet that remembers the old one.

## Pages to read

Every coloured name is a link. There are 11 main pages, including a newspaper that changes with the age, clickable family trees, a chart of who held power and when, and a museum.

<p>
<img src="screenshots/family-tree.png" width="32%" alt="A ruler's page with a clickable family tree">
<img src="screenshots/realms.png" width="32%" alt="A chart of which realm held power through history">
</p>

## Running it

1. Download `CaveToCosmos.exe` and put it in a folder of its own. It keeps its save file beside it.
2. Double-click it. It fills the first portrait monitor it finds. Without one, it opens in a tall window.

At normal speed it takes about an hour to reach the stars. The world is saved when you close it, and some years pass while you are away.

It needs 64-bit Windows 10 or 11 and a graphics card with OpenGL 4.5. The program is not signed, so Windows may warn you the first time you open it. It has been tested on one Windows 11 PC with a 1080 x 1920 monitor at 60 Hz.

| Key | What it does |
| --- | --- |
| Space | Pause |
| Up, Down | Faster, slower |
| 1 to 5 | Speed x1, x2, x4, x8, x20 |
| M | Back to the map |
| Backspace | Previous page |
| T | Tour: turns the pages by itself |
| L | Glow on or off |
| F | Drawing statistics |
| N, twice | Start a new world |
| H | Help |
| Esc | Save and close |

## Building it

You need Git Bash and a recent .NET SDK. There are no other dependencies.

```
bash build.sh app
```

Made with [Claude Code](https://claude.com/claude-code).
