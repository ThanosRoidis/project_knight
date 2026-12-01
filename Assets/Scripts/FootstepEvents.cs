using UnityEngine;

/// <summary>
/// Place on the same GameObject as the Animator. Add an Animation Event named "OnFootstep"
/// on the foot-contact frames of the walk/run clips.
/// </summary>
public class FootstepEvents : MonoBehaviour
{
    [SerializeField] private AudioClip[] stepClips;

    public void OnFootstep()
    {
        if (stepClips == null || stepClips.Length == 0) return;
        Shared.AudioController.Instance?.PlaySFXAt(stepClips[Random.Range(0, stepClips.Length)], transform.position);
    }
}
