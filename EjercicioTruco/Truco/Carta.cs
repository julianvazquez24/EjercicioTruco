using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioTruco.Truco
{
    public class Carta
    {
        public int Numero { get; set; }
        public string Palo { get; set; } = string.Empty;


        public Carta(int numero, string palo)
        {
            Numero = numero;
            Palo = palo;
        }
    }
}