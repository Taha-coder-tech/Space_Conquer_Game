// Location: Assets/Scripts/UI/UIScreen.cs
using UnityEngine;
using System.Collections;

namespace SpaceConquest
{
    /// <summary>
    /// Base class for all UI screens
    /// Handles show/hide animations
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class UIScreen : MonoBehaviour
    {
        [Header("═══ ANIMATION SETTINGS ═══")]
        [SerializeField] protected float fadeInDuration = 0.3f;
        [SerializeField] protected float fadeOutDuration = 0.3f;
        [SerializeField] protected AnimationType animationType = AnimationType.Fade;

        [Header("═══ SCALE ANIMATION ═══")]
        [SerializeField] protected Vector3 scaleFrom = new Vector3(0.8f, 0.8f, 1f);
        [SerializeField] protected Vector3 scaleTo = Vector3.one;

        protected CanvasGroup canvasGroup;
        protected RectTransform rectTransform;
        protected Coroutine currentAnimation;
        protected bool isVisible = false;

        public bool IsVisible => isVisible;

        // ═══════════════════════════════════════════
        // VIRTUAL METHODS - Child classes can override these
        // ═══════════════════════════════════════════

        protected virtual void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            
            rectTransform = GetComponent<RectTransform>();

            // Start hidden
            gameObject.SetActive(false);
        }

        protected virtual void Start()
        {
        }

        protected virtual void OnShown()
        {
        }

        protected virtual void OnHidden()
        {
        }

        // ═══════════════════════════════════════════
        // SHOW / HIDE METHODS
        // ═══════════════════════════════════════════

        /// <summary>
        /// Show this screen with animation
        /// </summary>
        public virtual void Show()
        {
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }

            gameObject.SetActive(true);
            isVisible = true;

            currentAnimation = StartCoroutine(ShowAnimation());

            OnShown();
        }

        /// <summary>
        /// Hide this screen with animation
        /// </summary>
        public virtual void Hide()
        {
            if (!gameObject.activeInHierarchy) return;

            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }

            currentAnimation = StartCoroutine(HideAnimation());

            OnHidden();
        }

        /// <summary>
        /// Show animation coroutine
        /// </summary>
        protected virtual IEnumerator ShowAnimation()
        {
            switch (animationType)
            {
                case AnimationType.Fade:
                    yield return FadeIn();
                    break;

                case AnimationType.Scale:
                    yield return ScaleIn();
                    break;

                case AnimationType.FadeAndScale:
                    yield return FadeAndScaleIn();
                    break;

                case AnimationType.Instant:
                default:
                    canvasGroup.alpha = 1f;
                    break;
            }
        }

        /// <summary>
        /// Hide animation coroutine
        /// </summary>
        protected virtual IEnumerator HideAnimation()
        {
            switch (animationType)
            {
                case AnimationType.Fade:
                    yield return FadeOut();
                    break;

                case AnimationType.Scale:
                    yield return ScaleOut();
                    break;

                case AnimationType.FadeAndScale:
                    yield return FadeAndScaleOut();
                    break;

                case AnimationType.Instant:
                default:
                    canvasGroup.alpha = 0f;
                    break;
            }

            gameObject.SetActive(false);
            isVisible = false;
        }

        // ═══════════════════════════════════════════
        // ANIMATION IMPLEMENTATIONS
        // ═══════════════════════════════════════════

        protected IEnumerator FadeIn()
        {
            canvasGroup.alpha = 0f;
            float elapsed = 0f;

            while (elapsed < fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
                yield return null;
            }

            canvasGroup.alpha = 1f;
        }

        protected IEnumerator FadeOut()
        {
            canvasGroup.alpha = 1f;
            float elapsed = 0f;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
                yield return null;
            }

            canvasGroup.alpha = 0f;
        }

        protected IEnumerator ScaleIn()
        {
            if (rectTransform == null) yield break;
            
            rectTransform.localScale = scaleFrom;
            canvasGroup.alpha = 1f;
            float elapsed = 0f;

            while (elapsed < fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / fadeInDuration;
                rectTransform.localScale = Vector3.Lerp(scaleFrom, scaleTo, t);
                yield return null;
            }

            rectTransform.localScale = scaleTo;
        }

        protected IEnumerator ScaleOut()
        {
            if (rectTransform == null) yield break;
            
            rectTransform.localScale = scaleTo;
            canvasGroup.alpha = 1f;
            float elapsed = 0f;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / fadeOutDuration;
                rectTransform.localScale = Vector3.Lerp(scaleTo, scaleFrom, t);
                yield return null;
            }

            rectTransform.localScale = scaleFrom;
        }

        protected IEnumerator FadeAndScaleIn()
        {
            if (rectTransform == null)
            {
                yield return FadeIn();
                yield break;
            }
            
            canvasGroup.alpha = 0f;
            rectTransform.localScale = scaleFrom;
            float elapsed = 0f;

            while (elapsed < fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / fadeInDuration;
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
                rectTransform.localScale = Vector3.Lerp(scaleFrom, scaleTo, t);
                yield return null;
            }

            canvasGroup.alpha = 1f;
            rectTransform.localScale = scaleTo;
        }

        protected IEnumerator FadeAndScaleOut()
        {
            if (rectTransform == null)
            {
                yield return FadeOut();
                yield break;
            }
            
            canvasGroup.alpha = 1f;
            rectTransform.localScale = scaleTo;
            float elapsed = 0f;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / fadeOutDuration;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
                rectTransform.localScale = Vector3.Lerp(scaleTo, scaleFrom, t);
                yield return null;
            }

            canvasGroup.alpha = 0f;
            rectTransform.localScale = scaleFrom;
        }
    }

    public enum AnimationType
    {
        Instant,
        Fade,
        Scale,
        FadeAndScale
    }
}