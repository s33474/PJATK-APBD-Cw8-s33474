using DataBaseFirst.DTOs;
using DataBaseFirst.Models;

namespace DataBaseFirst.Service;

public interface IService {
    
    public Task<IEnumerable<PatientResponseDTO>> getAllPatients(string? search, CancellationToken cancellationToken);
    public Task<PostResponseDTO> getPost(string pesel, BedAssignmentRequestDto request,  CancellationToken cancellationToken);
}