namespace evertec.Application.Dtos;


public class ChangeStateRequest
{
    public int NewStateId { get; set; }
    public string? Motive { get; set; }
}