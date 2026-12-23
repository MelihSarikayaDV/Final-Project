using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Delivery rules. Each round names two or three apartments. The door numbers show for six seconds and then hide;
/// the player delivers to those doors, left to right on the order card, from memory.
/// </summary>
public class GameController : MonoBehaviour
{
    private const int Rounds = 4;
    private const int Goal = 10; // 2 + 2 + 3 + 3
    private const int MaxLives = 3;
    private const float MemoriseSeconds = 6f;
    private const float StartSeconds = 20f;
    private const float SecondsLessPerRound = 2f;

    private enum Phase { Memorise, Deliver, Between, Finished }

    [SerializeField] private DoorButton[] doors;
    [SerializeField] private HudView hud;
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private GameOverPanel gameOverPanel;
    [SerializeField] private Button pauseButton;

    private string[] orders;
    private Phase phase;
    private int round = 1;
    private int next;
    private float timeLeft;
    private float timeTotal;
    private int score;
    private int lives = MaxLives;
    private int delivered;

    private void Start()
    {
        foreach (DoorButton door in doors) door.Clicked += OnDoorClicked;
        pauseButton.onClick.AddListener(pauseMenu.Pause);
        pauseMenu.gameObject.SetActive(false);
        gameOverPanel.gameObject.SetActive(false);
        hud.ShowScore(score);
        hud.ShowLives(lives);
        hud.ShowDeliveries(delivered, Goal);
        StartRound();
    }

    private void Update()
    {
        if (phase == Phase.Finished) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) pauseMenu.HandleEscape();
        if (pauseMenu.IsPaused || phase == Phase.Between) return;

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        hud.ShowTime(timeLeft, timeTotal);
        if (timeLeft > 0f) return;

        if (phase == Phase.Memorise) CloseDoors();
        else TimeOut();
    }

    private void StartRound()
    {
        // Twelve apartments, nine doors: shuffled every round.
        var numbers = new List<string>();
        for (int floor = 2; floor <= 4; floor++)
            foreach (char letter in "ABCD")
                numbers.Add($"{floor}{letter}");

        var onDoors = new List<string>();
        foreach (DoorButton door in doors)
        {
            int index = Random.Range(0, numbers.Count);
            door.SetNumber(numbers[index]);
            door.ShowNumber(true);
            onDoors.Add(numbers[index]);
            numbers.RemoveAt(index);
        }

        // Two deliveries in rounds 1 and 2, three in rounds 3 and 4.
        orders = new string[round <= 2 ? 2 : 3];
        for (int i = 0; i < orders.Length; i++)
        {
            int index = Random.Range(0, onDoors.Count);
            orders[i] = onDoors[index];
            onDoors.RemoveAt(index);
        }

        next = 0;
        phase = Phase.Memorise;
        timeTotal = timeLeft = MemoriseSeconds;
        hud.ShowRound(round, Rounds);
        hud.ShowOrders(orders, next);
        hud.ShowPhase("Memorise");
        hud.ShowTime(timeLeft, timeTotal);
    }

    private void CloseDoors()
    {
        foreach (DoorButton door in doors) door.ShowNumber(false);
        phase = Phase.Deliver;
        timeTotal = timeLeft = StartSeconds - (round - 1) * SecondsLessPerRound;
        hud.ShowPhase("Deliver");
        hud.ShowTime(timeLeft, timeTotal);
    }

    private void OnDoorClicked(DoorButton door)
    {
        // An open door (already delivered, or just peeked at) costs nothing.
        if (phase != Phase.Deliver || pauseMenu.IsPaused || door.IsOpen) return;

        if (door.Number != orders[next])
        {
            door.Peek(1f);
            door.ShowWrong();
            LoseLife();
            return;
        }

        door.ShowNumber(true);
        door.ShowCorrect();
        AudioManager.PlayCorrect();
        next++;
        delivered++;
        score += 100;
        hud.ShowOrders(orders, next);
        hud.ShowDeliveries(delivered, Goal);

        if (next >= orders.Length)
        {
            // Time left over is the round bonus.
            score += Mathf.RoundToInt(timeLeft * 10f);
            if (round >= Rounds) Finish(true);
            else
            {
                round++;
                NextRoundSoon();
            }
        }

        hud.ShowScore(score);
    }

    private void TimeOut()
    {
        LoseLife();
        // Same round again with new numbers.
        if (phase != Phase.Finished) NextRoundSoon();
    }

    private void LoseLife()
    {
        AudioManager.PlayWrong();
        lives--;
        hud.ShowLives(lives);
        if (lives <= 0) Finish(false);
    }

    private void NextRoundSoon()
    {
        phase = Phase.Between;
        foreach (DoorButton door in doors) door.ShowNumber(true);
        DOVirtual.DelayedCall(1.2f, StartRound, false).SetLink(gameObject);
    }

    private void Finish(bool won)
    {
        phase = Phase.Finished;
        foreach (DoorButton door in doors) door.ShowNumber(true);
        if (won) AudioManager.PlayWin();
        else AudioManager.PlayLose();

        DOVirtual.DelayedCall(0.8f, () => gameOverPanel.Show(won, score, delivered, Goal), false).SetLink(gameObject);
    }
}
