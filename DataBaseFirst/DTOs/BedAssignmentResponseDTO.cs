namespace DataBaseFirst.DTOs;

public class BedAssignmentResponseDTO {
    public int Id { get; set; }
    public DateTime from { get; set; }
    public DateTime? to { get; set; }
    public BedResponseDto Bed { get; set; }
}