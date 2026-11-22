using System;

namespace projeto_transporte_pilhas
{
    public class Viagem
    {
        public int Id { get; private set; }
        public int IdVeiculo { get; private set; }
        public string Origem { get; private set; }
        public string Destino { get; private set; }
        public int QuantidadePassageiros { get; private set; }

        public Viagem(int id, int idVeiculo, string origem, string destino, int quantidadePassageiros)
        {
            if (id <= 0 || idVeiculo <= 0)
            {
                throw new ArgumentException("Os IDs da viagem e do veículo devem ser maiores que zero.");
            }

            if (string.IsNullOrWhiteSpace(origem) || string.IsNullOrWhiteSpace(destino))
            {
                throw new ArgumentException("A origem e o destino são obrigatórios.");
            }

            if (quantidadePassageiros <= 0)
            {
                throw new ArgumentException("A quantidade de passageiros deve ser maior que zero.");
            }

            Id = id;
            IdVeiculo = idVeiculo;
            Origem = origem;
            Destino = destino;
            QuantidadePassageiros = quantidadePassageiros;
        }
    }
}
