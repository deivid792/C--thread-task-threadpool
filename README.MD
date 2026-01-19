# C# Concurrency Benchmark 
## Thread vs Task vs ThreadPool

---

## 📌 Descrição
Aplicação console desenvolvida em C# com o objetivo de comparar diferentes modelos de concorrência — `Thread`, `Task` e `ThreadPool` — sob múltiplos níveis de carga.

O foco é analisar trade-offs de desempenho e consumo de recursos, auxiliando decisões técnicas em aplicações back-end.

---

## 🎯 Objetivo
Avaliar, de forma prática, o comportamento de diferentes abordagens de concorrência em relação a:
- Tempo de execução
- Uso aproximado de memória
- Uso aproximado de CPU
- Escalabilidade conforme o número de tarefas aumenta

---

## ⚙️ Cenários Testados
Os testes são executados automaticamente com diferentes volumes de carga:

- 10 tarefas  
- 20 tarefas  
- 50 tarefas  
- 100 tarefas  

Para cada cenário, são comparadas as seguintes abordagens:
- Thread explícita (`Thread`)
- Task (`Task`)
- ThreadPool (`ThreadPool`)

---

## 📊 Métricas Coletadas
Durante a execução, a aplicação coleta e exibe:
- Tempo total de execução (ms)
- Uso aproximado de memória
- Uso aproximado de CPU
- Comparação visual dos resultados no console

---

## 🧠 Principais Observações
- Threads oferecem maior controle, porém maior custo de gerenciamento.
- Tasks abstraem o uso de threads e são mais eficientes para a maioria dos cenários.
- ThreadPool reduz overhead ao reutilizar threads.
- Diferenças tornam-se mais evidentes conforme a carga aumenta.

---

## ▶️ Como Executar

### Pré-requisitos
- .NET SDK instalado

### Execução
```bash
dotnet run
