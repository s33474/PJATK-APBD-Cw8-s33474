namespace DataBaseFirst.DTOs;

public class BedResponseDto {
    
    public int Id { get; set; }
    public BedTypeResponseDTO BedType { get; set; }
    public RoomResponseDto Room { get; set; }
    
}