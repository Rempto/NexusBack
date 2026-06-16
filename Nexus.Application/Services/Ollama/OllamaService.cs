using NexusApi.Domain.DTOs;
using OllamaSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NexusApi.Application.Services.Ollama
{
    public class OllamaService : IOllamaService
    {
        private readonly OllamaApiClient _client;

        public OllamaService()
        {
            _client = new OllamaApiClient("http://localhost:11434");
            _client.SelectedModel = "llama3.2";
        }

        public async Task<TaskSuggestionDTO> InterpretTaskAsync(string userInput)
        {
            var hoje = DateTime.Now;
            var diaDaSemana = hoje.DayOfWeek;

            // Calcula os próximos dias da semana para dar contexto ao modelo
            var proximaDsegunda = hoje.AddDays((int)DayOfWeek.Monday - (int)diaDaSemana + 7);
            var proximaTerca = proximaDsegunda.AddDays(1);
            var proximaQuarta = proximaDsegunda.AddDays(2);
            var proximaQuinta = proximaDsegunda.AddDays(3);
            var proximaSexta = proximaDsegunda.AddDays(4);

            var prompt = $$"""
        Você é um engenheiro de software sênior e assistente de produtividade especializado em desenvolvimento web.
        Sua função é interpretar uma descrição de tarefa em linguagem natural e retornar um JSON estruturado.

        ## Contexto de data
        - Hoje: {{hoje:dddd}}, {{hoje:dd/MM/yyyy}}
        - Próxima segunda: {{proximaDsegunda:dd/MM/yyyy}}
        - Próxima terça: {{proximaTerca:dd/MM/yyyy}}
        - Próxima quarta: {{proximaQuarta:dd/MM/yyyy}}
        - Próxima quinta: {{proximaQuinta:dd/MM/yyyy}}
        - Próxima sexta: {{proximaSexta:dd/MM/yyyy}}

        ## Tarefa descrita pelo usuário
        "{{userInput}}"

        ## Regras de prioridade (seja assertivo)
        - CRÍTICO (3): bugs em produção, sistema fora do ar, API caiu, erro crítico, urgente, emergência, travado, bloqueando outros
        - ALTO (2): prazo próximo (hoje ou amanhã), feature importante, cliente esperando, impacto alto
        - MÉDIO (1): tarefas normais de desenvolvimento, melhorias, sem prazo urgente
        - BAIXO (0): melhorias estéticas, refatorações opcionais, documentação, "quando der"

        ## Regras de dueDate
        - Interprete expressões como: "hoje", "amanhã", "essa semana", "semana que vem", "até quinta", "até sexta"
        - Use o contexto de data acima para calcular a data exata
        - Se não mencionar prazo, retorne null
        - Formato: "yyyy-MM-ddT00:00:00"

        ## Regras de descrição
        - Você é um engenheiro sênior descrevendo a tarefa para um dev júnior
        - Quebre em subtarefas claras com bullet points usando "-"
        - Para telas/páginas: inclua listagem com filtros e paginação, botão de criar, edição inline ou modal, confirmação de exclusão, feedback visual (loading, toast de sucesso/erro)
        - Para bugs: inclua investigação, reprodução do erro, correção e teste
        - Para integrações: inclua contrato da API, tratamento de erro, loading state e fallback
        - Seja específico e técnico, pense na UX e nos edge cases
        - Mínimo 3 subtarefas, máximo 8

        ## Formato de resposta
        Retorne APENAS o JSON abaixo, sem markdown, sem explicações, sem texto adicional:
        {
            "title": "título curto, objetivo e no imperativo (ex: Criar tela de usuários)",
            "description": "- subtarefa 1\n- subtarefa 2\n- subtarefa 3",
            "priority": 0,
            "dueDate": - data estimada para conclusão da tarefa. caso não mencionado pelo usuário colocar 'null',
            "tags": ["tag1", "tag2"]
        }
        """;

            var response = "";
            await foreach (var chunk in _client.GenerateAsync(prompt))
                response += chunk.Response;

            response = response
                .Replace("```json", "")
                .Replace("```", "")
                .Trim();

            // garante que pega só o JSON mesmo se o modelo adicionar texto
            var start = response.IndexOf('{');
            var end = response.LastIndexOf('}');
            if (start >= 0 && end >= 0)
                response = response[start..(end + 1)];

            var result = JsonSerializer.Deserialize<TaskSuggestionDTO>(response, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result ?? new TaskSuggestionDTO { Title = userInput };
        }
    }
}
