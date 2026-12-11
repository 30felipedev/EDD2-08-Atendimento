using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace projAtendimento
{
    internal class Guiche
    {
        public int Id { get; private set; }
        public Queue<Senha> Atendimentos { get; } = new Queue<Senha>();
        public Guiche() : this(0) { }
        public Guiche(int id) { Id = id; }
        public bool chamar(Queue<Senha> filaSenhas)
        {
            if (filaSenhas.Count == 0) return false;
            Senha s = filaSenhas.Dequeue(); s.atender(); Atendimentos.Enqueue(s); return true;
        }
        public override string ToString() { return "Guichê " + Id; }
    }

}
