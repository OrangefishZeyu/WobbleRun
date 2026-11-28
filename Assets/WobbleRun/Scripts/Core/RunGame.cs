using UnityEngine;
using UnityEngine.Rendering;

namespace WobbleRun
{
    public class RunGame : MonoBehaviour
    {
        [SerializeField] PlayerMotor runnerPrefab;
        [SerializeField] CourseGenerator course;
        [SerializeField] int startingSeed = 1701;
        PlayerMotor runner;
        FollowCamera follow;
        public RunState Race { get; } = new RunState();
        public int Seed { get; private set; }
        public bool Practice { get; private set; }
        public float Progress => Mathf.Clamp01((runner.transform.position.z - RunState.SpawnOffset) /
            ((Race.Count - 1) * CourseLayout.Length + RunState.FinishOffset - RunState.SpawnOffset));

        void Start()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            QualitySettings.shadows = ShadowQuality.Disable;
            runner = Instantiate(runnerPrefab);
            SetUpView();
            Prepare(startingSeed, false);
            gameObject.AddComponent<RunUI>().Bind(this);
        }

        void SetUpView()
        {
            var cam = new GameObject("Track camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(.63f, .84f, .91f);
            cam.fieldOfView = 53;
            cam.farClipPlane = 170;
            cam.allowHDR = false;
            follow = cam.gameObject.AddComponent<FollowCamera>();
            follow.Target = runner.transform;
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(43, -32, 0);
            sun.intensity = 1.05f;
            sun.shadows = LightShadows.None;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.73f, .79f, .84f);
        }

        public void Prepare(int seed, bool practice)
        {
            Seed = seed;
            Practice = practice;
            course.Build(practice ? CourseLayout.Practice() : CourseLayout.Generate(seed));
            Race.Prepare(course.Count);
            Respawn();
        }

        public void StartRun(int seed, bool practice)
        {
            if (seed != Seed || practice != Practice || Race.Phase != RunPhase.Ready)
                Prepare(seed, practice);
            Race.Start();
        }

        public void NewCourse()
        {
            int count = CourseLayout.RouteCount;
            int index = (int)((uint)Seed % (uint)count);
            int next = (index + Random.Range(1, count)) % count;
            StartRun(next, false);
        }

        void Respawn()
        {
            runner.Warp(new Vector3(0, .06f, Race.SpawnZ));
            follow.Snap();
        }

        void Update()
        {
            if (Race.Phase == RunPhase.Ready) return;
            if (Input.GetKeyDown(KeyCode.R)) { StartRun(Seed, Practice); return; }
            if (Input.GetKeyDown(KeyCode.N)) { NewCourse(); return; }
            if (Input.GetKeyDown(KeyCode.Escape)) { Race.TogglePause(); return; }
            Vector2 move = new Vector2(
                (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0),
                (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0));
            Simulate(move, Input.GetKeyDown(KeyCode.Space), Time.deltaTime);
        }

        public void Simulate(Vector2 move, bool jump, float frameSeconds)
        {
            // Small steps keep the controller and fast-moving bars in sync on slow frames.
            float remaining = Mathf.Min(frameSeconds, .1f);
            while (remaining > 0 && Race.Phase == RunPhase.Racing)
            {
                float dt = Mathf.Min(remaining, 1f / 60f);
                Race.Tick(dt);
                course.Advance(Race.Elapsed);
                runner.Step(move, jump, dt);
                jump = false;
                Vector3 feet = runner.transform.position;
                if (feet.y < -5)
                {
                    Race.Die();
                    Respawn();
                    break;
                }
                if (runner.Grounded) Race.Land(feet.x, feet.z);
                remaining -= dt;
            }
        }
    }
}
