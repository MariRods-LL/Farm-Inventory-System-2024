using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class Mdl

    {
        public class User {
            public String Name {  get; set; }
            public String Password {  get; set; }
            public String Email { get; set; }
            public String Endereco { get; set; }
            public String DataNasc { get; set; }
        }
        public class product
        {
            public String Id { get; set; }
            public String Name { get; set; }
            public String Description { get; set; }
            public String Price { get; set; }
            public String ProductId { get; set; } = String.Empty;
            
        }
        public class product_user {
            public String Name { get; set; }
            public String Name_Product { get; set; }
        
        }
    }
}
