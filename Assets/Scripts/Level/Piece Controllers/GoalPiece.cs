using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalPiece : MonoBehaviour {

    SingletonColourControl scc;

    GameObject goalCube;

	// Use this for initialization
	void Start () {
        scc = GameObject.FindGameObjectWithTag("GameControl").GetComponent<SingletonColourControl>();

        //goalCube = GetComponentInChildren<Cube>
	}
	
	// Update is called once per frame
	void Update () {

        this.transform.Rotate( new Vector3 (15, 10, 20) * Time.deltaTime );

	}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        /*if (collision.gameObject.name == "Player")
        {
            Destroy(this.gameObject);
            Destroy(collision.gameObject);
            scc.LoadedLevel += 1;
        }*/
    }
}
