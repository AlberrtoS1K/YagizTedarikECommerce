using System;
using YagizTedarik.Api.Models;

namespace YagizTedarik.Api.Repositories;

public interface IGenericRepository<Model> where Model : class
{
    public Task<List<Model>> GetAllAsync();
    public Task<Model?> GetByIdAsync(int id);
    public Task AddAsync(Model model);
    public void Update(Model model);
    public void Delete(Model model);
    public Task<int> SaveChangesAsync();
    IQueryable<Model> GetQuery();
}
