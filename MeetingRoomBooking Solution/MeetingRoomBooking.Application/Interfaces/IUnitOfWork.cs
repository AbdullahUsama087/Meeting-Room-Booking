using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoomBooking.Application.Interfaces
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class, new();
        Task<int> Complete();
        void ClearTrackedEntities();
    }
}
