namespace LewareTest.Data;

using Components.Data;
using Microsoft.EntityFrameworkCore;
using Services;

public class SqlTools
{
    private readonly ProjectDbContext _context;
    public SqlTools(ProjectDbContext context) => _context = context;

    public async Task<List<Product>> GetAllProducts()
    {
        var list = await _context.Products.ToListAsync();
        return list;
    }
}