using UnityEngine;

public class InputManager : MonoBehaviour
{
    private Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("CLICK!");

            // fix Z chuẩn
            Vector3 screenPos = Input.mousePosition;
            screenPos.z = -cam.transform.position.z;

            Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

            Debug.Log("World Pos: " + worldPos);

            // vẽ debug điểm click
            Debug.DrawLine(worldPos, worldPos + Vector2.up * 0.5f, Color.red, 1f);

            Collider2D col = Physics2D.OverlapPoint(worldPos);

            if (col != null)
            {
                Debug.Log("HIT: " + col.name);

                ISheep sheep = col.GetComponent<ISheep>();
                if (sheep != null)
                {
                    Debug.Log("Sheep detected → Call OnTouched()");
                    sheep.OnTouched();
                }
                else
                {
                    Debug.Log("Có collider nhưng KHÔNG có ISheep");
                }
            }
            else
            {
                Debug.Log("NO HIT (không trúng collider)");
            }
        }
    }
}