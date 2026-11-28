# Wobble Run

A single-player 3D obstacle course for Windows. Pick a seed, cross the course and reach the checkerboard gate. A green flag marks the checkpoint for each obstacle.

## Play

To play from a fresh clone, open the project in Unity and press Play, or build a Windows player using the command below. For a packaged build, keep the entire Windows folder together. Run `Builds/Windows/WobbleRun.exe` with `WobbleRun_Data`, `UnityPlayer.dll` and the other bundled files beside it. Use **Jump practice** for a short course or **Start run** for an eight-section course.

| Key | Action |
| --- | --- |
| WASD | Move. W moves toward the finish. |
| Space | Jump. |
| Esc | Pause or resume. |
| R | Retry the same course from the start. |
| N | Request a different course. |

The FALLS counter tracks respawns. The sliding block reflects your movement when you touch it and briefly takes control of the character. You can recover on the track. Falling off triggers a respawn. A rotating bar pushes the player and can cause a fall. Use **Choose seed** on the pause or result screen to return to the seed selector.

## Unity setup

Use Unity **6000.6.8f1**. In Unity Hub, select **Add project from disk**, then select the folder containing `Assets`, `Packages` and `ProjectSettings`. This project uses the Built-in Render Pipeline and imports directly.

Open `Assets/WobbleRun/Scenes/MainScene.unity` or select **Wobble Run → Open main scene**. Press Play. The course, camera and HUD appear when the game starts.

## Working with the five phases

| Phase | Files to adjust | In the editor |
| --- | --- | --- |
| Fixed course | PlayerMotor.cs, Runner.prefab, FollowCamera.cs, MainScene.unity | Select Jump practice. Compare the effect of changing Jump Height and Gravity in the player's Inspector. |
| Obstacles | Scripts/Obstacles, the four obstacle prefabs, RunState.cs | Open Ferry.prefab and select Shuttle. Change Cycle Seconds to try a slower or faster ride. |
| Course generation | CourseLayout.cs, CourseGenerator.cs | Set a seed and observe its layout. Open the same seed again to reproduce it. |
| Game loop | RunGame.cs, RunState.cs, RunUI.cs | Try recording the time before and after pausing. Compare the behaviour of R and N. |
| Testing and tuning | RuleChecks.cs, PlayChecks.cs, SeededCourseCheck.cs, WobbleTools.cs | Use the menu commands below to see the test results on the Console. |

## Test and build

1. **Wobble Run → Check course rules** checks the seed catalogue and the state machine.
2. **Wobble Run → Check physics in Play Mode** runs in MainScene with Play enabled. It runs the practice course, tests the individual interactions and drives seed 1701 from start to finish. It returns the game to the start menu.
3. **Wobble Run → Build Windows x64** runs in edit mode and writes the game executable and its data to `Builds/Windows`.

**Actual checks**: all 110 layouts passed the layout rules. The real Unity controller ran the fixed practice course and the full seed 1701 course with zero respawns. The latter took 28.68 simulated seconds. The editor also passed the hazard, checkpoint, platform, pause and restart checks. The Windows player started and accepted the new-course, pause and retry controls. Physical traversal was sampled at the specified seed. The 60 FPS setting is a cap. Frame times and power draw have not been profiled.

[Game design and tuning](Docs/Design.md)

