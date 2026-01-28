using AutoMapper;
using ApiEmpresa.DTOs;
using ApiEmpresa.Models;
using ApiEmpresa.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ApiEmpresa.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpresaController : ControllerBase
{
    private readonly IEmpresaRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<EmpresaDto> _validator;

    public EmpresaController(
        IEmpresaRepository repository,
        IMapper mapper,
        IValidator<EmpresaDto> validator)
    {
        _repository = repository;
        _mapper = mapper;
        _validator = validator;
    }

    [HttpGet]
    public ActionResult<IEnumerable<EmpresaResponseDto>> GetAll()
    {
        var empresas = _repository.GetAll();
        return Ok(_mapper.Map<IEnumerable<EmpresaResponseDto>>(empresas));
    }

    [HttpGet("{id}")]
    public ActionResult<EmpresaResponseDto> GetById(int id)
    {
        var empresa = _repository.GetById(id);
        if (empresa == null)
            return NotFound(new { message = $"Empresa con Id {id} no encontrada" });

        return Ok(_mapper.Map<EmpresaResponseDto>(empresa));
    }

    [HttpPost]
    public async Task<ActionResult<EmpresaResponseDto>> Create([FromBody] EmpresaDto dto)
    {
        var validationResult = await _validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var empresa = _mapper.Map<Empresa>(dto);
        var created = _repository.Create(empresa);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            _mapper.Map<EmpresaResponseDto>(created));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<EmpresaResponseDto>> Update(int id, [FromBody] EmpresaDto dto)
    {
        var validationResult = await _validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var empresa = _mapper.Map<Empresa>(dto);
        var updated = _repository.Update(id, empresa);

        if (updated == null)
            return NotFound(new { message = $"Empresa con Id {id} no encontrada" });

        return Ok(_mapper.Map<EmpresaResponseDto>(updated));
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var deleted = _repository.Delete(id);
        if (!deleted)
            return NotFound(new { message = $"Empresa con Id {id} no encontrada" });

        return NoContent();
    }
}
