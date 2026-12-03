using UnityEngine;
using UnityEngine.UI;

namespace Game.Core.UI
{
    /// <summary>
    /// Memutar animasi frame-by-frame dari daftar Sprite pada UI Image atau SpriteRenderer.
    /// Cocok untuk efek visual seperti Animasi Kertas Jatuh di awal scene.
    /// </summary>
    public class SpriteFrameAnimator : MonoBehaviour
    {
        [Header("Frames")]
        [SerializeField] private Sprite[] frames;

        [Header("Playback")]
        [SerializeField] private float framesPerSecond = 10f;
        [SerializeField] private bool loop = true;
        [Tooltip("Jeda (detik) sebelum animasi mengulang lagi saat Loop aktif.")]
        [SerializeField] private float loopDelay = 1.2f;
        [SerializeField] private bool playOnEnable = true;
        [SerializeField] private bool hideWhenIdle = true;
        [SerializeField] private bool useUnscaledTime = true;

        private Image uiImage;
        private SpriteRenderer spriteRenderer;

        private int currentIndex;
        private float timer;
        private float delayTimer;
        private bool isPlaying;
        private bool waitingLoopDelay;

        private void Awake()
        {
            uiImage = GetComponent<Image>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            if (playOnEnable)
            {
                Play();
            }
        }

        public void Play()
        {
            if (frames == null || frames.Length == 0) return;

            currentIndex = 0;
            timer = 0f;
            delayTimer = 0f;
            waitingLoopDelay = false;
            isPlaying = true;
            SetVisible(true);
            ApplyFrame(0);
        }

        public void Stop()
        {
            isPlaying = false;
            waitingLoopDelay = false;
            if (hideWhenIdle) SetVisible(false);
        }

        private void Update()
        {
            if (!isPlaying || frames == null || frames.Length == 0) return;

            float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

            if (waitingLoopDelay)
            {
                delayTimer += dt;
                if (delayTimer >= loopDelay)
                {
                    waitingLoopDelay = false;
                    delayTimer = 0f;
                    currentIndex = 0;
                    SetVisible(true);
                    ApplyFrame(currentIndex);
                }
                return;
            }

            float frameDuration = 1f / Mathf.Max(1f, framesPerSecond);
            timer += dt;

            while (timer >= frameDuration)
            {
                timer -= frameDuration;
                currentIndex++;

                if (currentIndex >= frames.Length)
                {
                    if (loop)
                    {
                        if (loopDelay > 0f)
                        {
                            waitingLoopDelay = true;
                            delayTimer = 0f;
                            if (hideWhenIdle) SetVisible(false);
                            return;
                        }
                        currentIndex = 0;
                    }
                    else
                    {
                        isPlaying = false;
                        if (hideWhenIdle) SetVisible(false);
                        return;
                    }
                }

                ApplyFrame(currentIndex);
            }
        }

        private void ApplyFrame(int index)
        {
            if (index < 0 || index >= frames.Length) return;
            Sprite s = frames[index];
            if (uiImage != null) uiImage.sprite = s;
            if (spriteRenderer != null) spriteRenderer.sprite = s;
        }

        private void SetVisible(bool visible)
        {
            if (uiImage != null) uiImage.enabled = visible;
            if (spriteRenderer != null) spriteRenderer.enabled = visible;
        }
    }
}
