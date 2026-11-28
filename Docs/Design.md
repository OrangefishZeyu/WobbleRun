# Wobble Run design notes

## Course length and layout

The game accepts an integer seed. A formal run uses eight 16-unit sections. The first is Start and the last is Finish. The middle six come from four reusable prefabs. Each prefab is centred on the same axis and has a safe entrance and exit. The outer edges of its floor meet the adjacent sections at 0 and 16 on the local Z axis.

CourseLayout builds a small catalogue once, at startup. Each slot can receive one of four obstacle types. The source reads a candidate from the enum in order. The generator discards that candidate if the previous slot already has that type, if the two choices both require timed movement over a gap, or if the first slot would be a bar or ferry. A four-bit mask records which obstacle types have appeared. A completed route is retained only if every type appears.

The result is 110 layouts. The game applies a fixed-seed shuffle to the catalogue, then uses the user's seed to index it. A given seed reproduces the same sequence on this version. Different seeds can select the same sequence. The New course control deliberately picks a different catalogue index. The front end receives a copy of the layout so it cannot accidentally change the stored values.

## Tunable assets

| Asset and game action | Setting in the editor | Effect |
| --- | --- | --- |
| Runner, jump | Jump Height 1.5; Gravity 23; Speed 6.5 | The input speed sets horizontal motion. Jump speed is the square root of twice the gravity times the height. |
| Gap, plan a jump | Width 2.4, range 1.5 to 2.8 | Two scaleable pieces change the width while keeping both outer edges fixed. |
| Sweeper, time a jump | RotatingBar, 75 degrees per second | The arm rotates around its centre. Its trigger applies a decaying push and allows the player to adjust their course. The same impact is suppressed for 0.75 seconds. |
| Slider, pick an opening | MovingBlock, 2.1-unit travel and 3.4-second base cycle | A sine wave moves the block along X. The player bounces away on contact. Bounce Distance (3.2) and Bounce Duration (0.30 seconds) determine the speed. The controller reflects the incoming velocity relative to the block and accounts for the block moving back into the player. A stationary player can still be hit from the side. Input resumes after the bounce and the runner respawns only after falling. |
| Ferry, schedule a ride | MovingPlatform, 2.3-unit travel and 5-second base cycle | The return path changes speed smoothly. The platform starts close to the player's side. |

At half a cycle, the ferry has reached the other side. The layout generator reduces the time spent waiting and reacting as the run progresses by applying a multiplier to the obstacle clock. Its value is 1 + 0.25 times the ratio of the section index to the maximum index. The runner always plays on the same keyboard mapping. Gap width and the distance between the two ends of the ferry course are fixed when a new seed is requested.

At the default speed a runner starting at full speed has a theoretical level-ground range of about 4.6 units. This is greater than the 2.4-unit gap. The timing window also depends on local input, character scale and the point at which the player leaves the ground. The tuning tests use a physical controller and editor-side movement inputs instead of relying on the theoretical range alone.

## Motion and state

RunGame samples input and steps the simulation in increments no larger than 1/60 second. Each step updates the clock, applies obstacle motion, synchronizes the transforms, moves the player and evaluates hazards and checkpoint progress. The input for a held direction can persist throughout the frame. The jump request is issued once, and the player can buffer it for 0.12 seconds.

The platform remembers the change in position during the current step. The controller applies that displacement when it was standing on the platform in the preceding step. Only a contact with a surface normal above 0.65 on the vertical axis can set the supporting platform. A vertical side wall therefore cannot pull the runner along. Respawning clears both the platform reference and the queued input.

RunState stores the current phase and the numeric values for time, checkpoints and respawns. Ready and Paused use a stable clock. A finish is accepted when the player is grounded inside the final section, past its finish marker. Once the player has reached the finish, calling the simulation again leaves the result available on screen.

## Low-load settings

The game uses a 1280 × 720 window, a 60 FPS cap, one directional light and shared materials. The controller uses the built-in physics system. Keyboard input, a fixed-follow camera and compact geometry keep the project easy to port and test. Character and obstacle movement do not require an animation package or a separate physics engine. The per-frame input and rendering cost has not been profiled on other hardware.
