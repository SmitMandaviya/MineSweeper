using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public static class GameManager
{
   public static void SetMusic(int val)
    {
        PlayerPrefs.SetInt("Music", val);
    }
    public static int GetMusic()
    {
        return PlayerPrefs.GetInt("Music");
    }
    public static void SetBestTime(float val)
    {
        PlayerPrefs.SetFloat("BestTime", val);
        
    }
    public static float GetBestTime()
    {

        return PlayerPrefs.GetFloat("BestTime");
    }
    public static void ShowBestTimeComplete(Text bst)
    {
        if (GameManager.GetBestTime() == 0 || GameManager.GetBestTime() == 300)
        {
            bst.text = "Best Time :";
        }
        else
        {
            int TMP_Min = Mathf.FloorToInt((300 - GameManager.GetBestTime()) / 60);
            int TMP_Sec = Mathf.FloorToInt((300 - GameManager.GetBestTime()) % 60);

            //bst.text = string.Format("Best time to completed: \n {0:00}:{1:00}", TMP_Min, TMP_Sec);
            bst.text = string.Format("Best Time: {0:00}:{1:00}", TMP_Min, TMP_Sec);

        }
    }
}
