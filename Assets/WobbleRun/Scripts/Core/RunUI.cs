using UnityEngine;

namespace WobbleRun
{
    public class RunUI : MonoBehaviour
    {
        static readonly Color Ink = new Color(.075f, .14f, .22f, .97f);
        static readonly Color Cream = new Color(1f, .98f, .90f);
        static readonly Color Mint = new Color(.56f, .91f, .82f);
        static readonly Color Gold = new Color(1f, .74f, .23f);
        RunGame game;
        string seedText;
        GUIStyle label, button, field;
        public void Bind(RunGame owner) { game = owner; seedText = owner.Seed.ToString(); }

        void OnGUI()
        {
            if (!game) return;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { clipping = TextClipping.Clip, padding = new RectOffset() };
                button = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 18, fontStyle = FontStyle.Bold };
                field = new GUIStyle(GUI.skin.textField) { fontSize = 19, alignment = TextAnchor.MiddleLeft };
            }
            Matrix4x4 old = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1060f, Screen.height / 600f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float width = Screen.width / scale, height = Screen.height / scale;
            var race = game.Race;
            if (race.Phase == RunPhase.Racing || race.Phase == RunPhase.Paused)
            {
                Box(new Rect(22, 20, 347, 84), Ink);
                Text(37, 28, "TIME", 14, Mint);
                Text(37, 50, Clock(race.Elapsed), 26, Cream, true);
                Text(172, 29, "FALLS   " + race.Deaths, 16, Cream, true);
                Text(172, 55, game.Practice ? "JUMP PRACTICE" : "SEED   " + game.Seed, 15, Mint);
                Box(new Rect(22, 98, 347 * game.Progress, 6), Gold);
                Box(new Rect(width - 220, 20, 198, 41), Ink);
                Text(width - 205, 28, "R  Retry     Esc  Pause", 16, Cream);
            }
            if (race.Phase != RunPhase.Racing)
            {
                float x = 36, y = (height - 372) * .5f;
                Box(new Rect(x, y, 430, 372), Ink);
                Box(new Rect(x, y, 8, 372), Gold);
                x += 31;
                if (race.Phase == RunPhase.Ready)
                {
                    Text(x, y + 23, "SINGLE-PLAYER  /  OBSTACLE RACE", 14, Mint, true);
                    Text(x, y + 46, "Wobble Run", 52, Cream, true);
                    Text(x, y + 132, "WASD to move. Space to jump.", 20, Cream);
                    Text(x, y + 165, "Green flags save your checkpoint.", 17, Mint);
                    Text(x, y + 221, "Course seed", 17, Cream);
                    seedText = GUI.TextField(new Rect(x + 132, y + 214, 220, 36), seedText, 11, field);
                    bool valid = int.TryParse(seedText, out int seed);
                    if (!valid) Text(x, y + 255, "Enter a signed 32-bit whole number.", 15, Gold);
                    bool enter = Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return;
                    if ((Button(x, y + 291, 165, "Start run", true) || enter) && valid)
                        game.StartRun(seed, false);
                    if (Button(x + 178, y + 291, 174, "Jump practice")) game.StartRun(game.Seed, true);
                }
                else
                {
                    bool paused = race.Phase == RunPhase.Paused;
                    Text(x, y + 25, game.Practice ? "JUMP PRACTICE" : "COURSE SEED   " + game.Seed, 15, Mint, true);
                    Text(x, y + 54, paused ? "Paused" : "Finish line!", 50, Cream, true);
                    Text(x, y + 145, Clock(race.Elapsed) + "     /     " + race.Deaths + " falls", 25, Gold, true);
                    if (Button(x, y + 220, 166, paused ? "Resume" : "Retry course", true))
                    {
                        if (paused) race.TogglePause(); else game.StartRun(game.Seed, game.Practice);
                    }
                    if (Button(x + 178, y + 220, 174, "New course")) game.NewCourse();
                    if (Button(x, y + 283, 352, "Choose seed"))
                    {
                        seedText = game.Seed.ToString();
                        game.Prepare(game.Seed, false);
                    }
                }
            }
            GUI.matrix = old;
        }

        static string Clock(float time)
        {
            int centiseconds = Mathf.FloorToInt(time * 100);
            return string.Format("{0:00}:{1:00}.{2:00}", centiseconds / 6000, centiseconds / 100 % 60, centiseconds % 100);
        }

        static void Box(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        void Text(float x, float y, string text, int size, Color color, bool bold = false)
        {
            label.fontSize = size;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.normal.textColor = color;
            GUI.Label(new Rect(x, y, 412, size * 1.65f), text, label);
        }

        bool Button(float x, float y, float width, string text, bool primary = false)
        {
            var rect = new Rect(x, y, width, 48);
            var fill = primary ? Gold : Mint;
            if (rect.Contains(Event.current.mousePosition)) fill = Color.Lerp(fill, Color.white, .24f);
            Box(rect, fill);
            button.normal.textColor = button.hover.textColor = button.active.textColor = Ink;
            return GUI.Button(rect, text, button);
        }
    }
}
