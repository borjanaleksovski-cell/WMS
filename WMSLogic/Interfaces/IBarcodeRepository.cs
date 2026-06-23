using WMSData.Entities;

namespace WMSLogic.Interfaces;

public interface IBarcodeRepository
{
    Task<List<Barcode>> GetAllAsync();
    Task<Barcode?> GetByIdAsync(int id);
    Task AddAsync(Barcode barcode);
    Task UpdateAsync(Barcode barcode);
    Task DeleteAsync(int id);
}
