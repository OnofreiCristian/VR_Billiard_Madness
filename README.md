# VR_Billiard_Madness
Local bars hate this one trick!


[Lab 4 homework](https://docs.google.com/document/d/1piOahs_ytPLMnKy0gdVYdzSpYwYHAnP8vEROz2fq0Us/edit?usp=sharing)

[Lab 5 homework](https://docs.google.com/document/d/1uQzS9Wt30iJg7r-76bo3VyhrUe2ACDtxCOq9vsssJgU/edit?usp=sharing)

Videos with progress: 
https://drive.google.com/drive/folders/1gQO8f-_DhD-tZj-8bTJ6SnLukchfNQTO?usp=sharing

Lab 7 progress - Modeled walls, floor, ceiling for constructing a play area in a modular way; Also modeled a functional, better billiard table with holes that's functional and can be used to play the game.

Implemented an inventory system. To add an item, we create its prefab and add it to a new InventoryItem asset. All that's left to do is to add it to the item list in InventoryUI, either dynamically or through the inspector (for starting items). 

InventoryItem - stores the item's name, icon and prefab
InventoryManager - spawns the clicked item at the SpawnPoint
InventoryUI - creates buttons dynamically and connects them to the Manager
ItemButton - button template

Lab 8/9 Progress - [Link to video with progress](https://drive.google.com/file/d/13bwfRjmdJhUrPO9eVhA9nstcvBY33onz/view?usp=sharing)
Modeled and added billiard balls that are to-scale with real ones;
Added hands as controllers with grip animations;
Attached the Inventory to the player's left hand - you can press X on the left controller or M on the keyboard to open the inventory and spawn it;
Added pocket logic that detects when a ball goes in, despawns it and gives score;

Lab 10 Progress - [Link to video](https://drive.google.com/file/d/1QIo4gSv1VOH5sxdZFpoB4Gp6MS-kuKyk/view?usp=sharing)
Improved pool cue VR grabbing and physics so the cue snaps directly to the hand's attach point and reliably registers fast swings (Continuous Dynamic collision detection); Added moody pool-hall lighting with an overhead table spotlight, colored accent lights, and post-processing bloom; Implemented an arcade combo scoring system (ScoreManager) with a visor-mounted World Space HUD showing total score, live style feed, and multipliers.

Lab 11 Progress - [Link to Video](https://drive.google.com/file/d/1rZLNjoD2DgTLafSPxWl4yePHVrucBDr4/view?usp=sharing)
Added respawn mechanic when balls hit the floor so they don't despawn / stay on the ground. Added new item, a gun with a laser that sends the balls flying.
