using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using NeneshAdventure.Core;

namespace NeneshAdventure.World
{
    public enum BiomeVfxMode { Forest, Cave, Swamp, Desert, Snow, Volcano }

    /// <summary>
    /// Pooled 2D VFX and ambient biome particle system (URP Forward+ safe: never uses SortingGroup,
    /// explicitly sets ParticleSystemRenderer.sortingOrder and Sprites/Default material).
    /// Handles fireflies, falling leaves, cave embers, swamp spores/mist, footsteps, dash afterimages, sparks, heal aura, and boss roar rings.
    /// </summary>
    public class WorldVfxPool2D : MonoBehaviour
    {
        static WorldVfxPool2D _instance;
        public static WorldVfxPool2D Instance
        {
            get
            {
                if (_instance == null)
                    _instance = FindAnyObjectByType<WorldVfxPool2D>();
                return _instance;
            }
        }

        class TimedSpriteFx
        {
            public GameObject Go;
            public SpriteRenderer Sr;
            public Vector3 Vel;
            public float Age;
            public float Duration;
            public float StartScale;
            public float EndScale;
            public Color StartColor;
        }

        ParticleSystem _firefliesPs;
        ParticleSystem _leavesPs;
        ParticleSystem _caveMotesPs;
        ParticleSystem _swampSporesPs;
        ParticleSystem _swampMistPs;
        ParticleSystem _emberPs;
        ParticleSystem _ashPs;
        ParticleSystem _snowFallPs;
        ParticleSystem _snowFlurryPs;
        ParticleSystem _desertSandPs;
        ParticleSystem _desertDustPs;
        ParticleSystem _burstPs;
        Material _spriteMat;
        Texture2D _dotTex;

        ObjectPool<TimedSpriteFx> _spritePool;
        readonly List<TimedSpriteFx> _activeSprites = new List<TimedSpriteFx>();

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;

            var shader = Shader.Find("Sprites/Default");
            _spriteMat = shader != null ? new Material(shader) : new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default"));

            _dotTex = new Texture2D(8, 8, TextureFormat.ARGB32, false);
            _dotTex.filterMode = FilterMode.Point;
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(3.5f, 3.5f));
                    _dotTex.SetPixel(x, y, d <= 3.6f ? Color.white : Color.clear);
                }
            }
            _dotTex.Apply();
            _spriteMat.mainTexture = _dotTex;

            _firefliesPs = CreateAmbientPs("Amb_Fireflies", new Color(1f, 0.90f, 0.42f, 0.72f), 0.14f, 14, 0.35f, false);
            _leavesPs = CreateAmbientPs("Amb_FallingLeaves", new Color(0.42f, 0.78f, 0.34f, 0.75f), 0.16f, 10, -0.75f, true);
            _caveMotesPs = CreateAmbientPs("Amb_CaveMotes", new Color(0.45f, 0.85f, 1.0f, 0.65f), 0.12f, 14, 0.25f, false);
            _caveMotesPs.gameObject.SetActive(false);
            _swampSporesPs = CreateAmbientPs("Amb_SwampSpores", new Color(0.55f, 1.0f, 0.72f, 0.74f), 0.15f, 16, 0.42f, false);
            _swampSporesPs.gameObject.SetActive(false);
            _swampMistPs = CreateAmbientPs("Amb_SwampMist", new Color(0.52f, 0.80f, 0.66f, 0.40f), 0.28f, 10, 0.10f, false);
            _swampMistPs.gameObject.SetActive(false);

            // Level 3 Desert: wind-blown sand grains + slow drifting dust motes
            _desertSandPs = CreateAmbientPs("Amb_DesertSand", new Color(0.98f, 0.84f, 0.56f, 0.78f), 0.10f, 40, -0.05f, false);
            var dVel = _desertSandPs.velocityOverLifetime;
            dVel.x = new ParticleSystem.MinMaxCurve(2.2f, 4.4f);
            dVel.y = new ParticleSystem.MinMaxCurve(-0.35f, 0.15f);
            var dEm = _desertSandPs.emission;
            dEm.rateOverTime = 11f;
            _desertSandPs.gameObject.SetActive(false);
            _desertDustPs = CreateAmbientPs("Amb_DesertDust", new Color(0.96f, 0.78f, 0.52f, 0.32f), 0.30f, 12, 0.06f, false);
            var duVel = _desertDustPs.velocityOverLifetime;
            duVel.x = new ParticleSystem.MinMaxCurve(0.6f, 1.4f);
            _desertDustPs.gameObject.SetActive(false);

            // Level 4 Montaña: gentle snowfall + occasional wind-blown flurries
            _snowFallPs = CreateAmbientPs("Amb_SnowFall", new Color(1f, 1f, 1f, 0.92f), 0.11f, 70, -0.9f, false);
            var sfVel = _snowFallPs.velocityOverLifetime;
            sfVel.x = new ParticleSystem.MinMaxCurve(-0.6f, 0.2f);
            sfVel.y = new ParticleSystem.MinMaxCurve(-1.4f, -0.7f);
            var sfEm = _snowFallPs.emission;
            sfEm.rateOverTime = 16f;
            _snowFallPs.gameObject.SetActive(false);
            _snowFlurryPs = CreateAmbientPs("Amb_SnowFlurry", new Color(0.9f, 0.95f, 1f, 0.6f), 0.07f, 30, -0.3f, false);
            var flVel = _snowFlurryPs.velocityOverLifetime;
            flVel.x = new ParticleSystem.MinMaxCurve(-3.6f, -1.8f);
            _snowFlurryPs.gameObject.SetActive(false);

            // Level 5 Caldera: rising embers + slowly falling ash
            _emberPs = CreateAmbientPs("Amb_Embers", new Color(1f, 0.62f, 0.22f, 0.95f), 0.08f, 50, 0.9f, false);
            var emVel = _emberPs.velocityOverLifetime;
            emVel.x = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
            emVel.y = new ParticleSystem.MinMaxCurve(0.6f, 1.6f);
            var emEm = _emberPs.emission;
            emEm.rateOverTime = 14f;
            _emberPs.gameObject.SetActive(false);
            _ashPs = CreateAmbientPs("Amb_Ash", new Color(0.35f, 0.3f, 0.32f, 0.7f), 0.09f, 30, -0.4f, false);
            _ashPs.gameObject.SetActive(false);

            _burstPs = CreateBurstPs("Pool_BurstParticles");

            _spritePool = new ObjectPool<TimedSpriteFx>(
                createFunc: () =>
                {
                    var go = new GameObject("PooledSpriteFx");
                    go.transform.SetParent(transform, false);
                    var sr = go.AddComponent<SpriteRenderer>();
                    go.SetActive(false);
                    return new TimedSpriteFx { Go = go, Sr = sr };
                },
                actionOnGet: item => item.Go.SetActive(true),
                actionOnRelease: item => item.Go.SetActive(false),
                defaultCapacity: 24,
                maxSize: 64
            );
        }

        ParticleSystem CreateAmbientPs(string goName, Color col, float size, int maxParticles, float ySpeed, bool driftDown)
        {
            var go = new GameObject(goName);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = driftDown ? 4.8f : 3.6f;
            main.startSpeed = 0.35f;
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.7f, size * 1.35f);
            main.startColor = col;
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var em = ps.emission;
            em.rateOverTime = driftDown ? 2.5f : 4.2f;

            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(22f, 10f, 0.1f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-0.55f, 0.45f);
            vel.y = new ParticleSystem.MinMaxCurve(ySpeed * 0.7f, ySpeed * 1.25f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var colLife = ps.colorOverLifetime;
            colLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(col, 0f), new GradientColorKey(col, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(col.a, 0.25f), new GradientAlphaKey(col.a, 0.75f), new GradientAlphaKey(0f, 1f) }
            );
            colLife.color = grad;

            var psr = go.GetComponent<ParticleSystemRenderer>();
            psr.sharedMaterial = _spriteMat;
            psr.sortingOrder = Sorting2DHelper.BandForeground * 20 + 2;
            return ps;
        }

        ParticleSystem CreateBurstPs(string goName)
        {
            var go = new GameObject(goName);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.28f, 0.55f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.8f, 5.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.22f);
            main.gravityModifier = 0.65f;
            main.maxParticles = 120;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var em = ps.emission;
            em.enabled = false;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var psr = go.GetComponent<ParticleSystemRenderer>();
            psr.sharedMaterial = _spriteMat;
            psr.sortingOrder = Sorting2DHelper.BandVfx * 20 + 6;
            return ps;
        }

        public void SetCaveAtmosphere(bool inCave)
        {
            SetBiomeAtmosphere(inCave ? BiomeVfxMode.Cave : BiomeVfxMode.Forest);
        }

        public void SetBiomeAtmosphere(BiomeVfxMode mode)
        {
            if (_firefliesPs != null) _firefliesPs.gameObject.SetActive(mode == BiomeVfxMode.Forest);
            if (_leavesPs != null) _leavesPs.gameObject.SetActive(mode == BiomeVfxMode.Forest);
            if (_caveMotesPs != null) _caveMotesPs.gameObject.SetActive(mode == BiomeVfxMode.Cave);
            if (_swampSporesPs != null) _swampSporesPs.gameObject.SetActive(mode == BiomeVfxMode.Swamp);
            if (_swampMistPs != null) _swampMistPs.gameObject.SetActive(mode == BiomeVfxMode.Swamp);
            if (_desertSandPs != null) _desertSandPs.gameObject.SetActive(mode == BiomeVfxMode.Desert);
            if (_snowFallPs != null) _snowFallPs.gameObject.SetActive(mode == BiomeVfxMode.Snow);
            if (_emberPs != null) _emberPs.gameObject.SetActive(mode == BiomeVfxMode.Volcano);
            if (_ashPs != null) _ashPs.gameObject.SetActive(mode == BiomeVfxMode.Volcano);
            if (_snowFlurryPs != null) _snowFlurryPs.gameObject.SetActive(mode == BiomeVfxMode.Snow);
            if (_desertDustPs != null) _desertDustPs.gameObject.SetActive(mode == BiomeVfxMode.Desert);
        }

        public void EmitBurst(Vector3 pos, Color color, int count = 10, float speed = 3.5f, float size = 0.16f)
        {
            if (_burstPs == null) return;
            var ep = new ParticleSystem.EmitParams
            {
                position = new Vector3(pos.x, pos.y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandVfx, 6)),
                startColor = color,
                startSize = size
            };
            var main = _burstPs.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            _burstPs.Emit(ep, count);
        }

        public void SpawnDustPuff(Vector3 pos, int count = 1)
        {
            var cat = SpriteCatalog.Load();
            if (cat == null || cat.VfxDustPuff == null || cat.VfxDustPuff.Length == 0)
            {
                EmitBurst(pos, new Color(0.84f, 0.80f, 0.70f, 0.85f), 5, 2.2f, 0.14f);
                return;
            }
            for (int i = 0; i < count; i++)
            {
                var fx = _spritePool.Get();
                fx.Sr.sprite = cat.VfxDustPuff[i % cat.VfxDustPuff.Length];
                fx.Sr.flipX = (i % 2 == 1);
                fx.StartColor = new Color(1f, 1f, 1f, 0.90f);
                fx.Sr.color = fx.StartColor;
                fx.Go.transform.position = new Vector3(pos.x + (i - 0.5f) * 0.25f, pos.y + 0.15f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandVfx, 2));
                fx.StartScale = 0.85f;
                fx.EndScale = 1.45f;
                fx.Go.transform.localScale = Vector3.one * fx.StartScale;
                fx.Vel = new Vector3((i % 2 == 0 ? -0.9f : 0.9f), 0.7f, 0f);
                fx.Age = 0f;
                fx.Duration = 0.28f;
                Sorting2DHelper.ApplyOrder(fx.Sr, Sorting2DHelper.BandVfx, 2);
                _activeSprites.Add(fx);
            }
        }

        public void SpawnDashAfterimage(Sprite sprite, Vector3 pos, bool flipX, Vector3 baseScale)
        {
            if (sprite == null) return;
            var fx = _spritePool.Get();
            fx.Sr.sprite = sprite;
            fx.Sr.flipX = flipX;
            fx.StartColor = new Color(0.45f, 0.82f, 1.0f, 0.52f);
            fx.Sr.color = fx.StartColor;
            fx.Go.transform.position = new Vector3(pos.x, pos.y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer, -3));
            fx.StartScale = baseScale.x;
            fx.EndScale = baseScale.x * 0.94f;
            fx.Go.transform.localScale = baseScale;
            fx.Vel = Vector3.zero;
            fx.Age = 0f;
            fx.Duration = 0.22f;
            Sorting2DHelper.ApplyOrder(fx.Sr, Sorting2DHelper.BandPlayer, -3);
            _activeSprites.Add(fx);
        }

        public void SpawnRoarRing(Vector3 pos, float maxScale = 4.6f)
        {
            var cat = SpriteCatalog.Load();
            if (cat == null || cat.VfxRoarRing == null)
            {
                EmitBurst(pos, new Color(0.55f, 0.85f, 1f, 0.9f), 18, 6.5f, 0.2f);
                return;
            }
            var fx = _spritePool.Get();
            fx.Sr.sprite = cat.VfxRoarRing;
            fx.Sr.flipX = false;
            fx.StartColor = new Color(0.75f, 0.92f, 1f, 0.92f);
            fx.Sr.color = fx.StartColor;
            fx.Go.transform.position = new Vector3(pos.x, pos.y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandVfx, 5));
            fx.StartScale = 0.6f;
            fx.EndScale = maxScale;
            fx.Go.transform.localScale = Vector3.one * fx.StartScale;
            fx.Vel = Vector3.zero;
            fx.Age = 0f;
            fx.Duration = 0.45f;
            Sorting2DHelper.ApplyOrder(fx.Sr, Sorting2DHelper.BandVfx, 5);
            _activeSprites.Add(fx);
        }

        void Update()
        {
            var cam = Camera.main;
            if (cam != null)
            {
                Vector3 cpos = cam.transform.position;
                Vector3 ambPos = new Vector3(cpos.x, cpos.y + 1.0f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandForeground, 2));
                if (_firefliesPs != null) _firefliesPs.transform.position = ambPos;
                if (_leavesPs != null) _leavesPs.transform.position = ambPos + Vector3.up * 2.5f;
                if (_caveMotesPs != null) _caveMotesPs.transform.position = ambPos;
                if (_swampSporesPs != null) _swampSporesPs.transform.position = ambPos;
                if (_desertSandPs != null) _desertSandPs.transform.position = ambPos + Vector3.left * 4f;
                if (_snowFallPs != null) _snowFallPs.transform.position = ambPos + Vector3.up * 4f;
                if (_emberPs != null) _emberPs.transform.position = ambPos + Vector3.down * 3.5f;
                if (_ashPs != null) _ashPs.transform.position = ambPos + Vector3.up * 4f;
                if (_snowFlurryPs != null) _snowFlurryPs.transform.position = ambPos + Vector3.right * 6f;
                if (_desertDustPs != null) _desertDustPs.transform.position = ambPos;
                if (_swampMistPs != null) _swampMistPs.transform.position = ambPos + Vector3.down * 1.4f;
            }

            for (int i = _activeSprites.Count - 1; i >= 0; i--)
            {
                var fx = _activeSprites[i];
                fx.Age += Time.deltaTime;
                if (fx.Age >= fx.Duration)
                {
                    _spritePool.Release(fx);
                    _activeSprites.RemoveAt(i);
                    continue;
                }
                float u = Mathf.Clamp01(fx.Age / fx.Duration);
                fx.Go.transform.position += fx.Vel * Time.deltaTime;
                float s = Mathf.Lerp(fx.StartScale, fx.EndScale, u);
                fx.Go.transform.localScale = new Vector3(s, s, 1f);
                var c = fx.StartColor;
                c.a = fx.StartColor.a * (1f - u);
                fx.Sr.color = c;
            }
        }
    }
}
