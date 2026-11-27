using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Dto
{
    public class LepingListDto
    {
        public int Id { get; set; }
        public string Too { get; set; }
        public decimal Makse { get; set; }
        public string Kirjeldus { get; set; }
        public decimal Grandtotal { get; set; }

        public IList<AutoListDto> Items { get; set; }


        public LepingListDto()
        {
            Items = new List<AutoListDto>();
        }
    }
}
