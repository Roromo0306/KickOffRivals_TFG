
using UnityEngine;
using UnityEngine.UI;
using KickOffRivals.Presentation.ViewModels;

namespace KickOffRivals.Presentation.Views
{
    public sealed class MatchActionsView : MonoBehaviour
    {
        [Header("Botones")]
        [SerializeField] private Button passButton;
        [SerializeField] private Button shootButton;

        [Header("Pase direccional")]
        [SerializeField] private PassAimButtonView passAimButton;

        private MatchActionsViewModel _viewModel;

        public void Bind(MatchActionsViewModel viewModel)
        {
            Unbind();

            if (passAimButton == null && passButton != null)
            {
                passAimButton =
                    passButton.GetComponent<PassAimButtonView>();
            }

            if (viewModel == null ||
                passAimButton == null ||
                shootButton == null)
            {
                Debug.LogError(
                    "Faltan referencias en MatchActionsView.");
                return;
            }

            _viewModel = viewModel;

            passAimButton.Tapped += OnPassTapped;
            passAimButton.Aimed += OnPassAimed;

            shootButton.onClick.AddListener(OnShoot);
        }

        private void OnPassTapped()
        {
            _viewModel?.Pass();
        }

        private void OnPassAimed(float horizontal, float vertical)
        {
            _viewModel?.PassAimed(horizontal, vertical);
        }

        private void OnShoot()
        {
            _viewModel?.Shoot();
        }

        public void Unbind()
        {
            if (passAimButton != null)
            {
                passAimButton.Tapped -= OnPassTapped;
                passAimButton.Aimed -= OnPassAimed;
            }

            if (shootButton != null)
                shootButton.onClick.RemoveListener(OnShoot);

            _viewModel = null;
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
