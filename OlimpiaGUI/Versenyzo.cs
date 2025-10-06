using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OlimpiaGUI
{
    internal class Versenyzo(int ev, string nev, string orszag, string sportag, int helyezes)
    {
        public int Ev { get; set; } = ev;
        public string Nev { get; set; } = nev;
        public string Orszag { get; set; } = orszag;
        public string Sportag { get; set; } = sportag;
        public int Helyezes { get; set; } = helyezes;
    }
}
