using System.Collections.Generic;
using UnityEngine;

public static class TransformExtension
{
    public static List<Transform> GetAllChildren(this Transform transform)
    {
        List<Transform> children = new List<Transform>();
        for (int i = 0; i < transform.childCount; i++)
        {
            children.Add(transform.GetChild(i));
        }

        return children;
    }
}
