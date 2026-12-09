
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

        [Header("Apuntado")]
        [SerializeField] private PassAimButtonView passAimButton;
        [SerializeField] private DirectionalAimButtonView shootAimButton;

        private MatchActionsViewModel _viewModel;

        public void Bind(MatchActionsViewModel viewModel)
        {
            Unbind();

            if (passAimButton == null && passButton != null)
            {
                passAimButton =
                    passButton.GetComponent<PassAimButtonView>();
            }

            if (shootAimButton == null && shootButton != null)
            {
                shootAimButton =
                    shootButton.GetComponent<DirectionalAimButtonView>();
            }

            if (viewModel == null ||
                passAimButton == null ||
                shootAimButton == null)
            {
                Debug.LogError(
                    "Faltan referencias en MatchActionsView.");
                return;
            }

            _viewModel = viewModel;

            // Pase normal y dirigido.
            passAimButton.Tapped += OnPassTapped;
            passAimButton.Aimed += OnPassAimed;

            // Disparo normal y dirigido.
            shootAimButton.Tapped += OnShootTapped;
            shootAimButton.Aimed += OnShootAimed;
        }

        private void OnPassTapped()
        {
            _viewModel?.Pass();
        }

        private void OnPassAimed(
            float horizontal,
            float vertical)
        {
            _viewModel?.PassAimed(
                horizontal,
                vertical);
        }

        private void OnShootTapped()
        {
            _viewModel?.Shoot();
        }

        private void OnShootAimed(
            float horizontal,
            float vertical)
        {
            _viewModel?.ShootAimed(
                horizontal,
                vertical);
        }

        public void Unbind()
        {
            if (passAimButton != null)
            {
                passAimButton.Tapped -= OnPassTapped;
                passAimButton.Aimed -= OnPassAimed;
            }

            if (shootAimButton != null)
            {
                shootAimButton.Tapped -= OnShootTapped;
                shootAimButton.Aimed -= OnShootAimed;
            }

            _viewModel = null;
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
