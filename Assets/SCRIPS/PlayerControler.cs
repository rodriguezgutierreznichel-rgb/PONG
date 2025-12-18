using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    [SerializeField]
    KeyCode upInput;

    [SerializeField]
    KeyCode downInput;


    [SerializeField]
    float speedPlayer = 3.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(upInput))
        {
            transform.position += Vector3.up * Time.deltaTime * speedPlayer;
        }
        else if (Input.GetKey(downInput))
        {
            transform.position += Vector3.down * Time.deltaTime * speedPlayer; //Tambien sirve -= Vector3.up...
        }
    }

}
