using UnityEngine;

namespace UserInterface.UIModule.Extensions
{
    public class SpinnerRotator : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 300f;
    
        private void Update()
        {
            transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
        }
    }
}