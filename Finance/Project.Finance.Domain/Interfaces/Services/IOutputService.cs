using Project.Finance.Domain.Entites;

namespace Project.Finance.Domain.Interfaces.Services;

public interface IOutputService
{
    Task<List<Output>> GetAll(int? quantity);

    Task<Output?> GetById(Guid id);

    Task<byte[]> GetReport(DateOnly initialDate, DateOnly finalDate);

    Task Insert(Output entity);

    Task Update(Guid id, Output entity);

    Task Delete(Guid id);
}
