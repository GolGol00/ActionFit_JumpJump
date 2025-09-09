using System.Collections;
using UnityEngine;

public class LoopGround : MonoBehaviour
{
    [SerializeField] private float _distance = 30.0f;
    [SerializeField] private float _calcTime = 2.0f;
    [SerializeField] private bool _flattenY = true; // Y 무시 옵션

    private Coroutine _calcCoroutine;
    private Transform _player; // 캐시

    private void OnEnable()
    {
        if (_calcCoroutine == null)
            _calcCoroutine = StartCoroutine(CheckDistanceRoutine());
    }

    private void OnDisable()
    {
        if (_calcCoroutine != null)
        {
            StopCoroutine(_calcCoroutine);
            _calcCoroutine = null;
        }
        _player = null;
    }

    private IEnumerator CheckDistanceRoutine()
    {
        var wait = new WaitForSeconds(_calcTime);

        while (true)
        {
            TryResolvePlayer(); 

            if (_player != null)
            {
                CalcPlayerDistance(_player);
            }

            yield return wait;
        }
    }

    private void TryResolvePlayer()
    {
        if (_player != null) return;

        var gm = JJGameManager.Instance;
        var playerGo = gm != null ? gm.GetPlayer() : null;
        _player = playerGo != null ? playerGo.transform : null;
    }

    private void CalcPlayerDistance(Transform player)
    {
        if (player == null)
        {
            player = JJGameManager.Instance.GetPlayer().transform;
            return;
        }

        Vector3 playerPos = player.position;

        if (_flattenY)
        {
            playerPos.y = 0f;
            var pos = transform.position;
            pos.y = 0f;
            float distance = Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(playerPos.x, playerPos.z));
            if (distance > _distance)
            {
                transform.position = new Vector3(playerPos.x, transform.position.y, playerPos.z);
            }
        }
        else
        {
            float distance = Vector3.Distance(transform.position, playerPos);
            if (distance > _distance)
            {
                transform.position = playerPos;
            }
        }
    }
}
