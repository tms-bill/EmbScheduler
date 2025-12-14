using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using EmbScheduler.Core.Entities;
using EmbScheduler.Core.Interfaces;
using EmbScheduler.Api.DTOs;

namespace EmbScheduler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MachinesController : ControllerBase
{
    private readonly IMachineRepository _machineRepository;
    private readonly IMapper _mapper;

    public MachinesController(IMachineRepository machineRepository, IMapper mapper)
    {
        _machineRepository = machineRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MachineDto>>> GetAll()
    {
        var machines = await _machineRepository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<MachineDto>>(machines));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MachineDto>> GetById(int id)
    {
        var machine = await _machineRepository.GetByIdAsync(id);
        if (machine == null)
            return NotFound();

        return Ok(_mapper.Map<MachineDto>(machine));
    }

    [HttpGet("serial/{serialNumber}")]
    public async Task<ActionResult<MachineDto>> GetBySerialNumber(string serialNumber)
    {
        var machine = await _machineRepository.GetBySerialNumberAsync(serialNumber);
        if (machine == null)
            return NotFound();

        return Ok(_mapper.Map<MachineDto>(machine));
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<MachineDto>>> GetByStatus(string status, [FromQuery] int tenantId)
    {
        var machines = await _machineRepository.GetByStatusAsync(tenantId, status);
        return Ok(_mapper.Map<IEnumerable<MachineDto>>(machines));
    }

    [HttpGet("maintenance-due")]
    public async Task<ActionResult<IEnumerable<MachineDto>>> GetMaintenanceDue([FromQuery] int tenantId)
    {
        var machines = await _machineRepository.GetMaintenanceDueAsync(tenantId);
        return Ok(_mapper.Map<IEnumerable<MachineDto>>(machines));
    }

    [HttpPost]
    public async Task<ActionResult<MachineDto>> Create([FromBody] CreateMachineDto createDto)
    {
        var machine = _mapper.Map<Machine>(createDto);
        var createdMachine = await _machineRepository.AddAsync(machine);

        var machineDto = _mapper.Map<MachineDto>(createdMachine);
        return CreatedAtAction(nameof(GetById), new { id = machineDto.Id }, machineDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMachineDto updateDto)
    {
        var existingMachine = await _machineRepository.GetByIdAsync(id);
        if (existingMachine == null)
            return NotFound();

        _mapper.Map(updateDto, existingMachine);
        await _machineRepository.UpdateAsync(existingMachine);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var machine = await _machineRepository.GetByIdAsync(id);
        if (machine == null)
            return NotFound();

        await _machineRepository.DeleteAsync(id);
        return NoContent();
    }
}
