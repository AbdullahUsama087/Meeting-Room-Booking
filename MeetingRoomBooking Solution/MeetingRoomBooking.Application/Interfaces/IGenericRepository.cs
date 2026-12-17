using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace MeetingRoomBooking.Application.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<IReadOnlyList<TEntity>> GetAllAsync();
        Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);
        Task<TEntity?> GetByIdAsync(object id);
        Task Add(TEntity entity);
        void Delete(TEntity entity);
    }
}
