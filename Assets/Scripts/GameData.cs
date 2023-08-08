using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public int level;
    public bool highContrast;

    //public int language;

    public GameData (int levelInt, bool highContrastActive)
    {
        level = levelInt;
        highContrast = highContrastActive;
    }

}
