using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Utils.Response
{
    public class ResponseModel
    {
        public int Status { get; }
        public string Message { get; } = string.Empty;
        public object? Content { get; }

        public ResponseModel(eResponseStatus status, string message = "", object? content = null)
        {
            Status = (int)status;
            Message = message;
            Content = content;
        }

        public object? GetResponse() => new { Message, Content };
    }

}
