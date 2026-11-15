using System;
using System.Linq;
using System.Windows.Forms;

namespace projeto_atendimento
{
    public partial class Form1 : Form
    {
        private readonly Senhas senhas;
        private readonly Guiches guiches;

        public Form1()
        {
            InitializeComponent();

            senhas = new Senhas();
            guiches = new Guiches();

            btnGerarSenha.Click += BtnGerarSenha_Click;
            btnAdicionarGuiche.Click += BtnAdicionarGuiche_Click;
            btnAtender.Click += BtnAtender_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lbSenhasGeradas.Items.Clear();
            lbSenhasAtendidas.Items.Clear();
            AtualizarTela();
        }

        private void BtnGerarSenha_Click(object sender, EventArgs e)
        {
            senhas.gerar();
            AtualizarTela();
        }

        private void BtnAdicionarGuiche_Click(object sender, EventArgs e)
        {
            int novoId = guiches.ListaGuiches.Count + 1;
            guiches.adicionar(new Guiche(novoId));
            AtualizarTela();
        }

        private void BtnAtender_Click(object sender, EventArgs e)
        {
            int idGuiche = (int)nupGuiche.Value;
            Guiche guiche = guiches.obterPorId(idGuiche);

            if (guiche == null)
            {
                MessageBox.Show("O guichê informado não existe.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (senhas.FilaSenhas.Count == 0)
            {
                MessageBox.Show("Não há senhas aguardando atendimento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool atendeu = guiche.chamar(senhas.FilaSenhas);
            if (atendeu)
            {
                Senha senhaAtendida = guiche.Atendimentos.Last();
                lbSenhasAtendidas.Items.Add(senhaAtendida.Id + " (G" + guiche.Id + ")");
                AtualizarTela();
            }
        }

        private void AtualizarTela()
        {
            lbSenhasGeradas.Items.Clear();
            foreach (Senha senha in senhas.FilaSenhas)
            {
                lbSenhasGeradas.Items.Add(senha.Id);
            }

            label1.Text = "Aguardando (" + senhas.FilaSenhas.Count + ")";
            label2.Text = "Atendidas (" + guiches.ListaGuiches.Sum(g => g.Atendimentos.Count) + ")";
            label4.Text = "Guichês operando: " + guiches.ListaGuiches.Count;
        }
    }
}
