using System;
using System.Collections;
using System.Text.RegularExpressions;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Networking;

namespace OssieCustomColors
{
    // Tells the player on the main menu that a newer release exists. It never downloads anything:
    // the button opens the releases page in the browser.
    public class UpdateNotice : MonoBehaviour
    {
        const string LatestApi    = "https://api.github.com/repos/Osqat/OssieCustomColors/releases/latest";
        const string DownloadPage = "https://github.com/Osqat/OssieCustomColors/releases/latest";

        // Set every frame the main menu is showing.
        internal static int MainMenuFrame = -10;

        string _newer;
        bool _dismissed;
        GUIStyle _text, _button;
        Texture2D _panel, _yellow, _grey;

        IEnumerator Start()
        {
            using (var request = UnityWebRequest.Get(LatestApi))
            {
                request.SetRequestHeader("User-Agent", "OssieCustomColors");
                request.timeout = 10;
                yield return request.SendWebRequest();

                // Offline or rate limited: say nothing.
                if (request.responseCode != 200) yield break;

                var tag = Regex.Match(request.downloadHandler.text, "\"tag_name\"\\s*:\\s*\"v?(\\d+\\.\\d+\\.\\d+)\"");
                if (!tag.Success) yield break;

                var latest  = new System.Version(tag.Groups[1].Value);
                var current = typeof(Plugin).Assembly.GetName().Version;
                if (latest > new System.Version(current.Major, current.Minor, current.Build))
                    _newer = latest.ToString();
            }
        }

        void OnGUI()
        {
            if (_newer == null || _dismissed || Time.frameCount - MainMenuFrame > 2) return;
            EnsureStyles();

            float scale = Mathf.Max(0.75f, Screen.height / 1080f);
            var matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            var box = new Rect((Screen.width / scale - 720f) * 0.5f, 12f, 720f, 64f);
            GUI.DrawTexture(box, _panel);
            GUI.Label(new Rect(box.x + 20f, box.y, 380f, box.height), $"CustomColors {_newer} is available", _text);
            if (GUI.Button(new Rect(box.x + 420f, box.y + 12f, 160f, 40f), "Download", _button))
                Application.OpenURL(DownloadPage);
            if (GUI.Button(new Rect(box.x + 592f, box.y + 12f, 108f, 40f), "Later", _button))
                _dismissed = true;

            // The game's cursor is drawn under this box, so mark the mouse while it is over it.
            var mouse = Event.current.mousePosition;
            if (box.Contains(mouse))
            {
                GUI.DrawTexture(new Rect(mouse.x - 11f, mouse.y - 1.5f, 22f, 3f), _yellow);
                GUI.DrawTexture(new Rect(mouse.x - 1.5f, mouse.y - 11f, 3f, 22f), _yellow);
            }

            GUI.matrix = matrix;
        }

        void EnsureStyles()
        {
            if (_text != null) return;
            _panel  = Solid(new Color(0.12f, 0.12f, 0.14f, 0.96f));
            _yellow = Solid(new Color(1f, 0.82f, 0.3f));
            _grey   = Solid(new Color(0.3f, 0.3f, 0.34f));

            _text = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleLeft };
            _text.normal.textColor = Color.white;
            _button = new GUIStyle(GUI.skin.button) { fontSize = 18 };
            _button.normal.background = _button.active.background = _grey;
            _button.hover.background = _yellow;
            _button.normal.textColor = Color.white;
            _button.hover.textColor = _button.active.textColor = Color.black;
        }

        static Texture2D Solid(Color color)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }
    }

    [HarmonyPatch(typeof(TabletMainMenuHome), "Update")]
    static class Patch_TabletMainMenuHome_Update
    {
        static void Postfix() => UpdateNotice.MainMenuFrame = Time.frameCount;
    }
}
