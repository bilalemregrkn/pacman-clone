namespace App
{
    public interface ISFXManager
    {
        void Play(string key);
        void PlayLoop(string key);
        void StopLoop();
    }
}
