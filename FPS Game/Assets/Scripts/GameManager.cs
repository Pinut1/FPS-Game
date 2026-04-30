using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager gm;

    private void Awake()
    {
        if (gm == null)
            gm = this;
    }

    public enum GameState
    {
        Opening,
        Ready,
        Run,
        Pause,
        GameOver
    }

    public GameState gState;

    public GameObject gameLabel;
    Text gameText;

    PlayerMove player;

    public GameObject gameOption;

    public TextMeshProUGUI killCountText;
    int killCount = 0;

    private void Start()
    {
        gState = GameState.Opening;
        gameText = gameLabel.GetComponent<Text>();

        player = GameObject.Find("Player").GetComponent<PlayerMove>();

        if (killCountText != null)
            killCountText.text = "Kill : 0";

        LockCursor();
    }

    public void AddKill()
    {
        killCount++;
        if (killCountText != null)
            killCountText.text = "Kill : " + killCount;
    }

    private void Update()
    {
        if (player.hp <= 0 && gState != GameState.GameOver)
        {
            player.GetComponentInChildren<Animator>().SetFloat("MoveMotion", 0);

            gameLabel.SetActive(true);
            gameText.text = "Game Over";
            gameText.color = new Color32(255, 0, 0, 255);

            Transform buttons = gameText.transform.GetChild(0);
            buttons.gameObject.SetActive(true);

            gState = GameState.GameOver;
            UnlockCursor();
        }
    }

    public void ReadyGo()
    {
        gState = GameState.Ready;
        gameText.text = "Ready...";
        gameText.color = new Color32(255, 185, 0, 255);

        StartCoroutine(ReadyToStart());
    }

    IEnumerator ReadyToStart()
    {
        yield return new WaitForSeconds(2f);
        gameText.text = "Go!";
        yield return new WaitForSeconds(0.5f);
        gameLabel.SetActive(false);

        gState = GameState.Run;
    }

    public void OpenOptionWindow()
    {
        gameOption.SetActive(true);
        Time.timeScale = 0;
        gState = GameState.Pause;
        UnlockCursor();
    }

    public void CloseOptionWindow()
    {
        gameOption.SetActive(false);
        Time.timeScale = 1f;
        gState = GameState.Run;
        LockCursor();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
