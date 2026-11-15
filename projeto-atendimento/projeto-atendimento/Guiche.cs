using System.Collections.Generic;

namespace projeto_atendimento
{
    internal class Guiche
    {
        private readonly int id;
        private readonly Queue<Senha> atendimentos;

        public int Id => id;
        public Queue<Senha> Atendimentos => atendimentos;

        public Guiche()
        {
            atendimentos = new Queue<Senha>();
            id = 0;
        }

        public Guiche(int id)
        {
            atendimentos = new Queue<Senha>();
            this.id = id;
        }

        public bool chamar(Queue<Senha> filaSenhas)
        {
            if (filaSenhas == null || filaSenhas.Count == 0)
            {
                return false;
            }

            Senha senha = filaSenhas.Dequeue();
            senha.registrarAtendimento();
            atendimentos.Enqueue(senha);
            return true;
        }
    }
}
