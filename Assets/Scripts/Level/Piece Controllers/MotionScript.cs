using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionScript : MonoBehaviour
{

    public bool UpDown;  //If it moves up and down or left and right
    public bool direction = true;   //If it moving positive or negative

    SingletonColourControl scc;

    // Start is called before the first frame update
    void Start()
    {

        scc = GameObject.Find("Main Game Controller").GetComponent<SingletonColourControl>();

        string o_Def = this.gameObject.name;

        if (o_Def == "u_Wall")
            UpDown = true;

        if (o_Def == "l_Wall")
            UpDown = false;
    }

    // Update is called once per frame
    void Update()
    {

        if (scc.MainMenuActive || scc.GameMenuActive || scc.EndLevelMenu)
        {
            //Do nothing yet
        }
        else
        {
            if (UpDown)
            {
                if (direction)
                {
                    this.transform.Translate(Vector3.up * 3 * Time.deltaTime);
                }
                else
                    this.transform.Translate(Vector3.down * 3 * Time.deltaTime);
            }
            else
            {
                if (direction)
                {
                    this.transform.Translate(Vector3.left * 3 * Time.deltaTime);
                }
                else
                    this.transform.Translate(Vector3.right * 3 * Time.deltaTime);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            direction = !direction;
        }
    }
}
