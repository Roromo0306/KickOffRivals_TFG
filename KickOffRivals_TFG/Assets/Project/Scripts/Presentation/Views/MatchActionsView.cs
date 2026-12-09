using UnityEngine;
using UnityEngine.UI;
using KickOffRivals.Presentation.ViewModels;

namespace KickOffRivals.Presentation.Views
{
    public sealed class MatchActionsView : MonoBehaviour
    {
        [SerializeField] private Button passButton;
        [SerializeField] private Button shootButton;

        private MatchActionsViewModel _viewModel;

        public void Bind(MatchActionsViewModel viewModel)
        {
            Unbind();

            _viewModel = viewModel;

            passButton.onClick.AddListener(OnPass);
            shootButton.onClick.AddListener(OnShoot);
        }

        private void OnPass()
        {
            _viewModel?.Pass();
        }

        private void OnShoot()
        {
            _viewModel?.Shoot();
        }

        public void Unbind()
        {
            if (passButton != null)
            {
                passButton.onClick.RemoveListener(OnPass);
            }

            if (shootButton != null)
            {
                shootButton.onClick.RemoveListener(OnShoot);
            }

            _viewModel = null;
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
