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
