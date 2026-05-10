using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class Pacman : MonoBehaviour
    {
        public Animator Animator;
        private const string FailAnimationName = "FailAnimation";

        private void Awake()
        {
            ServiceLocator.Register<Pacman>(this);
        }

        public void PlayFailAnimation()
        {
            Animator.Play(FailAnimationName);
        }
    }
}
