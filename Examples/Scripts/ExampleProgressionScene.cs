using Systems.SimpleCore.Operations;
using Systems.SimpleProgression.Utility;
using UnityEngine;

namespace Systems.SimpleProgression.Examples.Scripts
{
    [DisallowMultipleComponent]
    public sealed class ExampleProgressionScene : MonoBehaviour
    {
        [SerializeField] private ulong _questRewardExperience = 125UL;
        [SerializeField] private int _bonusLevels = 1;

        private ExampleProgressionController _controller;

        private void Awake()
        {
            if (!TryGetComponent(out _controller))
                _controller = gameObject.AddComponent<ExampleProgressionController>();
        }

        private void Start()
        {
            RunExample();
        }

        [ContextMenu("Run Progression Example")]
        public void RunExample()
        {
            OperationResult experienceResult = ProgressionAPI.AddExperience(gameObject, _questRewardExperience);
            OperationResult levelResult = ProgressionAPI.IncreaseLevel(gameObject, _bonusLevels);
            Debug.Log("[SimpleProgression] Experience result: " + experienceResult + ", level result: " + levelResult + ", level: " + _controller.CurrentExampleLevel + ", experience: " + _controller.Experience);
        }
    }
}
