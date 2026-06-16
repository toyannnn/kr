// Repositories/Repository.cs
using Microsoft.EntityFrameworkCore;
using PhotoCenter.Api.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace PhotoCenter.Api.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;
        
        public Repository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = context.Set<T>();
        }
        
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }
            return await _dbSet.Where(predicate).ToListAsync();
        }
        
        public async Task<T> AddAsync(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        
        public async Task UpdateAsync(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }
        
        public async Task DeleteAsync(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
        
        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }
            return await _dbSet.AnyAsync(predicate);
        }
        
        // Дополнительный метод для обновления статуса заказа
        public async Task UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                throw new ArgumentException("Статус не может быть пустым", nameof(newStatus));
            }
            
            var order = await _dbSet.FindAsync(orderId);
            if (order != null)
            {
                var statusProperty = order.GetType().GetProperty("Status");
                if (statusProperty != null)
                {
                    statusProperty.SetValue(order, newStatus);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}