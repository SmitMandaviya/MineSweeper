using System;
using UnityEngine;
using UnityEngine.UI;
public class BoxScript : MonoBehaviour
{
    //public static BoxScript Instance;
    public Text Txt_Number;
    public GameObject Go_Mine;
    public GameObject GO_Flag;
    public GameObject GO_BlankBox;
    public GameObject GO_BackGround;
    [HideInInspector]public int INT_Index;
    //[HideInInspector] public SpriteRenderer SR_MineBG;


    //private int[] INT_CheckNum;

    private void Start()
    {

    }


    public void OnMouseDown()
    {
        GamePlayManager.Instance.Flag(INT_Index);
        GamePlayManager.Instance.EventCalling_CheckGrid(INT_Index);
    }

    //private void Flag()
    //{
    //    if (UIManager.Instance.isFlag)
    //    {
    //        int TMP_MineNumber = int.Parse(UIManager.Instance.Txt_MineNumber.text);

    //        //if (!GO_Flag.activeSelf && UIManager.Instance.isFlag == true && UIManager.Instance.INT_FlagLimiter <= 10 || !GO_Flag.activeSelf && UIManager.Instance.isFlag == true && UIManager.Instance.INT_FlagLimiter == 0)
    //        if (!GO_Flag.activeSelf && TMP_MineNumber > 0 || !GO_Flag.activeSelf && TMP_MineNumber == 10)
    //        {
    //            GO_Flag.SetActive(true);
    //            UIManager.Instance.TXTMine(--TMP_MineNumber);

    //        }
    //        //else if (GO_Flag.activeSelf && UIManager.Instance.isFlag == true && UIManager.Instance.INT_FlagLimiter >= 10 || GO_Flag.activeSelf && UIManager.Instance.isFlag && UIManager.Instance.INT_FlagLimiter == 0)
    //        else if (GO_Flag.activeSelf && TMP_MineNumber < 10 || GO_Flag.activeSelf && TMP_MineNumber == 0)
    //        {
    //            GO_Flag.SetActive(false);
    //            UIManager.Instance.TXTMine(++TMP_MineNumber);
              
    //        }
    //    }
    //}

    //public int GridIndex()
    //{
    //    return INT_Index;
    //}

    //private void GridOpen()
    //{

        //ClickedIndex = INT_Index;
        //  GO_BlankBox.SetActive(false);

        //while (i <= GamePlayManager.Instance.LST_MineLocatedIndex.Count)
        //{
        //    if (INT_Index + 1 != GamePlayManager.Instance.LST_MineLocatedIndex[i])
        //    {
        //        GamePlayManager.Instance.LST_Grids[INT_Index + 1].transform.GetChild(3).gameObject.SetActive(false);
        //        return GridOpen();
        //    }
        //    if (INT_Index + 10 != GamePlayManager.Instance.LST_MineLocatedIndex[i])
        //    {
        //        GamePlayManager.Instance.LST_Grids[INT_Index + 10].transform.GetChild(3).gameObject.SetActive(false);
        //        return GridOpen();
        //    }
        //    if (INT_Index - 1 != GamePlayManager.Instance.LST_MineLocatedIndex[i])
        //    {
        //        GamePlayManager.Instance.LST_Grids[INT_Index - 1].transform.GetChild(3).gameObject.SetActive(false);
        //        return GridOpen();
        //    }
        //    if (INT_Index - 10 != GamePlayManager.Instance.LST_MineLocatedIndex[i])
        //    {
        //        GamePlayManager.Instance.LST_Grids[INT_Index - 10].transform.GetChild(3).gameObject.SetActive(false);
        //        return GridOpen();
        //    }
        //    i++;
        //}
        //return 0;

        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i % 10 != 9; i++)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}
        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i % 10 != 0; i--)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}
        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i <= 99; i += 10)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}
        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i > 0; i -= 10)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}
        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i % 10 != 9 && i < 89; i += 11)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}
        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i % 10 != 0 && i > 10; i -= 11)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}
        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i % 10 != 0 && i <= 90; i += 9)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}
        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i % 10 != 9 && i > 9; i -= 9)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}



        //for (int i = INT_Index; !GamePlayManager.Instance.LST_Numbers.Contains(i) && i <= 99; i += 10)
        //{
        //    GamePlayManager.Instance.LST_Grids[i].transform.GetChild(3).gameObject.SetActive(false);
        //}

        //    Debug.Log(INT_Index);

       // }

    }
    

