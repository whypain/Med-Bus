using UnityEngine;

public class Taskbar : MonoBehaviour
{
    public static int count = 0;

    void OnEnable()
    {
        count++;
        if (count > 1)
        {
            Destroy(gameObject);
        }
    }

    void OnDisable()
    {
        count--;
    }
}
