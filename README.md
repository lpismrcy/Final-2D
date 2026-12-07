# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
The first big bug I faced in this game was implementing the movement sysetem, more specifically it adding in the jump. When I first added in the jump, the player would continually keep floating into space. At first I thought this was the Unity Physics system proppeling the player as of result of overlapping hitboxes, but when I adjusted the player position, the issue continued. I messed around with changing the Rigidbody2d type between dynamic, static and kinetic, but this did not solve this. I found the issue was that I had a semicolon after my if statement that detected if the jump button was pressed, which always activates it. At this point in time the jump was working on a translate system, so it just moved the player into the sky endlessly. After removing the semicolon the jump still felt off so I changed the jump to work with _rigidbody,velocity, whcih gave the player the proper floaty feeling required for this platformer. 

### Milestone 2
A simple issue that I faced while working on milestone 2 was an issue with my tilemaps. What I had decided to do was use two main tilemaps for the game, one for the background, and one for the walls/platforms. What would seperate the two would be the use of a tilemap collider in walls/platfrom tilemap. After playtesting everything seemed to be going well, until I would press the play again button, and then the background tilemap would appear in front of the forground tilemap. I thought this could be a simple issue that could be fixed by setting inspector layer in front of one another. So what I did was create 2 layers, one for the forground and one for the background, yet this did not work. I was confused as to why this was not working, but I soon found the issue. Instead of adjusting the layers in the inspectoer, I needed to edit the layer in the tilemap renderer. This solved the issue by making the platforms/walls alway appear in front of the background istead of 50% of the time.

## Playtesting Reports
### Milestone 1
#### Report 1
To Theo: Overall the game is quite nice with good attention to polish, this is most obviously seen in the decoration, but can even be seen in the countdown rounding to the nearest interger. Some areas for improvements would be adding in more feedback for when the player jumps, and also it can be quite jarring as the items sometimes just disappear. The decoration is extremely nice but sometimes can be confused for the platform. Overall, the game is constructed throughly but could use a bit more polish to greatly imrove player experiance.

#### Report 2
Hello Sam, overall the game seems pretty put together and the decoration is pretty unique.  Some areas for improvement would be player feedback for the jump, the movement itself feels nice, but it lacks a visual response. Also when items are kicked they don't disappear, but you can't kick them anymore. Also the bacon hitbox is kind of big, but honestly it was funny so I don't mind. Overall the game is pretty put together and enjoyable.

### Milestone 2
#### Report 1
Hello Christine, my first impression of the game is that it is absolutely beautiful. Your detailing and decoration looks really nice. I know someone has already mentioned it but the lighting effects are really nice. Anyway the game feels good for the most part but could use some fine tweaking. The movement is a little too floaty in my opinion, and the kicks a little weak. Overall the game is all there a fun to play, but with some tweaks would make it even better.

#### Report 2
Hello Nathaniel, overall the game feels pretty good and is well polished. I think the style direction is extremely nice. Overall I felt the level design was quite good. Some places of improvement could be adding a little more power to the kick, and potentially changing some platform positions. Also some visual feedback for the jump would be nice. Overall though a pretty good play. One major thing is your game description says use WASD, but only arrow keys worked for me.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)