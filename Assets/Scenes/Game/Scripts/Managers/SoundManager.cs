using UnityEngine;


public class SoundManager : Singleton<SoundManager>
{
    // -------------------------------------------------------------------------
    // Public Enumerations:
    // --------------------
    //   Sounds
    // -------------------------------------------------------------------------

    #region .  Public Enumerations  .

    public enum Sounds
    {
        Ball_Hit_Paddle      =  0,
        Ball_Hit_Wall_Bottom =  1,
        Ball_Hit_Wall_Left   =  2,
        Ball_Hit_Wall_Right  =  3,
        Ball_Hit_Wall_Top    =  4,
        Brick_Cracked_1      =  5,
        Brick_Cracked_2      =  6,
        Brick_Destroyed_1    =  7,
        Brick_Destroyed_2    =  8,
        Explosion_1          =  9,
        Game_Over_1          = 10,
        Game_Over_2          = 11,
        Game_Over_3          = 12,
        Level_Completed_1    = 13,
        New_High_Score       = 14,
        Pop_1                = 15,
        Pop_2                = 16,
        Pop_3                = 17,
        Pop_4                = 18,
        Pop_5                = 19,
        Pop_6                = 20,
        Pop_7                = 21,
        Pop_8                = 22,
        Victory              = 23
    }

    #endregion



    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   Audio
    //   SoundClips
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    public AudioSource Audio;
    public SoundClip[] SoundClips;

    #endregion



    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   PlaySound()
    // -------------------------------------------------------------------------

    #region .  PlaySound()  .
    // -------------------------------------------------------------------------
    //  Method.......:  PlaySound()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void PlaySound(Sounds sound)
    {
        Audio.PlayOneShot(this.GetSoundClip(sound));

    }   // PlaySound()
    #endregion
    


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   GetSoundClip()
    // -------------------------------------------------------------------------

    #region .  GetSoundClip()  .
    // -------------------------------------------------------------------------
    //  Method.......:  GetSoundClip()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private AudioClip GetSoundClip(Sounds sound)
    {
        foreach (SoundClip soundClip in SoundClips)
        {
            if (soundClip.Sound == sound)
            {
                return soundClip.Clip;
            }
        }

        Debug.Log($"SoundManager.GetSoundClip:  Sound {sound} is not found!");
        return null;

    }   // GetSoundClip()
    #endregion


}   // class SoundManager



// --------------------------------------------------------------
// Public Class:
// -------------
//  SoundClip
// --------------------------------------------------------------

[System.Serializable]
public class SoundClip
{
    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   Sound
    //   Clip
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    public SoundManager.Sounds Sound;
    public AudioClip           Clip;

    #endregion


}   // class SoundAudioClip
