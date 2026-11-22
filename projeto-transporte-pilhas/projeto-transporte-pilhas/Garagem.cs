using System;
using System.Collections.Generic;
using System.Linq;

namespace projeto_transporte_pilhas
{
    public class Garagem
    {
        private readonly Stack<Veiculo> pilhaVeiculos;

        public int Id { get; private set; }
        public string Local { get; private set; }
        public int QtdeVeiculos
        {
            get { return pilhaVeiculos.Count; }
        }
        public IEnumerable<Veiculo> Veiculos
        {
            get { return pilhaVeiculos; }
        }

        public Garagem(int id, string local)
        {
            if (id <= 0)
            {
                throw new ArgumentException("O ID da garagem deve ser maior que zero.");
            }

            if (string.IsNullOrWhiteSpace(local))
            {
                throw new ArgumentException("O local da garagem é obrigatório.");
            }

            Id = id;
            Local = local.Trim();
            pilhaVeiculos = new Stack<Veiculo>();
        }

        public void EmpilharVeiculo(Veiculo veiculo)
        {
            if (veiculo == null)
            {
                throw new ArgumentNullException("veiculo");
            }

            pilhaVeiculos.Push(veiculo);
        }

        public Veiculo DesempilharVeiculo()
        {
            if (pilhaVeiculos.Count == 0)
            {
                return null;
            }

            return pilhaVeiculos.Pop();
        }

        public Veiculo ConsultarTopo()
        {
            if (pilhaVeiculos.Count == 0)
            {
                return null;
            }

            return pilhaVeiculos.Peek();
        }

        public List<Veiculo> RetirarTodosOsVeiculos()
        {
            var veiculos = new List<Veiculo>();

            while (pilhaVeiculos.Count > 0)
            {
                veiculos.Add(pilhaVeiculos.Pop());
            }

            return veiculos;
        }

        public int PotencialDeTransporte()
        {
            return pilhaVeiculos.Sum(veiculo => veiculo.MaximoPassageiros);
        }
    }
}
