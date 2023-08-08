using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Level", menuName = "Level")]
public class ScriptableLevel : ScriptableObject {

    public string[] LevelText; //Some helpful display text, showing the level number and hint

    public float EasyTime;
    public float LevelTime; //The amount of time in seconds to get a star
    public float HardTime;

    public int I_SIZE;
    public int J_SIZE;

    [System.Serializable]
    public class LevelArray
    {
        public int[] array;
    }

    public LevelArray[] levelArray;

}