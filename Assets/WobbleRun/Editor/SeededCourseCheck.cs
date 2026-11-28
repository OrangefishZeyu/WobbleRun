using System;
using UnityEngine;

namespace WobbleRun.Checks
{
    public static class SeededCourseCheck
    {
        // Drive the normal movement API, one frame at a time. No warps or direct checkpoint writes.
        public static void Run(RunGame game, PlayerMotor runner, int seed)
        {
            Section[] layout = CourseLayout.Generate(seed);
            game.StartRun(seed, false);
            int previous = -1;
            bool committed = false, jumped = false;
            MovingPlatform ferry = null;

            for (int frame = 0; frame < 7200 && game.Race.Phase == RunPhase.Racing; frame++)
            {
                Vector3 p = runner.transform.position;
                int index = Mathf.Clamp((int)(p.z / CourseLayout.Length), 0, layout.Length - 1);
                float z = p.z - index * CourseLayout.Length;
                if (index != previous)
                {
                    previous = index;
                    committed = jumped = false;
                    if (layout[index] == Section.Ferry)
                    {
                        foreach (var candidate in UnityEngine.Object.FindObjectsByType<MovingPlatform>())
                            if ((int)(candidate.transform.position.z / CourseLayout.Length) == index) ferry = candidate;
                    }
                }

                float lane = layout[index] == Section.Slider ? 2.6f : 0;
                float x = Mathf.Abs(p.x - lane) > .15f ? Mathf.Sign(lane - p.x) : 0;
                float forward = 1;
                bool jump = false;
                float rate = 1f + .25f * index / (layout.Length - 1);
                switch (layout[index])
                {
                    case Section.Gap:
                        jump = !jumped && z >= 5.8f;
                        break;
                    case Section.Sweeper:
                        if (z > 3.2f && !committed)
                        {
                            float angleAtCrossing = (game.Race.Elapsed + .76f) * 75f * rate;
                            committed = Mathf.Abs(Mathf.Cos(angleAtCrossing * Mathf.Deg2Rad)) > .95f;
                            forward = committed ? 1 : 0;
                        }
                        jump = !jumped && z >= 5.85f;
                        break;
                    case Section.Slider:
                        if (z > 4.5f && !committed)
                        {
                            float phase = game.Race.Elapsed * rate * 2f * Mathf.PI / 3.4f;
                            committed = Mathf.Sin(phase) < .1f && Mathf.Cos(phase) < -.55f;
                            forward = committed ? 1 : 0;
                        }
                        break;
                    case Section.Ferry:
                        if (z > 3.1f && !jumped)
                        {
                            float localFerry = ferry.transform.position.z - index * CourseLayout.Length;
                            jump = localFerry < 6.1f && ferry.Delta.z >= 0;
                            forward = jump ? 1 : 0;
                        }
                        else if (jumped && !committed)
                        {
                            float distance = ferry.transform.position.z - p.z;
                            forward = Mathf.Abs(distance) > .23f ? Mathf.Sign(distance) : 0;
                            if (runner.Grounded && z > 9.5f) { jump = true; committed = true; forward = 1; }
                        }
                        break;
                }
                jumped |= jump;
                game.Simulate(new Vector2(x, forward), jump, 1f / 60f);
                if (game.Race.Deaths != 0)
                    throw new InvalidOperationException($"Seed {seed} traversal fell in {layout[index]} at {p}.");
            }
            if (game.Race.Phase != RunPhase.Finished)
                throw new InvalidOperationException($"Seed {seed} traversal timed out at {runner.transform.position}.");
            Debug.Log($"Seed {seed} completed in {game.Race.Elapsed:F2} simulated seconds with zero respawns.");
        }
    }
}
