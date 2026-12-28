#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace AnimaLife.Presentation
{
    public sealed class AnimaLifeBootstrap : MonoBehaviour
    {
        [SerializeField, Range(3, 40)] private int population = 12;
        [SerializeField] private int worldSeed = 2552;
        private readonly List<CritterAgent> _agents = new List<CritterAgent>();
        private static CritterAgent? _selected;

        public static CritterAgent? Selected => _selected;
        public IReadOnlyList<CritterAgent> Agents => _agents;

        private void Start()
        {
            Random.InitState(worldSeed);
            gameObject.AddComponent<WorldHud>();
            CreateGround();
            CreateResidents();
            SetupCamera();
        }

        private void CreateGround()
        {
            GameObject ground = new GameObject("World • Meadow");
            ground.transform.position = new Vector3(0f, 0f, 2f);
            SpriteRenderer renderer = ground.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateSprite(Color.white);
            renderer.color = new Color(0.31f, 0.48f, 0.32f);
            ground.transform.localScale = new Vector3(18f, 10f, 1f);
            renderer.sortingOrder = -10;
        }

        private void CreateResidents()
        {
            System.Random random = new System.Random(worldSeed);
            for (int i = 0; i < population; i++)
            {
                GameObject resident = new GameObject("Resident " + (i + 1));
                resident.transform.position = new Vector3(Random.Range(-7f, 7f), Random.Range(-3.5f, 3.5f), 0f);
                SpriteRenderer sprite = resident.AddComponent<SpriteRenderer>();
                sprite.sprite = CreateCritterSprite();
                sprite.sortingOrder = 1;
                CritterAgent agent = resident.AddComponent<CritterAgent>();
                agent.Initialize(CritterProfile.CreateRandom(random, i));
                _agents.Add(agent);
            }
        }

        private void SetupCamera()
        {
            Camera? camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                camera = cameraObject.AddComponent<Camera>();
                camera.tag = "MainCamera";
            }
            camera.orthographic = true;
            camera.orthographicSize = 5.8f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.backgroundColor = new Color(0.12f, 0.18f, 0.2f);
        }

        private static Sprite CreateSprite(Color color)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1f);
        }

        private static Sprite CreateCritterSprite()
        {
            const int size = 64;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color clear = new Color(0, 0, 0, 0);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float nx = (x - 32f) / 23f;
                float ny = (y - 28f) / 21f;
                bool body = nx * nx + ny * ny <= 1f;
                bool earLeft = InTriangle(x, y, 13, 43, 25, 43, 17, 61);
                bool earRight = InTriangle(x, y, 39, 43, 51, 43, 47, 61);
                texture.SetPixel(x, y, body || earLeft || earRight ? Color.white : clear);
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 32f);
        }

        private static bool InTriangle(int px, int py, int ax, int ay, int bx, int by, int cx, int cy)
        {
            float d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
            float d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
            float d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
            return !((d1 < 0 || d2 < 0 || d3 < 0) && (d1 > 0 || d2 > 0 || d3 > 0));
        }

        public static void Select(CritterAgent agent) => _selected = agent;
    }
}
