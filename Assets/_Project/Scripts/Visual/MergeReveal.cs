using System.Collections.Generic;
using Project.Battle;
using Project.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Project.Visual
{
    // Presentation only. The board, roll and fusion resolve before this sequence begins.
    public sealed class MergeReveal : MonoBehaviour
    {
        enum Arrival { Roll, Merge, Mythic }

        internal readonly struct Ingredient
        {
            public readonly Sprite Sprite;
            public readonly Vector3 Position, Scale;
            public readonly Quaternion Rotation;
            public readonly Color Color;
            public readonly bool FlipX, FlipY;

            public Ingredient(SpriteRenderer body)
            {
                Sprite = body.sprite;
                var pose = body.transform;
                Position = pose.position;
                Rotation = pose.rotation;
                Scale = AbsoluteScale(pose);
                Color = body.color;
                FlipX = body.flipX ^ Vector3.Dot(pose.TransformVector(Vector3.right), pose.right) < 0;
                FlipY = body.flipY ^ Vector3.Dot(pose.TransformVector(Vector3.up), pose.up) < 0;
            }
        }

        const float BannerY = -670f;
        static Sprite ringArt;
        static readonly Color Violet = new(.83f, .51f, 1f);
        static readonly Color Gold = new(1f, .88f, .6f);
        readonly List<(Ingredient pose, SpriteRenderer ghost)> ingredients = new();
        SpriteRenderer body, entrant, ring, echo, pillar;
        SpriteRenderer[] sparks;
        GameObject effectsRoot;
        CanvasGroup banner;
        BattleFlow flow;
        RectTransform bannerPanel;
        Unit unit;
        Arrival arrival;
        Color tint;
        float elapsed, impact, duration;
        bool concealed;

        internal static List<Ingredient> Capture(IEnumerable<Unit> units)
        {
            if (!SharedSettings.EffectsEnabled) return null;
            var poses = new List<Ingredient>();
            foreach (var member in units)
            {
                if (!member) continue;
                var source = member.GetComponent<FrameUnitVisual>()?.BodyRenderer;
                if (source && source.enabled && source.sprite) poses.Add(new Ingredient(source));
            }
            return poses;
        }

        public static void Play(Unit unit) => StartReveal(unit, Arrival.Merge);
        internal static void Play(Unit unit, List<Ingredient> poses) => StartReveal(unit, Arrival.Merge, poses);
        internal static void Roll(Unit unit) => StartReveal(unit, Arrival.Roll);
        internal static void Mythic(Unit unit) => StartReveal(unit, Arrival.Mythic);

        static void StartReveal(Unit unit, Arrival kind, List<Ingredient> poses = null)
        {
            if (!unit) return;
            bool effects = SharedSettings.EffectsEnabled;
            if (!effects && kind != Arrival.Mythic) return;
            var previous = unit.GetComponent<MergeReveal>();
            if (previous) { previous.enabled = false; Destroy(previous); }
            var reveal = unit.gameObject.AddComponent<MergeReveal>();
            reveal.Initialize(unit, kind, poses, effects);
        }

        void Initialize(Unit owner, Arrival kind, List<Ingredient> poses, bool effects)
        {
            unit = owner;
            arrival = kind;
            flow = FindAnyObjectByType<BattleFlow>();
            impact = kind == Arrival.Roll ? .23f : kind == Arrival.Mythic ? .62f : poses != null && poses.Count > 0 ? .66f : 0;
            duration = kind == Arrival.Mythic ? 2.82f : impact + .78f;
            tint = kind == Arrival.Mythic ? Violet : kind == Arrival.Roll && unit.Definition.Rank == Project.Data.Rank.Common
                ? new Color(.77f, .96f, .69f) : PrepUnitRing.ColorForRank(unit.Definition.Rank);

            if (kind == Arrival.Mythic) BuildBanner();
            if (!effects) return;
            body = unit.GetComponent<FrameUnitVisual>()?.BodyRenderer;
            if (!body || !body.sprite || body.forceRenderingOff) return;

            effectsRoot = new GameObject("Ally arrival VFX");
            effectsRoot.transform.SetParent(unit.transform, true);
            var grouping = unit.GetComponent<SortingGroup>();
            int layer = grouping ? grouping.sortingLayerID : body.sortingLayerID;
            ring = Sprite("Impact ring", RingArt(), layer, body.sortingOrder - 2);
            echo = Sprite("Echo ring", ring.sprite, layer, body.sortingOrder - 1);
            if (kind == Arrival.Mythic)
                pillar = Sprite("Summon pillar", Resources.Load<Sprite>("Anim/LevelUp/lu-pillar"), layer, body.sortingOrder - 3);
            var star = Resources.Load<Sprite>("Anim/LevelUp/lu-star-small");
            if (star)
            {
                sparks = new SpriteRenderer[kind == Arrival.Roll ? 5 : kind == Arrival.Merge ? 9 : 12];
                for (int i = 0; i < sparks.Length; i++) sparks[i] = Sprite("Arrival spark", star, layer, body.sortingOrder + 1);
            }
            entrant = Sprite("Landing pose", FirstIdle(owner), layer, body.sortingOrder);
            if (poses != null)
                foreach (var pose in poses)
                {
                    var ghost = Sprite("Merge ingredient", pose.Sprite, layer, body.sortingOrder);
                    ghost.flipX = pose.FlipX;
                    ghost.flipY = pose.FlipY;
                    ingredients.Add((pose, ghost));
                }

            body.forceRenderingOff = true;
            concealed = true;
            DrawWorld(0);
        }

        void LateUpdate()
        {
            if (!unit.IsAlive || (flow && flow.Current != BattleFlow.Phase.Prep))
            {
                enabled = false;
                Destroy(this);
                return;
            }
            if (SharedSettings.IsPaused) return;
            elapsed += Time.unscaledDeltaTime;
            if (effectsRoot && !SharedSettings.EffectsEnabled) ClearWorld();
            if (effectsRoot) DrawWorld(elapsed);
            if (banner) DrawBanner();
            if (elapsed < duration) return;
            enabled = false;
            Destroy(this);
        }

        void DrawWorld(float time)
        {
            var fit = UnitEffectFit.For(unit);
            float after = time - impact;
            bool mythic = arrival == Arrival.Mythic;
            bool roll = arrival == Arrival.Roll;
            float fade = after < 0 ? 0 : Mathf.Clamp01(1 - after / (mythic ? .93f : .72f));
            float spread = Out(after / .34f);
            float charge = impact > 0 ? Mathf.Clamp01(time / impact) : 0;
            float width = fit.FootWidth * (.68f + spread * .8f);

            float cue = after < 0 ? charge * (roll ? .85f : .72f) : fade;
            DrawRing(ring, fit, after < 0 ? fit.FootWidth * Mathf.Lerp(.52f, .85f, charge) : width, tint, cue);
            float delay = mythic ? .155f : .07f;
            float echoAlpha = !roll && after >= delay ? fade * .78f : 0;
            DrawRing(echo, fit, width * (1 + .25f * Out((after - delay) / .3f)), mythic ? Gold : Color.white, echoAlpha);

            if (pillar)
            {
                float beam = after < 0 ? Out((charge - .16f) / .84f) * .75f : Mathf.Clamp01(1 - after / .51f);
                pillar.enabled = beam > 0 && pillar.sprite;
                if (pillar.enabled)
                {
                    pillar.color = Alpha(Color.Lerp(Violet, Gold, .25f), beam);
                    UnitEffectFit.PlaceAt(pillar.transform, pillar.sprite, fit.Feet,
                        new Vector2(.5f, .08f), new Vector2(fit.Width * 1.17f, fit.Height * (1.1f + .95f * charge)));
                }
            }

            foreach (var (pose, ghost) in ingredients)
            {
                ghost.enabled = after < 0;
                if (!ghost.enabled) continue;
                float join = Out((time - .22f) / .44f);
                ghost.color = Alpha(pose.Color, pose.Color.a * Mathf.Clamp01(-after / .11f));
                ghost.transform.SetPositionAndRotation(Vector3.Lerp(pose.Position, fit.Feet, join), pose.Rotation);
                WorldScale(ghost.transform, pose.Scale * Mathf.Lerp(1, .66f, join));
            }

            if (concealed && after < .33f)
            {
                entrant.enabled = after >= 0;
                if (entrant.enabled)
                {
                    var pose = new Ingredient(body);
                    float settle = Mathf.Clamp01(after / .33f);
                    float lift = mythic ? .48f * (1 - Mathf.Pow(Mathf.Clamp01(after / .155f), 2))
                        : Mathf.Sin(settle * Mathf.PI) * .18f * (1 - settle);
                    float scale = .77f + .23f * Out(after / .175f) + .10f * Mathf.Sin(settle * Mathf.PI);
                    entrant.flipX = pose.FlipX;
                    entrant.flipY = pose.FlipY;
                    entrant.color = Alpha(pose.Color, pose.Color.a * Mathf.Clamp01((after + .01f) / .062f));
                    entrant.transform.SetPositionAndRotation(fit.Feet + Vector3.up * (fit.Height * lift), pose.Rotation);
                    WorldScale(entrant.transform, pose.Scale * scale);
                }
            }
            else if (concealed)
            {
                body.forceRenderingOff = false;
                entrant.enabled = false;
                concealed = false;
            }

            if (sparks == null) return;
            for (int i = 0; i < sparks.Length; i++)
            {
                var spark = sparks[i];
                spark.enabled = fade > 0;
                if (!spark.enabled) continue;
                float angle = i * 2 * Mathf.PI / sparks.Length;
                float drift = Out(after / (.45f + i * .018f));
                spark.color = Alpha(i % 2 == 0 ? (mythic ? Gold : Color.white) : tint, fade);
                spark.transform.position = fit.Feet + new Vector3(
                    Mathf.Cos(angle) * fit.Width * (.2f + drift * .63f),
                    Mathf.Sin(angle) * fit.FootDepth * .45f + fit.Height * drift * (.18f + i % 4 * .15f), 0);
                float size = fit.Width * (i % 3 == 0 ? .13f : .085f) * Mathf.Lerp(.5f, 1f, fade);
                WorldScale(spark.transform, Vector3.one * (size / spark.sprite.bounds.size.x));
            }
        }

        void BuildBanner()
        {
            var root = new GameObject("Mythic summon banner", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 220;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1125, 2436);
            scaler.matchWidthOrHeight = 0;
            banner = root.GetComponent<CanvasGroup>();
            banner.blocksRaycasts = banner.interactable = false;
            banner.alpha = 0;

            var safe = Rect(root.transform, "Safe area", Vector2.zero, Vector2.zero);
            SafeAreaRoot.Attach(safe);
            bannerPanel = Rect(safe, "Mythic card", new Vector2(0, BannerY), new Vector2(970, 245));
            bannerPanel.anchorMin = bannerPanel.anchorMax = new Vector2(.5f, 1f);
            var border = bannerPanel.gameObject.AddComponent<Image>();
            BattleUiSkin.Skin(border, BattleUiSkin.Navy);
            border.color = new Color(.31f, .20f, .49f);
            var outline = border.gameObject.AddComponent<Outline>();
            outline.effectColor = Gold;
            outline.effectDistance = new Vector2(3, 3);

            var frame = Rect(bannerPanel, "Idle portrait frame", new Vector2(-352, 0), new Vector2(194, 194));
            var backing = frame.gameObject.AddComponent<Image>();
            BattleUiSkin.Skin(backing, BattleUiSkin.Purple);
            var portrait = Rect(frame, "Idle frame 1", Vector2.zero, new Vector2(162, 169)).gameObject.AddComponent<Image>();
            portrait.sprite = FirstIdle(unit);
            portrait.preserveAspect = true;
            BannerLabel(bannerPanel, "MYTHIC SUMMONED", 55, 38, Gold);
            BannerLabel(bannerPanel, unit.Definition.DisplayName, -36, 74, Color.white);
        }

        void DrawBanner()
        {
            float enter = Out((elapsed - (effectsRoot ? impact + .165f : 0)) / .3f);
            float leave = Mathf.Clamp01((elapsed - 2.36f) / .4f);
            banner.alpha = enter * (1 - leave);
            bannerPanel.anchoredPosition = new Vector2(-170 * (1 - enter) - 44 * leave, BannerY);
        }

        static void BannerLabel(Transform parent, string value, float y, int size, Color color)
        {
            var label = Rect(parent, value, new Vector2(110, y), new Vector2(672, 95)).gameObject.AddComponent<Text>();
            label.font = UiFonts.Display;
            label.text = value;
            label.fontSize = label.resizeTextMaxSize = size;
            label.resizeTextMinSize = 34;
            label.resizeTextForBestFit = true;
            label.color = color;
            label.alignment = TextAnchor.MiddleLeft;
            label.raycastTarget = false;
        }

        static RectTransform Rect(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            BattleUiSkin.Place(rect, Vector2.one * .5f, position, size);
            return rect;
        }

        SpriteRenderer Sprite(string name, Sprite art, int layer, int order)
        {
            var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(effectsRoot.transform, false);
            renderer.sprite = art;
            renderer.sortingLayerID = layer;
            renderer.sortingOrder = order;
            return renderer;
        }

        static Sprite FirstIdle(Unit owner)
        {
            var idle = owner.Definition.Animations?.Idle;
            return idle != null && idle.IsValid ? idle.FrameAt(0) : owner.Definition.Portrait;
        }

        static void DrawRing(SpriteRenderer sprite, UnitEffectFit fit, float width, Color color, float alpha)
        {
            sprite.enabled = alpha > 0;
            if (!sprite.enabled) return;
            sprite.color = Alpha(color, alpha);
            UnitEffectFit.PlaceAt(sprite.transform, sprite.sprite, fit.Feet, Vector2.one * .5f,
                new Vector2(width, Mathf.Max(.045f, width * .29f)));
        }

        static Sprite RingArt()
        {
            if (ringArt) return ringArt;
            const int size = 96;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float distance = Mathf.Abs(new Vector2(x + .5f - size / 2f, y + .5f - size / 2f).magnitude - 39);
                    byte ink = distance < 2.6f ? (byte)255 : (byte)42;
                    byte alpha = (byte)(255 * Mathf.Clamp01((5.2f - distance) / 1.3f));
                    pixels[y * size + x] = new Color32(ink, ink, ink, alpha);
                }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            ringArt = UnityEngine.Sprite.Create(texture, new UnityEngine.Rect(0, 0, size, size), Vector2.one * .5f);
            return ringArt;
        }

        static float Out(float value) => 1 - Mathf.Pow(1 - Mathf.Clamp01(value), 3);
        static Color Alpha(Color color, float alpha) { color.a = alpha; return color; }

        static Vector3 AbsoluteScale(Transform pose)
        {
            var scale = pose.lossyScale;
            return new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
        }

        static void WorldScale(Transform target, Vector3 scale)
        {
            var parent = AbsoluteScale(target.parent);
            target.localScale = new Vector3(scale.x / parent.x, scale.y / parent.y, scale.z / parent.z);
        }

        void ClearWorld()
        {
            if (concealed && body) body.forceRenderingOff = false;
            concealed = false;
            if (effectsRoot) { effectsRoot.SetActive(false); Destroy(effectsRoot); }
            effectsRoot = null;
        }

        void OnDisable()
        {
            ClearWorld();
            if (banner) { banner.gameObject.SetActive(false); Destroy(banner.gameObject); }
            banner = null;
        }
    }
}
