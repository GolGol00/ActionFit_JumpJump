using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class EffectManager : MonoBehaviour
{
    [SerializeField] private GameObject effectPrefab;
    [SerializeField] private GameObject sinkPrefab;
    [SerializeField] private GameObject PerfectChargePrefab;
    [SerializeField] private float floatValue = 1.0f;
    [SerializeField] private Color _perfectChargeColor = Color.red;

    public float loopTimeLimit = 0.8f;

    public float spawnScale = 1.0f;
    public float startScale = 0.5f;
    public float endScale = 1.6f;
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    public float burstInterval = 0.3f;
    public int maxComboSpawn = 5;

    public float _sinkduration = 5.0f;

    private CancellationToken _destroyToken;

    private void Awake()
    {
        _destroyToken = this.GetCancellationTokenOnDestroy();
    }

    private async UniTaskVoid PlayEffectLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                await PlayOneShotAtAsync(transform.position, transform.rotation, token);
                await UniTask.Delay(TimeSpan.FromSeconds(burstInterval), cancellationToken: token);
            }
        }
        catch (OperationCanceledException) { }
    }

    private async UniTask PlayOneShotAtAsync(Vector3 worldPos, Quaternion worldRot, CancellationToken token)
    {
        if (!effectPrefab) return;

        var go = Instantiate(effectPrefab, worldPos, worldRot);
        try
        {
            var ps = go.GetComponentInChildren<ParticleSystem>();
            Renderer rend = go.GetComponentInChildren<Renderer>();

            if (ps) ps.Play();

            float t = 0f;
            float life = Mathf.Max(0.0001f, loopTimeLimit);

            Color baseColor = Color.white;
            if (rend != null && rend.material.HasProperty("_Color"))
                baseColor = rend.material.color;

            while (t < life)
            {
                token.ThrowIfCancellationRequested();

                float norm = Mathf.Clamp01(t / life);

                float k = (scaleCurve != null) ? scaleCurve.Evaluate(norm) : norm;
                float s = Mathf.Lerp(startScale, endScale, k) * spawnScale;
                go.transform.localScale = Vector3.one * s;

                float alpha = 1f;
                if (norm >= 0.5f)
                {
                    float fadeNorm = (norm - 0.5f) / 0.5f; // 0~1
                    alpha = Mathf.Lerp(1f, 0f, fadeNorm);
                }

                if (rend != null && rend.material.HasProperty("_Color"))
                {
                    Color c = baseColor;
                    c.a = alpha;
                    rend.material.color = c;
                }

                await UniTask.Yield(PlayerLoopTiming.Update, token);
                t += Time.deltaTime;
            }
        }
        finally
        {
            if (go) Destroy(go);
        }
    }

    private UniTask PlayOneShotAtAsync(Transform anchor, CancellationToken token)
        => PlayOneShotAtAsync(anchor.position, anchor.rotation, token);

    public void PlayPerfectLandingEffect(int comboCount, Vector3 effectPos)
    {
        PlayPerfectLandingEffectAsync(comboCount, effectPos, _destroyToken).Forget();
    }

    private async UniTaskVoid PlayPerfectLandingEffectAsync(int comboCount, Vector3 effectPos, CancellationToken token)
    {
        if (comboCount <= 0) return;

        int n = Mathf.Min(comboCount,maxComboSpawn);

        try
        {
            for (int i = 0; i < n; i++)
            {
                PlayOneShotAtAsync(effectPos, Quaternion.identity, token).Forget();

                if (i < n - 1)
                    await UniTask.Delay(TimeSpan.FromSeconds(burstInterval), cancellationToken: token);
            }
        }
        catch (OperationCanceledException) { }
    }

    public void WaterSinkEffect(Vector3 pos)
    {
        GameObject effectPlayer = (GameObject)Instantiate(sinkPrefab, pos, Quaternion.identity);
			
        effectPlayer.GetComponent<ParticleSystem>().Play();

        Destroy(effectPlayer, _sinkduration);
    }
    public async UniTask PerfectChargeEffect(Vector3 pos)
    {
        pos.y += floatValue;

        GameObject effectPlayer = Instantiate(PerfectChargePrefab, pos, Quaternion.identity);
        var ps = effectPlayer.GetComponent<ParticleSystem>();

        if (ps != null)
        {
            var main = ps.main;
            main.startColor = _perfectChargeColor;

            ps.Play();

            await UniTask.WaitUntil(() => !ps.IsAlive(true),
                cancellationToken: this.GetCancellationTokenOnDestroy());
        }

        Destroy(effectPlayer);
    }
    
}
