using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public GameObject home;

    public GameObject mainMenuHolder;

    public GameObject gameMenuHolder;

    public GameObject endLevelMenuHolder;

    public GameObject dStar, tStar, bStar;
    public Text s1, s2, s3;
    public Sprite[] starLevel;

    SingletonColourControl scc;

    LevelMaker lm;

    // Start is called before the first frame update
    void Start()
    {
        scc = this.GetComponent<SingletonColourControl>();
        lm = this.GetComponent<LevelMaker>();
    }

    // Update is called once per frame
    void Update()
    {
       if (scc.MainMenuActive)
        {
            //play.enabled = true;
            mainMenuHolder.SetActive(true);
            home.gameObject.SetActive(false);
            endLevelMenuHolder.SetActive(false);
        }
       else if (scc.GameMenuActive)
        {
            home.gameObject.SetActive(false);
            endLevelMenuHolder.SetActive(false);
        }
       else if (scc.EndLevelMenu)
        {

            s1.text = lm.levelEasyTime.ToString() + " Seconds";
            s2.text = lm.levelTime.ToString() + " Seconds";
            s3.text = lm.levelHardTime.ToString() + " Seconds";

            if (lm.currentTimer < lm.levelEasyTime)
                dStar.GetComponent<Image>().sprite = starLevel[1];
            else
                dStar.GetComponent<Image>().sprite = starLevel[0];

            if (lm.currentTimer < lm.levelTime)
                tStar.GetComponent<Image>().sprite = starLevel[1];
            else
                tStar.GetComponent<Image>().sprite = starLevel[0];

            if (lm.currentTimer < lm.levelHardTime)
                bStar.GetComponent<Image>().sprite = starLevel[1];
            else
                bStar.GetComponent<Image>().sprite = starLevel[0];

                endLevelMenuHolder.SetActive(true);
            home.gameObject.SetActive(false);
        }
       else
        {
            //play.enabled = false;
            mainMenuHolder.SetActive(false);
            home.gameObject.SetActive(true);
            endLevelMenuHolder.SetActive(false);
        }
    }

    public void PlayGame()
    {
        scc.MainMenuActive = false;
        //scc.Save();
    }

    public void HomeButton()
    {
        scc.MainMenuActive = true;
    }

    public void Perspective()
    {
        Camera.main.orthographic = !Camera.main.orthographic;
    }

    public void ChangeColour()
    {
        lm.DestroyPreviousLevel();
    }

    public void RetryLevel()
    {
        scc.EndLevelMenu = false;
        scc.GameMenuActive = false;
        lm.DestroyPreviousLevel();
    }

    public void ContinueGame()
    {
        scc.EndLevelMenu = false;
        scc.LoadedLevel++;
        scc.Save();
    }

    public void BasicColourScheme()
    {
        scc.HighContrastActive = !scc.HighContrastActive;
        //lm.DestroyPreviousLevel();
    }


    //Language Contorl
    public void ENG()
    {
        scc.Language = 0;
    }
    public void FR()
    {
        scc.Language = 1;
    }
    public void ES()
    {
        scc.Language = 2;
    }
    public void GER()
    {
        scc.Language = 3;
    }

}
