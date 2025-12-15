using System.Linq;
using UnityEngine;

namespace _ProjectTemplate.GamePlay
{
    public class LongBlock : MonoBehaviour
    {
        [SerializeField] private Transform _pos1;
        [SerializeField] private Transform _pos2;
        [SerializeField] private Transform _mid;
        [SerializeField] private Transform _prefab;
        [SerializeField] private Transform _prefab_1;
        [SerializeField] private bool _isRevert;
        [SerializeField] private bool _isMid;
        [SerializeField] private bool _log;

        private void Start()
        {
            if (_isMid)
            {
                var vector3 = transform.localScale;
                vector3.x -= 0.25f;
                transform.localScale = vector3;
            }
            
            var gate = LevelController.Instance.ListGate
                .FirstOrDefault(g =>
                    Vector2.Distance(g.transform.position - transform.position, transform.right) < 0.25f);

            if (gate)
            {
                transform.position += transform.right.normalized * 0.45f;
                transform.localScale += new Vector3(0.225f, 0, 0);
                if (_log)
                {
                    Debug.LogError(transform.localScale.x);
                }
            }

            gate = LevelController.Instance.ListGate
                .FirstOrDefault(g =>
                    Vector2.Distance(g.transform.position - (_pos1.position - transform.up * 0.25f), -transform.right) < 0.25f);

            if (gate)
            {
                if (_log)
                {
                    Debug.LogError("HAVE GATE LEFT");
                }
                //transform.position += transform.right * 0.55f;
                transform.localScale += new Vector3(0.225f, 0, 0);
                if (_log)
                {
                    Debug.LogError(transform.localScale.x);
                }
            }

            var scale = transform.localScale;
            if (scale.x <= 1.9f)
            {
                var ins = Instantiate(_prefab_1, _mid.position, _mid.rotation, transform.parent);
                var vector3 = ins.transform.localScale;
                vector3.x = scale.x;
                if (_log)
                {
                    Debug.LogError(scale.x);
                }
                ins.transform.localScale = vector3;
                gameObject.SetActive(false);
            }
            else
            {
                scale.x -= 2;
                transform.localScale = scale;

                if (_isRevert)
                {
                    transform.position += transform.right * 2;
                }
                else
                {
                    transform.position -= transform.right * 2;
                }

                Instantiate(_prefab, _pos1.position, _pos1.rotation, transform.parent);
                Instantiate(_prefab, _pos2.position, _pos2.rotation, transform.parent);
            }

            if (_log)
            {
                Debug.LogError(transform.position);
            }
        }
    }
}