namespace Business;

public interface IInventoryRepository
{
    List<SparePart> LoadParts();
    void SaveParts(List<SparePart> parts);
    List<StockChange> LoadChanges();
    void SaveChanges(List<StockChange> changes);
}
