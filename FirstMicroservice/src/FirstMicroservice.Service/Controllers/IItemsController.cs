using Microsoft.AspNetCore.Mvc;

public interface IItemsController
{
    Task<IActionResult> Delete(Guid id);
    Task<IEnumerable<ItemDto>> GetAll();
    Task<ActionResult<ItemDto>> GetById(Guid id);
    Task<ActionResult<ItemDto>> Post(CreateItemDto dto);
    Task<IActionResult> Update(UpdateItemDto dto, Guid id);
}
