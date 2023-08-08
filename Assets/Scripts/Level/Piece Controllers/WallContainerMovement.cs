using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallContainerMovement : MonoBehaviour {

    Vector3 offset, MousePos;
    Vector3 screenPoint;
    Vector3 curPosition, curScreenPoint;

    [SerializeField]
    bool clicked, held;

    SingletonColourControl scc;

    // Use this for initialization
    void Start () {
      scc = GameObject.Find("Main Game Controller").GetComponent<SingletonColourControl>();
	}
	
	// Update is called once per frame
	void Update () {

        //MouseMoveAttempt1();

        if (!scc.MainMenuActive && !scc.GameMenuActive && !scc.EndLevelMenu)
        {

            if (this.transform.eulerAngles != new Vector3(0,0,0))
            {
                this.transform.eulerAngles = new Vector3(0, 0, 0);
            }

            if (Input.GetMouseButtonDown(0))
            {
                clicked = true;
                scc.NextLevelCreated = false;
            }

            if (Input.GetMouseButtonUp(0))
            {
                clicked = false;
            }

            if (clicked)
            {
                MouseMoveAttempt1();
            }
        }
        if (scc.MainMenuActive || scc.GameMenuActive)
        {
            this.transform.Rotate(new Vector3( 4 * Time.deltaTime, 5 * Time.deltaTime,3 *Time.deltaTime));
        }

        //TODO? Add an exploding block particle effect when the level has been completed

    }

    void MouseMoveAttempt1()
    {
        if (!scc.NextLevelCreated)
        {
            if (Input.GetMouseButtonDown(0))
            {
                MouseMovement();
            }

            if (Input.GetMouseButton(0))
            {
                curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);

                curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint) + offset;

                transform.position = curPosition;
            }
        }

        if (scc.NextLevelCreated)
        {
            clicked = false;
            Vector3 reset = new Vector3(0, 0, 0);
            offset = reset;
            screenPoint = reset;
            curScreenPoint = reset;
            curPosition = reset;
        }
    }

    void MouseMovement()
    {
        screenPoint = Camera.main.WorldToScreenPoint(gameObject.transform.position);

        offset = gameObject.transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z));

    }

}
