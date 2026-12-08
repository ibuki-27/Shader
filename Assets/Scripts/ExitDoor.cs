using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    [SerializeField] private float openAngle = 25f;

    private Quaternion closedRotation;
    private bool isOpened = false;

    private void Awake()
    {
        closedRotation = transform.localRotation;
    }

    public void OpenDoor()
    {
        if (isOpened) return;

        transform.localRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);

        isOpened = true;

        Debug.Log("èoå˚ÇÃî‡Ç™äJÇ¢ÇΩ");
    }
}
