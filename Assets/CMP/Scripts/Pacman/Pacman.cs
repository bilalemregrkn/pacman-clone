using Reflex.Attributes;
using UnityEngine;

namespace CMP.Scripts
{
    public class Pacman : MonoBehaviour
    {
        public Animator Animator;
        private const string FailAnimationName = "FailAnimation";

        public void PlayFailAnimation()
        {
            Animator.Play(FailAnimationName);
        }
    }
}
