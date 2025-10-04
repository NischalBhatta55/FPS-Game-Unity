using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerManager : MonoBehaviour
{
    public static int playerHP = 100;
    public int maxHP = 100;
    public TextMeshProUGUI playerHPText;
    public GameObject bloodOverlay;

    public static bool isGameOver;
    void Start()
    {
        isGameOver = false;
        playerHP = maxHP;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerHPText != null)
            playerHPText.text = "HP: " + playerHP;
        if (isGameOver)
        {
            // Reload original level like before; ensure time scale is normal
            Time.timeScale = 1f;
            SceneManager.LoadScene("Level");
        }
    }

    public IEnumerator TakeDamage(int damageAmount)
    {
        if (isGameOver) yield break;

        if (bloodOverlay != null) bloodOverlay.SetActive(true);
        playerHP = Mathf.Clamp(playerHP - damageAmount, 0, maxHP);
        if (playerHP <= 0)
        {
            isGameOver = true;
        }

        yield return new WaitForSeconds(1);
        if (bloodOverlay != null) bloodOverlay.SetActive(false);

    }
}
