
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public PlayerController player;
    public EnemyAI enemy;
    public Text messageText;

    void Start()
    {
        StartCoroutine(StartRound());
    }

    void Update()
    {
        if (player.health <= 0)
        {
            messageText.text = "You Lose!";
            Time.timeScale = 0; // Freeze game
        }
        else if (enemy.health <= 0)
        {
            messageText.text = "You Win!";
            Time.timeScale = 0; // Freeze game
        }
    }

    IEnumerator StartRound()
    {
        messageText.text = "Fight!";
        yield return new WaitForSeconds(2);
        messageText.text = "";
    }
}
