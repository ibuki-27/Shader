using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using TMPro;

public class NightVisionController : MonoBehaviour
{
    [SerializeField] private ScriptableRendererFeature nightVisionFeature;
    [SerializeField] private GameObject normalKey;
    [SerializeField] private GameObject nightVisionKey;
    [SerializeField] private ExitDoor exitDoor;

    [Header("鍵の取得状況UI")]
    [SerializeField] private TMP_Text normalKeyText;
    [SerializeField] private TMP_Text nightVisionKeyText;

    private bool isNightVision = false;
    private bool hasNormalKey = false;
    private bool hasNightVisionKey = false;

    private void Awake()
    {
        nightVisionFeature.SetActive(false);

        UpdateKeyVisibility();
        UpdateKeyUI();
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
        UpdateKeyUI();

        if (HasAllKeys())
        {
            exitDoor.OpenDoor();
        }
    }

    public bool HasAllKeys()
    {
        return hasNormalKey && hasNightVisionKey;
    }

    private void UpdateKeyUI()
    {
        normalKeyText.text = "NormalKey : " + (hasNormalKey ? 1 : 0) + "/1";

        nightVisionKeyText.text = "NightVisionKey : " + (hasNightVisionKey ? 1 : 0) + "/1";
    }
}
