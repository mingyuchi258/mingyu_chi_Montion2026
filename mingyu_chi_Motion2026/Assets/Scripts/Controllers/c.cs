using UnityEngine;
using UnityEngine.InputSystem;

public class c : MonoBehaviour
{


    public float doublePressTime = 0.3f;
    float timer = 0f;
    private bool p = false;
    private SpriteRenderer squareRenderer;

    public int fCount = 0;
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
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (fCount < 3)
            {
                float r = Random.Range(0f, 1f);
                float g = Random.Range(0f, 1f);
                float b = Random.Range(0f, 1f);
                squareRenderer.color = new Color(r, g, b, 1);
                fCount += 1;
            }else
            {
                Debug.Log("£¡£¡£¡");
            }
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            fCount = 0;
            Debug.Log("Refreshed");
        }
    
}


}
