using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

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

        Queue<T> newQueue = new Queue<T>(array);

        Debug.LogFormat(@$"
        <color=red><b>Old Queue: {queue.ToDisplayString()}</b></color>
        <color=green><b>New Queue: {newQueue.ToDisplayString()}</b></color>");

        queue = newQueue;
        return queue;
    }

    public static string ToDisplayString<T>(this Queue<T> queue)
    {
        return string.Join(", \n", queue.ToArray());
    }
}
