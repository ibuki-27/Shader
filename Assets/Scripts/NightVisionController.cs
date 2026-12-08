using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class NightVisionController : MonoBehaviour
{
    [SerializeField] private ScriptableRendererFeature nightVisionFeature;
    [SerializeField] private GameObject normalKey;
    [SerializeField] private GameObject nightVisionKey;

    private bool isNightVision = false;

    private void Awake()
    {
        nightVisionFeature.SetActive(false);

        UpdateKeyVisibility();
    }

    public void OnNightVision(InputValue value)
    {
        if (!value.isPressed) return;

        isNightVision = !isNightVision;

        nightVisionFeature.SetActive(isNightVision);

        UpdateKeyVisibility();
    }

    private void UpdateKeyVisibility()
    {
        normalKey.SetActive(!isNightVision);
        nightVisionKey.SetActive(isNightVision);
    }
}
