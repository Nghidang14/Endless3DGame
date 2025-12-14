using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    public float playerSpeed;
    public float maxX;
    float xInput;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        xInput = -Input.GetAxis("Horizontal");
        
        TouchInput();

        transform.Translate(xInput * playerSpeed * Time.deltaTime, 0, 0);

        float limitedX = Mathf.Clamp(transform.position.x, -maxX, maxX);

        transform.position = new Vector3(limitedX, transform.position.y, transform.position.z);
    }

    void TouchInput()
    {
        if(Input.GetMouseButton(0))
        {
            Vector3 touchPos = Input.mousePosition;
            if(touchPos.x > Screen.width / 2)
            {
                xInput = -1;
            }
            else
            {
                xInput = 1;
            }
        }
    }

    private void OnTriggerEnter(Collider other) 
    {
        if(other.gameObject.CompareTag("Enemy"))
        {
            GameManager.instance.Restart();
        }
    }
}
