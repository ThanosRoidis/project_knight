using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
public class GlobalCanvasFix : MonoBehaviour
{
    void Start()
    {
        // By the time Start() runs, CanvasScaler has run its initial pass,
        // but we delay by the end of the frame to guarantee layout numbers are absolute.
        StartCoroutine(FixTiledImagesRoutine());
    }

    private IEnumerator FixTiledImagesRoutine()
    {
        // Wait until the end of the very first frame loop 
        // when all screen sizes and canvas scaling metrics are fully locked in.
        yield return new WaitForEndOfFrame();

        var images = GetComponentsInChildren<Image>(true);
        foreach (var img in images) {
            if (img != null && img.type == Image.Type.Tiled) {
                img.SetVerticesDirty();
                img.SetLayoutDirty();
            }
        }

        // Self-destruct this script component so it consumes 0% CPU memory moving forward
        Destroy(this);
    }
}
