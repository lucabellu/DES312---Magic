using Abertay.Analytics;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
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

        GameStats stats = CastSpell.Instance.Stats();

        SetStats(stats);
        ShowMenu();

        Dictionary<string, object> parameters = new Dictionary<string, object>()
            {
                { "Time lasted",  stats.timeElapsed },
                { "Fireball damage",  stats.fireballDamage },
                { "Follow damage", stats.followDamage },
                {"Orbit damage", stats.orbitDamage },
                {"Teleport damage", stats.teleportDamage },
                {"Total damage", stats.totalDamage },
                {"Enemies defeated", stats.enemiesDefeated },
                {"Spells cast", stats.spellsCast },
                {"Spells failed", stats.spellsFailed }
            };
        //AnalyticsManager.SendCustomEvent(AnalyticsManager.GetCurrentSessionID(), parameters);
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
        fireballStats.text = $"Fireball damage: {stats.fireballDamage}, DPS: {stats.fireballDamage / stats.timeElapsed:F1}";
        followStats.text = $"Follow damage: {stats.followDamage}, DPS: {stats.followDamage / stats.timeElapsed:F1}";
        orbitStats.text = $"Orbit damage: {stats.orbitDamage}, DPS: {stats.orbitDamage / stats.timeElapsed:F1}";
        teleportStats.text = $"Teleport damage: {stats.teleportDamage}, DPS: {stats.teleportDamage / stats.timeElapsed:F1}";
        totalDamageText.text = $"Total damage: {stats.totalDamage}, DPS: {stats.totalDamage / stats.timeElapsed:F1}";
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
