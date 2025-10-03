using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.NewFolder
{
    public class Genero
    {
        //[Key]
        public int id { get; set; }
        public string descripcion { get; set; }
    }
}
