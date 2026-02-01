using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


public class Volume : MonoBehaviour
{
    const string MIXER_MUSIC = "MusicVolume";
    const string MIXER_SFX   = "SFXVolume";


    // --------------------------------------------------------------
    // Private SerializeFields:
    // ------------------------
    //  _AudioSourceMusic 
    //  _AudioSourceSFX
    //  _AudioStartImage
    //  _AudioStartImageDisabled
    //  _AudioStopImage
    //  _AudioStopImageDisabled
    //  _AudioStartButtonMusic
    //  _AudioStartButtonSFX
    //  _Mixer
    //  _SliderMusic
    //  _SliderSFX
    //  _ToggleOffImage
    //  _ToggleOnImage
    //  _ToggleMusic
    //  _ToggleSFX
    // --------------------------------------------------------------

    #region .  Private SerializeFields  .

    [SerializeField] private AudioSource _audioSourceMusic;
    [SerializeField] private AudioSource _audioSourceSFX;
    [SerializeField] private Image       _audioStartImage;
    [SerializeField] private Image       _audioStartImageDisabled;
    [SerializeField] private Image       _audioStopImage;
    [SerializeField] private Image       _audioStopImageDisabled;
    [SerializeField] private Button      _audioStartButtonMusic;
    [SerializeField] private Button      _audioStartButtonSFX;
    [SerializeField] private AudioMixer  _mixer;
    [SerializeField] private Slider      _sliderMusic;
    [SerializeField] private Slider      _sliderSFX;
    [SerializeField] private Image       _toggleOffImage;
    [SerializeField] private Image       _toggleOnImage;
    [SerializeField] private Toggle      _toggleMusic;
    [SerializeField] private Toggle      _toggleSFX;

    #endregion



    // --------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   PlayMusic()
    //   PlaySFX()
    //   SliderMusicVolumeChanged()
    //   SliderSFXVolumeChanged()
    // --------------------------------------------------------------

    #region .  PlayMusic()  .
    // --------------------------------------------------------------
    //  Method.......:  PlayMusic()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // ---------------------------------------------------------------
    public void PlayMusic()
    {
        _audioSourceMusic.Play();
        _audioStartButtonMusic.image = _audioStopImage;

        //do
        //{
        //} while (AudioSourceMusic.isPlaying);

        //PlayButtonMusic.image = AudioStartImage;
        //AudioSourceMusic.Stop();

    }   // PlayMusic()
    #endregion


    #region .  PlaySFX()  .
    // --------------------------------------------------------------
    //  Method.......:  PlaySFX()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // ---------------------------------------------------------------
    public void PlaySFX()
    {
        _audioSourceSFX.Play();
        _audioStartButtonSFX.image = _audioStopImage;

        //int a = 0;
        //do
        //{
        //    a++;

        //} while (AudioSourceSFX.isPlaying);

        //PlayButtonSFX.image = AudioStartImage;
        //AudioSourceSFX.Stop();

    }   // PlaySFX()
    #endregion


    #region .  SliderMusicVolumeChanged()  .
    // --------------------------------------------------------------
    //  Method.......:  SliderMusicVolumeChanged()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // ---------------------------------------------------------------
    public void SliderMusicVolumeChanged()
    {

    }   // SliderMusicVolumeChanged()
    #endregion


    #region .  SliderSFXVolumeChanged()  .
    // --------------------------------------------------------------
    //  Method.......:  SliderSFXVolumeChanged()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // ---------------------------------------------------------------
    public void SliderSFXVolumeChanged()
    {

    }   // SliderSFXVolumeChanged()
    #endregion



    // --------------------------------------------------------------
    // Private Methods:
    // ----------------
    //  Awake()
    //  SetMusicVolume()
    //  SetSFXVolume()
    // --------------------------------------------------------------

    #region .  Awake()  .
    // --------------------------------------------------------------
    //  Method.......:  Awake()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // ---------------------------------------------------------------
    private void Awake()
    {
        _sliderMusic.onValueChanged.AddListener(SetMusicVolume);
        _sliderSFX  .onValueChanged.AddListener(SetSFXVolume);

    }   // Awake()
    #endregion


    #region .  SetMusicVolume()  .
    // --------------------------------------------------------------
    //  Method.......:  SetMusicVolume()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // ---------------------------------------------------------------
    private void SetMusicVolume(float value)
    {
        _mixer.SetFloat(MIXER_MUSIC, Mathf.Log10(value) * 20f);

    }   // SetMusicVolume()

    #endregion


    #region .  SetSFXVolume()  .
    // --------------------------------------------------------------
    //  Method.......:  SetSFXVolume()
    //  Description..:
    //  Parameters...:  None
    //  Returns......:  Nothing
    // ---------------------------------------------------------------
    private void SetSFXVolume(float value)
    {
        _mixer.SetFloat(MIXER_SFX, Mathf.Log10(value) * 20f);

    }   // SetSFXVolume()

    #endregion


}   // class Volume
