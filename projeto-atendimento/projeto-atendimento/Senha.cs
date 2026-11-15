using System;

namespace projeto_atendimento
{
    internal class Senha
    {
        private readonly int id;
        private readonly DateTime dataGerac;
        private readonly DateTime horaGerac;
        private DateTime dataAtend;
        private DateTime horaAtend;

        public int Id => id;
        public DateTime DataGerac => dataGerac;
        public DateTime HoraGerac => horaGerac;
        public DateTime DataAtend => dataAtend;
        public DateTime HoraAtend => horaAtend;

        public Senha(int id)
        {
            this.id = id;
            dataGerac = DateTime.Today;
            horaGerac = DateTime.Now;
        }

        public void registrarAtendimento()
        {
            dataAtend = DateTime.Today;
            horaAtend = DateTime.Now;
        }

        public string dadosParciais()
        {
            return id + "-" + dataGerac + "-" + horaGerac;
        }

        public string dadosCompletos()
        {
            return id + "-" + dataGerac + "-" + horaGerac + "-" + dataAtend + "-" + horaAtend;
        }
    }
}
