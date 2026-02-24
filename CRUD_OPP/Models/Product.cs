using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Primitives;

namespace CRUD_OPP.Models
{
    public class Product
    {

        public int Id { get; set; }
        [Required(ErrorMessage ="Product Name is required.")]
        public string? Name { get; set; }



        [Range(1.00, double.MaxValue,ErrorMessage ="Price must be positive")]
        public decimal Price { get; set; }



        [Range(1, double.MaxValue,ErrorMessage = "Quantity is not negative")]
        public int Quantity {  get; set; }


        public DateTime CreatedDate { get; set; } = DateTime.Now;


        public bool IsActive { get; set; } = true;


        [EmailAddress(ErrorMessage = "Enter valid Email Id.")]
        public string? MailId { get; set; }




        public bool IsSelected { get; set; } = false;   


    }
}
