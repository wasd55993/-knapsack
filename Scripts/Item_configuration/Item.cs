using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item
{
    [ModleHelp(true,"ID", "long", true)]
    public long ID { get; set; }
    
    [ModleHelp(true, "Name", "string", false)]
    public string Name { get; set; }
    
    [ModleHelp(true, "Description", "string", false)]
    public string Description { get; set; }
    
    [ModleHelp(true, "Maximum_stacking", "long", false)]
    public long Maximum_stacking { get; set; }

    [ModleHelp(true, "Itemtype", "string", false)]
    public string Itemtype { get; set; }

    [ModleHelp(true, "Image", "string", false)]
    public string Image { get; set; }

    [ModleHelp(true, "Possession", "long", false)]
    public long Possession { get; set; }
    [ModleHelp(true, "Material", "string", false)]
    public string Material { get; set; }

    public Item(long id,string name,string description, long maximum_stacking,string itemtype,string image, long possession,string material) 
    {
        this.ID = id;
        this.Name = name;
        this.Description = description;
        this.Maximum_stacking = maximum_stacking;
        this.Itemtype = itemtype;
        this.Image = image;
        this.Possession = possession;
        this.Material = material;

    }
    public Item() { }
}
