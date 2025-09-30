using System.Security.Cryptography;

namespace FoodOrderApp.Domain.Entities
{
    public class FoodList
    {
        public long Id { get; set; }
        public string FoodName { get; set; }
        public bool IsAvailable { get; set; }
    }
}
