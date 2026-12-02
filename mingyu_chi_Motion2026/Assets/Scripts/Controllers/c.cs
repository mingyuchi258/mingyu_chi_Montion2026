using UnityEngine;
using UnityEngine.InputSystem;

public class c : MonoBehaviour
{


    public float doublePressTime = 0.3f;
    float timer = 0f;
    private bool p = false;
    private SpriteRenderer squareRenderer;
    void Start()
    {
        squareRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (p == true)
        {
            timer += Time.deltaTime;
            if (timer > doublePressTime)
            {
                p = false;
            }
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            if (p == true)
            {
                squareRenderer.color = Color.red;
                p = false;
            }
            else
            {
                squareRenderer.color = Color.blue;
                p = true;
                timer = 0f;
            }
        }
    }
}
