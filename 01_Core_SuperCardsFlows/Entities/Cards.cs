using System;
using System.Collections.Generic;
using System.Text;

namespace _01_Core_SuperCardsFlows.Entities
{
    public abstract class  BaseEntity
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public DateTime  CreatedDate{ get; set; }
        public DateTime? ModifiedDate { get; set; } = null;
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifyiedBy { get; set; } = string.Empty;
        public string? Description  { get; set; } = string.Empty;
        
    }
     
    public class  CardCollection :BaseEntity
    {
        public Categoty Category { get; set; }
        public List<Cards> Cards { get; set; }
        public List<CardCollection> Collections { get; set; }
        public string CoverPic { get; set; }
        public string Icon { get; set; }
        public int ParentCollection { get; set; }
        public CardCollection Parent { get; set; }
        public int Order { get; set; }
    }
    public class Categoty : BaseEntity
    {
        public string Icon { get; set; }
        public int Order { get; set; }
    }
    public class Cards : BaseEntity
    {
        public string CoverPic { get; set; }
        public int Order { get; set; }
    }
}
