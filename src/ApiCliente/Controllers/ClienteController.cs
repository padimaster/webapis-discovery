using AutoMapper;
using ApiCliente.DTOs;
using ApiCliente.Models;
using ApiCliente.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ApiCliente.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClienteController : ControllerBase
{
    private readonly IClienteRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<ClienteDto> _validator;

    public ClienteController(
        IClienteRepository repository,
        IMapper mapper,
        IValidator<ClienteDto> validator)
    {
        _repository = repository;
        _mapper = mapper;
        _validator = validator;
    }

    [HttpGet]
    public ActionResult<IEnumerable<ClienteResponseDto>> GetAll()
    {
        var clientes = _repository.GetAll();
        return Ok(_mapper.Map<IEnumerable<ClienteResponseDto>>(clientes));
    }

    [HttpGet("{id}")]
    public ActionResult<ClienteResponseDto> GetById(int id)
    {
        var cliente = _repository.GetById(id);
        if (cliente == null)
            return NotFound(new { message = $"Cliente con Id {id} no encontrado" });

        return Ok(_mapper.Map<ClienteResponseDto>(cliente));
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> Create([FromBody] ClienteDto dto)
    {
        var validationResult = await _validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var cliente = _mapper.Map<Cliente>(dto);
        var created = _repository.Create(cliente);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            _mapper.Map<ClienteResponseDto>(created));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ClienteResponseDto>> Update(int id, [FromBody] ClienteDto dto)
    {
        var validationResult = await _validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var cliente = _mapper.Map<Cliente>(dto);
        var updated = _repository.Update(id, cliente);

        if (updated == null)
            return NotFound(new { message = $"Cliente con Id {id} no encontrado" });

        return Ok(_mapper.Map<ClienteResponseDto>(updated));
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var deleted = _repository.Delete(id);
        if (!deleted)
            return NotFound(new { message = $"Cliente con Id {id} no encontrado" });

        return NoContent();
    }
}
