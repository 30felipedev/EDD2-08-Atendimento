using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace projAtendimento
{
    internal class Senhas
    {
        private int proximoAtendimento = 1;
        public Queue<Senha> FilaSenhas { get; } = new Queue<Senha>();
        public void gerar() { FilaSenhas.Enqueue(new Senha(proximoAtendimento++)); }
    }

}
