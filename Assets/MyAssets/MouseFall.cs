using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseFall : MonoBehaviour
{
    public bool gravity = false;
    public float minX = -2.6f;
    public float maxX = 2.6f;
    public float releaseDelay = 0.2f;
    private bool isDragging;
    private Rigidbody2D rb;
    private Camera mainCam;
    public float followSpeed = 20f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;

        //switch off gravity if mousefall
        if (rb != null)
        {
            rb.gravityScale = 0f;
            gravity = false;
        }
    }

    private void Update()
    {
        var mouse = Pointer.current;
        if (mouse == null) return;

        if (mouse.press.wasPressedThisFrame && !gravity)
        {
            isDragging = true;
        }

        if (isDragging && mouse.press.isPressed)
        {

            Vector2 screenPos = mouse.position.ReadValue();
            float depth = Mathf.Abs(mainCam.transform.position.z - transform.position.z);
            Vector3 worldPos = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));

            Vector3 pos = transform.position;
            float targetX = Mathf.Clamp(worldPos.x, minX + transform.localScale.x / 2, maxX - transform.localScale.x / 2);
            pos.x = Mathf.Lerp(pos.x, targetX, Time.deltaTime * followSpeed);
            transform.position = pos;

        }

        if (isDragging && mouse.press.wasReleasedThisFrame)
        {
            gravity = true;
            rb.gravityScale = 1f;
            isDragging = false;
        }


    }

}