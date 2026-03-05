using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AlberoDidattico
{

    class Program
    {
        static void Main(string[] args)
        {
            // Creiamo un file di test al volo se non esiste
            string fileName = "albero.txt";
            CreazioneFileEsempio(fileName);

            // LOGICA DI CARICAMENTO
            TreeNode root = CaricaAlberoDaFile(fileName);

            // LOGICA DI VISUALIZZAZIONE (DFS)
            if (root != null)
            {
                Console.WriteLine("=== Visualizzazione DFS dell'Albero ===");
                StampaDFS(root, 0);
            }
            else
            {
                Console.WriteLine("Errore nel caricamento del file.");
            }

            Console.WriteLine("\nPremi un tasto per uscire...");
            Console.ReadKey();
        }

        // Metodo di Parsing (Usa uno Stack per gestire la gerarchia dei trattini)
        static TreeNode CaricaAlberoDaFile(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            if (lines.Length == 0) return null;

            // La prima riga è sempre la radice (es. 'A') 
            TreeNode root = new TreeNode(lines[0].Trim());

            // Lo stack memorizza il nodo e il suo livello di profondità
            var stack = new Stack<(TreeNode Node, int Level)>();
            stack.Push((root, 0));

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                // Conta i trattini per determinare la profondità 
                int level = line.TakeWhile(c => c == '-').Count();
                string name = line.TrimStart('-').Trim();

                TreeNode newNode = new TreeNode(name);

                // DFS Logic: Se il livello è <= al precedente, risaliamo lo stack
                while (stack.Count > 0 && stack.Peek().Level >= level)
                {
                    stack.Pop();
                }

                // Aggiungiamo il nuovo nodo come figlio del nodo in cima allo stack
                if (stack.Count > 0)
                {
                    stack.Peek().Node.Nodes.Add(newNode);
                }

                stack.Push((newNode, level));
            }

            return root;
        }

        // Metodo di Stampa Ricorsiva (DFS Pre-Order)
        static void StampaDFS(TreeNode nodo, int livello)
        {
            // Indentazione visiva: 4 spazi per livello con un piccolo connettore
            string indent = new string(' ', livello * 4);
            string connector = livello > 0 ? "|-- " : "";

            Console.WriteLine($"{indent}{connector}{nodo.Name}");

            foreach (var figlio in nodo.Nodes)
            {
                StampaDFS(figlio, livello + 1);
            }
        }

        // Utility per creare il file basato sul tuo input
        static void CreazioneFileEsempio(string path)
        {
            string contenuto = "A\n-B\n--C\n---E\n-F\n--G\n---H\n-I";
            File.WriteAllText(path, contenuto);
        }
    }
}