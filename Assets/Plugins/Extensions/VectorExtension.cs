using System.Collections;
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

public static class ArrayExtension
{
    public static T[] Shuffle<T>(this T[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            int randomIndex = Random.Range(0, array.Length);
            T temp = array[randomIndex];
            array[randomIndex] = array[i];
            array[i] = temp;
        }

        return array;
    }

    public static string ToDisplayString<T>(this T[] array, string separator)
    {
        return string.Join(separator, array);
    }
}