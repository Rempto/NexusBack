using NexusApi.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Services.Ollama
{
    public interface IOllamaService
    {
        Task<TaskSuggestionDTO> InterpretTaskAsync(string userInput);
    }
}
