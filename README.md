# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. A technical problem I had with making my game was with the animations and getting the hud where the objects check after kicking show. At first I was confused with how to add animations. To fix this I checked animator and the sprite character prefab and I would add the cats different animations and wire them such as having Idle to Walk while setting the conditions. I made the parameters by making isGrounded a bool and is true so the cat is grounded. For kick I set it as a trigger so when space is clicked, the kick happens. 

 My second issue came with the hud since at first it would only show the beer 1 object and it stayed as checked. To fix this I checked on ChecklistItemUi to set the checkImage.sprite and checkImage.color so when an item is kicked, it reveals the checkmark. For my hud I wanted beer 1 and mushroom 1 to be checked off so originally only beer 1 popped up. To fix this I went on Hud.cs to set a newList<ChecklistItemUi> so both items would show. Overall my main concerns involved the hud and animations but I reviewed all the codes first before checking the animator for issues such as if I checked has exit time on something like Cat-Idle to Cat-Walk. I then checked gamecontroller in the hierarchy to make sure the required items are there.
 
 https://pearl-carp.itch.io/milestone-1-2d

### Milestone 2
Two technical problems I had this week was the explosion sound wouldn't play when an object was destroyed and issues of overlapping when it came to adding the UI where it shows the points of each item rarity kicked. When figuring out why the explosion sound wouldn't play when kicking an object I checked kickable.cs and noticed that Explode() didn't call TriggerExplosion() before the object was destroyed. I also didn't set the correct volume which I adjusted to 1 which then meant the audio would play clearly when an object was destroyed and that the audio plays when the object is kicked. For the points UI, I had an issue where Common,Uncommon and Rare wouldn't appear on the screen preoperly. To fix this I checked their rect transforms and changed the values so that they would properly show rather than the text appearing outside the game. 

https://pearl-carp.itch.io/final-milestone-2-2d

## Playtesting Reports
### Milestone 1
#### Report 1
Playtested Brennan Royle's Game: Hello, The  environment in your game looks good and I was able to put the items in the ball. The main problem I noticed is that at one point I fell off the map and my final score didn't show up at the end.

#### Report 2
Playtested Discord Username Muphone's game:Hello, the hud on the right corner tracks everything I kicked but I did have some trouble with two platforms where I couldn't jump onto them or the items in the game blocked me from jumping up.

### Milestone 2
#### Report 1
Platested Discord User Chezz's game: I played your game and I think everything works properly and that the UI where it shows the points, timer, and objects checked run smoothly. The environment looks great too and I didn't run into any issues when playing the game.

#### Report 2
Playtested Discord User Samuel Jia's Game:The game worked smoothly for me and I didn't have any major issues. I do like how for your checklist you use the squares to check items off instead of using something like an actual check which makes your game unique.  One small issue I had was that a game object would stay floating once but during another game it didn't.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)