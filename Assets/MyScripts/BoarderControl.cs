using UnityEngine;

public class BoarderControl : MonoBehaviour
{
    void Update()
    {
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -10f, 10f),
            Mathf.Clamp(transform.position.y, -5, 5), transform.position.z);
    }
}
