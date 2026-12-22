using System.Collections;
using UnityEngine;

// 中身が未実装のあいだ「使っていない変数」の警告を出さないための指定。実装が終わったら消してよい。
#pragma warning disable CS0169, CS0414, CS0649

/// <summary>
/// BGM と効果音を鳴らす窓口。シーンをまたいで1つだけ存在する。
///
/// 使い方:
///   AudioManager.Instance.PlayBgm(clip);
///   AudioManager.Instance.PlaySe(clip);                      // 画面全体に鳴らす（UI 音など）
///   AudioManager.Instance.PlaySeAt(clip, transform.position); // その場所から鳴らす（足音・ギミック音など）
///
/// 音量は 0..1。設定画面から SetXxxVolume を呼び、SaveVolumes で保存する。
/// AudioMixer を使う形に変えてもよい（その場合は音量設定を Mixer の Exposed Parameter に流す）。
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Tooltip("BGM 用。クロスフェードするため2つ用意する（Loop にチェック）")]
    [SerializeField] AudioSource[] bgmSources = new AudioSource[2];

    [Tooltip("効果音用（PlayOneShot で鳴らす）")]
    [SerializeField] AudioSource seSource;

    [Tooltip("BGM を切り替えるときのフェード時間（秒）")]
    [SerializeField] float bgmFadeDuration = 1f;

    [Tooltip("ゲームで使う音の一覧（Assets/Data/Audio/SoundLibrary.asset）")]
    [SerializeField] SoundLibrary library;

    /// <summary>ゲームで使う音の一覧。例: AudioManager.Instance.PlaySe(AudioManager.Instance.Library.UiSubmit)</summary>
    public SoundLibrary Library => library;

    const string MasterVolumeKey = "Audio.MasterVolume";
    const string BgmVolumeKey = "Audio.BgmVolume";
    const string SeVolumeKey = "Audio.SeVolume";

    public float MasterVolume { get; private set; } = 1f;
    public float BgmVolume { get; private set; } = 0.7f;
    public float SeVolume { get; private set; } = 1f;

    /// <summary>今流れている BGM（無ければ null）。</summary>
    public AudioClip CurrentBgm { get; private set; }

    int activeBgmIndex;
    Coroutine bgmFadeRoutine;

    void Awake()
    {
        // TODO: すでに Instance があれば自分を Destroy、なければ Instance = this にして DontDestroyOnLoad。
        //       LoadVolumes() → ApplyVolumes()。
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadVolumes();
        ApplyVolumes();
    }

    // ---------------- BGM ----------------

    /// <summary>BGM を流す。同じ曲が流れていれば何もしない。今の曲からはクロスフェードで切り替える。</summary>
    public void PlayBgm(AudioClip clip)
    {
        // TODO: clip が null か CurrentBgm と同じなら何もしない。
        //       使っていない方の bgmSource に clip を入れて再生し、CrossFadeRoutine で入れ替える。
        if (clip == null || CurrentBgm == clip)
            return;

        if (bgmSources == null || bgmSources.Length < 2)
        {
            Debug.LogError("[AudioManager] BGM用AudioSourceが2つ必要です。");
            return;
        }

        if (bgmFadeRoutine != null)
            StopCoroutine(bgmFadeRoutine);

        int nextIndex = 1 - activeBgmIndex;

        AudioSource from = bgmSources[activeBgmIndex];
        AudioSource to = bgmSources[nextIndex];

        if (to == null)
            return;

        to.Stop();
        to.clip = clip;
        to.loop = true;
        to.volume = 0f;
        to.Play();

        CurrentBgm = clip;
        activeBgmIndex = nextIndex;

        bgmFadeRoutine = StartCoroutine(
            CrossFadeRoutine(from, to)
        );
    }

    /// <summary>BGM を止める（フェードアウト）。</summary>
    public void StopBgm()
    {
        // TODO: 今の bgmSource をフェードアウトして止める。CurrentBgm = null。
        if (bgmSources == null || bgmSources.Length < 2)
            return;

        if (bgmFadeRoutine != null)
            StopCoroutine(bgmFadeRoutine);

        AudioSource from = bgmSources[activeBgmIndex];

        CurrentBgm = null;

        bgmFadeRoutine = StartCoroutine(
            CrossFadeRoutine(from, null)
        );
    }

    IEnumerator CrossFadeRoutine(AudioSource from, AudioSource to)
    {
        // TODO: bgmFadeDuration 秒かけて from の音量を 0、to の音量を BGM 音量にする。終わったら from を Stop。
        //       ポーズ中でも進むよう Time.unscaledDeltaTime を使う。
        float duration = Mathf.Max(0f, bgmFadeDuration);

        float fromStart = from != null ? from.volume : 0f;

        float targetVolume = MasterVolume * BgmVolume;

        if (duration <= 0f)
        {
            if (from != null)
            {
                from.Stop();
                from.volume = 0f;
            }

            if (to != null)
                to.volume = targetVolume;

            bgmFadeRoutine = null;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            if (from != null)
                from.volume = Mathf.Lerp(fromStart, 0f, t);

            if (to != null)
                to.volume = Mathf.Lerp(0f, targetVolume, t);

            yield return null;
        }

        if (from != null)
        {
            from.Stop();
            from.volume = 0f;
        }

        if (to != null)
            to.volume = MasterVolume * BgmVolume;

        bgmFadeRoutine = null;
        //yield break;

    }

    // ---------------- 効果音 ----------------

    /// <summary>効果音を鳴らす（場所に関係なく同じ大きさで聞こえる）。</summary>
    public void PlaySe(AudioClip clip, float volumeScale = 1f)
    {
        // TODO: seSource.PlayOneShot(clip, volumeScale)。clip が null なら何もしない。
        if (clip == null || seSource == null)
            return;

        seSource.PlayOneShot(
            clip,
            Mathf.Clamp01(volumeScale)
        );
    }

    /// <summary>効果音をその場所から鳴らす。</summary>
    public void PlaySeAt(AudioClip clip, Vector3 position, float volumeScale = 1f)
    {
        // TODO: AudioSource.PlayClipAtPoint(clip, position, 実際の効果音の音量 × volumeScale)。
        //       見下ろしでカメラが遠いと小さく聞こえるので、聞こえ方を見て PlaySe と使い分ける。
        if (clip == null)
            return;

        AudioSource.PlayClipAtPoint(
            clip,
            position,
            MasterVolume * SeVolume * Mathf.Clamp01(volumeScale)
        );
    }

    // ---------------- 音量 ----------------

    public void SetMasterVolume(float volume)
    {
        MasterVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
        // TODO: Mathf.Clamp01 して保存 → ApplyVolumes()。

    }

    public void SetBgmVolume(float volume)
    {
        BgmVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
        // TODO: Mathf.Clamp01 して保存 → ApplyVolumes()。
    }

    public void SetSeVolume(float volume)
    {
        SeVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
        // TODO: Mathf.Clamp01 して保存 → ApplyVolumes()。
    }

    /// <summary>今の音量設定を AudioSource に反映する。</summary>
    void ApplyVolumes()
    {
        if (seSource != null)
            seSource.volume = MasterVolume * SeVolume;

        if (bgmSources == null)
            return;

        for (int i = 0; i < bgmSources.Length; i++)
        {
            if (bgmSources[i] == null)
                continue;

            if (i == activeBgmIndex && bgmSources[i].isPlaying)
            {
                if (bgmFadeRoutine == null)
                    bgmSources[i].volume = MasterVolume * BgmVolume;
            }
        }
        // TODO: 再生中の BGM の音量 = MasterVolume × BgmVolume、seSource の音量 = MasterVolume × SeVolume。
    }

    /// <summary>音量設定を保存する（設定画面を閉じるときに呼ぶ）。</summary>
    public void SaveVolumes()
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
        PlayerPrefs.SetFloat(BgmVolumeKey, BgmVolume);
        PlayerPrefs.SetFloat(SeVolumeKey, SeVolume);

        PlayerPrefs.Save();
        // TODO: PlayerPrefs に3つ保存して PlayerPrefs.Save()。
    }

    void LoadVolumes()
    {
        MasterVolume = PlayerPrefs.GetFloat(
            MasterVolumeKey, 1f);

        BgmVolume = PlayerPrefs.GetFloat(
            BgmVolumeKey, 0.7f);

        SeVolume = PlayerPrefs.GetFloat(
            SeVolumeKey, 1f);
        // TODO: PlayerPrefs から読む（無ければ今の初期値のまま）。
    }

    //追加
    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
