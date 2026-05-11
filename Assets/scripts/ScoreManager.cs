using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static ScoreManager ScoreM;

    public GameObject GoalUIPrefab;
    ScoreAnim anim;
    public int accumulatedScore;

    public float throwTime;
    float scorePerTravelTime=50f;
    public int passScore = 0;

    void Awake()
    {
        ScoreM = this;
        anim = GoalUIPrefab.GetComponent<ScoreAnim>();
    }

    public void ThrowTime() 
    {
        throwTime = Time.time;
    }

    public void Goal(Vector3 position)
    {

        GoalUIPrefab.transform.position = position;

        int score= (int) ( (Time.time - throwTime) * scorePerTravelTime ) + passScore + 50;
        passScore = 0;
        anim.Setup(0,  score);

        lastPassDude = null;
    }
    public void Pass(GameObject go)
    {
        if(lastPassDude != go)
        passScore += 35;

        lastPassDude = go;
    }
    GameObject lastPassDude;

}
