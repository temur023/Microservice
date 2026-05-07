using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Common.MongoDB;

public class MongoRepository<T> : IRepository<T> where T : IEntity
{
    private readonly IMongoCollection<T> dbCollection;
    private readonly FilterDefinitionBuilder<T> filtedBuilder;

    public MongoRepository(IMongoDatabase database, string collectionName)
    {
        dbCollection = database.GetCollection<T>(collectionName);
        filtedBuilder = Builders<T>.Filter;
    }

    public async Task<IReadOnlyCollection<T>> GetAllAsync()
    {
        return await dbCollection.Find(filtedBuilder.Empty).ToListAsync();
    }
    
    public async Task<IReadOnlyCollection<T>> GetAllAsync(Expression<Func<T, bool>> filter)
    {
        return await dbCollection.Find(filter).ToListAsync();
    }
    
    public async Task<T> GetAsync(Guid id)
    {
        FilterDefinition<T> filter = filtedBuilder.Eq(e => e.Id, id);
        return await dbCollection.Find(filter).FirstOrDefaultAsync();
    }
    
    public async Task<T> GetAsync(Expression<Func<T, bool>> filter)
    {
        return await dbCollection.Find(filter).FirstOrDefaultAsync();
    }
    
    public async Task CreateAsync(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }

        await dbCollection.InsertOneAsync(entity);
    }
    
    public async Task UpdateAsync(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }
        FilterDefinition<T> filter = filtedBuilder.Eq(e => e.Id, entity.Id);
        await dbCollection.ReplaceOneAsync(filter, entity);
    }
    
    public async Task DeleteAsync(Guid id)
    {
        FilterDefinition<T> filter = filtedBuilder.Eq(e => e.Id, id);
        await dbCollection.DeleteOneAsync(filter);
    }
}