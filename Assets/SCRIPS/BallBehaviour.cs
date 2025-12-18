using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField]
    float speedBall = 2.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.right * Time.deltaTime * speedBall;
    }
    private void OnCollisionEnter(Collision other)
    {
        Debug.Log("La pelota choco con algo");
    }
}
