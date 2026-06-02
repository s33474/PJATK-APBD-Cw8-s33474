using DataBaseFirst.DAL;
using DataBaseFirst.DTOs;
using DataBaseFirst.Exceptions;
using DataBaseFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace DataBaseFirst.Service;

public class Service(AppDbContext ctx) : IService {

    public async Task<IEnumerable<PatientResponseDTO>> getAllPatients(string? search, CancellationToken cancellationToken) {

        var response = ctx.Patients.AsQueryable();
        if (!string.IsNullOrEmpty(search)) {
            var cleanSearch = search.Trim();
            response = response.Where(p => p.FirstName.Contains(cleanSearch) || p.LastName.Contains(cleanSearch));
        }

        return await response.Select(p => new PatientResponseDTO {
            Pesel = p.Pesel,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Age =  p.Age,
            Sex = p.Sex ? "Male" : "Female",
            
            Addmissions = p.Admissions.Select(a => new AddmissionsDTO {
                id = a.Id,
                admissionsDate = a.AdmissionDate,
                dischargeDate = a.DischargeDate,
                
                Ward = a.Ward == null ? null! : new WardResponseDTO
                {
                    Id = a.Ward.Id,
                    Name = a.Ward.Name,
                    Description =  a.Ward.Description,
                }
            }).ToList(),
            
            BedAssignments = p.BedAssignments.Select(b => new BedAssignmentResponseDTO
            {
                Id = b.Id,
                from = b.From,
                to = b.To,
                Bed = b.Bed == null ? null! : new BedResponseDto {
                    Id = b.Bed.Id,
                    BedType = b.Bed.BedType == null ? null! : new BedTypeResponseDTO
                    {
                        Id = b.Bed.BedType.Id,
                        Name = b.Bed.BedType.Name,
                        Description = b.Bed.BedType.Description
                    },
                    Room = b.Bed.Room == null ? null! : new RoomResponseDto
                    {
                        Id = b.Bed.Room.Id,
                        hasTv = b.Bed.Room.HasTv,
                        Ward = b.Bed.Room.Ward == null ? null! : new WardResponseDTO
                        {
                            Id = b.Bed.Room.Ward.Id,
                            Name = b.Bed.Room.Ward.Name,
                            Description = b.Bed.Room.Ward.Description
                        }
                    }
                }
            }).ToList()
        }).ToListAsync(cancellationToken);
    }

    public async Task<PostResponseDTO> getPost(string pesel, BedAssignmentRequestDto request, CancellationToken cancellationToken) {
        
        var patientsExists = await ctx.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!patientsExists) {
            throw new NotFoundException("Pacjent o {pesel} nie istnieje}");
        }
        
        var avaibleBed = await ctx.Beds.FirstOrDefaultAsync(b => b.BedType.Name == request.BedType && b.Room.Ward.Name == request.Ward);
        if (avaibleBed == null) {
            throw new NotFoundException($"Nie znaleziono {request.BedType} na oddziale {request.Ward}");
        }

        var newAssigment = new BedAssignment {
            PatientPesel = pesel,
            BedId = avaibleBed.Id,
            From = request.From,
            To = request.To,
        };
        
        ctx.BedAssignments.Add(newAssigment);
        await ctx.SaveChangesAsync(cancellationToken);
        return new PostResponseDTO {
            from = newAssigment.From,
            To = newAssigment.To,
            BedType = request.BedType,
            Ward = request.Ward,
        };
    }
}