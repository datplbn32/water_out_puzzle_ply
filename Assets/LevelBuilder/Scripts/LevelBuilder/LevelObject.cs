using System;
using System.Collections.Generic;
using UnityEngine;

namespace LongNC.LevelBuilder
{
    public class LevelObject : MonoBehaviour
    {
        public int prefabId;
        public Color currentColor = Color.white;

        private List<Renderer> _renderers;

        private void Awake()
        {
            // var queue = new Queue<Transform>();
            // queue.Enqueue(transform);
            // while (queue.Count > 0)
            // {
            //     var curTrans = queue.Dequeue();
            //     foreach (Transform trans in curTrans)
            //     {
            //         queue.Enqueue(trans);
            //     }
            //
            //     if (curTrans.TryGetComponent<Renderer>(out var rend))
            //     {
            //         _renderers.Add(rend);
            //     }
            // }
        }

        public void SetColor(Color color)
        {
            currentColor = color;
            // if (_renderers.Count > 0)
            // {
            //     _renderers.material.color = currentColor;
            // }
        }
    }
}