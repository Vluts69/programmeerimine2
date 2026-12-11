using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    // API for the end user. Every action works only with the data of the signed-in user.
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ----- Account -----

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var result = await _mediator.Send(new GetMyProfileQuery());

            return Result(result);
        }

        [HttpPost("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateMyProfileCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangeMyPasswordCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        // ----- My contracts -----

        [HttpGet("contracts/{page}/{pageSize}")]
        public async Task<IActionResult> ListContracts(int page, int pageSize)
        {
            var query = new ListMyContractsQuery { Page = page, PageSize = pageSize };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("contract/{id}")]
        public async Task<IActionResult> GetContract(int id)
        {
            var query = new GetMyContractQuery { Id = id };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpPost("start-contract")]
        public async Task<IActionResult> StartContract([FromBody] StartContractCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpPost("pay-contract/{id}")]
        public async Task<IActionResult> PayContract(int id)
        {
            var command = new PayMyContractCommand { Id = id };
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("cancel-contract/{id}")]
        public async Task<IActionResult> CancelContract(int id)
        {
            var command = new CancelMyContractCommand { Id = id };
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("payments/{page}/{pageSize}")]
        public async Task<IActionResult> ListPayments(int page, int pageSize)
        {
            var query = new ListMyPaymentsQuery { Page = page, PageSize = pageSize };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        // ----- My cars -----

        [HttpGet("cars/{page}/{pageSize}")]
        public async Task<IActionResult> ListCars(int page, int pageSize)
        {
            var query = new ListMyCarsQuery { Page = page, PageSize = pageSize };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpPost("add-car")]
        public async Task<IActionResult> AddCar([FromBody] AddCarToMyContractCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("remove-car/{id}")]
        public async Task<IActionResult> RemoveCar(int id)
        {
            var command = new RemoveCarFromMyContractCommand { Id = id };
            var result = await _mediator.Send(command);

            return Result(result);
        }

        // ----- Public data -----

        [HttpGet("services/{page}/{pageSize}")]
        public async Task<IActionResult> ListServices(int page, int pageSize)
        {
            var query = new ListServicesQuery { Page = page, PageSize = pageSize };
            var result = await _mediator.Send(query);

            return Result(result);
        }
    }
}
