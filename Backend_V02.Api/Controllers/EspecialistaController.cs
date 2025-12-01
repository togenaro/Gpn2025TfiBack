using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Backend_V02.Application.Dtos;
using Backend_V02.Application.Services;

namespace Backend_V02.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EspecialistaController : ControllerBase
{
    private readonly EspecialistaManagementService _service;

    public EspecialistaController(EspecialistaManagementService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<EspecialistaDto>>> GetAll()
    {
        return Ok(await _service.GetAllEspecialistas());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EspecialistaDto>> GetById(Guid id)
    {
        var especialista = await _service.GetEspecialistaById(id);
        if (especialista == null) return NotFound();
        return Ok(especialista);
    }

    [HttpPost]
    public async Task<ActionResult<EspecialistaDto>> Create(EspecialistaDto dto)
    {
        var created = await _service.CreateEspecialista(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, EspecialistaDto dto)
    {
        if (id != dto.Id && dto.Id != Guid.Empty) return BadRequest();
        await _service.UpdateEspecialista(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteEspecialista(id);
        return NoContent();
    }
}
