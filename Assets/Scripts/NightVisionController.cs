using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class NightVisionController : MonoBehaviour
{
    [SerializeField] private ScriptableRendererFeature nightVisionFeature;

    private bool isNightVision = false;

    private void Awake()
    {
        nightVisionFeature.SetActive(false);
    }

    public void OnNightVision(InputValue value)
    {
        if (!value.isPressed) return;

        isNightVision = !isNightVision;

        nightVisionFeature.SetActive(isNightVision);
    }
}
