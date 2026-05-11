using System.Collections;
using UnityEngine;
using static ScoreManager;
public class Goaldetect : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Transform Ball;

    public Transform GoalDetecter;

    public Transform Net;

    public Transform PointsStartUI;

    public float range;

    public AudioSource AudioSrc;

    void Start()
    {
        
    }

    Vector3 GoaltoBall;
    bool wasUp=false;
    void Update()
    {
        GoaltoBall = Ball.position - GoalDetecter.position;
        if (GoaltoBall.sqrMagnitude < range)
        {
            if (wasUp && GoaltoBall.y < 0)
            {
               
                wasUp = false;
                GoalUI();
                if (leNetAnim==null)
                    leNetAnim= StartCoroutine(nameof(NetAnim));
            }

            if (GoaltoBall.y > 0)
                wasUp = true;            

        }
        else
        {
            wasUp = false;
        }
        

    }


    void GoalUI()
    {
        ScoreM.Goal(PointsStartUI.position);
    }

    public float NetScaleAnimeTime = 0.5f;
    public float maxScale = 1.15f;

    Coroutine leNetAnim = null;
    float currentanimTime = 0;
    IEnumerator NetAnim()
    {
        currentanimTime = 0;
        AudioSrc.Play();

        currentanimTime += Time.deltaTime;
        while (currentanimTime < NetScaleAnimeTime)
        {
            float completion = (currentanimTime / NetScaleAnimeTime) * Mathf.PI;

            float scaleY = 1 + Mathf.Sin(completion) * (maxScale-1f);
            Net.transform.localScale = new Vector3(1, scaleY, 1);

            yield return null;
            currentanimTime += Time.deltaTime;
        }

        Net.transform.localScale = Vector3.one;
        leNetAnim = null;

    }

}
