using System.Collections;
using TMPro;
using UnityEngine;

public class LineByLineFader : MonoBehaviour
{
    [SerializeField] private TMP_Text textComponent;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float delayBetweenLines = 0.2f;

    private Coroutine fadeRoutine;

    /// <summary>True while lines are still fading in.</summary>
    public bool IsPlaying { get; private set; }

    private void Awake()
    {
        if (textComponent == null)
            textComponent = GetComponent<TMP_Text>();
    }

    public void ShowText(string fullText)
    {
        StopFade();
        IsPlaying = true;
        fadeRoutine = StartCoroutine(FadeLinesRoutine(fullText));
    }

    /// <summary>Stops the fade and shows the whole text at full opacity.</summary>
    public void ShowAllImmediately()
    {
        StopFade();
        IsPlaying = false;
        // Regenerates the mesh with the original (opaque) vertex colors
        textComponent.ForceMeshUpdate();
    }

    private void StopFade()
    {
        if (fadeRoutine != null) {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }
    }

    private IEnumerator FadeLinesRoutine(string fullText)
    {
        textComponent.text = fullText;
        textComponent.ForceMeshUpdate();

        TMP_TextInfo textInfo = textComponent.textInfo;
        int totalLines = textInfo.lineCount;

        // 1. Set all characters to completely transparent (alpha = 0) initially
        SetAllCharactersAlpha(textInfo, 0);
        textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

        // 2. Loop through each line and fade it in
        for (int lineIndex = 0; lineIndex < totalLines; lineIndex++) {
            if (delayBetweenLines > 0f)
                yield return new WaitForSeconds(delayBetweenLines);

            TMP_LineInfo lineInfo = textInfo.lineInfo[lineIndex];
            float elapsedTime = 0f;

            while (elapsedTime < fadeDuration) {
                elapsedTime += Time.deltaTime;
                byte alpha = (byte)Mathf.Clamp(Mathf.Lerp(0, 255, elapsedTime / fadeDuration), 0, 255);

                SetLineAlpha(textInfo, lineInfo, alpha);
                textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

                yield return null;
            }

            // Ensure the line ends at full opacity
            SetLineAlpha(textInfo, lineInfo, 255);
            textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

        }

        IsPlaying = false;
        fadeRoutine = null;
    }

    private void SetAllCharactersAlpha(TMP_TextInfo textInfo, byte alpha)
    {
        for (int i = 0; i < textInfo.characterCount; i++) {
            SetCharacterAlpha(textInfo, i, alpha);
        }
    }

    private void SetLineAlpha(TMP_TextInfo textInfo, TMP_LineInfo lineInfo, byte alpha)
    {
        for (int i = lineInfo.firstCharacterIndex; i <= lineInfo.lastCharacterIndex; i++) {
            SetCharacterAlpha(textInfo, i, alpha);
        }
    }

    private void SetCharacterAlpha(TMP_TextInfo textInfo, int charIndex, byte alpha)
    {
        TMP_CharacterInfo charInfo = textInfo.characterInfo[charIndex];

        // Skip invisible characters (spaces, newlines) as they have no mesh geometry
        if (!charInfo.isVisible) return;

        int materialIndex = charInfo.materialReferenceIndex;
        int vertexIndex = charInfo.vertexIndex;
        Color32[] vertexColors = textInfo.meshInfo[materialIndex].colors32;

        // Each character quad has 4 vertices
        vertexColors[vertexIndex + 0].a = alpha;
        vertexColors[vertexIndex + 1].a = alpha;
        vertexColors[vertexIndex + 2].a = alpha;
        vertexColors[vertexIndex + 3].a = alpha;
    }
}
