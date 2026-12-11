using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Dto
{
    public class TootajaDto
    {
        public int Id { get; set; }
        public string Nimi { get; set; }
        public string Kasutaja { get; set; }
        public string Roll   { get; set; }
        public string UserName { get; set; }
        public bool IsAdmin { get; set; }



    }
}