using Project.Battle;
using Project.UI;
using UnityEngine;

namespace Project.Visual
{
    [DefaultExecutionOrder(10010)]
    public sealed class ShieldVisual : MonoBehaviour
    {
        const float AppearSeconds = .16f;
        const float FadeStart = .32f;
        const float Duration = .58f;
        static Sprite rimArt;

        Unit unit;
        BattleFlow flow;
        SpriteRenderer rim;
        bool started;
        float age;

        public static void PlayGrant(Unit target)
        {
            if (!SharedSettings.EffectsEnabled) return;
            if (!target.TryGetComponent<ShieldVisual>(out var visual))
                visual = target.gameObject.AddComponent<ShieldVisual>();

            visual.started = false;
            visual.age = 0f;
            if (visual.rim) visual.rim.enabled = false;
            visual.enabled = true;
        }

        void Awake()
        {
            unit = GetComponent<Unit>();
            flow = FindFirstObjectByType<BattleFlow>();
        }

        void LateUpdate()
        {
            bool inWave = !flow || flow.Current == BattleFlow.Phase.Marching ||
                flow.Current == BattleFlow.Phase.Fighting;
            if (!inWave || !unit.IsAlive || unit.Shield <= 0f || !SharedSettings.EffectsEnabled)
            {
                enabled = false;
                return;
            }

            // A wave can grant armour before this ally enters the battlefield.
            if (!unit.Mythic || !unit.Mythic.Deployed) return;
            if (!started)
            {
                if (!rim && !CreateRim()) { enabled = false; return; }
                started = true;
                SkillEffects.FootRing(unit, new Color(.34f, .84f, 1f), .45f);
            }

            if (Time.timeScale > 0f) age += Time.unscaledDeltaTime;
            if (age >= Duration) { enabled = false; return; }

            float enter = Mathf.SmoothStep(0f, 1f, age / AppearSeconds);
            float fade = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(FadeStart, Duration, age));
            float scale = Mathf.Lerp(.82f, 1f, enter) + .045f * fade;
            Draw(scale, enter * (1f - fade));
        }

        bool CreateRim()
        {
            if (!rimArt) rimArt = Resources.Load<Sprite>("ShieldVfx/rim-v2");
            if (!rimArt) rimArt = Resources.Load<Sprite>("ShieldVfx/rim");
            if (!rimArt) return false;
            rim = new GameObject("Shield Rim").AddComponent<SpriteRenderer>();
            rim.transform.SetParent(transform, false);
            rim.sprite = rimArt;
            rim.sortingOrder = 3;
            return true;
        }

        void Draw(float scale, float alpha)
        {
            var fit = UnitEffectFit.For(unit);
            var artSize = rim.sprite.bounds.size;
            var parentScale = transform.lossyScale;
            float width = fit.Width * 1.27f * scale;
            float height = fit.Height * 1.26f * scale;
            float facing = Mathf.Sign(transform.TransformVector(Vector3.right).x);
            rim.transform.localScale = new Vector3(
                facing * width / (artSize.x * Mathf.Max(.001f, Mathf.Abs(parentScale.x))),
                height / (artSize.y * Mathf.Max(.001f, Mathf.Abs(parentScale.y))), 1f);
            rim.transform.position = new Vector3(fit.Center.x, fit.Feet.y + height * .43f, fit.Feet.z);
            rim.color = new Color(1f, 1f, 1f, alpha);
            rim.enabled = true;
        }

        void OnDisable()
        {
            if (rim) rim.enabled = false;
        }
    }
}
