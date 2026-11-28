# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. A technical problem I had with making my game was with the animations and getting the hud where the objects check after kicking show. At first I was confused with how to add animations. To fix this I checked animator and the sprite character prefab and I would add the cats different animations and wire them such as having Idle to Walk while setting the conditions. I made the parameters by making isGrounded a bool and is true so the cat is grounded. For kick I set it as a trigger so when space is clicked, the kick happens. 

 My second issue came with the hud since at first it would only show the beer 1 object and it stayed as checked. To fix this I checked on ChecklistItemUi to set the checkImage.sprite and checkImage.color so when an item is kicked, it reveals the checkmark. For my hud I wanted beer 1 and mushroom 1 to be checked off so originally only beer 1 popped up. To fix this I went on Hud.cs to set a newList<ChecklistItemUi> so both items would show. 
 
 https://pearl-carp.itch.io/milestone-1-2d

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)