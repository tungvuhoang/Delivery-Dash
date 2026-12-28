using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameSession : MonoBehaviour
{
    [SerializeField] Driver driver;
    [SerializeField] Delivery delivery;
    [SerializeField] Camera worldCamera;
    [SerializeField] CinemachineCamera followCamera;
    [SerializeField] EventSystem eventSystem;
    [SerializeField] GameAudio gameAudio;
    [SerializeField, Min(1)] int roundSeconds = 60;

    [Header("Menu")]
    [SerializeField] GameObject menu;
    [SerializeField] GameObject results;
    [SerializeField] Button playButton;
    [SerializeField] Button retryButton;
    [SerializeField] TMP_Text finalScore;

    [Header("HUD")]
    [SerializeField] RectTransform hud;
    [SerializeField] TMP_Text objective;
    [SerializeField] TMP_Text timer;
    [SerializeField] TMP_Text score;
    [SerializeField] GameObject boostNotice;
    [SerializeField] RectTransform arrow;

    bool playing;
    float deadline;
    int lastSecond;
    int lastScore;
    bool carrying;

    void Start()
    {
        if (driver) driver.enabled = false;
        if (delivery) delivery.enabled = false;
        string error = ConfigurationError();
        if (error != null)
        {
            Debug.LogError($"Thiếu cấu hình: {error}", this);
            if (playButton) playButton.interactable = false;
            enabled = false;
            return;
        }
        ShowMenu();
    }

    string ConfigurationError()
    {
        if (!driver) return nameof(driver);
        if (!delivery) return nameof(delivery);
        if (!worldCamera) return nameof(worldCamera);
        if (!followCamera) return nameof(followCamera);
        if (!eventSystem) return nameof(eventSystem);
        if (!menu) return nameof(menu);
        if (!results) return nameof(results);
        if (!playButton) return nameof(playButton);
        if (!retryButton) return nameof(retryButton);
        if (!finalScore) return nameof(finalScore);
        if (!hud) return nameof(hud);
        if (!objective) return nameof(objective);
        if (!timer) return nameof(timer);
        if (!score) return nameof(score);
        if (!boostNotice) return nameof(boostNotice);
        if (!arrow) return nameof(arrow);
        return driver.ConfigurationError() ?? delivery.ConfigurationError();
    }

    public void ShowMenu()
    {
        if (!enabled || playing) return;
        if (results.activeSelf && gameAudio) gameAudio.Menu();
        driver.ResetCar();
        followCamera.PreviousStateIsValid = false;
        hud.gameObject.SetActive(false);
        results.SetActive(false);
        menu.SetActive(true);
        eventSystem.SetSelectedGameObject(playButton.gameObject);
    }

    public void Play()
    {
        if (!enabled || playing) return;
        if (gameAudio) gameAudio.Menu();
        eventSystem.SetSelectedGameObject(null);
        menu.SetActive(false);
        results.SetActive(false);
        hud.gameObject.SetActive(true);
        driver.BeginRound();
        followCamera.PreviousStateIsValid = false;
        delivery.BeginRound();
        playing = true;
        deadline = Time.time + roundSeconds;
        lastSecond = -1;
        lastScore = -1;
        carrying = false;
        objective.text = "Đi lấy hàng";
        boostNotice.SetActive(false);
        UpdateHud(roundSeconds);
    }

    void Update()
    {
        if (!playing) return;
        int remaining = Mathf.CeilToInt(deadline - Time.time);
        if (remaining <= 0)
        {
            playing = false;
            driver.enabled = false;
            delivery.EndRound();
            if (gameAudio) gameAudio.TimeUp();
            hud.gameObject.SetActive(false);
            finalScore.text = $"Đã giao {delivery.DeliveredCount} đơn";
            results.SetActive(true);
            eventSystem.SetSelectedGameObject(retryButton.gameObject);
            return;
        }
        UpdateHud(remaining);
    }

    void UpdateHud(int remaining)
    {
        if (remaining != lastSecond)
        {
            if (remaining <= 5 && lastSecond > 0 && gameAudio) gameAudio.Countdown();
            lastSecond = remaining;
            timer.text = $"{remaining / 60:00}:{remaining % 60:00}";
        }
        if (lastScore != delivery.DeliveredCount)
        {
            lastScore = delivery.DeliveredCount;
            score.text = $"{lastScore} đơn";
        }
        if (carrying != delivery.HasPackage)
        {
            carrying = delivery.HasPackage;
            objective.text = carrying ? "Đi giao hàng" : "Đi lấy hàng";
        }
        if (boostNotice.activeSelf != driver.IsBoosting)
            boostNotice.SetActive(driver.IsBoosting);
    }

    void LateUpdate()
    {
        if (!playing) return;
        GameObject target = delivery.Target;
        if (!target)
        {
            arrow.gameObject.SetActive(false);
            return;
        }

        Vector3 viewport = worldCamera.WorldToViewportPoint(target.transform.position);
        Vector2 halfSize = hud.rect.size * 0.5f;
        Vector2 direction = Vector2.Scale(new Vector2(viewport.x - 0.5f, viewport.y - 0.5f), hud.rect.size);
        Vector2 bounds = halfSize - new Vector2(48f, 48f);
        // Reserve the top row for the timer, objective and score.
        float top = halfSize.y - (driver.IsBoosting && direction.x < 0f ? 176f : 122f);
        float horizontal = Mathf.Abs(direction.x) / bounds.x;
        float vertical = direction.y > 0 ? direction.y / top : -direction.y / bounds.y;
        float edge = Mathf.Max(horizontal, vertical);
        arrow.gameObject.SetActive(edge > 1f);
        if (edge <= 1f) return;

        arrow.anchoredPosition = direction / edge;
        arrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-direction.x, direction.y) * Mathf.Rad2Deg);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
