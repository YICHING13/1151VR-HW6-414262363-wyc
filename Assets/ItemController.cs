
using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float speed = 5f;

    private GameObject indicator;
    private Material indicatorMaterial;

    void Start()
    {
        // 建立落點提示
        indicator = GameObject.CreatePrimitive(
            PrimitiveType.Cylinder);

        indicator.name = "LandingIndicator";

        indicator.transform.position = new Vector3(
            transform.position.x,
            0.12f,
            transform.position.z);

        indicator.transform.localScale =
            new Vector3(1.5f, 0.01f, 1.5f);

        // 移除碰撞，避免影響遊戲
        Destroy(indicator.GetComponent<Collider>());

        // 根據物品設定顏色
        indicatorMaterial =
            indicator.GetComponent<Renderer>().material;

        if (CompareTag("Bomb"))
        {
            indicatorMaterial.color = Color.red;
        }
        else
        {
            indicatorMaterial.color = Color.yellow;
        }
    }

    void Update()
    {
        transform.position +=
            Vector3.down * speed * Time.deltaTime;

        if (transform.position.y < -2f)
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        if (indicator != null)
        {
            Destroy(indicator);
        }

        if (indicatorMaterial != null)
        {
            Destroy(indicatorMaterial);
        }
    }
}
