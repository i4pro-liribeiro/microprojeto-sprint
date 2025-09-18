# microprojeto-sprint

Aplicativo CLI de Lista de Tarefas em C# que salva as tarefas em um arquivo JSON.

## Funcionalidades
- **Adicionar tarefa:** Adiciona uma nova tarefa à lista.
- **Listar tarefas:** Exibe todas as tarefas cadastradas, mostrando o status (concluída ou não).
- **Marcar como concluída:** Marca uma tarefa como concluída pelo ID.
- **Remover tarefa:** Remove uma tarefa da lista pelo ID.
- As tarefas são salvas e carregadas automaticamente do arquivo `tarefas.json`.

## Como rodar o projeto
1. Certifique-se de ter o .NET 8.0 SDK instalado.
2. No terminal, navegue até a pasta do projeto.
3. Use os comandos abaixo:

### Adicionar uma tarefa
```
dotnet run --project microprojeto-sprint -- add <descrição da tarefa>
```
Exemplo:
```
dotnet run --project microprojeto-sprint -- add Comprar pão
```

### Listar tarefas
```
dotnet run --project microprojeto-sprint -- list
```

### Marcar tarefa como concluída
```
dotnet run --project microprojeto-sprint -- done <id>
```
Exemplo:
```
dotnet run --project microprojeto-sprint -- done 1
```

### Remover tarefa
```
dotnet run --project microprojeto-sprint -- remove <id>
```
Exemplo:
```
dotnet run --project microprojeto-sprint -- remove 1
```

---

Todas as tarefas são persistidas no arquivo `tarefas.json` na mesma pasta do projeto.
