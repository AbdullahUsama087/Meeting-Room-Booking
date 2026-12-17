using MeetingRoomBooking.Application.Interfaces;
using MeetingRoomBooking.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BookingDbContext _dbContext;
        private Hashtable _repositories;

        public UnitOfWork(BookingDbContext dbContext)
        {
            _dbContext = dbContext;
            _repositories = new Hashtable();
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class, new()
        {
            var type = typeof(TEntity).Name;
            if (!_repositories.ContainsKey(type))
            {
                var repository = new GenericRepository<TEntity>(_dbContext);
                _repositories.Add(type, repository);
            }
            return _repositories[type] as IGenericRepository<TEntity>;
        }

        public async Task<int> Complete()
        => await _dbContext.SaveChangesAsync();

        public async ValueTask DisposeAsync()
        => await _dbContext.DisposeAsync();

        public BookingDbContext GetContext()
        => _dbContext;


        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _dbContext.Database.BeginTransactionAsync();
        }

        public void ClearTrackedEntities()
        {
            var changedEntries = _dbContext.ChangeTracker.Entries()
                .Where(e => e.State != EntityState.Detached)
                .ToList();
            foreach (var entry in changedEntries)
            {
                entry.State = EntityState.Detached;
            }
        }


    }
}
