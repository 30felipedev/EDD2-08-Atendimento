using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace projAtendimento
{
    internal class Senha
    {
        private int id;
        private DateTime dataGerac, horaGerac, dataAtend, horaAtend;
        public Senha(int id) { this.id = id; dataGerac = horaGerac = DateTime.Now; }
        public void atender() { dataAtend = horaAtend = DateTime.Now; }
        public string dadosParciais() { return id + "-" + dataGerac.ToString("dd/MM/yyyy") + "-" + horaGerac.ToString("HH:mm:ss"); }
        public string dadosCompletos() { return dadosParciais() + "-" + dataAtend.ToString("dd/MM/yyyy") + "-" + horaAtend.ToString("HH:mm:ss"); }
    }

}
