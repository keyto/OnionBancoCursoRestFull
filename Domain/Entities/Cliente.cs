//https://www.youtube.com/watch?v=De0lv9T9e2U
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Cliente : AuditableBaseEntity
    {
       
        public String? Nombre{ get; set; }
        public String? Apellidos { get; set; }
        public DateTime FechaNacimiento{ get; set; }

        public String? Telefono { get; set; }
        public String? Email { get; set; }
        public String? Direccion { get; set; }

        // Propiedad public Edad se calcula a partir de la FechaNacimiento
        private int _edad;                
        public int Edad 
        { 
            get 
            {
                if (this._edad <=0)
                {
                    this._edad = new DateTime(DateTime.Now.Subtract(this.FechaNacimiento).Ticks).Year - 1;
                }

                return this._edad;
            }

            set { 
                this._edad = value;
            }
            
        }
    }
}
