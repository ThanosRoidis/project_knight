using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractableUI : Shared.Singleton<InteractableUI>
{
    [SerializeField] private TMP_Text interactTextLabel;
    [SerializeField] private TMP_Text nameTextLabel;
    [SerializeField] private GameObject promptGO;
    [SerializeField] private Image interactionProgressFill;
    [SerializeField] private Image holdIcon;
    [SerializeField] private CanvasGroup canvasGroup;

    private Interactable currentInteractable;
    private NamedAimable currentNamed;

    protected override void Awake()
    {
        base.Awake();

        if (canvasGroup == null) {
            canvasGroup = GetComponent<CanvasGroup>();

            if (canvasGroup == null) {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        Hide();
    }

    public void Show(Interactable interactable)
    {
        if (interactable == null) return;
        promptGO.SetActive(true);

        currentNamed = null;
        currentInteractable = interactable;

        bool hasInteractDuration = interactable.HasInteractDuration;

        
        holdIcon.gameObject.SetActive(hasInteractDuration);
        interactTextLabel.gameObject.SetActive(true);
        interactTextLabel.text = interactable.InteractText;
        interactTextLabel.color = interactable.InteractTextColor;
        nameTextLabel.text = interactable.AimName;
        interactionProgressFill.gameObject.SetActive(hasInteractDuration);

        SetVisible(true);
        SetProgress(interactable, interactable.ProgressNormalized);
    }

    public void ShowName(NamedAimable named)
    {
        if (named == null) return;
        promptGO.SetActive(false);

        currentInteractable = null;
        currentNamed = named;

        interactTextLabel.gameObject.SetActive(false);
        nameTextLabel.text = named.AimName;

        SetVisible(true);
    }

    public void Hide(NamedAimable named)
    {
        if (currentNamed != named) return;
        Hide();
    }

    public void Hide(Interactable interactable)
    {
        if (currentInteractable != interactable) return;
        Hide();
    }

    public void Hide()
    {
        currentInteractable = null;
        currentNamed = null;
        SetProgressRaw(0f);
        SetVisible(false);
    }

    public void SetProgress(Interactable interactable, float normalized)
    {
        if (currentInteractable != interactable) return;
        SetProgressRaw(normalized);
    }

    private void SetProgressRaw(float normalized)
    {
        if (interactionProgressFill == null || !interactionProgressFill.gameObject.activeSelf) return;
        interactionProgressFill.fillAmount = Mathf.Clamp01(normalized);
    }

    private void SetVisible(bool visible)
    {
        if (canvasGroup == null) return;

        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.blocksRaycasts = visible;
        canvasGroup.interactable = visible;
    }
}
