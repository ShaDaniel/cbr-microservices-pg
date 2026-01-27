using Microsoft.AspNetCore.Mvc;
using CurrencyService.Application.Queries;
using CurrencyService.Application.DTOs;
using MediatR;
using System.Threading.Tasks;

namespace CurrencyService.API.Controllers
{
    /// <summary>
    /// Controller for managing currency exchange rates operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CurrencyExchangeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CurrencyExchangeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get currency exchange rates for a specific user by their login
        /// </summary>
        /// <param name="userLogin">The login of the user</param>
        /// <returns>List of currency exchange rates for the user</returns>
        [HttpGet("user/{userLogin}")]
        [ProducesResponseType(typeof(UserCurrencyRatesDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCurrencyRatesByUser(string userLogin)
        {
            try
            {
                var query = new GetUserCurrencyRatesQuery { UserLogin = userLogin };
                var result = await _mediator.Send(query);

                if (result == null)
                {
                    return NotFound(new { message = $"User with login '{userLogin}' not found" });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while retrieving currency rates", error = ex.Message });
            }
        }
    }
}