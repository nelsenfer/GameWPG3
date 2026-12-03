using UnityEngine;
using Ink.UnityIntegration;
using Game.Core;
using Game.Dialogue.Core;

namespace Game.Progression
{
    /// <summary>
    /// Memutar narasi 1 kali saat MC mendekati penghalang kertas jatuh di sisi kanan Dunia Lain,
    /// memberi petunjuk agar MC mencari jalan/cara lain di arah sebaliknya (kiri).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class PaperBarrierHintTrigger : MonoBehaviour
    {
        [SerializeField] private InkFile hintInk;
        [SerializeField] private string objectiveAfterHint = "Cari cara lain di sisi kiri untuk menghentikan kertas jatuh";

        private bool hasTriggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasTriggered || hintInk == null) return;
            if (!other.CompareTag("Player") && other.GetComponent<PlayerController>() == null) return;

            var dm = FindFirstObjectByType<DialogueManager>();
            if (dm == null || dm.IsDialogueActive) return;

            hasTriggered = true;
            dm.StartDialogue(hintInk, () =>
            {
                if (!string.IsNullOrWhiteSpace(objectiveAfterHint))
                {
                    var progress = FindFirstObjectByType<StoryProgress>();
                    if (progress != null) progress.SetObjective(objectiveAfterHint);
                }
            });
        }
    }
}
