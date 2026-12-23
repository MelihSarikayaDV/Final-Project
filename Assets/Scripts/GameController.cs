using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Delivery rules: memorise the apartment, then find its door before time runs out.</summary>
public class GameController : MonoBehaviour
{
    private const int Goal = 10;
    private const int MaxLives = 3;
    private const float StartSeconds = 7f;
    private const float MinSeconds = 3.5f;
    private const float MemoriseSeconds = 2f;

    [SerializeField] private DoorButton[] doors;
    [SerializeField] private HudView hud;
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private GameOverPanel gameOverPanel;
    [SerializeField] private Button pauseButton;

    private string target;
    private float timeLeft;
    private float timeTotal;
    private int score;
    private int lives = MaxLives;
    private int delivered;
    private bool waiting;
    private float memoriseLeft;
    private bool finished;

    private void Start()
    {
        foreach (DoorButton door in doors) door.Clicked += OnDoorClicked;
        pauseButton.onClick.AddListener(pauseMenu.Pause);
        pauseMenu.gameObject.SetActive(false);
        gameOverPanel.gameObject.SetActive(false);
        hud.ShowScore(score);
        hud.ShowLives(lives);
        hud.ShowDeliveries(delivered, Goal);
        NextOrder();
    }

    private void Update()
    {
        if (finished) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) pauseMenu.HandleEscape();
        if (pauseMenu.IsPaused || waiting) return;

        if (memoriseLeft > 0f)
        {
            memoriseLeft -= Time.deltaTime;
            if (memoriseLeft <= 0f) HideOrder();
            return;
        }

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        hud.ShowTime(timeLeft, timeTotal);
        if (timeLeft <= 0f) Miss(null);
    }

    private void OnDoorClicked(DoorButton door)
    {
        if (finished || waiting || memoriseLeft > 0f || pauseMenu.IsPaused) return;

        if (door.Number != target)
        {
            Miss(door);
            return;
        }

        door.ShowCorrect();
        hud.ShowOrder(target);
        AudioManager.PlayCorrect();
        delivered++;
        score += 100 + Mathf.RoundToInt(timeLeft * 10f);
        hud.ShowScore(score);
        hud.ShowDeliveries(delivered, Goal);

        if (delivered >= Goal) Finish(true);
        else Wait();
    }

    private void Miss(DoorButton door)
    {
        if (door != null) door.ShowWrong();
        // Show what the order was, so a mistake can be checked.
        hud.ShowOrder(target);
        AudioManager.PlayWrong();
        lives--;
        hud.ShowLives(lives);

        if (lives <= 0) Finish(false);
        else Wait();
    }

    private void Wait()
    {
        waiting = true;
        DOVirtual.DelayedCall(0.7f, NextOrder, false).SetLink(gameObject);
    }

    private void NextOrder()
    {
        // Shuffle apartment numbers so the player has to search every time.
        var numbers = new List<string>();
        for (int floor = 2; floor <= 4; floor++)
            foreach (char letter in "ABCD")
                numbers.Add($"{floor}{letter}");

        foreach (DoorButton door in doors)
        {
            int index = Random.Range(0, numbers.Count);
            door.SetNumber(numbers[index]);
            numbers.RemoveAt(index);
        }

        target = doors[Random.Range(0, doors.Length)].Number;
        timeTotal = Mathf.Max(MinSeconds, StartSeconds - delivered * 0.4f);
        timeLeft = timeTotal;
        waiting = false;
        memoriseLeft = MemoriseSeconds;
        foreach (DoorButton door in doors) door.ShowNumber(false);
        hud.ShowOrder(target);
        hud.ShowTime(timeLeft, timeTotal);
    }

    private void HideOrder()
    {
        hud.HideOrder();
        foreach (DoorButton door in doors) door.ShowNumber(true);
    }

    private void Finish(bool won)
    {
        finished = true;
        if (won) AudioManager.PlayWin();
        else AudioManager.PlayLose();

        DOVirtual.DelayedCall(0.8f, () => gameOverPanel.Show(won, score, delivered, Goal), false).SetLink(gameObject);
    }
}
