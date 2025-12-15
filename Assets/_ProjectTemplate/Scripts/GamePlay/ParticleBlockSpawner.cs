using UnityEngine;

namespace _ProjectTemplate.GamePlay
{
    public class ParticleBlockSpawner : MonoBehaviour
    {
        private Gate _gate;

        public Gate Gate
        {
            get => _gate;
            set => _gate = value;
        }
    }
}