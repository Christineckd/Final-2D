# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
The problem I had during this Milestone is that my cat keep falling though the ground. I had the Collider 2D on both of them but it still did not work. At last I add a Rigid body to my ground and that did the trick. Also, I had some problem after I build my project.By following the instructions in week10 pre-learning, I changed the size of Game window to 960*600pix. This make my export too big for itch. I don't want to build the game again so I gange the window size in itch instead.

### Milestone 2
The issue I encountered this time was that the score in the UI was consistently displaying incorrectly. Instead of showing the actual numerical value, it displayed the variable name itself within the UI. This happened because the script couldn't locate the corresponding variable in another script. The solution is to add [SerializeField] private HUD _hud; to the member variables section; this allows the current class to access variables defined within the HUD script.

## Playtesting Reports
### Milestone 1
#### Report 1
Really impressive work! I love the game surrounding you, it's so cute. The only problem I find for game play is that the bubble disappear after hitting the wall for a second time. Otherwise, It's wonderful!
#### Report 2
Really well done game, every thing is set up well and both the Timer and UI is working. However, the tick on the donut object hasn't ever been gone, that might be a bug you need to fix.

### Milestone 2
#### Report 1
I really like how your project turned out! The bubble mechanics work perfectly. However, there's a noticeable issue with the UI: after a game ends, it only displays numbers without any labels for "common," "uncommon," or "rare," which makes it a bit confusing to figure out exactly what I've earned.

#### Report 2
A very complete project! The bubbles move perfectly smoothly. The only potential issue I encountered was a slight tilt when I first started the game, but it corrected itself afterward! Nothing major!

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)