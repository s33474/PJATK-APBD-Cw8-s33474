using DataBaseFirst.DTOs;
using DataBaseFirst.Exceptions;
using DataBaseFirst.Models;
using DataBaseFirst.Service;
using Microsoft.AspNetCore.Mvc;

namespace DataBaseFirst.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HospitalController(IService service) : ControllerBase {


    [HttpGet]
    public async Task<IActionResult> getAllPatients([FromQuery] string? search, CancellationToken cancellationToken) {
        var patients = await service.getAllPatients(search, cancellationToken);
        return Ok(patients);
    }

    [HttpPost]
    [Route("/api/{pesel}/bedassigments")]
    public async Task<IActionResult> assingBed([FromRoute] string pesel,[FromBody] BedAssignmentRequestDto request, CancellationToken cancellationToken) {
        try {
            var result = await service.getPost(pesel, request, cancellationToken);
            return Created(string.Empty, result);
        } catch (NotFoundException e) {
            return NotFound(e.Message);
        }
    }
}