using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using WardrobeInventory.Models;
using WardrobeInventory.Services;

namespace WardrobeInventory.Controllers;

public class ClothController : Controller
{
    private readonly IService<Cloth> _service;

    public ClothController(IService<Cloth> service) => _service = service;

    public async Task<List<Cloth>?> GetAll() => await _service.GetAllAsync();

    public async Task<Cloth?> Get(int id) => await _service.GetAsync(id);

    [HttpPost]
    public async Task<Cloth> Create([FromBody] Cloth cloth) => await _service.CreateAsync(cloth);

    [HttpPut]
    public async Task<bool> Update(int id, [FromBody] Cloth cloth) => await _service.UpdateAsync(id, cloth);

    [HttpDelete]
    public async Task<bool> Delete(int id) => await _service.DeleteAsync(id);

    [HttpPost]
    public async Task<bool> UploadImage([FromBody] ClothImageFile file)
    {
        if (file.Cloth != null && file.File != null)
        {
            await using (FileStream fs = new($"{Directory.GetCurrentDirectory()}/wwwroot/img/test/{file.Cloth.Category!.Name}/{file.Cloth.Name}.jpg", FileMode.Create))
            {
                try
                {
                    var fileCreation = file.File.OpenReadStream().CopyToAsync(fs);
                    
                    return fileCreation.IsCompletedSuccessfully;
                }
                catch { return false; }
            }
        }
        return false;
    }

    public async Task<List<Cloth>?> GetByBodyPart(int id)
    {
        List<Cloth>? clothes = await GetAll();
        if(clothes != null) clothes = clothes.Where(x => x.Category!.BodyPartId == id).ToList();
        return clothes;
    }
}

