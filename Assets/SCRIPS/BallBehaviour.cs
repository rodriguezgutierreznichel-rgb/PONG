using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    //update ==> Application.targetFrameRate = 10; (fps que ira la ball)

    [SerializeField]
    float speedBall = 2.5f;

    [SerializeField]
    Vector3 direction;


    Vector3 ballOrigin;

    //[SerializeField]
    //ScoreManager scoreManager;    //Segunda manera sin utilizar el singelton

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballOrigin = transform.position;

        SetBallDirection();
    }

    void SetBallDirection()
    {
        direction.x = Random.Range(-1, 2); //No se pone 1 porque ira de -1 a 0, se debe poner un numero mas del que queremos.
        direction.y = Random.Range(-1, 2);

        while (direction.x == 0) //Mientras se busca el numero x en el random, si sale 0 busca otro numero.
        {
            direction.x = Random.Range(-1, 2);
        }
        while (direction.y == 0)
        {
            direction.y = Random.Range(-1, 2);
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += direction.normalized * Time.deltaTime * speedBall;

        if (speedBall >= 10)
        {
            speedBall = 10;
        }
        
        
        
        //El normalized es para que la bola se mueva siempre a unidad a 1 
    }                                                                            //y asi evitar errores de que si va en diagonal vaya mas rapido (porque suma 1 + 1 = 2).
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            direction.x = -direction.x;
            speedBall = speedBall + 1f;

        }

        else if (other.gameObject.CompareTag("borde")) //Solo el ultimo else sera sin el if, el resto sera else if.
        {
            direction.y = - direction.y;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        transform.position = ballOrigin;
        
        SetBallDirection();

        if (other.CompareTag("GoalZone2"))
        {
            //scoreManager.GoalPlayerOne(); 
            speedBall = 2.5f;
            ScoreManager.instance.GoalPlayerOne();
        }
        else if (other.CompareTag("GoalZone1"))
        {
            //scoreManager.GoalPlayerTwo();
            speedBall = 2.5f;
            ScoreManager.instance.GoalPlayerTwo();
        }


       
    }
}
