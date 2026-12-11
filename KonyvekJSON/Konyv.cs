using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;

namespace KonyvekJSON
{
    public class Kiado
    {

        public string nev {  get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }
    }
  
    public class Konyv
    {

        public string cim { get; set;  }
        public List<String> szerzok {  get; set; }
        public int oldalszam { get; set; }
        public List<String> kategoriak { get; set; }
        public int ar {  get; set; }
        public bool elkeszult { get; set; }


        public Konyv(string cim, List<string> szerzok, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }

    }
}
