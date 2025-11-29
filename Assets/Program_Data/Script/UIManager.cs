using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [SerializeField] private Image Flag;
    [SerializeField] private Image SoundImg;
    [SerializeField] private Image RevTimeFillImg;
    [SerializeField] private Sprite[] SP_FlagOrMine;
    [SerializeField] private Sprite[] SoundBtnImgAry;
    [SerializeField] private GameObject FlagNo;
    [HideInInspector] public Text Txt_MineNumber;
    [HideInInspector] public bool isFlag;
    [SerializeField] private GameObject[] GO_Panels;
    [HideInInspector] public int INT_FlagLimiter = 1;

    [SerializeField] private Image LoadingBarImage;
    [SerializeField] private AudioSource GameMusic;

    [SerializeField] private AudioClip ButtonClickClip;
    [SerializeField] private AudioClip GridClickClip;
    [SerializeField] private AudioClip FlagPlaceClip;


    private bool isMusicOn;

    public bool isOtherPanelIsOn = true;
    //private bool isRestartClicked = false;

    [SerializeField] private Text Txt_GameSceneTimer;
    public float FL_RemainingTime = 300;

    public Text txt_GameOverBestTimer;
    public Text txt_GameOverPlayedTimer;
    public Text txt_GameWinBestTimer;
    public Text txt_GameWinPlayedTimer;

    [SerializeField] private Text txt_Revivetime;
    [SerializeField] private Text txt_BestTimeInTimeOver;

    //public Text txt_GameOverBestTime;
    //private bool isReviveTimeUsed = false;
    public int INT_ReviveTimeCounter = 0;
    //private IEnumerator WaitForCountDownTime;
    public bool istTimeOver = false;

    public Text Txt_Loading;

    void Start()
    {
       
        Instance = this;
        Txt_MineNumber.text = GamePlayManager.Instance.INT_TotalMine.ToString();
        SavedMusicOption();

        LoadingScreen();
    }

    public void TXTMine(int value)
    {
        Txt_MineNumber.text = value.ToString();
    }

    public void OnButtonClicked_Restart()
    {
        FL_RemainingTime = 300;
        //isReviveTimeUsed = false;
        INT_ReviveTimeCounter = 0;
        TimerStringFormat();
        Flag.sprite = SP_FlagOrMine[0];
        //isRestartClicked = true;
        StopCoroutine("WaitForCountDownTime");
        ButtonSound();
        GamePlayManager.Instance.ResetObject();
        SetActivePanel();
        StartCoroutine("WaitForCountDownTime");
        //isRestartClicked = false;
    }

    public void OnButtonClicked_SoundBtn()
    {
        ButtonSound();
        if (SoundImg.sprite == SoundBtnImgAry[0])
        {
            SoundImg.sprite = SoundBtnImgAry[1];
            GameMusic.Pause();
            GameManager.SetMusic(1);
            isMusicOn = false;
        }
        else if (SoundImg.sprite == SoundBtnImgAry[1])
        {
            SoundImg.sprite = SoundBtnImgAry[0];
            GameManager.SetMusic(0);
            GameMusic.Play();
            isMusicOn = true;
        }
    }

    private void SavedMusicOption()
    {
        if (GameManager.GetMusic() == 0)
        {
            SoundImg.sprite = SoundBtnImgAry[0];
            GameMusic.Play();
            isMusicOn = true;
        }
        else if (GameManager.GetMusic() == 1)
        {
            SoundImg.sprite = SoundBtnImgAry[1];
            GameMusic.Pause();
            isMusicOn = false;
        }
    }

    private void ButtonSound()
    {
        if (isMusicOn == true)
        {
            AudioSource.PlayClipAtPoint(ButtonClickClip, new Vector3(5, 1, transform.position.z));
        }
    }
    public void GridSound()
    {
        if (isMusicOn == true)
        {
            AudioSource.PlayClipAtPoint(GridClickClip, new Vector3(5, 1, transform.position.z));
        }
    }

    public void FlagPlacementSound()
    {
        if (isMusicOn == true)
        {
            AudioSource.PlayClipAtPoint(FlagPlaceClip, new Vector3(5, 1, transform.position.z));
        }
    }

    public void OnButtonClicked_Flag()
    {
        ButtonSound();
        if (Flag.sprite == SP_FlagOrMine[0])
        {
            Flag.sprite = SP_FlagOrMine[1];
            FlagNo.SetActive(true);
            isFlag = true;
        }
        else
        {
            Flag.sprite = SP_FlagOrMine[0];
            FlagNo.SetActive(false);
            isFlag = false;
        }
    }

    public void OnButtonClicked_ReviveTimer()
    {
        //StopCoroutine("WaitForCountDownTime");
        StopAllCoroutines();
        INT_ReviveTimeCounter++;
        SetActivePanel();
        FL_RemainingTime = 60;
        TimerStringFormat();
        StartCoroutine("WaitForCountDownTime");
    }

    public void OnButtonClick_Resume()
    {
        TimerStringFormat();
        StopCoroutine("WaitForCountDownTime");
        ButtonSound();
        SetActivePanel();
        StartCoroutine("WaitForCountDownTime");
    }

    public void OnButtonClick_Home()
    {
        ButtonSound();
        INT_ReviveTimeCounter = 0;
        //isReviveTimeUsed = false;
        StopCoroutine("WaitForCountDownTime");
        FL_RemainingTime = 300;
        GamePlayManager.Instance.ResetObject();
        SetActivePanel(0);
    }

    public void OnButtonClick_Pause()
    {
        ButtonSound();
        SetActivePanel(4);
    }

    public void OnButtonClick_Thanks()
    {
        Debug.Log("Loaded");
        //GameManager.ShowBestTimeComplete(txt_BestTimeInTimeOver);
        SetActivePanel(6);
    }

    private void LoadingScreen()
    {
        SetActivePanel(1);
        float TMP_Loading = 0;
        string LoadingTxt = "Loading";
        StartCoroutine(WaitForTimer());

        IEnumerator WaitForTimer()
        {
            Txt_Loading.text = LoadingTxt;
            yield return new WaitForSeconds(0.5f);
            LoadingBarImage.fillAmount = TMP_Loading / 100f;

            LoadingTxt += ".";

            if (TMP_Loading != 100)
            {
                StartCoroutine(WaitForTimer());
            }
            else
            {
                SetActivePanel(0);
            }
            if (TMP_Loading %40 == 0)
            {
                LoadingTxt = "Loading";
                Txt_Loading.text = LoadingTxt;
            }
            TMP_Loading += 10;
        }
    }
    public void SetActivePanel()
    {
        GamePlayManager.Instance.isGameRunning = true;
        foreach (GameObject i in GO_Panels)
        {
            i.SetActive(false);
        }
    }

    public void SetActivePanel(int index)
    {
        SetActivePanel();
        GO_Panels[index].SetActive(true);
        GamePlayManager.Instance.isGameRunning = false;
    }

    //public void OnButtonClick_Play()
    //{
    //    ButtonSound();
    //    SetActivePanel();
    //    StartCoroutine("WaitForCountDownTime");
    //    //CheckPanel();
    //    //ToStartCoroutine();

    //}

    public void CheckPanel()
    {
        foreach (GameObject i in GO_Panels)
        {
            if (i.activeSelf)
            {
                isOtherPanelIsOn = true;
                //isCoroutineRun = false;
                break;
            }
            else
            {
                isOtherPanelIsOn = false;
            }
        }
    }

    private void TimerStringFormat()
    {
        int TMP_Min = Mathf.FloorToInt(FL_RemainingTime / 60);
        int TMP_Sec = Mathf.FloorToInt(FL_RemainingTime % 60);
        Txt_GameSceneTimer.text = string.Format("<color='red'>{0:00}:{1:00}</color>", TMP_Min, TMP_Sec);
    }
    IEnumerator WaitForCountDownTime()
    {
        yield return new WaitForSeconds(1);
        CheckPanel();
        if (isOtherPanelIsOn == true)
        {
            //yield break;
            StopCoroutine("WaitForCountDownTime");
        }

        if (FL_RemainingTime > 0 )
        {
            if (isOtherPanelIsOn == false)
            {
                FL_RemainingTime--;
                TimerStringFormat();
                //isCoroutineRun = false;
                //yield return new WaitForSeconds(1);
                StartCoroutine("WaitForCountDownTime");
            }
        }
        else
        {
            FL_RemainingTime = 5;
            SetActivePanel(5);
            //StartCoroutine(WaitForReviveTimeCountDown());
            RevTime();
        }
    }

    //private int INT_Time = 5;
   
    private void RevTime()
    {
        int TMP_FillImg = 100;

        StartCoroutine(WaitForReviveTimeCountDown());
        IEnumerator WaitForReviveTimeCountDown()
        {
            RevTimeFillImg.fillAmount = TMP_FillImg / 100f;
            if (FL_RemainingTime > 0)
            {
                int TMP_Sec = Mathf.FloorToInt(FL_RemainingTime % 60);
                txt_Revivetime.text = string.Format("{0:0}", TMP_Sec);
                //if (FL_RemainingTime > 1)
                //{
                //    txt_Revivetime.text = string.Format("Revive Time: \n {0:0} Seconds", TMP_Sec);
                //}
                //else
                //{
                //    txt_Revivetime.text = string.Format("Revive Time: \n {0:0} Second", TMP_Sec);
                //}
                yield return new WaitForSeconds(1);
                TMP_FillImg -= 20;
                FL_RemainingTime--;
                StartCoroutine(WaitForReviveTimeCountDown());
            }
            else
            {
                GameManager.ShowBestTimeComplete(txt_BestTimeInTimeOver);
                SetActivePanel(6);
            }
        }

    }

    //public void ToStartCoroutine()
    //{
    //    if (isCoroutineRun == false)
    //    {
    //        StartCoroutine(WaitForCountDownTime());
    //    }
    //    else
    //    {
    //        Debug.Log("Coroutine Already Running");
    //    }
    //}
}
