using WEB_ALPHA.Controllers;

namespace WEB_ALPHA.DTOs;

public class CreateRoom
{
    
    public int Id { get; set; }
    public string Name { get; set; }
    public string BuildingCode { get; set; }
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }
    
    
  
}