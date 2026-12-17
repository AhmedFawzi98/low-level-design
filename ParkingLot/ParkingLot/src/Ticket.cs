using System;

namespace ParkingLot;

public class Ticket
{
    private readonly string _id;
    private readonly ParkingSpot _parkingSpot;
    private readonly VehicleType _vehicleType;
    private readonly DateTime _issuedAt;

    public Ticket(string id, ParkingSpot parkingSpot, VehicleType vehicleType)
    {
        _id = id;
        _parkingSpot = parkingSpot;
        _vehicleType = vehicleType;
        _issuedAt = DateTime.UtcNow;
    }

    public string GetId() => _id;

    public ParkingSpot GetParkingSpot() => _parkingSpot;

    public VehicleType GetVehicleType() => _parkingSpot;

    public DateTime GetIssuedAt() => _issuedAt;
}
