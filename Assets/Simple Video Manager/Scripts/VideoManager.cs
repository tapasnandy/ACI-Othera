using DG.Tweening; // DOTween namespace
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoManager : MonoBehaviour
{
    [SerializeField] Sprite m_PlaySprite;
    [SerializeField] Sprite m_PauseSprite;

    [SerializeField] Image m_PlayPauseBG;
    [SerializeField] VideoPlayer m_VideoPlayer;

    [SerializeField] List<string> m_VideoURLs; // Use URLs instead of VideoClip
    private int m_VideoClipIndex = 0;

    [SerializeField] Text m_CurrentTime;
    [SerializeField] Text m_TotalTime;

    [SerializeField] Slider m_CurrentTimeSlider;
    [SerializeField] Slider m_InteractiveSlider;

    [SerializeField] RawImage m_RawImage;
    [SerializeField] RenderTexture m_RenderTexture;

    [SerializeField] Slider m_VolumeSlider;

    // Panels
    [SerializeField] GameObject panel1;
    [SerializeField] GameObject panel2;

    // Panel Buttons
    [SerializeField] Button panel1Button;        // Continue to video 2
    [SerializeField] Button panel2Video3Button;  // Play video 3
    [SerializeField] Button panel2Video4Button;  // Play video 4

    // SHUFFLE //
    [SerializeField] Image m_ShuffleImage;
    [SerializeField] Color32 m_Shuffle_Enabled;
    [SerializeField] Color32 m_Shuffle_Disabled;
    private bool m_Shuffle = false;

    // Loop
    [SerializeField] Image m_LoopImage;
    [SerializeField] Color32 m_Loop_Enabled;
    [SerializeField] Color32 m_Loop_Disabled;
    private bool m_Loop = false;

    // Autoplay //
    [SerializeField] bool m_AutoPlay = false;
    [SerializeField] bool m_LandscapeMode = false;

    // MUTE //
    [SerializeField] Image m_SoundImage;
    [SerializeField] Sprite m_SoundOn;
    [SerializeField] Sprite m_SoundOff;

    private bool isVideo2Play = false;


    private void Start()
    {
        isVideo2Play = false;

        m_CurrentTimeSlider.value = 0;
        m_InteractiveSlider.value = 0;

        m_VideoPlayer.loopPointReached += VideoComplete;

        if (m_LandscapeMode)
        {
            OnClick_FlipOrientation();
        }

        if (m_VideoURLs.Count < 4)
        {
            Debug.LogError("Please add 4 video URLs in VideoManager!");
            return;
        }

        // Hide panels at start
        panel1.SetActive(false);
        panel2.SetActive(false);

        // Button setup
        panel1Button.onClick.AddListener(OnClick_PlaySecondVideo);
        panel2Video3Button.onClick.AddListener(OnClick_PlayThirdVideo);
        panel2Video4Button.onClick.AddListener(OnClick_PlayFourthVideo);
    }

    public void Play1stVideo()
    {
        StartCoroutine(Video1Play());
    }

    IEnumerator Video1Play()
    {
        yield return new WaitForSeconds(0.5f);
        PlayVideo(0);
        m_PlayPauseBG.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (m_VideoPlayer.isPlaying && m_VideoPlayer.frameCount > 0)
        {
            SetCurrentTimeUI();
            MovePlayHead();
        }
    }

    // -------------------- PANEL ANIMATIONS --------------------
    private void ShowPanel(GameObject panel)
    {
        if (isVideo2Play)
        {
            StartCoroutine(DalayFrame(panel));
        }
        else
        {
            StartCoroutine(DalayFrame2(panel));
        }
        
    }

    private void HidePanel(GameObject panel)
    {
        panel.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack)
            .OnComplete(() => panel.SetActive(false));
    }

    IEnumerator DalayFrame(GameObject panel)
    {
        yield return new WaitForSeconds(2f);
        panel.SetActive(true);
        panel.transform.localScale = Vector3.zero;
        panel.transform.DOScale(Vector3.one, 0.9f).SetEase(Ease.InCubic);
    }

    IEnumerator DalayFrame2(GameObject panel)
    {
        yield return new WaitForSeconds(0.6f);
        panel.SetActive(true);
        panel.transform.localScale = Vector3.zero;
        panel.transform.DOScale(Vector3.one, 0.9f).SetEase(Ease.InCubic);
    }

    // -------------------- PANEL BUTTON FUNCTIONS --------------------

    private void OnClick_PlaySecondVideo()
    {
        HidePanel(panel1);

        PlayVideo(1);
    }

    private void OnClick_PlayThirdVideo()
    {
        HidePanel(panel2);
        PlayVideo(2);
    }

    private void OnClick_PlayFourthVideo()
    {
        HidePanel(panel2);
        PlayVideo(3);
    }

    // -------------------- MAIN FLOW --------------------

    private void VideoComplete(UnityEngine.Video.VideoPlayer vp)
    {
        if (m_VideoClipIndex == 0) // After first video
        {
            ShowPanel(panel1);
        }
        else if (m_VideoClipIndex == 1) // After second video
        {
            
            ShowPanel(panel2);
            isVideo2Play = true;
        }
        else if (m_VideoClipIndex == 2 || m_VideoClipIndex == 3) // After 3rd or 4th
        {
            ShowPanel(panel2); // Loop back to Panel 2
        }
    }

    private void PlayVideo(int index)
    {
        m_VideoClipIndex = index;

#if UNITY_WEBGL && !UNITY_EDITOR
    string path = System.IO.Path.Combine(Application.streamingAssetsPath, "Videos/" + m_VideoURLs[index]);
    m_VideoPlayer.url = path;
    Debug.Log("WEBGL video path: " + path);
#else
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, "Videos/" + m_VideoURLs[index]);
        m_VideoPlayer.url = path.Replace("\\", "/");
        Debug.Log("Editor/PC video path: " + path);
#endif


        m_CurrentTimeSlider.value = 0;
        m_InteractiveSlider.value = 0;

        StartCoroutine(PrepareAndPlay());
    }

    private IEnumerator PrepareAndPlay()
    {
        m_VideoPlayer.Prepare();
        while (!m_VideoPlayer.isPrepared)
        {
            yield return null;
        }

        SetTotalTimeUI();
        m_VideoPlayer.Play();
        SetIsPlayingSprite(true);
    }

    // -------------------- EXISTING FEATURES (unchanged) --------------------

    public void UpdateVolume()
    {
        m_VideoPlayer.SetDirectAudioVolume(0, m_VolumeSlider.value);
    }

    public void OnClick_Shuffle()
    {
        m_Shuffle = !m_Shuffle;
        m_ShuffleImage.color = m_Shuffle ? m_Shuffle_Enabled : m_Shuffle_Disabled;
    }

    public void OnClick_Loop()
    {
        m_Loop = !m_Loop;
        m_LoopImage.color = m_Loop ? m_Loop_Enabled : m_Loop_Disabled;
        m_VideoPlayer.isLooping = m_Loop;
        if (m_Loop) m_VideoPlayer.Play();
    }

    public void OnClick_ToggleMute()
    {
        bool isMute = m_VideoPlayer.GetDirectAudioMute(0);
        isMute = !isMute;
        m_SoundImage.sprite = isMute ? m_SoundOff : m_SoundOn;
        m_VideoPlayer.SetDirectAudioMute(0, isMute);
    }

    public void OnClick_FlipOrientation()
    {
        switch (Screen.orientation)
        {
            case ScreenOrientation.LandscapeLeft:
                Screen.orientation = ScreenOrientation.Portrait;
                FlipRenderTexture();
                break;
            case ScreenOrientation.Portrait:
                Screen.orientation = ScreenOrientation.LandscapeLeft;
                FlipRenderTexture();
                break;
        }
    }

    private void FlipRenderTexture()
    {
        int width = m_RenderTexture.height;
        int height = m_RenderTexture.width;
        m_RenderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
        m_RawImage.texture = m_RenderTexture;
        m_VideoPlayer.targetTexture = m_RenderTexture;
    }

    public void OnClick_PlayPause()
    {
        if (m_VideoPlayer.isPlaying)
        {
            m_VideoPlayer.Pause();
            SetIsPlayingSprite(false);
        }
        else
        {
            m_VideoPlayer.Play();
            SetIsPlayingSprite(true);
            SetTotalTimeUI();
        }
    }

    private void SetIsPlayingSprite(bool isActive)
    {
        m_PlayPauseBG.sprite = (isActive) ? m_PauseSprite : m_PlaySprite;
    }

    private void SetCurrentTimeUI()
    {
        if (m_VideoPlayer.clip == null && !m_VideoPlayer.isPrepared) return;

        string minutes = Mathf.Floor((int)m_VideoPlayer.time / 60).ToString("00");
        string seconds = ((int)m_VideoPlayer.time % 60).ToString("00");
        m_CurrentTime.text = minutes + " : " + seconds;
        Debug.Log(minutes + " : " + seconds);
    }

    private void SetTotalTimeUI()
    {
        if (!m_VideoPlayer.isPrepared) return;

        string minutes = Mathf.Floor((int)m_VideoPlayer.length / 60).ToString();
        string seconds = ((int)m_VideoPlayer.length % 60).ToString("00");
        m_TotalTime.text = minutes + " : " + seconds;
        Debug.Log(minutes + " : " + seconds);
    }

    private void MovePlayHead()
    {
        if (!m_VideoPlayer.isPrepared) return;

        m_CurrentTimeSlider.value = (float)m_VideoPlayer.time;
        m_CurrentTimeSlider.maxValue = (float)m_VideoPlayer.length;
        m_InteractiveSlider.maxValue = Mathf.Floor((int)m_VideoPlayer.length);
    }

    public void ScrubBarHeadMove()
    {
        if (!m_VideoPlayer.isPrepared) return;

        m_CurrentTimeSlider.value = m_InteractiveSlider.value;
        m_VideoPlayer.time = m_InteractiveSlider.value;

        if (!m_VideoPlayer.isPlaying)
        {
            m_VideoPlayer.Play();
            m_PlayPauseBG.sprite = m_PauseSprite;
        }
    }

    public void SceneChange()
    {
        m_VideoPlayer.Stop();

        if (m_RenderTexture != null)
        {
            RenderTexture.active = m_RenderTexture;
            GL.Clear(true, true, Color.black);
            RenderTexture.active = null;
            m_RenderTexture.Release();
        }

        if (m_RawImage != null)
        {
            m_RawImage.texture = null;
        }

        SceneManager.LoadScene(0);
    }
}
