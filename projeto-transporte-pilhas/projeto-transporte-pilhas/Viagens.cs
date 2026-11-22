using System;
using System.Collections.Generic;
using System.Linq;

namespace projeto_transporte_pilhas
{
    public class Viagens
    {
        private readonly List<Viagem> listaViagens;

        public Viagens()
        {
            listaViagens = new List<Viagem>();
        }

        public IEnumerable<Viagem> Todas
        {
            get { return listaViagens; }
        }

        public void CadastrarViagem(Viagem viagem)
        {
            if (viagem == null)
            {
                throw new ArgumentNullException("viagem");
            }

            listaViagens.Add(viagem);
        }

        public IEnumerable<Viagem> Filtrar(string origem, string destino)
        {
            return listaViagens.Where(viagem =>
                string.Equals(viagem.Origem, origem, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(viagem.Destino, destino, StringComparison.OrdinalIgnoreCase));
        }

        public int Quantidade(string origem, string destino)
        {
            return Filtrar(origem, destino).Count();
        }

        public int TotalPassageiros(string origem, string destino)
        {
            return Filtrar(origem, destino).Sum(viagem => viagem.QuantidadePassageiros);
        }

        public void Limpar()
        {
            listaViagens.Clear();
        }
    }
}
