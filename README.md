# Lanterns of Halewick

*A game by Brian Fu*

An Octopath-inspired 2.5D action RPG made in Unity: pixel-art characters in a lit 3D world, real-time fights, and a harbour town with trouble in its woods.

![The harbour at dusk](docs/harbour-dusk.jpg)

| Midday in Port Halewick | Evening in Cinderhearth |
| --- | --- |
| ![The harbour steps by day](docs/town-day.jpg) | ![The fire square in the snow](docs/cinderhearth.jpg) |

| A lane in Applewick | The spring at Amberwell |
| --- | --- |
| ![Applewick](docs/applewick.jpg) | ![Amberwell](docs/amberwell.jpg) |

| Heronwade, on its stilts | Rain over the harbour |
| --- | --- |
| ![Heronwade, on its stilts in the marsh](docs/heronwade.jpg) | ![The harbour steps on a wet night](docs/harbour-rain.jpg) |

| The Tanglewood | The Red Stair |
| --- | --- |
| ![Giant toadstools over a forest path](docs/tanglewood.jpg) | ![The guardian before the locked city](docs/red-stair.jpg) |

| The Long Strand | Hollin Point |
| --- | --- |
| ![Something large on the shingle](docs/long-strand.jpg) | ![The boatyard at the end of the road](docs/hollin-point.jpg) |

## What's in it

- Real-time combat: attack, dodge, four skills per hero, elemental weaknesses, guards to break, and swapping between party members mid-fight
- Thirteen families of weapons, from great swords and spears to tomes, hand bells and throwing knives. Each has its own chain of attacks, a heavy blow you gather by holding the button, and a quick one straight out of a roll. Smiths make the one you like stronger, with gold and the trophies foes leave behind
- Every weapon family has its own sounds, and every monster its own voice: when it sees you, strikes, is hurt and falls
- A talent tree for every hero: three paths of upgrades, each ending in a new ability with its own animation, twelve in all
- Sixteen bosses, each with moves of its own and a second half that is fought another way, and counters for dodging at the last moment
- After the story, eleven of them leave shadows to fight again, always as strong as you are, at three depths
- Eleven outdoor areas and nineteen interiors, with a main town, a hamlet outside its walls, four walled towns and a village on stilts, each with its own look
- Four lands off the main road, each with its own story, its own trick and a reward that changes how you fight:
  - **The Tanglewood**, where the goblins who walked out on their king keep bees. Throw honey to lure beasts into the brambles
  - **The Long Strand**, a beach with a wreck, a drowned chapel and an empty lamp house. Ring the tide bells to move the sea
  - **The Red Stair**, a locked city that is all steps. Turn bronze mirrors to carry sunlight into the dark
  - **Hollin Point**, the way home, after the story is over. Carry the light from post to post through the dark
- A rowing boat you can steer across the bay, with floating salvage to find and a lighthouse island to explore
- A main story told in chapters, about seven lights that keep the dark off Halewick, with side quests and party members who join along the way
- A first hour that teaches as you play: one hint at a time, a straw man to practise on, and a How to play page to look things up in
- Every region has its own monsters, townspeople, plants and battle music
- Stone waylights to travel between, once you have found them
- Controller support, keys you can change, larger speech and other danger colours, three save slots
- Plenty that is not a quest: enemy camps, nests, standing-stone trials and stranded travellers, wayside shrines, torn maps and buried boxes, notice boards with daily hunting work
- Pastimes: fishing (22 kinds), cooking over open fires, foraging, archery, tavern dice and street musicians, all kept in a journal
- Things that happen on the way: children who want a game of hide and seek, pickpockets to chase through the streets, a packman on the country roads, and twelve named beasts that turn up when the birds go quiet
- Champions with traits, night-only creatures, and enemies that burrow, leap, blink, lob, split and call for help
- Birds, hares, frogs and crabs that scatter as you come near, dogs, cats and farm animals you can pet, and townsfolk, children, night watch and travellers going about their day
- A day and night cycle, and weather that passes over: rain in the green lands and thick snow in the mountains. People go indoors, birds go quiet and fish bite sooner
- One look for everything: people, beasts, buildings and spells brought to one scale, and close to one dot size and outline, with the townspeople as the measure
- Miniature-style picture: long lens, depth blur, sunbeams, drifting cloud and leaf shadows, lamp halos
- Shops, equipment, bestiary, settings and saving
- Runs on Windows, Linux and Mac, with picture settings that reach down to laptops without a graphics card of their own
- Automated play tests that walk every map, finish the story and measure fight balance

## What's not in it

This repository holds the code, the maps generated by code, and the openly licensed art. **It does not run on its own.** These are left out because their licences don't allow sharing them:

| Missing | Where it comes from |
| --- | --- |
| `Assets/Top-Down city` | [Top-Down City](https://assetstore.unity.com/packages/3d/environments/fantasy/top-down-city-13757) by Manufactura K4 (paid) |
| `Assets/Scenes/game.unity` | The town, built on that pack's demo scene |
| Footstep sounds, skyboxes | Free Unity Asset Store packs |

## Code

Unity **2022.3.62f3**, built-in render pipeline.

| Path | Contents |
| --- | --- |
| `Assets/RPG/Scripts` | The game. `GameData.cs` holds every item, enemy, skill, quest and character |
| `Assets/RPG/Scripts/Armoury.cs`, `Arms.cs` | The families of weapons: their numbers, items and words, and how they move (pictures and sounds: `Tools/make_arms_art.py`, `Tools/make_fight_sounds.py`) |
| `Assets/RPG/Scripts/Talents.cs`, `Arts.cs` | The talent trees, and the abilities at the end of them |
| `Tools/make_battle_art.py` | Draws the battle poses and every move effect |
| `Tools/unify_sprites.py`, `match_pixels.py` | Bring monsters, animals and critters closer to the dot size, outline and colours of the townspeople, from the pictures in `Tools/originals` |
| `Assets/RPG/Editor/Painted.cs` | Swaps the bought ground, stonework and boulders for painted ones that fit the rest |
| `Assets/RPG/Editor/WorldBuilder.cs` | Generates the town, forest, lighting, people and walkable areas |
| `Assets/RPG/Editor/Wild.cs`, `Dress.cs` | Generate the other areas, and the flowers, market goods and bunting |
| `Assets/RPG/Editor/Interiors.cs`, `Decor.cs` | Generate the rooms: patterned walls and floors, furniture, window light and shade |
| `Assets/RPG/Editor/Outskirts.cs`, `Gates.cs` | Generate the land outside the harbour town, and the gatehouses and homesteads |
| `Assets/RPG/Editor/Isle.cs`, `Fill.cs` | Generate the lighthouse island and sea finds, and the set pieces and far hills in every area |
| `Assets/RPG/Editor/Dune.cs` | Generates the desert: mudbrick houses, the spring and its channels, the caravanserai |
| `Assets/RPG/Editor/Fen.cs`, `Marsh.cs` | Generate the marsh: the causeway, the boardwalks and stilt houses, the reed hall, boats and water plants |
| `Assets/RPG/Scripts/Land.cs`, `Assets/RPG/Editor/Plots.cs` | What a new land brings with it: people, beasts, quests and lessons, and its shape. One file of each for every land (`LandStrand.cs`, `Strand.cs`, ...) |
| `Assets/RPG/Editor/Native.cs`, `Assets/RPG/Scripts/FolkData.cs` | The plants, and the townspeople, that belong to each region |
| `Assets/RPG/Editor/Ports.cs` | Builds the Windows, Linux and Mac versions |
| `Assets/RPG/Editor/Village.cs` | Builds the village houses from kit parts |
| `Assets/RPG/Editor/Plans.cs`, `Township.cs`, `Port.cs` | The town plans, and the code that turns them into streets, walls, a harbour and gardens. [How they were planned](docs/towns.md) |
| `tools/towns` | Draws the town plans to scale |
| `Assets/RPG/Editor/Life.cs` | Places the camps, shrines, fishing spots, notice boards and everything else there is to come across |
| `Assets/RPG/Editor/PlayTest.cs`, `LifeTest.cs` | Automated play tests |

## History

The game began in August 2023 as **Project Horizon**, a narrative exploration game. Its systems were reworked at TAMUhack 2025 ([team archive](https://github.com/jiacheng-fu/financial-quest-prototype)), and the project was then rebuilt as this RPG. The original scripts are in [docs/project-horizon](docs/project-horizon).

## Credits

Art and audio credits and licences are in [CREDITS.txt](CREDITS.txt).
