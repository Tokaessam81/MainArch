using MainArch.Application.Common.Specifications;
using MainArch.Application.Interfaces;
using MainArch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Infrastructure.persistence
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly AppDbContext _dbcontext;
        private IDbContextTransaction? _transaction;
 
        private readonly Hashtable _repo;
        public UnitOfWork(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
            _repo = new Hashtable();
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            /// if Key is not available create object from TEntity
            var Key = typeof(TEntity).Name;
            if (!_repo.ContainsKey(Key))
            {
                /// we don't need to inject service of IGeneric Repository because we create an object from it manual
                var repository = new GenericRepository<TEntity>(_dbcontext);
                _repo.Add(Key, repository);
            }
            return _repo[Key] as IGenericRepository<TEntity>;
        }

        public async Task<int> CompleteAsync() => await _dbcontext.SaveChangesAsync();

        public async ValueTask DisposeAsync() => await _dbcontext.DisposeAsync();
      
        public async Task BeginTransactionAsync()
        {
            if (_transaction != null) return;
            _transaction = await _dbcontext.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            var tx = _transaction;
            if (tx == null)
            {
                // no active transaction, just save
                await _dbcontext.SaveChangesAsync();
                return;
            }

            try
            {
                await _dbcontext.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                try { await tx.DisposeAsync(); } catch { /* swallow dispose errors */ }
                if (ReferenceEquals(_transaction, tx)) _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            var tx = _transaction;
            if (tx == null) return;

            try
            {
                await tx.RollbackAsync();
            }
            finally
            {
                try { await tx.DisposeAsync(); } catch { /* swallow dispose errors */ }
                if (ReferenceEquals(_transaction, tx)) _transaction = null;
            }
        }


    }

}