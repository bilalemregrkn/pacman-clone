namespace App
{
    public interface ICanvasManager
    {
        void Show<T>() where T : CanvasBase;
        void Hide<T>() where T : CanvasBase;
        T GetCanvas<T>() where T : CanvasBase;
    }
}
