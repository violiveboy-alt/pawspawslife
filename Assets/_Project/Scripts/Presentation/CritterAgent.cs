#nullable enable
using UnityEngine;

namespace AnimaLife.Presentation
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CritterAgent : MonoBehaviour
    {
        [SerializeField] private CritterProfile profile = new CritterProfile();
        [SerializeField] private float moveSpeed = 1.6f;
        [SerializeField] private float decisionInterval = 2.5f;
        private SpriteRenderer _renderer = null!;
        private Vector2 _destination;
        private float _decisionTimer;
        private float _needTimer;

        public CritterProfile Profile => profile;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.color = profile.FurColor;
            _decisionTimer = Random.Range(0.2f, decisionInterval);
            _destination = transform.position;
        }

        public void Initialize(CritterProfile newProfile)
        {
            profile = newProfile;
            if (_renderer != null) _renderer.color = profile.FurColor;
        }

        private void Update()
        {
            _needTimer += Time.deltaTime;
            if (_needTimer >= 1f)
            {
                _needTimer = 0f;
                profile.Hunger = Mathf.Min(100f, profile.Hunger + 1.1f);
                profile.Energy = Mathf.Max(0f, profile.Energy - 0.35f);
                profile.Social = Mathf.Max(0f, profile.Social - 0.2f);
                profile.Happiness = Mathf.Clamp(profile.Happiness + (profile.Social > 35 ? 0.1f : -0.25f), 0f, 100f);
            }

            _decisionTimer -= Time.deltaTime;
            if (_decisionTimer <= 0f)
            {
                ChooseAction();
                _decisionTimer = decisionInterval * Random.Range(0.7f, 1.4f);
            }

            Vector2 next = Vector2.MoveTowards(transform.position, _destination, moveSpeed * Time.deltaTime);
            transform.position = new Vector3(next.x, next.y, transform.position.z);
        }

        private void ChooseAction()
        {
            if (profile.Energy < 20f)
            {
                profile.Energy = Mathf.Min(100f, profile.Energy + 9f);
                _destination = transform.position;
                return;
            }

            if (profile.Hunger > 75f)
            {
                profile.Hunger = Mathf.Max(0f, profile.Hunger - 12f);
                profile.Happiness = Mathf.Min(100f, profile.Happiness + 2f);
            }
            else if (profile.Social < 35f)
            {
                profile.Social = Mathf.Min(100f, profile.Social + 8f);
                profile.Happiness = Mathf.Min(100f, profile.Happiness + 1.5f);
            }

            _destination = new Vector2(Random.Range(-8f, 8f), Random.Range(-4f, 4f));
            Vector2 direction = _destination - (Vector2)transform.position;
            if (direction.sqrMagnitude > 0.01f) _renderer.flipX = direction.x < 0f;
        }

        private void OnMouseDown()
        {
            AnimaLifeBootstrap.Select(this);
        }
    }
}
