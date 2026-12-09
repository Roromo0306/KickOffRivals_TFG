using System;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Presentation.ViewModels
{
    public sealed class MatchHudViewModel : IDisposable
    {
        private readonly INavigationService _navigation;
        private readonly MatchModel _model;

        public event Action Changed;

        public string ScoreText => _model == null ? "- - -" : $"{_model.HomeGoals} - {_model.AwayGoals}";

        public MatchHudViewModel(IMatchService matchService, INavigationService navigation)
        {
            if (matchService == null)
            {
                throw new ArgumentNullException(nameof(matchService));
            }
                

            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));

            _model = matchService.CurrentMatch;

            if (_model != null)
            {
                _model.ScoreChanged += OnScoreChanged;
            }          
        }

        private void OnScoreChanged()
        {
            Changed?.Invoke();
        }

        public void FinishMatch()
        {
            _navigation.ShowResults();
        }

        public void Dispose()
        {
            if (_model != null)
            {
                _model.ScoreChanged -= OnScoreChanged;
            }             
        }
    }
}
