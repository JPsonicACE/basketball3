using UnityEngine;

public class InstaGoal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Transform CenterOfGoal;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 7)
        {       
            TrickShot(collision.gameObject);
        }

    }

    void TrickShot(GameObject Ball)
    {
        Rigidbody body = Ball.GetComponent<Rigidbody>();
        float speed = body.linearVelocity.magnitude;


        Vector3 hitPosition = Ball.transform.position;

        Vector3 directTravel = CenterOfGoal.position - hitPosition;
        float dist = directTravel.magnitude;

        float time = dist / speed;
        float vitesseSecretBonus = (time + Time.fixedDeltaTime) * 0.5f * -Physics.gravity.y;

        body.linearVelocity = directTravel.normalized * speed + Vector3.up * vitesseSecretBonus;

    }

}
