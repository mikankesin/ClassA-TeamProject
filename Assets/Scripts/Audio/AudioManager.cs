using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// BGM と効果音を鳴らす窓口。シーンをまたいで1つだけ存在する。
///
/// 使い方:
///   AudioManager.TryPlayBgm(s => s.BgmTitle);                // SoundLibrary の曲を流す
///   AudioManager.TryPlaySe(s => s.UiSubmit);                 // SoundLibrary の効果音を鳴らす
///   AudioManager.Instance.PlayBgm(clip);                     // SoundLibrary に無い曲（ステージの BGM など）
///   AudioManager.Instance.PlaySeAt(clip, transform.position); // その場所から鳴らす（足音・ギミック音など）
///
/// TryPlay～ は、AudioManager や SoundLibrary が無いシーン（テスト用など）では何もしない。
///
/// 音量は 0..1。設定画面から SetXxxVolume を呼び、SaveVolumes で保存する。
/// </summary>
[DefaultExecutionOrder(-500)] // 他のスクリプトの OnEnable より先に Instance を用意する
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

    /// <summary>ゲームで使う音の一覧。</summary>
    public SoundLibrary Library => library;

    const string MasterVolumeKey = "Audio.MasterVolume";
    const string BgmVolumeKey = "Audio.BgmVolume";
    const string SeVolumeKey = "Audio.SeVolume";

    public float MasterVolume { get; private set; } = 1f;
    public float BgmVolume { get; private set; } = 0.7f;
    public float SeVolume { get; private set; } = 1f;

    /// <summary>今流れている BGM（無ければ null）。</summary>
    public AudioClip CurrentBgm { get; private set; }

    float BgmOutputVolume => MasterVolume * BgmVolume;
    float SeOutputVolume => MasterVolume * SeVolume;

    int activeBgmIndex;
    Coroutine bgmFadeRoutine;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadVolumes();
        ApplyVolumes();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------------- SoundLibrary の音を鳴らす ----------------

    /// <summary>SoundLibrary の曲を流す。例: AudioManager.TryPlayBgm(s => s.BgmTitle)</summary>
    public static void TryPlayBgm(Func<SoundLibrary, AudioClip> pick)
    {
        if (Instance != null && Instance.library != null) Instance.PlayBgm(pick(Instance.library));
    }

    /// <summary>SoundLibrary の効果音を鳴らす。例: AudioManager.TryPlaySe(s => s.UiSubmit)</summary>
    public static void TryPlaySe(Func<SoundLibrary, AudioClip> pick)
    {
        if (Instance != null && Instance.library != null) Instance.PlaySe(pick(Instance.library));
    }

    // ---------------- BGM ----------------

    /// <summary>BGM を流す。同じ曲がすでに流れていれば何もしない。別の曲ならクロスフェードする。</summary>
    public void PlayBgm(AudioClip clip)
    {
        if (clip == null || clip == CurrentBgm) return;

        if (bgmSources.Length < 2 || bgmSources[0] == null || bgmSources[1] == null)
        {
            Debug.LogError("[AudioManager] Bgm Sources に AudioSource を2つ設定してください。", this);
            return;
        }

        activeBgmIndex = 1 - activeBgmIndex;
        CurrentBgm = clip;

        var next = bgmSources[activeBgmIndex];
        next.Stop();
        next.clip = clip;
        next.loop = true;
        next.volume = 0f;
        next.Play();

        StartBgmFade(next);
    }

    /// <summary>BGM を止める（フェードアウト）。</summary>
    public void StopBgm()
    {
        CurrentBgm = null;
        StartBgmFade(null);
    }

    /// <summary>target だけを残し、それ以外の BGM をフェードアウトして止める。null なら全部止める。</summary>
    void StartBgmFade(AudioSource target)
    {
        if (bgmFadeRoutine != null) StopCoroutine(bgmFadeRoutine);
        bgmFadeRoutine = null;

        if (bgmFadeDuration > 0f) bgmFadeRoutine = StartCoroutine(BgmFadeRoutine(target));
        else FinishBgmFade(target);
    }

    IEnumerator BgmFadeRoutine(AudioSource target)
    {
        // フェードの途中で呼ばれることもあるので、今の音量から始める
        var startVolumes = Array.ConvertAll(bgmSources, s => s != null ? s.volume : 0f);

        // ポーズ中でも進むように unscaledDeltaTime を使う
        for (float elapsed = 0f; elapsed < bgmFadeDuration; elapsed += Time.unscaledDeltaTime)
        {
            float t = elapsed / bgmFadeDuration;
            for (int i = 0; i < bgmSources.Length; i++)
            {
                if (bgmSources[i] == null) continue;
                float endVolume = bgmSources[i] == target ? BgmOutputVolume : 0f;
                bgmSources[i].volume = Mathf.Lerp(startVolumes[i], endVolume, t);
            }
            yield return null;
        }

        FinishBgmFade(target);
    }

    void FinishBgmFade(AudioSource target)
    {
        bgmFadeRoutine = null;
        foreach (var source in bgmSources)
        {
            if (source == null) continue;
            if (source == target)
            {
                source.volume = BgmOutputVolume;
            }
            else
            {
                source.Stop();
                source.volume = 0f;
            }
        }
    }

    // ---------------- 効果音 ----------------

    /// <summary>効果音を鳴らす（場所に関係なく同じ大きさで聞こえる）。</summary>
    public void PlaySe(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null || seSource == null) return;
        seSource.PlayOneShot(clip, volumeScale); // 音量設定は seSource.volume に反映済み
    }

    /// <summary>
    /// 効果音をその場所から鳴らす。
    /// 見下ろしでカメラが遠いと小さく聞こえるので、聞こえ方を見て PlaySe と使い分ける。
    /// </summary>
    public void PlaySeAt(AudioClip clip, Vector3 position, float volumeScale = 1f)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position, SeOutputVolume * volumeScale);
    }

    // ---------------- 音量 ----------------

    public void SetMasterVolume(float volume)
    {
        MasterVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
    }

    public void SetBgmVolume(float volume)
    {
        BgmVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
    }

    public void SetSeVolume(float volume)
    {
        SeVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
    }

    /// <summary>今の音量設定を AudioSource に反映する。</summary>
    void ApplyVolumes()
    {
        if (seSource != null) seSource.volume = SeOutputVolume;

        // フェード中は BgmFadeRoutine が新しい音量に合わせてくれる
        if (CurrentBgm != null && bgmFadeRoutine == null) bgmSources[activeBgmIndex].volume = BgmOutputVolume;
    }

    /// <summary>音量設定を保存する（設定画面を閉じるときに呼ぶ）。</summary>
    public void SaveVolumes()
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
        PlayerPrefs.SetFloat(BgmVolumeKey, BgmVolume);
        PlayerPrefs.SetFloat(SeVolumeKey, SeVolume);
        PlayerPrefs.Save();
    }

    void LoadVolumes()
    {
        // 保存されていなければ、今の初期値のまま
        MasterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, MasterVolume);
        BgmVolume = PlayerPrefs.GetFloat(BgmVolumeKey, BgmVolume);
        SeVolume = PlayerPrefs.GetFloat(SeVolumeKey, SeVolume);
    }
}
