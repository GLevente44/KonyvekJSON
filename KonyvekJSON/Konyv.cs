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

        public string cim { get; set; }
        public List<string> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<string> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        public string SzerzokSzoveg => szerzok != null ? string.Join(", ", szerzok) : "";
        public string KategoriakSzoveg => kategoriak != null ? string.Join(", ", kategoriak) : "";

        public Konyv() {

        }
        public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }


    }
}
