namespace WEB_ALPHA.DTOs.Reservations;

public class DtoReservation
{
    
    
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string OrganizerName { get; set; }
    public string Topic { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; }


    public DtoReservation(int id, int roomId, string organizerName, string topic, DateTime date, string status)
    {
        Id = id;
        RoomId = roomId;
        OrganizerName = organizerName;
        Topic = topic;
        Date = date;
        Status = status;
    }
}