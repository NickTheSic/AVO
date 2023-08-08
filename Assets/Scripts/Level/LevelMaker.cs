using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelMaker : MonoBehaviour {

    [SerializeField]
    Camera mainCamera;
    float cameraOffset_Z;

    [SerializeField]
    GameObject Level;
    [SerializeField]
    GameObject WallContainer;
    [SerializeField]
    GameObject Wall_Piece, Goal_Piece, Player_Piece;

    public Text levelHint;

    GameObject _player;

    SingletonColourControl scc;
    ColourValues LevelColour;
    ScriptableLevel LevelScript;

    public float currentTimer, levelTime, levelHardTime, levelEasyTime;
    float timePassed;

    [SerializeField]
    int currentLevel;

    public Text TextBarThing, TimerText;

    List<GameObject> levelObjects;

    int FixTheIfStatementDuplicationIssue = 0;

    // Use this for initialization
    void Start () {

        //Finds the script once on start
        scc = /*GameObject.Find("Main Game Controller").*/this.GetComponent<SingletonColourControl>();

        scc.Load();

        currentLevel = scc.LoadedLevel;

        cameraOffset_Z = mainCamera.transform.position.z;

        levelObjects = new List<GameObject>();

        //Calls the function to create a level
        //This function will be reused
        CreateCurrentLevel();
        //CurrentLevelArray();

    }
	
	// Update is called once per frame
	void Update ()
    {
        if (scc.EndLevelMenu)
        {
            //scc.CurrentDeaths = 0;
        }

        if (!scc.MainMenuActive && !scc.GameMenuActive && !scc.EndLevelMenu)
        {
            currentTimer += 1 * Time.deltaTime;
        }

        timePassed = Mathf.Round (currentTimer * 100.0f) / 100.0f ;
        TimerText.text = "Time: " + timePassed.ToString();

        if (_player != null)
        {
            if (scc.MainMenuActive || scc.GameMenuActive || scc.EndLevelMenu)
            {
                _player.gameObject.SetActive(false);
            }
            else
                _player.gameObject.SetActive(true);
        }

        if (currentLevel != scc.LoadedLevel)
        {
            DestroyPreviousLevel();
        }

        if (scc.ResetLevel && FixTheIfStatementDuplicationIssue == 0)
        {
            FixTheIfStatementDuplicationIssue = 10;
            scc.ResetLevel = false;
            scc.NextLevelCreated = true;
            DestroyPreviousLevel();
        }

	}

    public void DestroyPreviousLevel()
    {
        scc.NextLevelCreated = true;
        scc.ResetLevel = false;
        foreach (GameObject obj in levelObjects)
        {
            Destroy(obj.gameObject);
        }

        levelObjects.Clear();

        WallContainer.transform.position = new Vector3(0, 0, 0);

        if (scc.LoadedLevel < scc.levels.Length)
        {
            currentLevel = scc.LoadedLevel;
        }

        else if (scc.LoadedLevel >= scc.levels.Length)
        {
            currentLevel = 0;
            scc.LoadedLevel = 0;
        }

        CreateCurrentLevel();
        //CurrentLevelArray();

    }

    public void CreateCurrentLevel()
    {
        //Checks to see if the user wants it to be high contrast
        if (scc.HighContrastActive)
        {
            LevelColour = scc.colours[0];
        }
        //If not pick a random set of colours
        else
        {
            LevelColour = scc.colours[Random.Range(1, scc.colours.Length)];
        }

        mainCamera.backgroundColor = LevelColour.BG;

        CurrentLevelArray();

    }

    void CurrentLevelArray()
    {
        LevelScript = scc.levels[scc.LoadedLevel];

        levelEasyTime = LevelScript.EasyTime;
        levelTime = LevelScript.LevelTime;
        levelHardTime = LevelScript.HardTime;
        currentTimer = 0;

        //TextBarThing.color = LevelColour.Circle;
        if (LevelScript.LevelText.Length == 0)
            levelHint.text = LevelScript.name;
        else if (LevelScript.LevelText.Length < scc.Language - 1) //THIS NEEDS WORK
            levelHint.text = LevelScript.LevelText[0];
        else
            levelHint.text = LevelScript.LevelText[scc.Language];

        int iSize = LevelScript.I_SIZE;
        int jSize = LevelScript.J_SIZE;

        for (int i = 0; i < iSize; i++)
        {
            for (int j = 0; j < jSize; j++)
            {
                Vector3 loc = new Vector3(j, i, 0);

                switch(LevelScript.levelArray[i].array[j])
                {
                    case 0:
                        //Load nothing
                        break;

                    case 1:
                        //Load a wall
                        GameObject c_WallPiece = Instantiate(Wall_Piece, loc, Quaternion.identity) as GameObject;
                        c_WallPiece.transform.parent = WallContainer.transform;
                        c_WallPiece.GetComponent<MeshRenderer>().material.color = LevelColour.Walls;
                        c_WallPiece.name = "Wall";
                        levelObjects.Add(c_WallPiece);
                        break;

                    case 2:
                        GameObject c_PlayerPiece = Instantiate(Player_Piece, loc, Quaternion.identity) as GameObject;
                        c_PlayerPiece.transform.parent = Level.transform;
                        c_PlayerPiece.GetComponent<MeshRenderer>().material.color = LevelColour.Circle;
                        mainCamera.transform.position = new Vector3(loc.x, loc.y, cameraOffset_Z);
                        c_PlayerPiece.name = "Player";
                        levelObjects.Add(c_PlayerPiece);
                        _player = c_PlayerPiece;
                        break;

                    case 3:
                        GameObject c_GoalPiece = Instantiate(Goal_Piece, loc, Quaternion.identity) as GameObject;
                        c_GoalPiece.transform.parent = WallContainer.transform;
                        c_GoalPiece.GetComponentInChildren<MeshRenderer>().material.color = LevelColour.Square;
                        c_GoalPiece.name = "Goal";
                        levelObjects.Add(c_GoalPiece);
                        break;

                    case 4:
                        //Load a wall that moves left and right
                        GameObject c_MoveWallLeft = Instantiate(Wall_Piece, loc, Quaternion.identity) as GameObject;
                        c_MoveWallLeft.transform.parent = WallContainer.transform;
                        c_MoveWallLeft.GetComponent<MeshRenderer>().material.color = LevelColour.Walls;
                        c_MoveWallLeft.name = "l_Wall";
                        c_MoveWallLeft.AddComponent<MotionScript>();
                        levelObjects.Add(c_MoveWallLeft);
                        break;

                    case 5:
                        //Load a wall that moves up or down
                        GameObject c_MoveWallUp = Instantiate(Wall_Piece, loc, Quaternion.identity) as GameObject;
                        c_MoveWallUp.transform.parent = WallContainer.transform;
                        c_MoveWallUp.GetComponent<MeshRenderer>().material.color = LevelColour.Walls;
                        c_MoveWallUp.name = "u_Wall";
                        c_MoveWallUp.AddComponent<MotionScript>();
                        levelObjects.Add(c_MoveWallUp);
                        break;

                }
            }
        }
        FixTheIfStatementDuplicationIssue = 0;
    }

}
