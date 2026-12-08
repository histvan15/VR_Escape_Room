using UnityEngine;

public class SimpleHUD : MonoBehaviour
{
    void OnGUI()
    {
        GUI.color = Color.white;

        float dot = 6f;
        GUI.DrawTexture(new Rect(Screen.width / 2f - dot / 2f,
                                 Screen.height / 2f - dot / 2f, dot, dot),
                        Texture2D.whiteTexture);

        if (GameManager.Instance == null) return;
        string msg = GameManager.Instance.CurrentMessage;
        if (string.IsNullOrEmpty(msg)) return;

        int fontSize = Mathf.Max(18, Screen.height / 28);
        var style = new GUIStyle
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = fontSize,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            clipping = TextClipping.Overflow
        };

        Rect rect = new Rect(0f, Screen.height * 0.82f, Screen.width, fontSize * 2.5f);

        style.normal.textColor = Color.black;
        GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), msg, style);

        style.normal.textColor = Color.white;
        GUI.Label(rect, msg, style);
    }
}