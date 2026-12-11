using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace projAtendimento
{
    internal class Guiches
    {
        public List<Guiche> ListaGuiches { get; } = new List<Guiche>();
        public void adicionar(Guiche guiche) { if (!ListaGuiches.Any(g => g.Id == guiche.Id)) ListaGuiches.Add(guiche); }
    }

}
