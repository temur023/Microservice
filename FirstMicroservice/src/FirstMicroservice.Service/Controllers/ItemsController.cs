using Common;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("items")]
public class ItemsController(IRepository<Item> repository) : ControllerBase, IItemsController
{
    [HttpGet("GetAll")]
    public async Task<IEnumerable<ItemDto>> GetAll()
    {
        var items = (await repository.GetAllAsync())
            .Select(item => item.AsDto());
        return items;
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<ItemDto>> GetById(Guid id)
    {
        var item = await repository.GetAsync(id);
        if (item == null)
        {
            return NotFound();
        }
        return item.AsDto();
    }
    [HttpPost("create")]
    public async Task<ActionResult<ItemDto>> Post(CreateItemDto dto)
    {
        var item = new Item
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            CreatedDate = DateTimeOffset.UtcNow
        };
        await repository.CreateAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(UpdateItemDto dto, Guid id)
    {
        var item = await repository.GetAsync(id);
        if (item == null) return NotFound();
        item.Name = dto.Name;
        item.Description = dto.Description;
        item.Price = dto.Price;
        await repository.UpdateAsync(item);
        return NoContent();
    }
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var item = await repository.GetAsync(id);
        if (item == null) return NotFound();
        await repository.DeleteAsync(item.Id);
        return NoContent();
    }
}