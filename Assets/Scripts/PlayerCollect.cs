using UnityEngine;
using TMPro;

public class PlayerCollect : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public int healAmount = 1;

    public AudioClip coinSound;
    public AudioClip healthSound;

    private int coins;
    private PlayerHealth playerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            CollectCoins(collision.gameObject);
        }
        else if (collision.CompareTag("Health"))
        {
            CollectHealth(collision.gameObject);
        }
    }

    void CollectCoins(GameObject item)
    {
        coins++;
        UpdateCoinText();
        AudioManager.Instance.PlaySound(coinSound);
        Destroy(item);
    }

    void CollectHealth(GameObject item)
    {
        playerHealth.Heal(healAmount);
        AudioManager.Instance.PlaySound(healthSound);
        Destroy(item);
    }

    void UpdateCoinText()
    {
        coinText.text = coins.ToString();
    }

}
