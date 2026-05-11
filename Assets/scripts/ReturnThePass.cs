using UnityEngine;

public class ReturnThePass : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Pcontroller Player;
    public float height = 0.5f;
    private Rigidbody BallRB;

    AudioSource aud;
    private void Start()
    {
        BallRB =Pcontroller.PlayerCrt.BasketBall.GetComponent<Rigidbody>();
        Player = Pcontroller.PlayerCrt;

        aud=GetComponent<AudioSource>();
    }

    public float returnTime = 0.6f;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == 7)
            ReturnBallToplayer();
    }


    void ReturnBallToplayer()
    {
        if(Dribble.DribbleInstance.InPossesion) return;
 
        ScoreManager.ScoreM.Pass(gameObject);
        aud.PlayOneShot(aud.clip);

        Vector3 playerDestination= Player.transform.position + Vector3.up * height + Player.horizontalVelocity * returnTime;

        Vector3 BallToDestination = playerDestination - BallRB.position;
        Vector3 linearSpeed = BallToDestination /returnTime;

        float vitesseSecretBonus = (returnTime + Time.fixedDeltaTime) * 0.5f * -Physics.gravity.y;

        BallRB.linearVelocity = linearSpeed + Vector3.up * vitesseSecretBonus;


    }
}
