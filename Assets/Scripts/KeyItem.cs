using UnityEngine;

public class KeyItem : MonoBehaviour
{
    [SerializeField] private bool isNightVisionKey;

    private void OnTriggerEnter(Collider other)
    {
        NightVisionController controller = other.GetComponentInParent<NightVisionController>();

        if (controller == null) return;

        Debug.Log("プレイヤーがカギに触れた");

        controller.CollectKey(isNightVisionKey);
    }
}
