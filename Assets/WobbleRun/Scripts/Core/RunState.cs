using System;

namespace WobbleRun
{
    public enum RunPhase { Ready, Racing, Paused, Finished }

    // Independent of Unity so state transitions can also be tested without loading a scene.
    public class RunState
    {
        public RunPhase Phase { get; private set; }
        public int Deaths { get; private set; }
        public int Checkpoint { get; private set; }
        public float Elapsed { get; private set; }
        public int Count { get; private set; }
        public const float SpawnOffset = 1.4f;
        public const float FinishOffset = 9f;
        public float SpawnZ => Checkpoint * CourseLayout.Length + SpawnOffset;

        public void Prepare(int sections)
        {
            Count = sections;
            Deaths = Checkpoint = 0;
            Elapsed = 0;
            Phase = RunPhase.Ready;
        }

        public void Start()
        {
            if (Phase == RunPhase.Ready) Phase = RunPhase.Racing;
        }

        public void TogglePause()
        {
            if (Phase == RunPhase.Racing) Phase = RunPhase.Paused;
            else if (Phase == RunPhase.Paused) Phase = RunPhase.Racing;
        }

        public void Tick(float seconds)
        {
            if (Phase == RunPhase.Racing) Elapsed += seconds;
        }

        public void Die()
        {
            if (Phase == RunPhase.Racing) Deaths++;
        }

        public void Land(float x, float z)
        {
            if (Phase != RunPhase.Racing || Math.Abs(x) > 3.4f || z < 0 || z >= Count * CourseLayout.Length) return;
            int section = (int)(z / CourseLayout.Length);
            float localZ = z - section * CourseLayout.Length;
            if (section == Count - 1 && localZ >= FinishOffset)
                Phase = RunPhase.Finished;
            else if (section > Checkpoint && section < Count - 1 && localZ >= SpawnOffset)
                Checkpoint = section;
        }
    }
}
