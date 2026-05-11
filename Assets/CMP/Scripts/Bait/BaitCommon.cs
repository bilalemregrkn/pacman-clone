namespace CMP.Scripts
{
    public class BaitCommon : BaitBase
    {
        public override int GetScore() => AssetDatabase.Instance.GameSettings.BaitScore;
    }
}
