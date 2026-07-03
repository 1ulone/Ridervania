using UnityEngine;
using UnityEngine.UI;

public class HidePanel : MonoBehaviour
{
    [SerializeField] Image panel;

    public void hide()
        => panel.enabled = true;

    public void unhide()
        => panel.enabled = false;
}
