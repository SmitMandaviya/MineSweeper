using System.Collections.Generic;
using UnityEngine;
public class GamePlayManager : MonoBehaviour
{
    public static GamePlayManager Instance;
    public List<GameObject> LST_Grids;
    public List<int> LST_MineLocatedIndex;
    public List<int> LST_NullIndex;
    //private GameObject GO_ListIndex;
    [HideInInspector] public int INT_TotalMine = 15;
    private int INT_Counter = 0;

    public bool isGameRunning = false;
    // private BoxScript BoxScript;
    //public int INT_CurrentIndex;

    //private int[] FixedMineAr = {16,44,53,61,70,84,85,94,97,99};
    

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        // BoxScript = GetComponent<BoxScript>();

        //if (GameManager.GetBestTime() == 0)
        //{
        //}
        //Debug.Log(GameManager.GetBestTime());

        LST_MineLocatedIndex = new List<int>();
        LST_NullIndex = new List<int>();
        INT_TotalMine = 10 % LST_Grids.Count;
        GenerateMine();
        NumberGenerator();

        for (int i = 0; i < LST_Grids.Count; i++)
        {
            LST_Grids[i].GetComponent<BoxScript>().INT_Index = i;

            //if (LST_MineLocatedIndex.Contains(i))
            //{
            //    Debug.Log(i);
            //}
        }

        

    }

    private void OnApplicationPause(bool pause)
    {
        if (pause == true)
        {
            UIManager.Instance.CheckPanel();

            if (!UIManager.Instance.isOtherPanelIsOn)
            {
                UIManager.Instance.SetActivePanel(4);
            }
        }
    }

   

    private void GridOpen(int index)
    {
        //Debug.Log("Index" + index);
        //LST_Grids[index].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);


        for (int i = index; i < (i + 10);)
        {

            // Debug.LogError("" + LST_Grids[i].GetComponent<BoxScript>().INT_Index);
            //if (!LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox)
            //    break;

            LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
            if (LST_Grids[i].GetComponent<BoxScript>().Txt_Number.text != "")
            {
                LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
                break;
            }
            if (!LST_NullIndex.Contains(i) && !LST_MineLocatedIndex.Contains(i))
            {
                LST_NullIndex.Add(i);
            }
            i++;
            if (i % 10 == 0)
            {
                break;
            }
        }

        for (int i = index; i >= (i - 10) && i > 0;)
        {
            //Debug.LogError("" + LST_Grids[i].GetComponent<BoxScript>().INT_Index);
            //if (!LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox)
            //    return;
            //if (!LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox)
            //    break;
            LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
            if (LST_Grids[i].GetComponent<BoxScript>().Txt_Number.text != "")
            {
                LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
                break;
            }
            if (!LST_NullIndex.Contains(i) && !LST_MineLocatedIndex.Contains(i))
            {
                LST_NullIndex.Add(i);
            }
            i--;
            if (i % 10 == 9 && i != 0)
            {
                break;
            }
        }
        for (int i = index; i < LST_Grids.Count; i += 10)
        {
            //if (!LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox)
            //    break;
            LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
            if (LST_Grids[i].GetComponent<BoxScript>().Txt_Number.text != "")
            {
                LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
                break;
            }
            if (!LST_NullIndex.Contains(i) && !LST_MineLocatedIndex.Contains(i))
            {
                LST_NullIndex.Add(i);
            }
        }

        for (int i = index; i >= 0; i -= 10)
        {
            //if (!LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox)
            //    break;
            LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
            if (LST_Grids[i].GetComponent<BoxScript>().Txt_Number.text != "")
            {
                LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
                break;
            }
            if (!LST_NullIndex.Contains(i) && !LST_MineLocatedIndex.Contains(i))
            {
                LST_NullIndex.Add(i);
            }
        }




        //for (int i = 0; i < LST_NullIndex.Count; i++)
        //{
        //    GridOpen(LST_NullIndex[i]);
        //}

        //if (LST_Grids[index].GetComponent<BoxScript>().Txt_Number.text == "")
        //{
        //    if (index % 10 != 9 && index < LST_Grids.Count)
        //    {
        //        index += 1;
        //        EventCalling_CheckGrid(index);
        //    }
        //    else if (index % 10 != 0 && index > 0)
        //    {
        //        index -= 1;
        //        EventCalling_CheckGrid(index);
        //    }
        //    else if(index < LST_Grids.Count)
        //    {
        //        index += 10;
        //        EventCalling_CheckGrid(index);
        //    }
        //    else if(index > 0)
        //    {
        //        index -= 10;
        //        EventCalling_CheckGrid(index);
        //    }
        //}

        //BoxScript BoxScript = GetComponent<BoxScript>();
        //for (int i = 0; i < LST_Grids.Count; i++)
        //{
        //    //GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
        //    if (!LST_Grids[i].transform.GetChild(2).gameObject.activeSelf)
        //    {
        //        LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //    }
        //}

        //Debug.Log("Index: "+ INT_CurrentIndex);
        //LST_Grids[INT_CurrentIndex].transform.GetChild(3).gameObject.SetActive(false); //GameObject Disable 
        //LST_Grids[INT_CurrentIndex].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);

    }
    //public void forloop()
    //{
    //    //foreach (int i in LST_NullIndex)
    //    //{
    //    //    GridOpen(i);
    //    //}

    //}
    public void EventCalling_CheckGrid(int index)
    {
        if (!UIManager.Instance.isFlag && isGameRunning)
        {
            if (!LST_Grids[index].GetComponent<BoxScript>().GO_Flag.activeSelf)
            {
                UIManager.Instance.GridSound();
                if (LST_MineLocatedIndex.Contains(index))
                {
                    LST_Grids[index].GetComponent<BoxScript>().GO_BackGround.GetComponent<SpriteRenderer>().color = Color.red;
                    foreach (int i in LST_MineLocatedIndex)
                    {
                        LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.SetActive(false);
                    }
                    UIManager.Instance.istTimeOver = true;

                    int TMP_TimeNumber = 300 + (60 * UIManager.Instance.INT_ReviveTimeCounter);
                    int TMP_Min = Mathf.FloorToInt((TMP_TimeNumber + - UIManager.Instance.FL_RemainingTime) / 60);
                    int TMP_Sec = Mathf.FloorToInt((TMP_TimeNumber - UIManager.Instance.FL_RemainingTime) % 60);
                    //UIManager.Instance.txt_GameOverSceneTimer.text = string.Format("Played time:\n{0:00}:{1:00} minutes", TMP_Min, TMP_Sec);
                    //UIManager.Instance.txt_GameOverBestTime.text = string.Format("Played time:\n{0:00}:{1:00} minutes", TMP_Min, TMP_Sec);
                    UIManager.Instance.txt_GameOverPlayedTimer.text = string.Format("Played time:{0:00}:{1:00}", TMP_Min, TMP_Sec);

                    GameManager.ShowBestTimeComplete(UIManager.Instance.txt_GameOverBestTimer);
                    UIManager.Instance.SetActivePanel(2);
                 

                }
                else
                {
                    GridOpen(index);
                    //forloop();
                    for (int i = 0; i < LST_NullIndex.Count; i++)
                    {
                        GridOpen(LST_NullIndex[i]);
                    }
                    for (int i = 0; i < LST_Grids.Count; i++)
                    {
                        //if (LST_Grids[i].GetComponent<BoxScript>().Txt_Number.text == "" && !LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.activeSelf && !LST_MineLocatedIndex.Contains(i) ||
                        //    LST_Grids[i].GetComponent<BoxScript>().Txt_Number.text != "" && !LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.activeSelf && !LST_MineLocatedIndex.Contains(i))
                        if (LST_Grids[i].GetComponent<BoxScript>().Txt_Number.text == "" || LST_Grids[i].GetComponent<BoxScript>().Txt_Number.text != "")
                        {
                            if (!LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.activeSelf && !LST_MineLocatedIndex.Contains(i))
                            {
                                INT_Counter++;
                              //  Debug.Log("Counter:" + INT_Counter);
                                if (INT_Counter == LST_Grids.Count - 10)
                                {
                                    BestTimeCondition();
                                    //if (UIManager.Instance.FL_RemainingTime >= GameManager.GetBestTime())
                                    //{
                                    //    GameManager.SetBestTime(UIManager.Instance.FL_RemainingTime);
                                    //    int TMP_Min = Mathf.FloorToInt((300 - UIManager.Instance.FL_RemainingTime) / 60);
                                    //    int TMP_Sec = Mathf.FloorToInt((300 - UIManager.Instance.FL_RemainingTime) % 60);
                                    //    UIManager.Instance.txt_GameWinningSceneTimer.text = string.Format("You achieved game complete with in {0:00}:{1:00} minutes. Which is Best Time To Complete", TMP_Min, TMP_Sec);
                                    //    UIManager.Instance.SetActivePanel(3);

                                    //}
                                    //else
                                    //{

                                    //    int TMP_Min = Mathf.FloorToInt((300 - UIManager.Instance.FL_RemainingTime) / 60);
                                    //    int TMP_Sec = Mathf.FloorToInt((300 - UIManager.Instance.FL_RemainingTime) % 60);
                                    //    UIManager.Instance.txt_GameWinningSceneTimer.text = string.Format("You achieved game complete with in {0:00}:{1:00} minutes", TMP_Min, TMP_Sec);
                                    //    UIManager.Instance.SetActivePanel(3);
                                    //}
                                }
                                if (LST_Grids[i].GetComponent<BoxScript>().GO_Flag.activeSelf)
                                {
                                    int TMP_MineNumber;
                                    if (UIManager.Instance.Txt_MineNumber.text == "Ouf Of Flag")
                                    {
                                        TMP_MineNumber = 0;
                                    }
                                    else
                                    {
                                     TMP_MineNumber = int.Parse(UIManager.Instance.Txt_MineNumber.text);
                                    }
                                    LST_Grids[i].GetComponent<BoxScript>().GO_Flag.SetActive(false);
                                    UIManager.Instance.TXTMine(++TMP_MineNumber);

                                }
                            }
                        }
                        //if (!LST_Grids[i].GetComponent<BoxScript>().GO_BlankBox.activeSelf)
                        //{
                        //    Debug.Log(i);
                        //}
                    }
                    INT_Counter = 0;
                }
            }
        }
    }

    private void BestTimeCondition()
    {
        int TMP_Min = Mathf.FloorToInt((300 - UIManager.Instance.FL_RemainingTime) / 60);
        int TMP_Sec = Mathf.FloorToInt((300 - UIManager.Instance.FL_RemainingTime) % 60);

        

        UIManager.Instance.txt_GameWinPlayedTimer.text = string.Format("Played time:{0:00}:{1:00}", TMP_Min, TMP_Sec);

        GameManager.ShowBestTimeComplete(UIManager.Instance.txt_GameWinBestTimer);

            if (UIManager.Instance.FL_RemainingTime >= GameManager.GetBestTime() || GameManager.GetBestTime() == 300 || GameManager.GetBestTime() == 0)
            {
                GameManager.SetBestTime(UIManager.Instance.FL_RemainingTime);

                //UIManager.Instance.txt_GameWinningSceneTimer.text = string.Format("You achieved game complete with in {0:00}:{1:00} minutes. Which is Best Time To Complete", TMP_Min, TMP_Sec);
                //UIManager.Instance.txt_GameWinningSceneTimer.text = string.Format("Best Time: {0:00}:{1:00} minutes. Which is Best Time To Complete", TMP_Min, TMP_Sec);
                //UIManager.Instance.txt_GameWinPlayedTimer.text = string.Format("Best Time: {0:00}:{1:00} minutes. Which is Best Time To Complete", TMP_Min, TMP_Sec);
            }
            //else
            //{
            //    Debug.Log("Loading");
            //    UIManager.Instance.txt_GameWinPlayedTimer.text = string.Format("Best Time: {0:00}:{1:00} minutes. Which is Best Time To Complete", TMP_Min, TMP_Sec);
            //    //UIManager.Instance.txt_GameWinningSceneTimer.text = string.Format("Playerd Time: {0:00}:{1:00}", TMP_Min, TMP_Sec);
            //    //UIManager.Instance.txt_GameWinningSceneTimer.text = string.Format("You achieved game complete with in {0:00}:{1:00} minutes", TMP_Min, TMP_Sec);
            //}

        UIManager.Instance.SetActivePanel(3);
    }

    private void GenerateMine()
    {
        // int TMP_Random = Random.Range(0, 100);
        for (int i = 0; i < INT_TotalMine; i++)
        {
            RandomNumber();
        }
    }

    public void ResetObject()
    {
        LST_MineLocatedIndex.Clear();
        LST_NullIndex.Clear();
        INT_Counter = 0;
        for (int i = 0; i < LST_Grids.Count; i++)
        {
            //GameObject obj = LST_Grids[i];
            LST_Grids[i].GetComponent<BoxScript>().GO_BackGround.GetComponent<SpriteRenderer>().color = Color.white;
            BoxScript bx = LST_Grids[i].GetComponent<BoxScript>();
            //obj.transform.GetChild(1).gameObject.SetActive(false);
            bx.Go_Mine.SetActive(false);
            bx.GO_Flag.SetActive(false);
            bx.GO_BlankBox.SetActive(true);
            bx.Txt_Number.text = "";
            //BoxScript.transform.GetChild(1).gameObject.SetActive(false);
        }
        GenerateMine();
        NumberGenerator();
        UIManager.Instance.Txt_MineNumber.text = "10";
        //for (int i = 0; i < LST_Grids.Count; i++)
        //{
        //    //GameObject obj = LST_Grids[i];
        //    if (LST_MineLocatedIndex.Contains(i))
        //    {
        //        Debug.Log(i);
        //    }
        //}
    }

    public void Flag(int index)
    {
        if (UIManager.Instance.isFlag && isGameRunning)
        {
            int TMP_MineNumber = int.Parse(UIManager.Instance.Txt_MineNumber.text);

        

            //if (UIManager.Instance.Txt_MineNumber.text == "Ouf Of Flag")
            //{
            //    TMP_MineNumber = 0;
            //}
            //else
            //{ 
            //    TMP_MineNumber = int.Parse(UIManager.Instance.Txt_MineNumber.text);
            //}

            //if (!GO_Flag.activeSelf && UIManager.Instance.isFlag == true && UIManager.Instance.INT_FlagLimiter <= 10 || !GO_Flag.activeSelf && UIManager.Instance.isFlag == true && UIManager.Instance.INT_FlagLimiter == 0)
            if (!LST_Grids[index].GetComponent<BoxScript>().GO_Flag.activeSelf && TMP_MineNumber > 0 || !LST_Grids[index].GetComponent<BoxScript>().GO_Flag.activeSelf && TMP_MineNumber == 10)
            {
                if (LST_Grids[index].GetComponent<BoxScript>().GO_BlankBox.activeSelf)
                { 
                UIManager.Instance.FlagPlacementSound();
                LST_Grids[index].GetComponent<BoxScript>().GO_Flag.SetActive(true);
                UIManager.Instance.TXTMine(--TMP_MineNumber);
                }
               
                
            }
            //else if (GO_Flag.activeSelf && UIManager.Instance.isFlag == true && UIManager.Instance.INT_FlagLimiter >= 10 || GO_Flag.activeSelf && UIManager.Instance.isFlag && UIManager.Instance.INT_FlagLimiter == 0)
            else if (LST_Grids[index].GetComponent<BoxScript>().GO_Flag.activeSelf && TMP_MineNumber < 10 || LST_Grids[index].GetComponent<BoxScript>().GO_Flag.activeSelf && TMP_MineNumber == 0)
            {
                UIManager.Instance.FlagPlacementSound();
                LST_Grids[index].GetComponent<BoxScript>().GO_Flag.SetActive(false);
                UIManager.Instance.TXTMine(++TMP_MineNumber);
            }
            //if (UIManager.Instance.Txt_MineNumber.text == "0")
            //{
            //    UIManager.Instance.Txt_MineNumber.text = "Ouf Of Flag";
            //}
        }
    }
    private void RandomNumber()
    {
        int TMP_Random = Random.Range(0, 100);

        //for (int i = 0; i < 10; i++)
        //{
     
        GameObject TMP_go = LST_Grids[TMP_Random];

            if (TMP_go.transform.GetChild(2).gameObject.activeSelf) // if already active get another number 
            {
                RandomNumber();
            }
            else
            {
                TMP_go.transform.GetChild(2).gameObject.SetActive(true);
                LST_MineLocatedIndex.Add(TMP_Random);
            }
       // }
    }


    private void NumberGenerator()
    {

        for (int i = 0; i < LST_MineLocatedIndex.Count; i++)
        {
            int TMP_MineIndex = LST_MineLocatedIndex[i];

            if (TMP_MineIndex % 10 != 9)
            {
                //GO_ListIndex = LST_Grids[TMP_MineIndex + 1];
                IncreaseNumbers(LST_Grids[TMP_MineIndex + 1]);

            }

            if (TMP_MineIndex % 10 != 0)
            {
                IncreaseNumbers(LST_Grids[TMP_MineIndex - 1]);
            }

            if (TMP_MineIndex < 90)
            {
                IncreaseNumbers(LST_Grids[TMP_MineIndex + 10]);
            }

            if (TMP_MineIndex > 9)
            {
                IncreaseNumbers(LST_Grids[TMP_MineIndex - 10]);
            }

            if (TMP_MineIndex % 10 != 9 && TMP_MineIndex < 89)
            {
                IncreaseNumbers(LST_Grids[TMP_MineIndex + 11]);
            }

            if (TMP_MineIndex % 10 != 0 && TMP_MineIndex > 10)
            {
                IncreaseNumbers(LST_Grids[TMP_MineIndex - 11]);
            }

            if (TMP_MineIndex % 10 != 0 && TMP_MineIndex <= 90)
            {
                IncreaseNumbers(LST_Grids[TMP_MineIndex + 9]);
            }

            if (TMP_MineIndex % 10 != 9 && TMP_MineIndex > 9)
            {
                IncreaseNumbers(LST_Grids[TMP_MineIndex - 9]);
            }
        }
    }

    private void IncreaseNumbers(GameObject obj)
    {
        BoxScript BoxScript = obj.GetComponent<BoxScript>();
        if (BoxScript.Txt_Number.text != "")
        {
            int TMP_Text = int.Parse(BoxScript.Txt_Number.text);
            TMP_Text++;

            if (TMP_Text == 2)
            {
                BoxScript.Txt_Number.color = new Color(244f / 255f, 197f / 255f, 52f / 255f);
            }
            else if (TMP_Text == 3)
            {
                BoxScript.Txt_Number.color = new Color(255f / 255f, 28f / 255f, 28f / 255f);
            }
            else if (TMP_Text == 4)
            {
                BoxScript.Txt_Number.color = new Color(12f / 255f, 134f / 255f, 133f / 255f);
            }
            else if (TMP_Text == 5)
            {
                BoxScript.Txt_Number.color = new Color(255f / 255f, 161f / 255f, 53f / 255f);
            }
            else if (TMP_Text == 6)
            {
                BoxScript.Txt_Number.color = new Color(166f / 255f, 80f / 255f, 209f / 255f);
            }
            else if (TMP_Text == 7)
            {
                BoxScript.Txt_Number.color = new Color(93f / 255f, 206f / 255f, 255f / 255f);
            }
            else if (TMP_Text == 8)
            {
                BoxScript.Txt_Number.color = new Color(123f / 255f, 201f / 255f, 32f / 255f);
            }
            BoxScript.Txt_Number.text = TMP_Text.ToString();
        }
        else
        {
            BoxScript.Txt_Number.color = new Color(0,46,251);
            BoxScript.Txt_Number.text = "1";
            //GO_ListIndex.transform.GetChild(1).gameObject.SetActive(true);
        }

       
    }


}
