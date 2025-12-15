using System;
using UnityEngine;

namespace _ProjectTemplate.GamePlay
{
    public class Block : MonoBehaviour
    {
        [SerializeField] private BlockGroup _blockGroup;

        public BlockGroup BlockGroup => _blockGroup;
    }
}