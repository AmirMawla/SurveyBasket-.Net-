using Microsoft.EntityFrameworkCore;
using SurveyBasket.BLL.Interfaces;
using SurveyBasket.DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Repositories;


public class BaseRepository<T>(AppDbContext context) : IBaseRepository<T> where T : class
{
    private readonly AppDbContext _Context = context;
    private readonly DbSet<T> _dbSet = context.Set<T>();

    public async Task<T> GetAsync(int id , CancellationToken cancellationToken = default) => 
        await _dbSet.FindAsync(id , cancellationToken);


    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
       await _dbSet.AsNoTracking().ToListAsync(cancellationToken);


    public async Task<T> AddAsync(T entity , CancellationToken cancellationToken = default)
    {
       await _dbSet.AddAsync(entity , cancellationToken);
       await _Context.SaveChangesAsync(cancellationToken);
        return entity;
    }
       
    public async Task<bool> UpdateAsync(int id, T entity , CancellationToken cancellationToken = default)
    {
        var existingEntity = await GetAsync(id , cancellationToken);
        if (existingEntity == null)
            return false;

        // Copy values from the incoming entity onto the tracked existing entity
        _Context.Entry(existingEntity).CurrentValues.SetValues(entity);

        await _Context.SaveChangesAsync(cancellationToken);
        return true;
    }


    public async Task<bool> DeleteAsync(int Id , CancellationToken cancellationToken = default)
    {
        var entity = await GetAsync(Id , cancellationToken);

        if (entity is null) 
            return false;

        _dbSet.Remove(entity);
       await _Context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
