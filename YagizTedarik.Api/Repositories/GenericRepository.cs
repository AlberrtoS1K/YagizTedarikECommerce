using System;
using YagizTedarik.Api.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace YagizTedarik.Api.Repositories;

public class GenericRepository<Model> : IGenericRepository<Model> where Model : class
{
    private readonly AppDbContext appDbContext;

    public GenericRepository(AppDbContext appDbContext)
    {
        this.appDbContext = appDbContext;
    }

    public async Task AddAsync(Model model)
    {
        await appDbContext.Set<Model>().AddAsync(model);
    }

    public void Delete(Model model)
    {
        appDbContext.Set<Model>().Remove(model);
    }

    public async Task<List<Model>> GetAllAsync()
    {
        return await appDbContext.Set<Model>().ToListAsync();
    }

    public async Task<Model?> GetByIdAsync(int id)
    {
        return await appDbContext.Set<Model>().FindAsync(id);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await appDbContext.SaveChangesAsync();
    }

    public void Update(Model model)
    {
        appDbContext.Set<Model>().Update(model);
    }
    public IQueryable<Model> GetQuery()
    {
        return appDbContext.Set<Model>().AsNoTracking();
    }

}
