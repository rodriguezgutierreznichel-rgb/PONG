using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    [SerializeField]
    int playerOneGoals = 0;

    [SerializeField]
    int playerTwoGoals = 0;

    [SerializeField]
    TextMeshProUGUI labelScore;

    //Singelton.
    public static ScoreManager instance;

    private void Awake()
    {
        if (ScoreManager.instance == null)
        {
            ScoreManager.instance = this; //El ScoreManager es este scrip
        }
        else
        {
            Destroy(this); //Si hay otro se destruye
        }
        
    }

    private void Start()
    {
        UpdateGoalText();
    }

    public void GoalPlayerOne()
    {
        playerOneGoals++;
        UpdateGoalText();
    }

    public void GoalPlayerTwo()
    {
        playerTwoGoals++;
        UpdateGoalText();
    }

    void UpdateGoalText()
    {
        labelScore.text = playerOneGoals.ToString() + " : " + playerTwoGoals.ToString();
    }
}
