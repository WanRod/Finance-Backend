using MediatR;

namespace Project.Finance.Application.Commands.Output;

public class OutputGetReportRequest : IRequest<byte[]>
{
    public DateOnly InitialDate { get; set; }

    public DateOnly FinalDate { get; set; }
}
