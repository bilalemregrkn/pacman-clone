using App;
using Reflex.Core;
using UnityEngine;

namespace CMP.Scripts
{
    public class GameInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private UpdateManager _updateManager;
        [SerializeField] private SFXManager _sfxManager;
        [SerializeField] private CanvasManager _canvasManager;
        [SerializeField] private ScoreManager _scoreManager;

        public void InstallBindings(ContainerBuilder builder)
        {
            builder.RegisterValue(_updateManager, new[] { typeof(IUpdateManager) });
            builder.RegisterValue(_sfxManager, new[] { typeof(ISFXManager) });
            builder.RegisterValue(_canvasManager, new[] { typeof(ICanvasManager) });
            builder.RegisterValue(SignalBus.Instance, new[] { typeof(ISignalBus) });
            builder.RegisterValue(_scoreManager, new[] { typeof(ScoreManager) });
        }
    }
}
