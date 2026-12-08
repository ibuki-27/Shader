using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        NightVisionController controller = other.GetComponentInParent<NightVisionController>();

        if (controller == null) return;

        if (controller.HasAllKeys())
        {
            Debug.Log("ゲームクリア!");

            SceneManager.LoadScene("GoalScene");
        }
        else
        {
            Debug.Log("まだカギが揃っていません。");
        }
    }
}
