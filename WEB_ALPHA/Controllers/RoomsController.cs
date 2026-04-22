using Microsoft.AspNetCore.Mvc;
using WEB_ALPHA.DTOs;
using WEB_ALPHA.Models;


namespace WEB_ALPHA.Controllers;





[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{

    public static List<Room> Rooms = new List<Room>
    {
        new Room
        {
            Id = 1, Name = "Sala A1", BuildingCode = "B-01", Floor = 1, Capacity = 15, HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 2, Name = "Sala B2", BuildingCode = "B-01", Floor = 1, Capacity = 30, HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 3, Name = "Gabinet C", BuildingCode = "A-12", Floor = 2, Capacity = 4, HasProjector = false,
            IsActive = true
        },
        new Room
        {
            Id = 4, Name = "Audytorium Maxim", BuildingCode = "C-05", Floor = 0, Capacity = 150, HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 5, Name = "Brainstorm Room", BuildingCode = "B-01", Floor = 3, Capacity = 10, HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 6, Name = "Warsztatowa 1", BuildingCode = "D-03", Floor = 1, Capacity = 25, HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 7, Name = "Cicha Praca", BuildingCode = "A-12", Floor = 2, Capacity = 2, HasProjector = false,
            IsActive = true
        },
        new Room
        {
            Id = 8, Name = "Sala Zarządu", BuildingCode = "C-05", Floor = 5, Capacity = 12, HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 9, Name = "Laboratorium IT", BuildingCode = "D-03", Floor = 1, Capacity = 20, HasProjector = true,
            IsActive = false
        }, // Nieaktywna
        new Room
        {
            Id = 10, Name = "Chillout Room", BuildingCode = "B-01", Floor = 4, Capacity = 50, HasProjector = false,
            IsActive = true
        }
    };





    
      

    [HttpGet]
    public IActionResult GetAll([FromQuery] int? RoomNumber
    , [FromQuery] int? MinCapacity
    , [FromQuery] bool? HasProjector
    , [FromQuery] bool? IsActive)
    {
        var query = Rooms.AsQueryable();

        if (RoomNumber.HasValue)
            query = query.Where(r => r.Id == RoomNumber.Value);

        if (MinCapacity.HasValue)
            query = query.Where(r => r.Capacity >= MinCapacity.Value);

        if (HasProjector.HasValue)
            query = query.Where(r => r.HasProjector == HasProjector.Value);

        if (IsActive.HasValue && IsActive.Value)
            query = query.Where(r => r.IsActive);

        var result = query
            .Select(e => new DtoRoom(e.Id, e.Name, e.BuildingCode, e.Floor))
            .ToList();
        
        if(!result.Any())
            return NotFound("No rooms found");

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var Room = Rooms.FirstOrDefault(e => e.Id == id);

        if (Room is null)
        {
            return NotFound($"Room with id {id} not found");
        }

        return Ok(new DtoRoom(id, Room.Name, Room.BuildingCode, Room.Floor));

    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding(string buildingCode)
    {
        var BuildingRooms = Rooms.Where(e => e.BuildingCode == buildingCode)
            .Select(e => new DtoRoom(e.Id, e.Name, e.BuildingCode, e.Floor))
            .ToList();
        
        if(!BuildingRooms.Any())
            return NotFound("No rooms found");
        
        return Ok(BuildingRooms);
        
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateRoom CreateRoom)
    {
        int newId = Rooms.Any() ? Rooms.Max(r => r.Id) + 1 : 1;
        
        
        if(CreateRoom is null)
            return  BadRequest();
        
        var newRoom = new Room 
        {
            Id = newId, 
            Name = CreateRoom.Name,
            BuildingCode = CreateRoom.BuildingCode,
            Floor = CreateRoom.Floor,
            Capacity = CreateRoom.Capacity,
            HasProjector = CreateRoom.HasProjector,
            IsActive = CreateRoom.IsActive
        };

        Rooms.Add(newRoom);
        
       return CreatedAtAction(nameof(GetById), new { Id = newId }, newRoom);
        
        
    }



    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] UpdateRoom UpdateRoom)
    {
        var Room  = Rooms.FirstOrDefault(e => e.Id == id);
        
        
        if(Room is null)
            return NotFound("No room found");
        UpdateRoom.Id = Room.Id;
        Room.Name = UpdateRoom.Name;
        Room.BuildingCode = UpdateRoom.BuildingCode;
        Room.Floor = UpdateRoom.Floor;
        Room.IsActive = UpdateRoom.IsActive;
        Room.HasProjector = UpdateRoom.HasProjector;
        Room.Capacity = UpdateRoom.Capacity;
        
        
        
        return Ok();
    }
    
    
    
    
    

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var RoomToEliminate = Rooms.FirstOrDefault(e => e.Id == id);
        
        if(RoomToEliminate is null)
            return NotFound();
        Rooms.Remove(RoomToEliminate);
        return Ok();
    }
    

    


}