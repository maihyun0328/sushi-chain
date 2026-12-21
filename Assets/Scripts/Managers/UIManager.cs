using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    public static UIManager i;
    public GameObject Title;
    public GameObject Menu;
    public GameObject Songs;
    public GameObject Options;
    public GameObject Credits;
    public GameObject GamePlay;
    public Text Combo;
    public GameObject TransitionUI;
    public Material TransitionMat;
    public Transform ComboObj;
    public GameObject GameResult;
    public GameObject GameOverUI;
    public Text GameOverText;
    public Slider Gauge;
    public GameObject GaugeObj;
    public GameObject PauseUI;
    public Sprite[] TutorialImgs;
    public Image Tutorial;
    public Text[] Keys;
    public Image SongImgUI;
    private Color Perfect_Color = new Color32(0, 255, 204, 255);
    private Color Great_Color = new Color32(124, 255, 0, 255);
    private Color Good_Color = new Color32(255, 217, 0, 255);
    private Color Bad_Color = new Color32(255, 51, 51, 255);
    private Color Miss_Color = new Color32(107, 88, 117, 255);
    public GameObject Manual;
    [SerializeField] private GameObject[] ManualPage;
    private const int PAGE_COUNT = 4;
    [SerializeField] private GameObject ManualLeft;
    [SerializeField] private Image ManualLeftImg;
    [SerializeField] private Sprite BtnPressedImg;
    [SerializeField] private GameObject ManualRight;
    
    private bool IsTransitioning = false;
    
    void Awake()
    {
        i = this;
    }
    public void OnSongs()
    {
        AudioManager.i.PlayUI(AudioManager.i.Choice);
        Transition(Menu, Songs);
    }
    public void OnOptoins()
    {
        AudioManager.i.PlayUI(AudioManager.i.Choice);
        Transition(Menu, Options);
    }
    public void OnCredits()
    {
        AudioManager.i.PlayUI(AudioManager.i.Choice);
        Transition(Menu, Credits);
    }
    public void OnMenu()
    {
        GameObject obj;
        if(Songs.activeSelf) obj = Songs;
        else if(Options.activeSelf) obj = Options;
        else if(Credits.activeSelf) obj = Credits;
        else if(GameResult.activeSelf) 
        {
            obj = GameResult;
            AudioManager.i.SetBGM();
        }
        else if(GameOverUI.activeSelf) 
        {
            obj = GameOverUI;
            AudioManager.i.SetBGM();
        }
        else if(GamePlay.activeSelf) 
        {
            obj = GamePlay;
            AudioManager.i.SetBGM();
        }
        else if(Title.activeSelf) obj = Title;
        else return;
        Transition(obj, Menu);
    }
    public void OnTitle()
    {
        Transition(Menu, Title);
    }
    public void GameStart(int index = 0)
    {
        Transition(Songs, GamePlay, GAME_STATUS.GAMESTART, index);
        Gauge.maxValue = 100;
        Gauge.value = 100;
        Combo.text = "";
        Keys[0].text = JudgeManager.i.L1_Key.ToString();
        Keys[1].text = JudgeManager.i.L2_Key.ToString();
        Keys[2].text = JudgeManager.i.R1_Key.ToString();
        Keys[3].text = JudgeManager.i.R2_Key.ToString();
        GaugeObj.SetActive(false);
    }
    public void TutorialGameStart()
    {
        Transition(Tutorial.gameObject, GamePlay, GAME_STATUS.TUTORIAL);
        Gauge.maxValue = 100;
        Gauge.value = 100;
        Combo.text = "";
        Keys[0].text = JudgeManager.i.L1_Key.ToString();
        Keys[1].text = JudgeManager.i.L2_Key.ToString();
        Keys[2].text = JudgeManager.i.R1_Key.ToString();
        Keys[3].text = JudgeManager.i.R2_Key.ToString();
        GaugeObj.SetActive(false);
    }
    public void GameClear()
    {
        Transition(GamePlay, GameResult, GAME_STATUS.GAMECLEAR);
    }
    public void GameOver()
    {
        Color color = GameOverText.color;
        color.a = 0f;
        GameOverText.color = color;
        GameOverUI.SetActive(true);
        GameOverText.DOFade(1f, 1f);
        GameManager.i.ResetGame();
    }
    public void SetPointUI(JUDGE_RESULT judge_result)
    {
        switch(judge_result)
        {
            case JUDGE_RESULT.PERFECT:
                Combo.color = Perfect_Color;
                SetLifeGauge(10);
                break;
            case JUDGE_RESULT.GREAT:
                Combo.color = Great_Color;
                SetLifeGauge(5);
                break;
            case JUDGE_RESULT.GOOD:
                Combo.color = Good_Color;
                SetLifeGauge(2.5f);
                break;
            case JUDGE_RESULT.BAD:
                Combo.color = Bad_Color;
                RemoveLife(5);
                break;
            case JUDGE_RESULT.MISS:
                Combo.color = Miss_Color;
                RemoveLife(20);
                break;
        }
        Combo.text = judge_result.ToString() + "\nX" + PointManager.i.Combo;
        ComboAnim();
    }
    public void Transition(GameObject obj1, GameObject obj2, 
    GAME_STATUS status = GAME_STATUS.IDLE, int index = 0, bool IsMainMenu = false)
    {
        if(IsTransitioning) return;
        IsTransitioning = true;
        TransitionUI.SetActive(true);
        TransitionMat.DOFloat(2.6f, "_Scroll", 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            TransitionMat.SetFloat("_Scroll", 0f);
            TransitionMat.SetFloat("_IsOutColor", 1f);
            TransitionMat.SetColor("_OutColor", Color.black);
            TransitionMat.SetColor("_InColor", Color.white);
            if(status == GAME_STATUS.GAMESTART) GameManager.i.GameStart(index);
            else if(status == GAME_STATUS.GAMECLEAR) GameManager.i.GameClear();
            else if(status == GAME_STATUS.TUTORIAL) GameManager.i.TutorialGameStart();
            else if(IsMainMenu) 
            {
                GameManager.i.GamePlay.SetActive(false);
                PauseUI.SetActive(false);
            }
            obj1.SetActive(false);
            obj2.SetActive(true);
            TransitionMat.DOFloat(2.6f, "_Scroll", 0.5f).SetEase(Ease.InQuad).OnComplete(() =>
            {
                TransitionMat.SetColor("_OutColor", Color.white);
                TransitionMat.SetColor("_InColor", Color.black);
                TransitionMat.SetFloat("_IsOutColor", 0f);
                TransitionMat.SetFloat("_Scroll", 0f);
                TransitionUI.SetActive(false);
                IsTransitioning = false;
            });
        });
    }
    public void ComboAnim()
    {
        ComboObj.DOKill();
        ComboObj.localScale = Vector3.one * 0.6f;
        ComboObj.DOScale(Vector3.one, 0.1f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            ComboObj.DOScale(Vector3.one * 0.8f, 0.05f).SetEase(Ease.OutQuad);
        });
    }
    public void SetLifeGauge(float value)
    {
        Gauge.value += value;
        GameManager.i.Life = Mathf.Clamp(GameManager.i.Life + value, GameManager.MIN_LIFE, GameManager.MAX_LIFE);
        if(Gauge.value >= Gauge.maxValue) GaugeObj.SetActive(false);
    }
    public void RemoveLife(float value)
    {
        GaugeObj.SetActive(true);
        GameManager.i.Life = Mathf.Clamp(GameManager.i.Life - value, GameManager.MIN_LIFE, GameManager.MAX_LIFE);
        Gauge.value -= value;
    }
    public void SetImg(int index)
    {
        Tutorial.sprite = TutorialImgs[index];
    }
    public void SetSongImg(int index)
    {
        SongImgUI.sprite = JsonManager.i.TakeSongImg(index);
    }

    public void SetManual(int dir)
    {
        int index = 0;
        for (int i = 0; i < PAGE_COUNT; i++)
        {
            if (ManualPage[i].activeSelf)
            {
                index = i;
                break;
            }
        }
        Debug.Log(index);
        switch (dir)
        {
            case 0:
                ManualPage[index - 1].SetActive(true);
                if (index - 1 == 0)
                {
                    ManualLeft.SetActive(false);
                }
                break;
            case 1:
                if (index + 1 == PAGE_COUNT)
                {
                    ManualPage[0].SetActive(true);
                    ManualPage[3].SetActive(false);
                    ManualLeft.SetActive(false);
                    Manual.SetActive(false);
                    GameManager.i.TutorialStart();
                    break;
                }
                else if (index == 0)
                {
                    ManualLeft.SetActive(true);
                    ManualLeftImg.sprite = BtnPressedImg;
                }
                ManualPage[index + 1].SetActive(true);
                break;
        }
        ManualPage[index].SetActive(false);
    }
}
