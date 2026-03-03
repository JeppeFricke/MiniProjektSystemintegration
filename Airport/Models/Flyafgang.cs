namespace Airport.Models;

public class Flyafgang
{
    
    public long Id { get; set; }
    public string FlightNumber { get; set; }
    public string Destination { get; set; }
    public DateTime DepartureTime { get; set; }
    public string Gate { get; set; }
    public Status Status { get; set; }

    public Flyafgang() {}
    
    public Flyafgang(string flightNumber, string destination, DateTime departureTime, string gate, Status status)
    {
        FlightNumber = flightNumber;
        Destination = destination;
        DepartureTime = departureTime;
        Gate = gate;
        Status = status;
    }


    public override string ToString()
    {
        return "(" + FlightNumber + ", " + Destination +   ", " + DepartureTime + ", " + Gate + ", " + Status + ")";
    }
}