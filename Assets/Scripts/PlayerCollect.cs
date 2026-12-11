using UnityEngine;
using TMPro;

public class PlayerCollect : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public int healAmount = 1;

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
        Destroy(item);
    }

    void CollectHealth(GameObject item)
    {
        playerHealth.Heal(healAmount);
        Destroy(item);
    }

    void UpdateCoinText()
    {
        coinText.text = coins.ToString();
    }

}
