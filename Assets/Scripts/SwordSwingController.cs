using UnityEngine;

public class SwordSwingController : MonoBehaviour
{
    [SerializeField] private GameObject trailObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DisableTrail();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnableTrail()
    {
        if (trailObject != null) {
            trailObject.SetActive(true);
        }
    }

    public void DisableTrail()
    {
        if (trailObject != null) {
            trailObject.SetActive(false);
        }
    }
}
