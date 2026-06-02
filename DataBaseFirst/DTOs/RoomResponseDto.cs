namespace DataBaseFirst.DTOs;

public class RoomResponseDto {
    public string Id { get; set; }
    public bool hasTv { get; set; }
    public WardResponseDTO Ward { get; set; }
}