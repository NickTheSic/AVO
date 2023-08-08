using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

[System.Serializable]
public class SingletonColourControl : MonoBehaviour {

    public ColourValues[] colours; //Holds all the colour sets

    public bool HighContrastActive = false; //If user wants high contrast colours

    //public int ContrastSymbols = 0; //Checks if the user wants the contrast material to be active


    //Holds all the levels now too
    public ScriptableLevel[] levels;

    public int LoadedLevel = 0;

    public bool NextLevelCreated = false;
    public bool ResetLevel = false;

    public bool MainMenuActive = true;
    public bool GameMenuActive = false;
    public bool EndLevelMenu = false;

    //public int CurrentDeaths = 0;

    public int Language = 0; //0 = English; 1 = French; 2 = Spanish; 3 = German

    private void Start()
    {
        Load();
    }

    public void Load()
    {
        string destination = Application.persistentDataPath + "/AVOSave.banana";
        FileStream file;
        GameData data;

        if (File.Exists(destination))
        {
            file = File.OpenRead(destination);
            BinaryFormatter bf = new BinaryFormatter();
             data = (GameData)bf.Deserialize(file);
            file.Close();
        }
        else
        {
            Debug.LogError("No save file");
            data = new GameData(0, false);
            // return;
        }

        LoadedLevel = data.level;
        HighContrastActive = data.highContrast;
    }

    public void Save()
    {
        string destination = Application.persistentDataPath + "/AVOSave.banana";
        FileStream file;

        if (File.Exists(destination)) file = File.OpenWrite(destination);
        else file = File.Create(destination);

        GameData data = new GameData(LoadedLevel, HighContrastActive);
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(file, data);
        file.Close();
    }
}
