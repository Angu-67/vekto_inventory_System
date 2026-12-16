namespace Business;

public sealed class InventoryService(IInventoryRepository repository)
{
    public List<SparePart> GetParts() => repository.LoadParts().OrderBy(part => part.PartNumber).ToList();
    public List<StockChange> GetChanges() => repository.LoadChanges().OrderByDescending(change => change.Date).ToList();
    public List<SparePart> GetLowStockParts() => GetParts().Where(part => part.Stock <= part.MinimumStock).ToList();

    public void CreatePart(SparePart part)
    {
        part.PartNumber = part.PartNumber.Trim();
        part.Name = part.Name.Trim();
        part.PrimarySupplier = part.PrimarySupplier.Trim();
        if (part.PartNumber.Length == 0 || part.Name.Length == 0 || part.PrimarySupplier.Length == 0)
            throw new InvalidOperationException("Varenummer, navn og primær leverandør skal udfyldes.");
        if (part.Stock < 0 || part.MinimumStock < 0)
            throw new InvalidOperationException("Lager og minimumslager kan ikke være negative.");
        var parts = repository.LoadParts();
        if (parts.Any(existing => existing.PartNumber.Equals(part.PartNumber, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Varenummeret findes allerede.");
        parts.Add(part);
        repository.SaveParts(parts);
    }

    public void RegisterChange(string partNumber, int quantity, bool isReceipt, DateTime date, string employee)
    {
        employee = employee.Trim();
        if (quantity <= 0) throw new InvalidOperationException("Antallet skal være større end 0.");
        if (employee.Length == 0) throw new InvalidOperationException("Medarbejderens navn skal udfyldes.");
        var parts = repository.LoadParts();
        var part = parts.FirstOrDefault(item => item.PartNumber == partNumber)
            ?? throw new InvalidOperationException("Varen blev ikke fundet.");
        var delta = isReceipt ? quantity : -quantity;
        if (part.Stock + delta < 0) throw new InvalidOperationException("Forbruget er større end lagerbeholdningen.");
        part.Stock += delta;
        repository.SaveParts(parts);
        var changes = repository.LoadChanges();
        changes.Add(new StockChange
        {
            PartNumber = part.PartNumber, PartName = part.Name, QuantityChange = delta,
            Date = date, Employee = employee, Type = isReceipt ? "Modtagelse" : "Forbrug"
        });
        repository.SaveChanges(changes);
    }
}
