using PedidoUpdate.Propiedades;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PedidoUpdate.Utils
{
    // Nodo del trie inverso
    public class ReverseTrieNode
    {
        public Dictionary<char, ReverseTrieNode> Children { get; } = new Dictionary<char, ReverseTrieNode>();
        public short? Coordenada { get; set; } = null;
    }

    // Trie inverso
    public class ReverseTrie
    {
        private readonly ReverseTrieNode root = new ReverseTrieNode();

        public void Insert(string tld, short coordenada)
        {
            var node = root;

            for (int i = tld.Length - 1; i >= 0; i--)
            {
                char c = tld[i];

                if (!node.Children.TryGetValue(c, out var next))
                {
                    next = new ReverseTrieNode();
                    node.Children[c] = next;
                }

                node = next;
            }

            node.Coordenada = coordenada;
        }

        public short? Search(string texto)
        {
            var node = root;

            for (int i = texto.Length - 1; i >= 0; i--)
            {
                char c = texto[i];

                if (!node.Children.TryGetValue(c, out node))
                    return null;

                if (node.Coordenada.HasValue)
                    return node.Coordenada;
            }

            return null;
        }
    }

    // Clase para manejar países
    public static class PaisHelper
    {
        private static readonly ReverseTrie trie = new ReverseTrie();
        private static bool trieInicializado = false;

        public static void InicializarTrie()
        {
            if (trieInicializado) return;

            foreach (var kvp in PaisesImage.coordenadasPaises)
            {
                trie.Insert(kvp.Key.ToLower(), kvp.Value);
            }

            trieInicializado = true;
        }

        public static void ObtenerPaisPorDominio(string texto)
        {
            InicializarTrie(); 

            short? coord = trie.Search(texto.ToLower());
            if (!coord.HasValue) return;

            switch (coord.Value)
            {
                case 1: AppSettings.AmericaS++; break;
                case 2: AppSettings.AmericaC++; break;
                case 3: AppSettings.Africa++; break;
                case 4: AppSettings.AmericaN++; break;
                case 6: AppSettings.Europa++; break;
                case 7: AppSettings.Oceania++; break;
                case 8: AppSettings.Asia++; break;
            }
        }
    }
}
