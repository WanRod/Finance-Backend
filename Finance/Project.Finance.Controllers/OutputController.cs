using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.Finance.Application.Commands.Output;
using System.Net.Mime;

namespace Project.Finance.Controllers;

[ApiController]
[Route("api/finance/output")]
public class OutputController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public Task<List<OutputResponse>> GetAll([FromQuery] OutputGetAllRequest request)
    {
        return mediator.Send(request);
    }

    [HttpGet("{id}")]
    [Authorize]
    public Task<OutputResponse> GetById(Guid id)
    {
        return mediator.Send(new OutputGetByIdRequest(id));
    }

    [HttpGet("report")]
    [Authorize]
    public async Task<IActionResult> GetReport([FromQuery] OutputGetReportRequest request)
    {
        byte[] report = await mediator.Send(request);

        string fileName = $"Relatório de Saídas de {request.InitialDate:dd-MM-yyyy} até {request.FinalDate:dd-MM-yyyy}.pdf";
        string encodedFileName = Uri.EscapeDataString(fileName);

        Response.Headers.Append("Content-Disposition", $"attachment; filename*=UTF-8''{encodedFileName}");
        return File(report, MediaTypeNames.Application.Pdf);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Insert([FromBody] OutputInsertRequest request)
    {
        await mediator.Send(request);
        Response.StatusCode = 201;
        return Created();
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] OutputUpdateRequest request)
    {
        await mediator.Send(request);

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new OutputDeleteRequest(id));

        return Ok();
    }
}
