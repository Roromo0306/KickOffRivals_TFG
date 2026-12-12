
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using KickOffRivals.Presentation.ViewModels;

namespace KickOffRivals.Presentation.Views
{
    public sealed class MatchActionsView : MonoBehaviour
    {
        [Header("Botones existentes")]
        [SerializeField] private Button passButton;
        [SerializeField] private Button shootButton;

        [Header("Apuntado existente")]
        [SerializeField] private PassAimButtonView passAimButton;
        [SerializeField] private DirectionalAimButtonView shootAimButton;

        [Header("Feedback contextual")]
        [SerializeField] private TMP_Text primaryActionLabel;
        [SerializeField] private TMP_Text cooldownLabel;
        [SerializeField] private TMP_Text feedbackLabel;

        [SerializeField] private Image primaryBackground;
        [SerializeField] private Image cooldownFill;

        [Header("Colores")]
        [SerializeField]
        private Color passColor =
            new Color(0.15f, 0.55f, 1f);

        [SerializeField]
        private Color tackleColor =
            new Color(1f, 0.55f, 0.18f);

        private MatchActionsViewModel _viewModel;

        public void Bind(MatchActionsViewModel viewModel)
        {
            Unbind();

            if (passAimButton == null && passButton != null)
                passAimButton =
                    passButton.GetComponent<PassAimButtonView>();

            if (shootAimButton == null && shootButton != null)
                shootAimButton =
                    shootButton.GetComponent<DirectionalAimButtonView>();

            if (primaryBackground == null && passButton != null)
                primaryBackground = passButton.GetComponent<Image>();

            if (viewModel == null ||
                passAimButton == null ||
                shootAimButton == null)
            {
                Debug.LogError(
                    "Faltan referencias de botones en MatchActionsView.");
                return;
            }

            _viewModel = viewModel;
            _viewModel.Changed += Refresh;

            // Ahora PASS envía la accion contextual.
            passAimButton.Tapped += OnPrimaryTapped;
            passAimButton.Aimed += OnPrimaryAimed;

            // SHOOT permanece exactamente igual.
            shootAimButton.Tapped += OnShootTapped;
            shootAimButton.Aimed += OnShootAimed;

            Refresh();
        }

        private void OnPrimaryTapped()
        {
            _viewModel?.PrimaryAction();
        }

        private void OnPrimaryAimed(
            float horizontal,
            float vertical)
        {
            _viewModel?.PrimaryActionAimed(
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

        private void Refresh()
        {
            if (_viewModel == null)
                return;

            if (primaryActionLabel != null)
                primaryActionLabel.text =
                    _viewModel.PrimaryActionLabel;

            if (passButton != null)
                passButton.interactable =
                    _viewModel.CanUsePrimaryAction;

            if (primaryBackground != null)
            {
                primaryBackground.color =
                    _viewModel.IsPassMode
                        ? passColor
                        : tackleColor;
            }

            if (cooldownLabel != null)
                cooldownLabel.text =
                    _viewModel.CooldownText;

            if (feedbackLabel != null)
                feedbackLabel.text =
                    _viewModel.FeedbackText;

            if (cooldownFill != null)
            {
                float fill = _viewModel.CooldownFill;

                cooldownFill.fillAmount = fill;
                cooldownFill.gameObject.SetActive(fill > 0f);
            }
        }

        public void Unbind()
        {
            if (passAimButton != null)
            {
                passAimButton.Tapped -= OnPrimaryTapped;
                passAimButton.Aimed -= OnPrimaryAimed;
            }

            if (shootAimButton != null)
            {
                shootAimButton.Tapped -= OnShootTapped;
                shootAimButton.Aimed -= OnShootAimed;
            }

            if (_viewModel != null)
            {
                _viewModel.Changed -= Refresh;
                _viewModel.Dispose();
                _viewModel = null;
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
