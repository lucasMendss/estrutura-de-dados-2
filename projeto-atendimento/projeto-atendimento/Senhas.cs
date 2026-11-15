using System.Collections.Generic;

namespace projeto_atendimento
{
    internal class Senhas
    {
        private int proximoAtendimento;
        private readonly Queue<Senha> filaSenhas;

        public Queue<Senha> FilaSenhas => filaSenhas;

        public Senhas()
        {
            filaSenhas = new Queue<Senha>();
            proximoAtendimento = 1;
        }

        public void gerar()
        {
            filaSenhas.Enqueue(new Senha(proximoAtendimento));
            proximoAtendimento++;
        }
    }
}
