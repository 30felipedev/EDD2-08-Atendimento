using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace projAtendimento
{
    internal class Form1 : Form
    {
        private Senhas senhas = new Senhas();
        private Guiches guiches = new Guiches();
        private NumericUpDown quantidade = new NumericUpDown();
        private ComboBox guiche = new ComboBox();
        private ListBox espera = new ListBox(), historico = new ListBox();
        public Form1()
        {
            Text = "Central de atendimento"; ClientSize = new Size(810, 440); AutoScroll = true;
            Button gerar = new Button { Parent = this, Text = "Gerar senha", Left = 16, Top = 15, Width = 118, Height = 32 };
            gerar.Click += gerarSenha;
            quantidade.Parent = this; quantidade.SetBounds(158, 20, 64, 26); quantidade.Minimum = 1;
            Button adicionar = new Button { Parent = this, Text = "Adicionar guichês", Left = 232, Top = 15, Width = 150, Height = 32 };
            adicionar.Click += adicionarGuiche;
            guiche.Parent = this; guiche.SetBounds(405, 19, 160, 28); guiche.DropDownStyle = ComboBoxStyle.DropDownList; guiche.SelectedIndexChanged += listar;
            Button chamar = new Button { Parent = this, Left = 578, Top = 15, Text = "Chamar próxima", Width = 200, Height = 32 };
            chamar.Click += chamarSenha;
            new Label { Parent = this, Text = "Senhas em espera", Left = 16, Top = 70, Width = 240 };
            new Label { Parent = this, Text = "Atendimentos do guichê selecionado", Left = 300, Top = 70, Width = 420 };
            espera.Parent = this; espera.SetBounds(16, 95, 270, 330);
            historico.Parent = this; historico.SetBounds(300, 95, 490, 330);
        }
        private void gerarSenha(object sender, EventArgs e) { senhas.gerar(); listar(sender, e); }
        private void adicionarGuiche(object sender, EventArgs e)
        {
            for (int i = 0; i < quantidade.Value; i++)
            {
                Guiche g = new Guiche(guiches.ListaGuiches.Count + 1); guiches.adicionar(g); guiche.Items.Add(g);
            }
            guiche.SelectedIndex = guiche.Items.Count - 1;
        }
        private void chamarSenha(object sender, EventArgs e)
        {
            Guiche g = (Guiche)guiche.SelectedItem;
            if (g == null) MessageBox.Show("Cadastre um guichê.");
            else if (!g.chamar(senhas.FilaSenhas)) MessageBox.Show("Fila vazia.");
            listar(sender, e);
        }
        private void listar(object sender, EventArgs e)
        {
            espera.Items.Clear(); historico.Items.Clear();
            foreach (Senha s in senhas.FilaSenhas) espera.Items.Add(s.dadosParciais());
            Guiche g = (Guiche)guiche.SelectedItem;
            if (g != null) foreach (Senha s in g.Atendimentos) historico.Items.Add(s.dadosCompletos());
        }
    }

}
