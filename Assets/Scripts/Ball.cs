using UnityEngine;
namespace Pong{
public class Ball : MonoBehaviour
{
    [SerializeField]public float speed;
    [SerializeField]Rigidbody2D rb;
    public Vector3 startPosition;

    [SerializeField]public AudioSource audioSource;
    [SerializeField]public AudioClip ballBounce;

    public void Awake(){
        audioSource = GetComponent<AudioSource>();
    }

    public void Start()
    {
        startPosition = transform.position;
        Launch();
    }

    public void Reset(){
        rb.linearVelocity = Vector2.zero;
        transform.position = startPosition;
        Launch();
    }

    public void Launch(){
        float x = Random.Range(0,2) == 0 ? -1 : 1;
        float y = Random.Range(0,2) == 0 ? -1 : 1;
        rb.linearVelocity = new Vector2(speed * x, speed * y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Paddle")){
            if(ballBounce != null && audioSource != null){
                audioSource.PlayOneShot(ballBounce);
            }
        }
    }

}
}