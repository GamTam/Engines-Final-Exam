CONTROLS:<BR>
MOVE | ARROW KEYS<br>
FIRE | Z

Singleton was used in many places, including the UIManager, CharacterController, and GameManager.<br>
Factory was used for the enemy spawning routine at the start of each wave.<br>
The Observer & State pattern was used upon an enemy's death. The GameManager is subscribed to each enemy's death, and updates the UI and the game state depending on how many enemies are remaining.<br>
The dirty flag was used in the GameManager. Whenever a wave is completed, a flag is set to begin the countdown for the next wave. Upon the timer's completion, the flag is reset.<br>
Object pooling was used for the explosion effect whenever an enemy dies. This is to make sure that the game doesn't have to keep loading and unloading the graphics for the explosion over and over.<br>
Wwise was used as audio middleware for the Plugin/DLL. This was done for ease of sound integration with the game, as well as support for things such as random pitch shifting within the software itself.<br><br>

Assets not made by me:
<br>SND_MenuMove (Persona 2: Eternal Punishment (PSP))
<br>SND_DeltaruneExplosion (Deltarune)
<br>explosion.png (Deltarune)
<br>MUS_P6Battle (I Don't Remember, It Was On My Computer)
