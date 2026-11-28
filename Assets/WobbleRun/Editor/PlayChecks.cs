using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WobbleRun.Checks
{
    // Run from the menu while playing MainScene. Fixtures use the active prefabs and CharacterController.
    public static class PlayChecks
    {
        const float Frame = 1f / 60f;
        [MenuItem("Wobble Run/Check physics in Play Mode", true)]
        static bool CanRun() => EditorApplication.isPlaying && Object.FindAnyObjectByType<RunGame>();

        [MenuItem("Wobble Run/Check physics in Play Mode")]
        public static void Run()
        {
            var game = Object.FindAnyObjectByType<RunGame>();
            var runner = Object.FindAnyObjectByType<PlayerMotor>();
            int originalSeed = game.Seed;
            try
            {
                game.StartRun(originalSeed, true);
                bool jumped = false;
                for (int i = 0; i < 600 && game.Race.Phase == RunPhase.Racing; i++)
                {
                    bool takeOff = !jumped && runner.transform.position.z >= 21.8f;
                    game.Simulate(Vector2.up, takeOff, Frame);
                    jumped |= takeOff;
                }
                Check(jumped && game.Race.Phase == RunPhase.Finished && game.Race.Deaths == 0,
                    "Run and jump from the practice start to its finish");

                game.StartRun(1701, false);
                runner.Warp(new Vector3(0, .07f, 18));
                Stand(game, 12);
                Check(game.Race.Checkpoint == 1, "Land after the first flag");
                runner.Warp(new Vector3(5, -6, 20));
                Stand(game, 1);
                Check(game.Race.Deaths == 1 && Mathf.Abs(runner.transform.position.z - game.Race.SpawnZ) < .01f,
                    "Fall and return to the checkpoint");

                CheckSlider(game, runner);
                game.StartRun(1701, false);

                var bar = Object.FindAnyObjectByType<RotatingBar>();
                Vector3 end = bar.transform.TransformPoint(Vector3.right * 1.5f);
                runner.Warp(new Vector3(end.x, .03f, end.z));
                Stand(game, 10);
                Check(Mathf.Abs(runner.transform.position.x - end.x) > .3f && game.Race.Deaths == 0,
                    "Padded arm knockback");

                var ferry = Object.FindAnyObjectByType<MovingPlatform>();
                Vector3 deck = ferry.transform.position;
                runner.Warp(new Vector3(deck.x, .08f, deck.z));
                Stand(game, 15);
                Check(runner.Grounded, "Land on the ferry");
                float offset = runner.transform.position.z - ferry.transform.position.z;
                float before = ferry.transform.position.z;
                Stand(game, 65);
                Check(Mathf.Abs(ferry.transform.position.z - before) > .4f &&
                    Mathf.Abs(runner.transform.position.z - ferry.transform.position.z - offset) < .14f,
                    "Ride the ferry with no input");
                game.Simulate(Vector2.up, true, Frame);
                Stand(game, 9);
                Check(runner.transform.position.y > .65f, "Jump off the ferry");

                game.Race.TogglePause();
                float time = game.Race.Elapsed;
                Vector3 position = ferry.transform.position;
                Stand(game, 30);
                Check(time == game.Race.Elapsed && position == ferry.transform.position, "Pause freezes the race");
                game.NewCourse();
                Check(game.Seed != 1701 && game.Race.Deaths == 0 && game.Race.Elapsed == 0, "New course reset");
                SeededCourseCheck.Run(game, runner, 1701);
                Debug.Log("Wobble Run physics checks passed: practice finish, checkpoint, fall, hazards, ferry, pause and restart.");
            }
            finally { game.Prepare(originalSeed, false); }
        }

        static void CheckSlider(RunGame game, PlayerMotor runner)
        {
            foreach (var input in new[] { Vector2.up, Vector2.up * .25f, new Vector2(.55f, 1) })
            {
                game.StartRun(1701, false);
                var slider = Object.FindAnyObjectByType<MovingBlock>();
                float front = slider.transform.position.z;
                runner.Warp(new Vector3(.7f, .03f, front - 1.42f));
                bool caught = false;
                for (int i = 0; i < 80; i++)
                {
                    Vector3 before = runner.transform.position;
                    game.Simulate(input, false, Frame);
                    if (runner.transform.position.z >= before.z - .01f) continue;
                    // Keep the same input held to check that the player cannot cancel the bounce.
                    for (int j = 1; j < 18; j++) game.Simulate(input, false, Frame);
                    Vector3 movement = runner.transform.position - before;
                    Check(movement.z < -2.4f && game.Race.Deaths == 0, "Input cannot cancel the slider bounce");
                    if (input.x > 0) Check(movement.x > .4f, "Diagonal approach preserves lateral travel");
                    for (int j = 0; j < 10; j++) game.Simulate(Vector2.up, false, Frame);
                    Check(runner.transform.position.z > before.z + movement.z, "Steering returns after the bounce");
                    caught = true;
                    break;
                }
                Check(caught, "Slider starts pushing during the contact");
            }
            game.StartRun(1701, false);
            var block = Object.FindAnyObjectByType<MovingBlock>();
            runner.Warp(new Vector3(2f, .03f, block.transform.position.z));
            Stand(game, 23);
            Check(4f < runner.transform.position.x && game.Race.Deaths == 0, "A moving slider can push a stationary player");
            Stand(game, 100);
            Check(game.Race.Deaths == 1 && Mathf.Abs(runner.transform.position.z - game.Race.SpawnZ) < .05f,
                "Leaving the track costs exactly one respawn");
        }

        static void Stand(RunGame game, int frames)
        {
            for (int i = 0; i < frames; i++) game.Simulate(Vector2.zero, false, Frame);
        }

        static void Check(bool ok, string step)
        {
            if (!ok) throw new InvalidOperationException("Play check failed: " + step);
        }
    }
}


