using UnityEngine;

public static class GameObjectExtension
{
    public static T GetOrAddComponent<T>(this GameObject gameObject, out T component) where T : Component
    {
        if (gameObject.TryGetComponent(out component))
        {
            return component;
        }
        else
        {
            return gameObject.AddComponent<T>();
        }
    }
}
