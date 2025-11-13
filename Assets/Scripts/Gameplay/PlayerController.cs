using UnityEngine;

public class PlayerController : MonoBehaviour
{
    #region SerializedFields

    [SerializeField] private float _moveSpeed = 5f;

    #endregion

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal"); // obsługuje A/D oraz lewo/prawo
        float moveY = Input.GetAxis("Vertical");   // obsługuje W/S oraz góra/dół

        Vector3 move = new Vector3(moveX, moveY, 0) * _moveSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);
    }
}
