using UnityEngine;

public class playerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    [SerializeField] public bool truePosition = true;

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        Vector3 move;

        if(truePosition == true)
        {
            move = new Vector3(-moveX, 0, -moveY);
        }
        else
        {
            move = new Vector3(moveX, 0, moveY);
        }

        transform.Translate(move * moveSpeed * Time.deltaTime, Space.World); 
    }
}
