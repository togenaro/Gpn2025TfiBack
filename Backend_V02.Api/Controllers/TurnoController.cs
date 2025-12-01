using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Backend_V02.Application.Dtos;
using Backend_V02.Application.Services;

namespace Backend_V02.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TurnoController : ControllerBase
{
    private readonly TurnoManagementService _service;

    public TurnoController(TurnoManagementService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<TurnoDto>>> GetAll()
    {
        return Ok(await _service.GetAllTurnos());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TurnoDto>> GetById(Guid id)
    {
        var turno = await _service.GetTurnoById(id);
        if (turno == null) return NotFound();
        return Ok(turno);
    }

    [HttpPost]
    public async Task<ActionResult<TurnoDto>> Create(TurnoDto dto)
    {
        var created = await _service.CreateTurno(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, TurnoDto dto)
    {
        if (id != dto.Id && dto.Id != Guid.Empty) return BadRequest();
        await _service.UpdateTurno(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteTurno(id);
        return NoContent();
    }
}
