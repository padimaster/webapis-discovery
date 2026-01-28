using System.Collections.Concurrent;
using ApiEmpresa.Models;

namespace ApiEmpresa.Repositories;

public interface IEmpresaRepository
{
    IEnumerable<Empresa> GetAll();
    Empresa? GetById(int id);
    Empresa Create(Empresa empresa);
    Empresa? Update(int id, Empresa empresa);
    bool Delete(int id);
}

public class EmpresaRepository : IEmpresaRepository
{
    private readonly ConcurrentDictionary<int, Empresa> _empresas = new();
    private int _nextId = 1;

    public EmpresaRepository()
    {
        // Seed with sample data
        Create(new Empresa { Nombre = "Empresa Demo", Ruc = "12345678901", Direccion = "Av. Principal 123" });
    }

    public IEnumerable<Empresa> GetAll()
    {
        return _empresas.Values.ToList();
    }

    public Empresa? GetById(int id)
    {
        _empresas.TryGetValue(id, out var empresa);
        return empresa;
    }

    public Empresa Create(Empresa empresa)
    {
        empresa.Id = Interlocked.Increment(ref _nextId) - 1;
        _empresas.TryAdd(empresa.Id, empresa);
        return empresa;
    }

    public Empresa? Update(int id, Empresa empresa)
    {
        if (!_empresas.ContainsKey(id))
            return null;

        empresa.Id = id;
        _empresas[id] = empresa;
        return empresa;
    }

    public bool Delete(int id)
    {
        return _empresas.TryRemove(id, out _);
    }
}
