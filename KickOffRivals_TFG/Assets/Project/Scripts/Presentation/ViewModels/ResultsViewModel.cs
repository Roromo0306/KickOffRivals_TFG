using System;
using KickOffRivals.Application.Services;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Presentation.ViewModels
{
    public sealed class ResultViewModel
    {
        private readonly INavigationService _navigation;
        
        public string Summary { get; }

        public ResultViewModel(IMatchService matchService, INavigationService navigation)
        {
            if(matchService == null)
            {
                throw new ArgumentNullException(nameof(matchService));
            }

            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));

            var result = matchService.LastResult;

            if (result == null)
            {
                Summary = "No hay resultados";
                return;
            }

            string outcome = !result.Winner.HasValue ? "DRAW" : result.Winner.Value == TeamSide.Home ? "VICTORY" : "DEFEAT";

            Summary =$"{outcome}\n" + $"{result.HomeGoals} - {result.AwayGoals}";

        }

        public void BackToHome()
        {
            _navigation.GoHome();
        }
    }
}