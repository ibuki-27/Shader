using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class NightVisionController : MonoBehaviour
{
    [SerializeField] private ScriptableRendererFeature nightVisionFeature;
    [SerializeField] private GameObject normalKey;
    [SerializeField] private GameObject nightVisionKey;

    private bool isNightVision = false;
    private bool hasNormalKey = false;
    private bool hasNightVisionKey = false;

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
        normalKey.SetActive(!isNightVision && !hasNormalKey);
        nightVisionKey.SetActive(isNightVision && !hasNightVisionKey);
    }

    public void CollectKey(bool isNightVisionKey)
    {
        if (isNightVisionKey)
        {
            hasNightVisionKey = true;
            Debug.Log("暗視モードのカギを取得");
        }
        else
        {
            hasNormalKey = true;
            Debug.Log("通常モードのカギを取得");
        }

        UpdateKeyVisibility();
    }
}
