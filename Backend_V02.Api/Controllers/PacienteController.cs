using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Backend_V02.Application.Dtos;
using Backend_V02.Application.Services;

namespace Backend_V02.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacienteController : ControllerBase
{
    private readonly PacienteManagementService _service;

    public PacienteController(PacienteManagementService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<PacienteDto>>> GetAll()
    {
        return Ok(await _service.GetAllPacientes());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PacienteDto>> GetById(Guid id)
    {
        var paciente = await _service.GetPacienteById(id);
        if (paciente == null) return NotFound();
        return Ok(paciente);
    }

    [HttpPost]
    public async Task<ActionResult<PacienteDto>> Create(PacienteDto dto)
    {
        var created = await _service.CreatePaciente(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, PacienteDto dto)
    {
        if (id != dto.Id && dto.Id != Guid.Empty) return BadRequest();
        await _service.UpdatePaciente(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeletePaciente(id);
        return NoContent();
    }
}
