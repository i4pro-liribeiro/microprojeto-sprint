// microprojeto-sprint - Aplicativo CLI de Lista de Tarefas
// Refatorado para melhor legibilidade e modularização
using System;
using System.Collections.Generic;
using MicroprojetoSprint;

namespace MicroprojetoSprint
{
    class Program
    {
        static void Main(string[] args)
        {
            ConsoleHelper.WriteColor("Bem-vindo ao microprojeto-sprint: Lista de Tarefas CLI!", ConsoleColor.Cyan);
            if (args.Length == 0)
            {
                ConsoleHelper.WriteColor("Comandos disponíveis: add <descrição>, list, done <id>, remove <id>", ConsoleColor.Yellow);
                return;
            }

            var tarefas = TaskStorage.CarregarTarefas();
            string comando = args[0].ToLower();

            switch (comando)
            {
                case "add":
                    AdicionarTarefa(args, tarefas);
                    break;
                case "list":
                    ListarTarefas(tarefas);
                    break;
                case "done":
                    MarcarComoConcluida(args, tarefas);
                    break;
                case "remove":
                    RemoverTarefa(args, tarefas);
                    break;
                default:
                    ConsoleHelper.WriteColor("Comando não reconhecido. Use: add, list, done, remove", ConsoleColor.Red);
                    break;
            }
        }

        static void AdicionarTarefa(string[] args, List<TaskItem> tarefas)
        {
            if (args.Length < 2)
            {
                ConsoleHelper.WriteColor("Uso: add <descrição da tarefa>", ConsoleColor.Red);
                return;
            }
            string descricao = string.Join(" ", args, 1, args.Length - 1);
            if (string.IsNullOrWhiteSpace(descricao))
            {
                ConsoleHelper.WriteColor("Descrição da tarefa não pode ser vazia.", ConsoleColor.Red);
                return;
            }
            bool existe = tarefas.Exists(t => t.Descricao.Equals(descricao, StringComparison.OrdinalIgnoreCase));
            if (existe)
            {
                ConsoleHelper.WriteColor($"Aviso: já existe uma tarefa com a descrição '{descricao}'.", ConsoleColor.Red);
                return;
            }
            int novoId = tarefas.Count > 0 ? tarefas[^1].Id + 1 : 1;
            tarefas.Add(new TaskItem { Id = novoId, Descricao = descricao, Concluida = false });
            TaskStorage.SalvarTarefas(tarefas);
            ConsoleHelper.WriteColor($"Tarefa adicionada: {descricao}", ConsoleColor.Green);
        }

        static void ListarTarefas(List<TaskItem> tarefas)
        {
            if (tarefas.Count == 0)
            {
                ConsoleHelper.WriteColor("Nenhuma tarefa encontrada.", ConsoleColor.Yellow);
                return;
            }
            foreach (var t in tarefas)
            {
                string status = t.Concluida ? "[X]" : "[ ]";
                var cor = t.Concluida ? ConsoleColor.Green : ConsoleColor.Yellow;
                ConsoleHelper.WriteColor($"{t.Id}. {status} {t.Descricao}", cor);
            }
        }

        static void MarcarComoConcluida(string[] args, List<TaskItem> tarefas)
        {
            if (args.Length < 2 || !int.TryParse(args[1], out int idDone))
            {
                ConsoleHelper.WriteColor("Uso: done <id da tarefa>", ConsoleColor.Red);
                return;
            }
            var tarefaDone = tarefas.Find(t => t.Id == idDone);
            if (tarefaDone == null)
            {
                ConsoleHelper.WriteColor("Tarefa não encontrada.", ConsoleColor.Red);
                return;
            }
            tarefaDone.Concluida = true;
            TaskStorage.SalvarTarefas(tarefas);
            ConsoleHelper.WriteColor($"Tarefa {idDone} marcada como concluída.", ConsoleColor.Green);
        }

        static void RemoverTarefa(string[] args, List<TaskItem> tarefas)
        {
            if (args.Length < 2 || !int.TryParse(args[1], out int idRemove))
            {
                ConsoleHelper.WriteColor("Uso: remove <id da tarefa>", ConsoleColor.Red);
                return;
            }
            var tarefaRemove = tarefas.Find(t => t.Id == idRemove);
            if (tarefaRemove == null)
            {
                ConsoleHelper.WriteColor("Tarefa não encontrada.", ConsoleColor.Red);
                return;
            }
            tarefas.Remove(tarefaRemove);
            TaskStorage.SalvarTarefas(tarefas);
            ConsoleHelper.WriteColor($"Tarefa {idRemove} removida.", ConsoleColor.Green);
        }
    }
}
