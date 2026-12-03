using System;
using System.Collections;
using UnityEngine;
using Game.Core;

namespace Game.Progression
{
    /// <summary>
    /// Cutscene saat tombol di sisi kiri Dunia Lain ditekan:
    /// 1. Warna tombol berubah (merah -> hijau).
    /// 2. Kamera bergerak (pan) ke arah Penghalang Kertas Jatuh di sisi kanan.
    /// 3. Animasi kertas jatuh perlahan memudar (fade out) hingga menghilang & penghalang jalan terbuka.
    /// 4. Kamera kembali ke MC, lalu lanjut ke dialog berikutnya.
    /// </summary>
    public class PaperBarrierCutscene : MinigameLauncher
    {
        [Header("References")]
        [SerializeField] private PlayerController player;
        [SerializeField] private SideScrollCamera sideScrollCamera;
        [SerializeField] private GameObject paperBarrierRoot;
        [SerializeField] private SpriteRenderer paperBarrierRenderer;
        [SerializeField] private Collider2D paperBarrierSolidCollider;
        [SerializeField] private GameObject paperBarrierHintZone;
        [SerializeField] private SpriteRenderer buttonRenderer;

        [Header("Visual Tombol")]
        [SerializeField] private Color buttonPressedColor = new Color(0.28f, 0.82f, 0.48f, 1f);

        [Header("Timing Cutscene")]
        [SerializeField] private float panToBarrierDuration = 0.9f;
        [SerializeField] private float holdBeforeFadeDuration = 0.35f;
        [SerializeField] private float fadeOutDuration = 1.4f;
        [SerializeField] private float holdAfterFadeDuration = 0.35f;
        [SerializeField] private float panBackDuration = 0.9f;

        private bool isRunning;
        private bool isCleared;

        public override bool IsOpen => isRunning;
        public bool IsCleared => isCleared;

        public override void Launch(Action onSuccess)
        {
            if (isRunning) return;
            StartCoroutine(CutsceneRoutine(onSuccess));
        }

        private IEnumerator CutsceneRoutine(Action onSuccess)
        {
            isRunning = true;

            if (player == null) player = FindFirstObjectByType<PlayerController>();
            if (sideScrollCamera == null) sideScrollCamera = FindFirstObjectByType<SideScrollCamera>();

            if (player != null) player.SetFrozen(true);

            // Efek tekan tombol
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX("Pickup");

            if (buttonRenderer != null)
                buttonRenderer.color = buttonPressedColor;

            Camera cam = Camera.main;
            Transform camTr = cam != null ? cam.transform : null;

            if (sideScrollCamera != null)
                sideScrollCamera.SetCutsceneControlled(true);

            Vector3 startCamPos = camTr != null ? camTr.position : Vector3.zero;
            float barrierX = paperBarrierRoot != null ? paperBarrierRoot.transform.position.x : -9.5f;
            float clampedBarrierX = sideScrollCamera != null ? sideScrollCamera.ClampX(barrierX) : barrierX;
            Vector3 targetCamPos = new Vector3(clampedBarrierX, startCamPos.y, startCamPos.z);

            // 1. Pan kamera menuju animasi kertas jatuh
            if (camTr != null)
            {
                yield return PanCamera(camTr, startCamPos, targetCamPos, panToBarrierDuration);
            }

            yield return new WaitForSeconds(holdBeforeFadeDuration);

            // 2. Animasi kertas jatuh perlahan memudar dan menghilang
            if (paperBarrierRenderer != null)
            {
                Color c = paperBarrierRenderer.color;
                float startAlpha = c.a;
                float elapsed = 0f;

                while (elapsed < fadeOutDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / fadeOutDuration);
                    c.a = Mathf.Lerp(startAlpha, 0f, t);
                    paperBarrierRenderer.color = c;
                    yield return null;
                }

                c.a = 0f;
                paperBarrierRenderer.color = c;
            }

            // Buka penghalang jalan & matikan objek kertas jatuh
            if (paperBarrierSolidCollider != null) paperBarrierSolidCollider.enabled = false;
            if (paperBarrierHintZone != null) paperBarrierHintZone.SetActive(false);
            if (paperBarrierRoot != null) paperBarrierRoot.SetActive(false);
            isCleared = true;

            yield return new WaitForSeconds(holdAfterFadeDuration);

            // 3. Pan kamera kembali ke MC
            if (camTr != null)
            {
                float playerX = player != null ? player.transform.position.x : startCamPos.x;
                float clampedPlayerX = sideScrollCamera != null ? sideScrollCamera.ClampX(playerX) : playerX;
                Vector3 backCamPos = new Vector3(clampedPlayerX, startCamPos.y, startCamPos.z);
                yield return PanCamera(camTr, camTr.position, backCamPos, panBackDuration);
            }

            if (sideScrollCamera != null)
                sideScrollCamera.SetCutsceneControlled(false);

            if (player != null) player.SetFrozen(false);

            isRunning = false;
            onSuccess?.Invoke();
        }

        private static IEnumerator PanCamera(Transform camTr, Vector3 from, Vector3 to, float duration)
        {
            if (duration <= 0f)
            {
                camTr.position = to;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float smooth = t * t * (3f - 2f * t); // SmoothStep
                camTr.position = Vector3.Lerp(from, to, smooth);
                yield return null;
            }
            camTr.position = to;
        }
    }
}
