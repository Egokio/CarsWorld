using System;
using System.Collections.Generic;
using System.Text;


namespace Cars.Core;

public class CarGroup
{
    public Guid Id { get; }
    public string Name { get; private set; }


    // Stores group membership using the CarId value object.
    private readonly List<CarId> carIds = new();

    // Exposes car identifiers as Guid values for compatibility.
    public IReadOnlyCollection<Guid> CarIds =>
        carIds.Select(carId => carId.Value).ToList().AsReadOnly();


    public CarGroup(string name, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Group name cannot be empty.");

        Id = id ?? Guid.NewGuid();
        Name = name;
    }

    public bool AddCar(Guid carId)
    {
        CarId id = new(carId);

        if (carIds.Contains(id))
            return false;

        carIds.Add(id);
        return true;
    }

    // Removes a car and reports whether it was a group member.
    public bool RemoveCar(Guid carId)
    {
        return carIds.Remove(new CarId(carId));
    }
}
