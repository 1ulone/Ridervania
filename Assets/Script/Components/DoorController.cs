using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private GameObject doorTop;
    [SerializeField] private GameObject doorBottom;
    private BoxCollider2D wallCollider;
    
    private void Start()
    {
        wallCollider = GetComponent<BoxCollider2D>();
    }

    public void OpenDoor()
    {
        wallCollider.enabled = false;
        doorTop.gameObject.SetActive(false);
        doorBottom.gameObject.SetActive(false);
    }
}
