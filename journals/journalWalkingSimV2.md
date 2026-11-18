# Walking Sim V2 - Prototype 4

09/Nov
I was trying to start the project but got many issues with my repository and the .gitignore. I had to create a new repository only for the Prototype 4.

11/Nov
I started this prototype with one clear intention: keep the snow environment and the snowman that follows me from prototype 3. That snowman was the thing I liked the most about the previous project, and I did not want to leave it behind.

I created the repository and commited the base project.

12/Nov
The snow environment did not survive the second day. The more I thought about it, the more it felt like I was just repeating prototype 3 with better textures. If the snowman was going to follow me, I needed a space where following meant something, where being followed was uncomfortable.

That is when I changed the environment for a maze. Two references were in my head the whole time: the short film *The Other Side of the Box*, and the maze at the end of *The Shining*. Both work because of the same thing, the space itself is hostile and you never know what is around the next corner. A maze does that without needing a single monster.

13/Nov
I started building the cells for the maze, but then realize I could just generate a maze with a tutorial.

14/Nov
I added the Maze Generator. The first version was very simple and did not really generate anything interesting, so I changed it to a recursive algorithm: it picks a cell, looks at its neighbours, and carves a path between them until every cell has been visited.

It took me a while to understand the logic, especially the part where the algorithm has to go back when it reaches a dead end. But once it worked, the result was instantly satisfying: a different maze every time I pressed play.

15/Nov
I finished the maze and added the first person package. Walking through it for the first time was strange, because the space was already complete but completely empty.

I added the snowman(men?)

16/Nov
I imported a snowman package. My first thought was to make it throw snowballs at me, like a winter version of the robots from the original template. I dropped that idea quickly, because it turned the project into a Christmas variation of something that already existed, and I wanted the snowman to be something of my own.

So I wrote the first version of the Snowman Director and the Snowman Controller. The snowman would appear randomly somewhere in the maze, and disappear again. It did not work well. Most of the time it appeared inside a wall or outside the maze entirely, and when it did appear correctly, it just stood there.

17/Nov
I tried a different version: the snowman would teleport, appear and disappear randomly, but only when I was looking at it. I thought that would be the creepy part, being watched by something that refuses to stay still.

I did not love it. It looked like a glitch instead of something intentional.

18/Nov
Today was the day the idea finally became what I wanted.

The rule changed to the one I had in mind from the start: the snowman follows me when I am not looking at it. It freezes the moment I turn around. The moment I look away, it starts moving again. It is the same logic as the weeping angels, and it is the same logic as the thing in *The Other Side of the Box*: the horror is not in the movement, it is in the fact that the movement only happens when you are not there to see it.

Getting there took three fixes.

The first problem was that the snowmen were walking through walls. They were moving with a simple position change.I rewrote the controller to use a NavMesh Agent, so the snowman now has to follow a real path through the corridors instead of cutting through them.

The second problem was that they spawned outside the maze. The NavMesh was being generated from every object in the scene, including the floor plane, so there was a piece of walkable ground outside the walls and the snowmen were being placed there. I changed the surface to collect only the maze objects and baked it again.

The third problem was the one that mattered most to me. They kept moving even when I was looking at them. I added a check that combines the camera frustum with a linecast, so the snowman only stops when I can actually see it, not when it is behind a wall.

There was one last change, and it was the one that saved the whole thing. The walls were too tall, so the snowmen took forever to reach me, and the fear turned into boredom. Walking around a maze where nothing ever happens is not tense, it is just tiring. I lowered the walls, and the moment I did, I could see the snowmen coming from far away. That made the maze itself less claustrophobic, less oppressive on its own, but it made the snowmen far more terrifying, because now I can watch them approach and I know exactly what is walking towards me.

Now the rule works: the snowman follows me through the maze, and it freezes the moment I turn around and look at it.

I did not plan any of this at the beginning of the week. I started wanting to keep the snow, and I ended up building the space that made the snowman mean something.

# Materials

TEXTURE PACKAGE
https://assetstore.unity.com/packages/2d/textures-materials/4-snow-materials-high-quality-materials-collection-69201?srsltid=AYCX9vIj7rUKRvmOp8MWgX4YInHsb2MnywieSvL8anc6j4-xqN_hut0m

SNOWMAN 3D ASSETS PACK
https://assetstore.unity.com/packages/3d/characters/low-poly-winter-pack-78938

TUTORIALS
MAZE
https://youtu.be/_aeYq5BmDMg?si=PthREVm-Zuutz9NI
SNOWMEN
https://youtube.com/shorts/IadrHxq6yy4?si=iYui3ZawfxoLqZKT
https://youtu.be/UvDqnbjEEak?si=Eoxv2cv9XpXkNt5h



