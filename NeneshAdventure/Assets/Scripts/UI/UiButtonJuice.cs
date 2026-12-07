using UnityEngine;
using UnityEngine.EventSystems;
using NeneshAdventure.Core;

namespace NeneshAdventure.UI
{
    /// <summary>
    /// Adds tactile pixel-game hover/press spring scaling and hover SFX to any uGUI Button.
    /// Runs on unscaled time so Pause & Inventory buttons stay responsive at Time.timeScale = 0.
    /// </summary>
    public class UiButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        Vector3 _baseScale = Vector3.one;
        float _targetMul = 1f;
        float _curMul = 1f;

        void Awake()
        {
            _baseScale = transform.localScale;
        }

        void OnEnable()
        {
            _targetMul = 1f;
            _curMul = 1f;
            transform.localScale = _baseScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _targetMul = 1.05f;
            if (Application.isPlaying)
                GameAudioManager.Instance.PlaySfx(SfxKind.UiHover, 0.04f);
        }

        public void OnPointerExit(PointerEventData eventData) => _targetMul = 1f;
        public void OnPointerDown(PointerEventData eventData) => _targetMul = 0.96f;
        public void OnPointerUp(PointerEventData eventData) => _targetMul = 1.04f;

        void Update()
        {
            if (Mathf.Approximately(_curMul, _targetMul)) return;
            _curMul = Mathf.Lerp(_curMul, _targetMul, Time.unscaledDeltaTime * 18f);
            transform.localScale = _baseScale * _curMul;
        }
    }
}
