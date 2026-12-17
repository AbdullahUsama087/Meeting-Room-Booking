using MeetingRoomBooking.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Xml.Linq;

namespace MeetingRoomBooking.Infrastructure.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class, new()
    {

        private readonly BookingDbContext _dbContext;
        public GenericRepository(BookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        //private readonly DbSet<TEntity> _dbSet = _dbContext.Set<TEntity>();

        public async Task<IReadOnlyList<TEntity>> GetAllAsync() =>
            await _dbContext.Set<TEntity>().ToListAsync();

        public async Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate) =>
            await _dbContext.Set<TEntity>().AsNoTracking().Where(predicate).ToListAsync();

        public async Task<TEntity?> GetByIdAsync(object id) =>
            await _dbContext.Set<TEntity>().FindAsync(id);

        public async Task Add(TEntity entity)
            => await _dbContext.Set<TEntity>().AddAsync(entity);

        public void Delete(TEntity entity) => _dbContext.Set<TEntity>().Remove(entity);

    }
}
