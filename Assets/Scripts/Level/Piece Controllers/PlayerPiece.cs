using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPiece : MonoBehaviour {

    SingletonColourControl scc;

    private void Start()
    {
        scc = GameObject.FindGameObjectWithTag("GameControl").GetComponent<SingletonColourControl>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            scc.ResetLevel = true;
            //scc.CurrentDeaths++;
        }

        if (collision.gameObject.tag == "Goal")
        {
            Destroy(this.gameObject);
            Destroy(collision.gameObject);
            scc.EndLevelMenu = true;
            scc.Save();
            //scc.LoadedLevel += 1;
        }

    }

}
