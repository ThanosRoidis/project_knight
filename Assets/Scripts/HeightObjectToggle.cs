using UnityEngine;

public class HeightObjectToggle : MonoBehaviour
{
    public Transform player;
    public GameObject[] targetObjects;
    public float yThreshold = 0f;

    private void Update()
    {
        bool isAbove = player.position.y >= transform.position.y;

        foreach (GameObject obj in targetObjects) {
            if (obj.activeSelf != isAbove) {
                obj.SetActive(isAbove);
            }
        }
    }
}
