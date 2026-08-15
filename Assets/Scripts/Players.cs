using UnityEngine;
namespace Pong{
  
public class Paddle : MonoBehaviour
{
  [SerializeField]public bool isPlayer1;
  [SerializeField]public Rigidbody2D rb;
  [SerializeField]public float speed;
  private float movement;
  private Vector3 startPosition;

  public void Awake(){
    rb = GetComponent<Rigidbody2D>();
  }

  public void Start(){
    startPosition = transform.position;
  }

  public void FixedUpdate(){
    if(isPlayer1){
        movement = Input.GetAxisRaw("Vertical");
    }
    else{
        movement = Input.GetAxisRaw("Vertical2");
    }

    rb.linearVelocity = new Vector2(rb.linearVelocity.x , movement * speed);
  }

  public void Reset(){
    rb.linearVelocity = Vector2.zero;
    transform.position = startPosition;
  }
}
}
