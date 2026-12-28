using UnityEngine;

public class SideZoneTrigger : MonoBehaviour
{
    public wallmanager wm;
    public bool isLeftSide;

    private void OnTriggerEnter2D(Collider2D other)
    {
        wm.OnZoneEnter(isLeftSide, other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        wm.OnZoneExit(isLeftSide, other);
    }
}