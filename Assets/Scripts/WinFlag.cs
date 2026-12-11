using UnityEngine;
using UnityEngine.SceneManagement;

public class WinFlag : MonoBehaviour
{

    public GameObject winScreen;
    public AudioClip winSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioManager.Instance.PlaySound(winSound);
            winScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }

}
