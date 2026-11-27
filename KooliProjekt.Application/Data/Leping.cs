using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;



namespace KooliProjekt.Application.Data
{   


    public class Leping
    {
        public int Id { get; set; }

        [Required]

      
        [StringLength(255)]


        public string Too { get; set; }

        public string Title { get; set; }

        public string UserId { get; set; }


        public decimal Makse { get; set; }

        [Required]


        [StringLength(255)]
        public string Kirjeldus { get; set; }

   
        public decimal Grandtotal { get; set; }


        public IList<Auto> Items { get; set; }
        public Leping()
        {
            Items = new List<Auto>();
        }




    }
}
