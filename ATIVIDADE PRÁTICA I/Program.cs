using System;
using System.Collections.Generic;
using System.Linq;

namespace ATIVIDADE_PRÁTICA_I
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> nomes = new List<string>();
            List<string> gruposMusculares = new List<string>();
            List<double> cargas = new List<double>();
            List<int> repeticoes = new List<int>();

            int opcao;

            do
            {
                Console.WriteLine("===== MENU =====");
                Console.WriteLine("1 - Adicionar exercício");
                Console.WriteLine("2 - Listar exercícios");
                Console.WriteLine("3 - Buscar exercício por nome");
                Console.WriteLine("4 - Filtrar por grupo muscular");
                Console.WriteLine("5 - Calcular carga total do treino");
                Console.WriteLine("6 - Exibir exercício mais pesado");
                Console.WriteLine("7 - Remover exercício");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                int.TryParse(Console.ReadLine(), out opcao);

                switch (opcao)
                {
                    case 1:
                        AdicionarExercicio(nomes, gruposMusculares, cargas, repeticoes);
                        break;

                    case 2:
                        ListarExercicios(nomes, gruposMusculares, cargas, repeticoes);
                        break;

                    case 3:
                        BuscarExercicioPorNome(nomes, gruposMusculares, cargas, repeticoes);
                        break;

                    case 4:
                        FiltrarPorGrupoMuscular(nomes, gruposMusculares);
                        break;

                    case 5:
                        CalcularCargaTotal(cargas);
                        break;

                    case 6:
                        ExibirExercicioMaisPesado(nomes, cargas);
                        break;

                    case 7:
                        RemoverExercicio(nomes, gruposMusculares, cargas, repeticoes);
                        break;

                    case 0:
                        Console.WriteLine("Encerrando o sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                Console.WriteLine();

            } while (opcao != 0);
        }

        static void AdicionarExercicio(
            List<string> nomes,
            List<string> gruposMusculares,
            List<double> cargas,
            List<int> repeticoes)
        {
            Console.WriteLine("\n=== ADICIONAR EXERCÍCIO ===");

            string nome;
            do
            {
                Console.Write("Nome do exercício: ");
                nome = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nome))
                {
                    Console.WriteLine("O nome não pode ser vazio.");
                }

            } while (string.IsNullOrWhiteSpace(nome));

            string grupo;
            do
            {
                Console.Write("Grupo muscular: ");
                grupo = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(grupo))
                {
                    Console.WriteLine("O grupo muscular não pode ser vazio.");
                }

            } while (string.IsNullOrWhiteSpace(grupo));

            double carga;
            while (true)
            {
                Console.Write("Carga (kg): ");
                string entradaCarga = Console.ReadLine();

                if (double.TryParse(entradaCarga, out carga) && carga >= 0)
                {
                    break;
                }

                Console.WriteLine("Carga inválida. Digite um número maior ou igual a 0.");
            }

            int repeticao;
            while (true)
            {
                Console.Write("Repetições: ");
                string entradaRepeticao = Console.ReadLine();

                if (int.TryParse(entradaRepeticao, out repeticao) && repeticao >= 1)
                {
                    break;
                }

                Console.WriteLine("Repetições inválidas. Digite um número inteiro maior ou igual a 1.");
            }

            nomes.Add(nome);
            gruposMusculares.Add(grupo);
            cargas.Add(carga);
            repeticoes.Add(repeticao);

            Console.WriteLine("Exercício cadastrado com sucesso.");
        }

        static void ListarExercicios(
            List<string> nomes,
            List<string> gruposMusculares,
            List<double> cargas,
            List<int> repeticoes)
        {
            Console.WriteLine("\n=== LISTA DE EXERCÍCIOS ===");

            if (nomes.Count == 0)
            {
                Console.WriteLine("Nenhum exercício cadastrado.");
                return;
            }

            for (int i = 0; i < nomes.Count; i++)
            {
                Console.WriteLine($"{nomes[i]} - {gruposMusculares[i]} - {cargas[i]} kg - {repeticoes[i]} repetições");
            }
        }

        static void BuscarExercicioPorNome(
            List<string> nomes,
            List<string> gruposMusculares,
            List<double> cargas,
            List<int> repeticoes)
        {
            Console.WriteLine("\n=== BUSCAR EXERCÍCIO POR NOME ===");

            if (nomes.Count == 0)
            {
                Console.WriteLine("Nenhum exercício cadastrado.");
                return;
            }

            Console.Write("Digite o nome do exercício: ");
            string nomeBusca = Console.ReadLine();

            int indice = nomes.FindIndex(n => n.Equals(nomeBusca, StringComparison.OrdinalIgnoreCase));

            if (indice == -1)
            {
                Console.WriteLine("Exercício não encontrado.");
                return;
            }

            Console.WriteLine($"Nome: {nomes[indice]}");
            Console.WriteLine($"Grupo muscular: {gruposMusculares[indice]}");
            Console.WriteLine($"Carga: {cargas[indice]} kg");
            Console.WriteLine($"Repetições: {repeticoes[indice]}");
        }

        static void FiltrarPorGrupoMuscular(
            List<string> nomes,
            List<string> gruposMusculares)
        {
            Console.WriteLine("\n=== FILTRAR EXERCÍCIOS POR GRUPO MUSCULAR ===");

            if (nomes.Count == 0)
            {
                Console.WriteLine("Nenhum exercício cadastrado.");
                return;
            }

            Console.Write("Digite o grupo muscular: ");
            string grupoBusca = Console.ReadLine();

            var exerciciosFiltrados = nomes
                .Where((nome, indice) => gruposMusculares[indice].Equals(grupoBusca, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (exerciciosFiltrados.Count == 0)
            {
                Console.WriteLine("Nenhum exercício encontrado para esse grupo muscular.");
                return;
            }

            Console.WriteLine("Exercícios encontrados:");
            foreach (var exercicio in exerciciosFiltrados)
            {
                Console.WriteLine(exercicio);
            }
        }

        static void CalcularCargaTotal(List<double> cargas)
        {
            Console.WriteLine("\n=== CARGA TOTAL DO TREINO ===");

            if (cargas.Count == 0)
            {
                Console.WriteLine("Nenhum exercício cadastrado.");
                return;
            }

            double cargaTotal = cargas.Sum();

            Console.WriteLine($"Carga total do treino: {cargaTotal} kg");
        }

        static void ExibirExercicioMaisPesado(
            List<string> nomes,
            List<double> cargas)
        {
            Console.WriteLine("\n=== EXERCÍCIO MAIS PESADO ===");

            if (nomes.Count == 0)
            {
                Console.WriteLine("Nenhum exercício cadastrado.");
                return;
            }

            double maiorCarga = cargas.Max();
            int indice = cargas.IndexOf(maiorCarga);

            Console.WriteLine($"Exercício mais pesado: {nomes[indice]}");
            Console.WriteLine($"Carga: {cargas[indice]} kg");
        }

        static void RemoverExercicio(
            List<string> nomes,
            List<string> gruposMusculares,
            List<double> cargas,
            List<int> repeticoes)
        {
            Console.WriteLine("\n=== REMOVER EXERCÍCIO ===");

            if (nomes.Count == 0)
            {
                Console.WriteLine("Nenhum exercício cadastrado.");
                return;
            }

            Console.Write("Digite o nome do exercício a remover: ");
            string nomeRemover = Console.ReadLine();

            int indice = nomes.FindIndex(n => n.Equals(nomeRemover, StringComparison.OrdinalIgnoreCase));

            if (indice == -1)
            {
                Console.WriteLine("Exercício não encontrado.");
                return;
            }

            nomes.RemoveAt(indice);
            gruposMusculares.RemoveAt(indice);
            cargas.RemoveAt(indice);
            repeticoes.RemoveAt(indice);

            Console.WriteLine("Exercício removido com sucesso.");
        }
    }
}