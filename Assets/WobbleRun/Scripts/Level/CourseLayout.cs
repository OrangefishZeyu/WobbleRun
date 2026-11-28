using System;
using System.Collections.Generic;

namespace WobbleRun
{
    public enum Section { Start, Gap, Sweeper, Slider, Ferry, Finish }

    public static class CourseLayout
    {
        public const float Length = 16f;
        const int ObstacleCount = 6;
        static readonly List<Section[]> routes = MakeRoutes();
        public static int RouteCount => routes.Count;

        public static Section[] Practice() => new[] { Section.Start, Section.Gap, Section.Finish };

        // A seed indexes the same immutable catalogue each time. Callers may edit their own copy.
        public static Section[] Generate(int seed) => (Section[])routes[(int)((uint)seed % (uint)routes.Count)].Clone();

        static List<Section[]> MakeRoutes()
        {
            var result = new List<Section[]>();
            var route = new Section[ObstacleCount + 2];
            route[0] = Section.Start;
            route[route.Length - 1] = Section.Finish;
            Append(result, route, 1, 0);
            // Scramble the catalogue once so nearby seed values give visibly different courses.
            var shuffle = new Random(1701);
            for (int i = result.Count - 1; i > 0; i--)
            {
                int j = shuffle.Next(i + 1);
                var saved = result[i];
                result[i] = result[j];
                result[j] = saved;
            }
            return result;
        }

        static void Append(List<Section[]> result, Section[] route, int slot, int usedKinds)
        {
            if (slot > ObstacleCount)
            {
                if (usedKinds == 15) result.Add((Section[])route.Clone());
                return;
            }

            for (Section next = Section.Gap; next <= Section.Ferry; next++)
            {
                Section previous = route[slot - 1];
                bool bothNeedLanding = NeedsLanding(previous) && NeedsLanding(next);
                if (next == previous || bothNeedLanding) continue;
                // Introduce the controls on a simple gap or a flat lane.
                if (slot == 1 && next != Section.Gap && next != Section.Slider) continue;
                route[slot] = next;
                Append(result, route, slot + 1, usedKinds | (1 << ((int)next - 1)));
            }
        }

        static bool NeedsLanding(Section section) => section == Section.Gap || section == Section.Ferry;
    }
}

