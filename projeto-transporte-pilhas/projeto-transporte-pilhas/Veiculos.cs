using System;
using System.Collections.Generic;
using System.Linq;

namespace projeto_transporte_pilhas
{
    public class Veiculos
    {
        private readonly Stack<Veiculo> pilhaVeiculos;

        public Veiculos()
        {
            pilhaVeiculos = new Stack<Veiculo>();
        }

        public IEnumerable<Veiculo> Todos
        {
            get { return pilhaVeiculos; }
        }

        public void CadastrarVeiculo(Veiculo veiculo)
        {
            if (veiculo == null)
            {
                throw new ArgumentNullException("veiculo");
            }

            if (pilhaVeiculos.Any(item => item.Id == veiculo.Id))
            {
                throw new InvalidOperationException("Já existe um veículo com esse ID.");
            }

            pilhaVeiculos.Push(veiculo);
        }

        public Veiculo ObterPorId(int id)
        {
            return pilhaVeiculos.FirstOrDefault(veiculo => veiculo.Id == id);
        }

        public int ProximoId()
        {
            return pilhaVeiculos.Any() ? pilhaVeiculos.Max(veiculo => veiculo.Id) + 1 : 1;
        }
    }
}
