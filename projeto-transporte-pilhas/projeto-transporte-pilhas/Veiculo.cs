using System;

namespace projeto_transporte_pilhas
{
    public class Veiculo
    {
        public int Id { get; private set; }
        public int MaximoPassageiros { get; private set; }

        public Veiculo(int id, int maximoPassageiros)
        {
            if (id <= 0)
            {
                throw new ArgumentException("O ID do veículo deve ser maior que zero.");
            }

            if (maximoPassageiros <= 0)
            {
                throw new ArgumentException("A capacidade do veículo deve ser maior que zero.");
            }

            Id = id;
            MaximoPassageiros = maximoPassageiros;
        }
    }
}
