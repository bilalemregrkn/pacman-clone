namespace CMP.Scripts
{
    public class BaitCommon : BaitBase
    {
        protected override int GetScore() => AssetDatabase.Instance.GameSettings.BaitScore;
    }
}
