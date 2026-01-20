using Data.Data;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class PersonRepository : IPersonRepository
{
    private readonly TradeMarketDbContext context;

    public PersonRepository(TradeMarketDbContext context)
    {
        this.context = context;
    }

    public async Task AddAsync(Person entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to add cannot be null.");
        }

        await this.context.Persons.AddAsync(entity);
    }

    public void Delete(Person entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to delete cannot be null.");
        }

        this.context.Persons.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var person = await this.context.Persons.FindAsync(id);

        if (person == null)
        {
            throw new ArgumentException($"No Person found with ID {id}.");
        }

        this.context.Persons.Remove(person);
    }

    public async Task<IEnumerable<Person>> GetAllAsync()
    {
        return await this.context.Persons.ToListAsync();
    }

    public async Task<Person?> GetByIdAsync(int id)
    {
        return await this.context.Persons.FindAsync(id);
    }

    public async void Update(Person entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "The entity to update cannot be null.");
        }

        this.context.Persons.Update(entity);
    }
}
