using System.Collections.Generic;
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

        return new Queue<T>(array);
    }
}
