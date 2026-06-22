using Microsoft.AspNetCore.Components.Forms;

namespace WardrobeInventory.Models;

public class ClothImageFile
{
    public Cloth? Cloth { get; set; }

    public IBrowserFile? File { get; set; }

    public ClothImageFile(Cloth? cloth, IBrowserFile? file) { Cloth = cloth; File = file; }
}
