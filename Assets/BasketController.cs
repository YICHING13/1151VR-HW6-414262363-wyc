
using UnityEngine;
using UnityEngine.InputSystem;

public class BasketController : MonoBehaviour
{
    public Director director;

    void Update()
    {
        if (director.gameOver) return;

        if (Mouse.current == null) return;

        Vector2 mousePos =
            Mouse.current.position.ReadValue();

        Ray ray =
            Camera.main.ScreenPointToRay(mousePos);

        Plane ground =
            new Plane(Vector3.up, Vector3.zero);

        if (ground.Raycast(ray, out float distance))
        {
            Vector3 point = ray.GetPoint(distance);

            float x = Mathf.Clamp(
                Mathf.Round(point.x / 3f) * 3f,
                -3f, 3f);

            float z = Mathf.Clamp(
                Mathf.Round(point.z / 3f) * 3f,
                -3f, 3f);

            transform.position = new Vector3(
                x, transform.position.y, z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (director.gameOver) return;

        if (other.CompareTag("Apple"))
        {
            director.AddScore(10);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            director.AddScore(-20);
            Destroy(other.gameObject);
        }
    }
}
