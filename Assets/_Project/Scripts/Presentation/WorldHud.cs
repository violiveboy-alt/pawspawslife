#nullable enable
using UnityEngine;

namespace AnimaLife.Presentation
{
    public sealed class WorldHud : MonoBehaviour
    {
        private GUIStyle _panel = null!;
        private GUIStyle _heading = null!;
        private GUIStyle _body = null!;

        private void Awake()
        {
            _panel = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, padding = new RectOffset(14, 14, 10, 10) };
            _heading = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            _body = new GUIStyle(GUI.skin.label) { fontSize = 13, normal = { textColor = Color.white } };
        }

        private void OnGUI()
        {
            AnimaLifeBootstrap? world = FindObjectOfType<AnimaLifeBootstrap>();
            if (world == null) return;

            GUI.Box(new Rect(16, 16, 290, 118), GUIContent.none, _panel);
            GUI.Label(new Rect(30, 25, 260, 28), "ANIMALIFE  •  ЖИВОЙ МИР", _heading);
            GUI.Label(new Rect(30, 56, 260, 22), "Жителей: " + world.Agents.Count, _body);
            GUI.Label(new Rect(30, 79, 260, 22), "Нажми на жителя, чтобы изучить его.", _body);

            CritterAgent? selected = AnimaLifeBootstrap.Selected;
            if (selected == null) return;
            CritterProfile profile = selected.Profile;
            GUI.Box(new Rect(16, 144, 290, 148), GUIContent.none, _panel);
            GUI.Label(new Rect(30, 153, 260, 26), profile.Name + "  •  " + profile.Species, _heading);
            GUI.Label(new Rect(30, 185, 260, 20), "Энергия: " + profile.Energy.ToString("0"), _body);
            GUI.Label(new Rect(30, 207, 260, 20), "Сытость: " + (100f - profile.Hunger).ToString("0"), _body);
            GUI.Label(new Rect(30, 229, 260, 20), "Общение: " + profile.Social.ToString("0"), _body);
            GUI.Label(new Rect(30, 251, 260, 20), "Настроение: " + profile.Happiness.ToString("0"), _body);
        }
    }
}
