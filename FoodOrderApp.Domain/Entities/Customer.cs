namespace FoodOrderApp.Domain.Entities
{
    public  class Customer

    {
     public string CustomerId { get; set; }
     public string FirstName {  get; set; }
     public string LastName { get; set; }
     public string PhoneNumber {  get; set; }
     public string EmailAddress { get; set; }
     public CustomerAddress CustomerAddressId { get; set; }

    }
}
