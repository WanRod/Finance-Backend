using MediatR;
using Project.Finance.Application.Commands.Output;
using Project.Finance.Domain.Interfaces.Services;

namespace Project.Finance.Application.Handlers.Output;

public class OutputGetReportHandler(IOutputService service) : IRequestHandler<OutputGetReportRequest, byte[]>
{
    public async Task<byte[]> Handle(OutputGetReportRequest request, CancellationToken cancellationToken)
    {
        if (request.InitialDate > request.FinalDate)
        {
            throw new Exception("A Data Inicial não pode ser maior que a Data Final.");
        }

        return await service.GetReport(request.InitialDate, request.FinalDate);
    }
}
