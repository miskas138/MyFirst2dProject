using UnityEngine;
using UnityEngine.SceneManagement;
public class Enemy : MonoBehaviour
{
   [SerializeField] 
   private float moveSpeed;
   [SerializeField]
   private Vector3 startPos;
   [SerializeField]
   private Vector3 endPos;

   private Vector3 targetPos;
   
   [SerializeField]
   private SpriteRenderer spriteRenderer;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = startPos;
        targetPos = endPos;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        if (transform.position == targetPos)
        {
            if (targetPos == startPos)
            {
                targetPos = endPos;
            }
            else
            {
                targetPos = startPos;
            }
        }

        float xDir = targetPos.x - transform.position.x;
        spriteRenderer.flipX = xDir < 0;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

}
