using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// TEMPORARY debug overlay: shows on screen whether touches reach Unity and which UI object is under the finger.
// Put it on any active GameObject (e.g. GameManager). Remove before the final build.
public class TouchDebug : MonoBehaviour
{
    string live = "";
    string lastTap = "(no tap yet)";
    readonly List<RaycastResult> hits = new List<RaycastResult>();
    GUIStyle style;

    void Update()
    {
        var es = EventSystem.current;
        var sb = new StringBuilder();
        sb.AppendLine("EventSystem: " + (es ? es.name : "NONE"));
        sb.AppendLine("Input module: " + (es && es.currentInputModule ? es.currentInputModule.GetType().Name : "NONE (not running!)"));
        sb.AppendLine("Touchscreen device: " + (Touchscreen.current != null ? "yes" : "NO"));
        sb.AppendLine("Mouse device: " + (Mouse.current != null ? "yes" : "no"));
        sb.AppendLine("Selected UI: " + (es && es.currentSelectedGameObject ? es.currentSelectedGameObject.name : "-"));
        live = sb.ToString();

        // Detect a press from touch or mouse
        Vector2? pos = null;
        string source = "";
        var ts = Touchscreen.current;
        if (ts != null && ts.primaryTouch.press.wasPressedThisFrame) { pos = ts.primaryTouch.position.ReadValue(); source = "TOUCH"; }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) { pos = Mouse.current.position.ReadValue(); source = "MOUSE"; }

        if (pos.HasValue)
        {
            var tap = new StringBuilder();
            tap.AppendLine($"Last {source} press at {pos.Value}");
            if (es)
            {
                hits.Clear();
                es.RaycastAll(new PointerEventData(es) { position = pos.Value }, hits);
                tap.AppendLine("UI under it: " + (hits.Count == 0 ? "nothing" : ""));
                for (int i = 0; i < Mathf.Min(5, hits.Count); i++)
                    tap.AppendLine($"  {i + 1}. {hits[i].gameObject.name}  (canvas: {hits[i].module?.name})");
            }
            lastTap = tap.ToString();
        }
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.box) { fontSize = Mathf.Max(14, Screen.height / 55), alignment = TextAnchor.UpperLeft, wordWrap = true };
            style.normal.textColor = Color.yellow;
        }
        GUI.Box(new Rect(10, 10, Screen.width - 20, Screen.height * 0.35f), live + "\n" + lastTap, style);
    }
}
