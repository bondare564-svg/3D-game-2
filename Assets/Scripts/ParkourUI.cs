using UnityEngine;

namespace ParkourGame
{
    public class ParkourUI : MonoBehaviour
    {
        float elapsed;
        bool running = true;

        void Update()
        {
            if (running)
                elapsed += Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                elapsed = 0f;
                running = true;
            }
        }

        void OnGUI()
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                alignment = TextAnchor.UpperLeft
            };

            GUI.Label(new Rect(20, 20, 300, 40), "TIME: " + elapsed.ToString("F2"), style);
            GUI.Label(new Rect(20, 50, 500, 40), "WASD — MOVE  |  SPACE — JUMP  |  R — RESPAWN", style);
        }

        public void StopTimer() => running = false;
    }
}
