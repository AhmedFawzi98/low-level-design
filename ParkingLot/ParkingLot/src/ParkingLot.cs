using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Data;

namespace ParkingLot;

public class ParkingLot
{
    private readonly Dictionary<ParkingSpotType, ConcurrentQueue<ParkingSpot>>
        _availableParkingSpots;

    private readonly ConcurrentDictionary<string, Ticket> _activeTickets;
    private readonly decimal _hourlyRate;

    public ParkingLot(IEnumerable<ParkingSpot> parkingSpots, decimal hourlyRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hourlyRate);

        ArgumentNullException.ThrowIfNull(parkingSpots);
        if(!parkingSpots.Any())
            throw new ArgumentException(
              "At least one parkingSpot is required.", nameof(elevators));

        _availableParkingSpots = parkingSpots
            .GroupBy(parkingspot => parkingspot.GetSpotType())
            .ToDictionary(
                group => group.Key,
                group => new ConcurrentQueue(group)
            )

         _hourlyRate = hourlyRate;
        _activeTickets = new ConcurrentDictionary<string, Ticket>();
    }

    public Ticket Enter(VehicleType vehicleType)
    {
        var parkingSpotType = MapVehicleTypeToParkingSpotType(vehicleType);

        ParkingSpot spot = ClaimAvailableSpot(parkingSpotType);

        try
        {
            return RegisterTicket(vehicleType, spot);
        }
        catch
        {
            //compensate 
            _availableParkingSpots[parkingSpotType].Enqueue(spot);
            throw;
        }
    }

    public decimal Exit(string ticketId)
    {
        if(!_activeTickets.TryRemove(ticketId, out Ticket ticket))
            throw new Exception("Ticket is invalid or previously used")

        try
        {
            decimal fee = CalculateParkingFee(ticket);

            ParkingSpot spot = ticket.GetParkingSpot();
            _availableParkingSpots[spot.GetSpotType()].Enqueue(spot);

            return fee;
        }
        catch
        {
            _activeTickets[ticketId] = ticket; 
            throw;
        }

    }

    private ParkingSpotType MapVehicleTypeToParkingSpotType(VehicleType vehicleType)
    {
        return vehicleType switch
        {
            VehicleType.Motorcycle => ParkingSpotType.Motorcycle,
            VehicleType.Compact => ParkingSpotType.Compact,
            VehicleType.Large => ParkingSpotType.Large,
            _ => throw new ArgumentException("Invalid or unsupported vehicle type", nameof(vehicleType))
        };
    }

    private ParkingSpot ClaimAvailableSpot(ParkingSpotType spotType)
    {
        if (!_availableParkingSpots.TryGetValue(spotType, out ConcurrentQueue<ParkingSpot> spots))
            throw new Exception("The parking lot does not have parking spots of the specified type.");

        if (!spots.TryDequeue(out ParkingSpot spot))
            throw new Exception("All parking spots of the specified type are currently occupied.");

        return spot;
    }

    private Ticket RegisterTicket(VehicleType vehicleType, ParkingSpot spot)
    {
        string ticketId = Guid.NewGuid().ToString(); 
        
        Ticket ticket = new Ticket(ticketId, spot, vehicleType);

        if (!_activeTickets.TryAdd(ticketId, ticket))
            throw new InvalidOperationException("Failed to register ticket.");

        return ticket;
    }

    private decimal CalculateParkingFee(Ticket ticket)
    {
        DateTime issuedAt = ticket.GetIssuedAt();
        DateTime utcNow = DateTime.UtcNow;
        if(issuedAt > utcNow)
            throw new Exception("Invalid ticket issuance time.")

        double hoursParked = (utcNow - issuedAt).TotalHours;

        decimal fee = (decimal)Math.Ceiling(hoursParked) * _hourlyRate;

        return fee;
    }
}