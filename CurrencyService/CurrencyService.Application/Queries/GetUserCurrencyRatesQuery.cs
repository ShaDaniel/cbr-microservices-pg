using CurrencyService.Application.DTOs;
using MediatR;

namespace CurrencyService.Application.Queries
{
    /// <summary>
    /// Query to retrieve currency exchange rates for a specific user
    /// Implements CQRS Command pattern
    /// </summary>
    public class GetUserCurrencyRatesQuery : IRequest<UserCurrencyRatesDto>
    {
        public string UserLogin { get; set; }
    }
}