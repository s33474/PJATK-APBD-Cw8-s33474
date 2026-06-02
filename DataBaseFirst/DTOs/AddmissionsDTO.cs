namespace DataBaseFirst.DTOs;

public class AddmissionsDTO {
    
    public int id { get; set; }
    public DateTime admissionsDate { get; set; }
    public DateTime? dischargeDate { get; set; }
    public WardResponseDTO Ward { get; set; }
    
}