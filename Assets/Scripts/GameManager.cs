using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum Player
    {
        PLAYER_ONE,
        PLAYER_TWO
    }

    public static GameManager Instance { get; private set; }
    public Player CurrentPlayer { get; private set; }

    [SerializeField] private TextMeshProUGUI turnText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        CurrentPlayer = Player.PLAYER_ONE;
        UpdateTurnUI();
    }

    public void SwitchTurn()
    {
        CurrentPlayer = (CurrentPlayer == Player.PLAYER_ONE) ? Player.PLAYER_TWO : Player.PLAYER_ONE;
        Debug.Log($"{CurrentPlayer}'s turn!");
        UpdateTurnUI();
    }

    private void UpdateTurnUI()
    {
        if (turnText != null)
        {
            if (CurrentPlayer == Player.PLAYER_ONE)
            {
                turnText.text = "PLAYER ONE's TURN";
            }
            else
            {
                turnText.text = "PLAYER TWO's TURN";
            }

        }
    }
    public void OnPlayAgainButtonPressed()
    {
        SceneManager.LoadScene(0);
    }
}
