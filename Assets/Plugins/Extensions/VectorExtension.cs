using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class VectorExtension 
{
    public static Vector3 With(this Vector3 vector, float? x = null, float? y = null, float? z = null)
    {
        return new Vector3(x ?? vector.x, y ?? vector.y, z ?? vector.z);
    }

    public static Vector2 With(this Vector2 vector, float? x = null, float? y = null)
    {
        return new Vector3(x ?? vector.x, y ?? vector.y);
    }
}

public static class QueueExtension
{
    public static Queue<T> Shuffle<T>(this Queue<T> queue)
    {
        var array = queue.ToArray();
        for (int i = 0; i < array.Length; i++)
        {
            var temp = array[i];
            int randomIndex = Random.Range(i, array.Length);
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }

        return new Queue<T>(array);
    }
}
