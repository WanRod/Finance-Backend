using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Finance.Application.Commands.Input;

namespace Project.Finance.Controllers;

[ApiController]
[Authorize]
[Route("api/finance/input")]
public class InputController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public Task<List<InputResponse>> GetAll([FromQuery] InputGetAllRequest request)
    {
        return mediator.Send(request);
    }

    [HttpGet("{id}")]
    public Task<InputResponse> GetById(Guid id)
    {
        return mediator.Send(new InputGetByIdRequest(id));
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] InputInsertRequest request)
    {
        await mediator.Send(request);
        Response.StatusCode = 201;
        return Created();
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] InputUpdateRequest request)
    {
        await mediator.Send(request);

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new InputDeleteRequest(id));

        return Ok();
    }
}
