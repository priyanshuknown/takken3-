
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public PlayerController player;
    public EnemyAI enemy;
    public Slider playerHealthSlider;
    public Slider enemyHealthSlider;

    void Start()
    {
        playerHealthSlider.maxValue = player.health;
        enemyHealthSlider.maxValue = enemy.health;
    }

    void Update()
    {
        playerHealthSlider.value = player.health;
        enemyHealthSlider.value = enemy.health;
    }
}
