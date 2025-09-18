using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace MicroprojetoSprint
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public bool Concluida { get; set; }
    }

    public static class TaskStorage
    {
        private static string filePath = "tarefas.json";

        public static List<TaskItem> CarregarTarefas()
        {
            if (!File.Exists(filePath))
                return new List<TaskItem>();
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }

        public static void SalvarTarefas(List<TaskItem> tarefas)
        {
            string json = JsonSerializer.Serialize(tarefas, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }
}
