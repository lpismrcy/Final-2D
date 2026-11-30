# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
The first big bug I faced in this game was implementing the movement sysetem, more specifically it adding in the jump. When I first added in the jump, the player would continually keep floating into space. At first I thought this was the Unity Physics system proppeling the player as of result of overlapping hitboxes, but when I adjusted the player position, the issue continued. I messed around with changing the Rigidbody2d type between dynamic, static and kinetic, but this did not solve this. I found the issue was that I had a semicolon after my if statement that detected if the jump button was pressed, which always activates it. At this point in time the jump was working on a translate system, so it just moved the player into the sky endlessly. After removing the semicolon the jump still felt off so I changed the jump to work with _rigidbody,velocity, whcih gave the player the proper floaty feeling required for this platformer. 

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
To Theo: Overall the game is quite nice with good attention to polish, this is most obviously seen in the decoration, but can even be seen in the countdown rounding to the nearest interger. Some areas for improvements would be adding in more feedback for when the player jumps, and also it can be quite jarring as the items sometimes just disappear. The decoration is extremely nice but sometimes can be confused for the platform. Overall, the game is constructed throughly but could use a bit more polish to greatly imrove player experiance.

#### Report 2
Hello Sam, overall the game seems pretty put together and the decoration is pretty unique.  Some areas for improvement would be player feedback for the jump, the movement itself feels nice, but it lacks a visual response. Also when items are kicked they don't disappear, but you can't kick them anymore. Also the bacon hitbox is kind of big, but honestly it was funny so I don't mind. Overall the game is pretty put together and enjoyable.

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