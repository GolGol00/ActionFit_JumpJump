using JSAM;

namespace Runtime.Wrappings
{
    public static class SoundWrapping
    {
        // TODO : JSM Wrapping Class 
        public static void Click()
        {

                
            AudioManager.PlaySound(AudioAssetSounds.Btn);
            //AudioManager.PlaySound(AudioAssetSounds.Button);
            //throw new System.NotImplementedException("Sound Wrapping not implemented");
        }
    }
}