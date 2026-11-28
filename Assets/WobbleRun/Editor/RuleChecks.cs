using System;
using System.Collections.Generic;
using System.Linq;

namespace WobbleRun.Checks
{
    public static class RuleChecks
    {
        static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        public static string Run()
        {
            var unique = new HashSet<string>();
            for (int seed = 0; seed < CourseLayout.RouteCount; seed++)
            {
                var route = CourseLayout.Generate(seed);
                Check(route.SequenceEqual(CourseLayout.Generate(seed)), "Seed mismatch");
                Check(route.Length == 8 && route[0] == Section.Start && route[7] == Section.Finish, "Endpoints");
                var middle = route.Skip(1).Take(6).ToArray();
                Check(middle.Distinct().Count() == 4, "Missing obstacle");
                Check(middle[0] == Section.Gap || middle[0] == Section.Slider, "Opening difficulty");
                for (int i = 1; i < middle.Length; i++)
                {
                    Check(middle[i - 1] != middle[i], "Repeated neighbour");
                    bool previousGap = middle[i - 1] == Section.Gap || middle[i - 1] == Section.Ferry;
                    bool currentGap = middle[i] == Section.Gap || middle[i] == Section.Ferry;
                    Check(!(previousGap && currentGap), "Back-to-back aerial sections");
                }
                Check(unique.Add(string.Join(",", route)), "Duplicate catalogue entry");
            }
            Check(unique.Count > 10, "Expected varied courses");
            foreach (int seed in new[] { int.MinValue, -1701, 0, 1701, int.MaxValue })
                Check(CourseLayout.Generate(seed).SequenceEqual(CourseLayout.Generate(seed)), "Signed seed");
            var disposable = CourseLayout.Generate(0);
            disposable[0] = Section.Ferry;
            Check(CourseLayout.Generate(0)[0] == Section.Start, "Mutable catalogue");

            var race = new RunState();
            race.Prepare(8);
            race.Tick(1); race.Die();
            Check(race.Elapsed == 0 && race.Deaths == 0, "Ready state");
            race.Start(); race.Tick(1); race.Land(0, 34); race.Land(0, 18); race.Die();
            Check(race.Checkpoint == 2 && race.Deaths == 1 && Math.Abs(race.SpawnZ - 33.4f) < .01f, "Respawn");
            race.TogglePause(); race.Tick(4); race.Land(0, 122); race.Die();
            Check(race.Phase == RunPhase.Paused && race.Elapsed == 1 && race.Deaths == 1, "Pause");
            race.TogglePause(); race.Land(9, 122); race.Land(0, 119);
            Check(race.Phase == RunPhase.Racing, "Premature finish");
            race.Land(0, 122); race.Tick(4); race.Die();
            Check(race.Phase == RunPhase.Finished && race.Elapsed == 1 && race.Deaths == 1, "Finish");
            race.Prepare(3);
            Check(race.Checkpoint == 0 && race.Elapsed == 0 && race.Deaths == 0 && race.Phase == RunPhase.Ready, "Replay");
            return unique.Count + " unique layouts, every seed index and race state checks passed.";
        }
    }
}
