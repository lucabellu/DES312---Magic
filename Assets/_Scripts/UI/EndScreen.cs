using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    //stats to show, time lasted, number of times each spell used, damage each spell dealt, total damage

    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject endScreenContainer;

    [SerializeField] private TextMeshProUGUI timeLastedText;

    [SerializeField] private TextMeshProUGUI fireballStats;
    [SerializeField] private TextMeshProUGUI followStats;
    [SerializeField] private TextMeshProUGUI orbitStats;
    [SerializeField] private TextMeshProUGUI teleportStats;

    [SerializeField] private TextMeshProUGUI totalDamageText;
    [SerializeField] private TextMeshProUGUI enemiesDefeatedText;

    private void OnEnable() {
        PlayerMovement.Instance.OnPlayerDeath += OnPlayerDeath;
    }

    private void OnDisable() {
        PlayerMovement.Instance.OnPlayerDeath -= OnPlayerDeath;
    }


    private void OnPlayerDeath() {
        SetStats(CastSpell.Instance.Stats());
        ShowMenu();
    }

    private void Awake() {
        endScreenContainer.SetActive(false);
    }

    public void ShowMenu() {
        Time.timeScale = 0f;
        hud.SetActive(false);
        endScreenContainer.SetActive(true);
    }

    public void SetStats(GameStats stats) {
        timeLastedText.text = $"Time lasted: {Mathf.Floor(stats.timeElapsed / 60).ToString("00") + " : " + Mathf.FloorToInt(stats.timeElapsed % 60).ToString("00")}";
        fireballStats.text = $"Fireball damage: {stats.fireballDamage}, DPS: {(int)stats.fireballDamage / (int)stats.timeElapsed}";
        followStats.text = $"Follow damage: {stats.followDamage}, DPS: {(int)stats.followDamage / (int)stats.timeElapsed}";
        orbitStats.text = $"Orbit damage: {stats.orbitDamage}, DPS: {(int)stats.orbitDamage / (int)stats.timeElapsed}";
        teleportStats.text = $"Teleport damage: {stats.teleportDamage}, DPS: {(int)stats.teleportDamage / (int)stats.timeElapsed}";
        totalDamageText.text = $"Total damage: {stats.totalDamage}, DPS: {(int)stats.totalDamage / (int)stats.timeElapsed}";
        enemiesDefeatedText.text = $"Enemies defeated: {stats.enemiesDefeated}";
    }

    public void RestartGame() {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu() {
        Time.timeScale = 1f;

        SceneManager.LoadScene(0);
    }
}
