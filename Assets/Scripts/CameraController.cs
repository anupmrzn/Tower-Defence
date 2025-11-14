using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float panSpeed = 30f;
    public float panBoarderThickness = 10f;

  //  private bool doMovement = true;

    public float scrollSpeed = 5f;
    public float minY = 10f;
    public float maxY = 80f;

    public float minX = 15f;
    public float maxX = 60f;

    public float minZ = -10f;
    public float maxZ = 30f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(GameManager.isGameOver)
        {
            this.enabled = false;
            return;
        }

        //To stop camera movement after a key is pressed..
        //if(Input.GetKeyDown(KeyCode.Escape))
        //{
        //    doMovement = !doMovement;
        //}

        //if(!doMovement)
        //{
        //    return;
        //}

        /* if(Input.GetKey("w") || Input.mousePosition.y >= Screen.height - panBoarderThickness)
         {
             transform.Translate(Vector3.forward * panSpeed * Time.deltaTime,Space.World) ;
         }
         if (Input.GetKey("s") || Input.mousePosition.y <= panBoarderThickness)
         {
             transform.Translate(Vector3.back * panSpeed * Time.deltaTime, Space.World);
         }
         if (Input.GetKey("d") || Input.mousePosition.x >= Screen.width - panBoarderThickness)
         {
             transform.Translate(Vector3.right * panSpeed * Time.deltaTime, Space.World);
         }
         if (Input.GetKey("a") || Input.mousePosition.x <= panBoarderThickness)
         {
             transform.Translate(Vector3.left * panSpeed * Time.deltaTime, Space.World);
         }*/
        if (Input.GetKey("w") )
        {
            transform.Translate(Vector3.forward * panSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey("s") )
        {
            transform.Translate(Vector3.back * panSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey("d") )
        {
            transform.Translate(Vector3.right * panSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey("a") )
        {
            transform.Translate(Vector3.left * panSpeed * Time.deltaTime, Space.World);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        Vector3 pos = transform.position;

        pos.y -= scroll * 1000 * scrollSpeed * Time.deltaTime ;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }
}
