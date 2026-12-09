using System.Collections.Generic;
using UnityEngine;

namespace NeneshAdventure.Animation
{
    /// <summary>
    /// Crisp frame-by-frame 8-bit SpriteRenderer animator with clip dictionary,
    /// horizontal flip, unscaled time support (for menus/loading), and flash feedback.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFrameAnimator2D : MonoBehaviour
    {
        struct ClipData
        {
            public Sprite[] Frames;
            public float Fps;
            public bool Loop;
        }

        public bool UseUnscaledTime = false;

        readonly Dictionary<string, ClipData> _clips = new Dictionary<string, ClipData>();
        SpriteRenderer _sr;
        string _currentClip = string.Empty;
        float _timer;
        int _frameIdx;
        float _flashTimer;
        Color _baseColor = Color.white;
        Color _flashColor = Color.white;

        public SpriteRenderer Renderer
        {
            get
            {
                if (_sr == null) _sr = GetComponent<SpriteRenderer>();
                return _sr;
            }
        }

        public string CurrentClip => _currentClip;
        public bool FacingRight { get; private set; } = true;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
        }

        public void RegisterClip(string clipName, Sprite[] frames, float fps = 8f, bool loop = true)
        {
            if (string.IsNullOrEmpty(clipName) || frames == null || frames.Length == 0) return;
            _clips[clipName] = new ClipData
            {
                Frames = frames,
                Fps = Mathf.Max(1f, fps),
                Loop = loop
            };
            if (string.IsNullOrEmpty(_currentClip))
                Play(clipName, true);
        }

        public void Play(string clipName, bool forceRestart = false)
        {
            if (!_clips.TryGetValue(clipName, out var clip)) return;
            if (!forceRestart && _currentClip == clipName) return;

            _currentClip = clipName;
            _frameIdx = 0;
            _timer = 0f;
            if (Renderer != null && clip.Frames.Length > 0)
                Renderer.sprite = clip.Frames[0];
        }

        public void SetFacingRight(bool right)
        {
            FacingRight = right;
            if (Renderer != null)
                Renderer.flipX = !right;
        }

        public void SetBaseColor(Color c)
        {
            _baseColor = c;
            if (_flashTimer <= 0f && Renderer != null)
                Renderer.color = _baseColor;
        }

        public void TriggerFlash(Color flashColor, float duration = 0.14f)
        {
            _flashColor = flashColor;
            _flashTimer = Mathf.Max(_flashTimer, duration);
            if (Renderer != null) Renderer.color = _flashColor;
        }

        void Update()
        {
            float dt = UseUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

            if (_flashTimer > 0f)
            {
                _flashTimer -= dt;
                if (_flashTimer <= 0f && Renderer != null)
                    Renderer.color = _baseColor;
            }

            if (string.IsNullOrEmpty(_currentClip) || !_clips.TryGetValue(_currentClip, out var clip))
                return;
            if (clip.Frames == null || clip.Frames.Length <= 1) return;

            _timer += dt * clip.Fps;
            if (_timer >= 1f)
            {
                int advance = Mathf.FloorToInt(_timer);
                _timer -= advance;
                if (clip.Loop)
                    _frameIdx = (_frameIdx + advance) % clip.Frames.Length;
                else
                    _frameIdx = Mathf.Min(_frameIdx + advance, clip.Frames.Length - 1);

                if (Renderer != null)
                    Renderer.sprite = clip.Frames[_frameIdx];
            }
        }
    }
}
