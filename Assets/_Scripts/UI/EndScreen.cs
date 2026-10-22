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

    public void ShowMenu() {
        Time.timeScale = 0f;
        hud.SetActive(false);
        endScreenContainer.SetActive(true);
    }

    public void SetStats(GameStats stats) {
        timeLastedText.text = Mathf.Floor(stats.timeElapsed / 60).ToString("00") + " : " + Mathf.FloorToInt(stats.timeElapsed % 60).ToString("00");
        fireballStats.text = $"Fireball damage: {stats.fireballDamage}, DPS: {stats.fireballDamage / stats.timeElapsed}";
        followStats.text = $"Follow damage: {stats.followDamage}, DPS: {stats.followDamage / stats.timeElapsed}";
        orbitStats.text = $"Orbit damage: {stats.orbitDamage}, DPS: {stats.orbitDamage / stats.timeElapsed}";
        teleportStats.text = $"Teleport damage: {stats.teleportDamage}, DPS: {stats.teleportDamage / stats.timeElapsed}";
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
