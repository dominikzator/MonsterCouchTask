using UnityEngine;

public class PlayerController : MonoBehaviour
{
    #region SerializedFields

    [SerializeField] private float _moveSpeed = 5f;

    #endregion

    #region Private Methods
    
    private void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, moveY, 0) * _moveSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);
    }
    
    #endregion
}
