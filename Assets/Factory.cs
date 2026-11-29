
using UnityEngine;

public class Factory : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;

    public float interval = 1f;
    public float speed = 5f;

    [Range(0f, 1f)]
    public float bombRate = 0.25f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    void SpawnItem()
    {
        float x = Random.Range(-1, 2) * 3f;
        float z = Random.Range(-1, 2) * 3f;

        Vector3 position = new Vector3(x, 7f, z);

        GameObject prefab = Random.value < bombRate
            ? bombPrefab : applePrefab;

        GameObject item = Instantiate(
            prefab, position, Quaternion.identity);

        item.GetComponent<ItemController>().speed = speed;
    }
}
