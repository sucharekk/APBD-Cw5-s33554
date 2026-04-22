namespace WEB_ALPHA.DTOs;

public class DtoRoom
{
    
    public int Id { get; set; }
    public string Name { get; set; }
    public string BuildingCode { get; set; }
    public int Floor { get; set; }

    public DtoRoom(int id, string name, string buildingCode, int floor)
    {
        Id = id;
        Name = name;
        BuildingCode = buildingCode;
        Floor = floor;
    }
}