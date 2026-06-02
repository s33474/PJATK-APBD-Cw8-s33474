using DataBaseFirst.Models;

namespace DataBaseFirst.DTOs;

public class PatientResponseDTO {

    public string Pesel { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public string Sex { get; set; }
    public List<AddmissionsDTO> Addmissions { get; set; }
    public List<BedAssignmentResponseDTO> BedAssignments { get; set; }
}