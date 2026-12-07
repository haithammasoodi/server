using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Abstraction.Repository;
using ProjectManagement.Domain.Models;
using ProjectManagement.Repository.Data;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ProjectManagement.Repository.Repository
{
    internal class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly ProjectManagementDbContext context;

        public BaseRepository( ProjectManagementDbContext context )
        {
            this.context = context;
        }

        public async Task<int> AddAsync( TEntity model )
        {
            await context.Set<TEntity>().AddAsync( model );
            return await context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync( TEntity model )
        {
            context.Set<TEntity>().Remove( model );
            return await context.SaveChangesAsync();
        }

        public async Task<int> DeleteByIdAsync( Guid id )
        {
            var model = new TEntity { Id = id };
            context.Set<TEntity>().Remove( model );
            return await context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync( TEntity model )
        {
            context.Set<TEntity>().Update( model );
            return await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await Task.Run( () => context.Set<TEntity>().ToList() );
        }

        public async Task<TEntity?> GetByIdAsync( Guid id )
        {
            return await context.Set<TEntity>().FindAsync( id );
        }

        public async Task<int> ExecuteSqlAsync( FormattableString query )
        {
            return await context.Database.ExecuteSqlAsync( query );
        }

        public async Task<bool> ExistsAsync( Expression<Func<TEntity, bool>> expression )
        {
            return await context.Set<TEntity>().AnyAsync( expression );
        }

        public async Task<IEnumerable<TEntity>> FindByAsync( Expression<Func<TEntity, bool>> expression )
        {
            var result = await context.Set<TEntity>().Where( expression ).ToListAsync();
            return result;
        }

        public async Task<IEnumerable<TModel>> SqlQuery<TModel>( FormattableString query ) where TModel : class
        {
            return await context.Database.SqlQuery<TModel>( query ).ToListAsync();
        }

        public async Task<TModel?> FirstOrDefaultAsync<TModel>( FormattableString query ) where TModel : class
        {
            return await context.Database.SqlQuery<TModel>( query ).FirstOrDefaultAsync();
        }

        public async Task<TModel?> FirstOrDefaultAsync<TModel>( Expression<Func<TModel, bool>> expression ) where TModel : class
        {
            return await context.Set<TModel>().Where( expression ).FirstOrDefaultAsync();
        }

        public async Task<TModel?> LastOrDefaultAsync<TModel>( FormattableString query ) where TModel : class
        {
            return await context.Database.SqlQuery<TModel>( query ).LastOrDefaultAsync();
        }

        public async Task<TModel?> LastOrDefaultAsync<TModel>( Expression<Func<TModel, bool>> expression ) where TModel : class
        {
            return await context.Set<TModel>().Where( expression ).LastOrDefaultAsync();
        }
    }
}
