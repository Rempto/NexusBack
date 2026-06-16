using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Utils.Response
{
    public static class ResponseFactory
    {
        public static ResponseModel CreateOk(string message = "", object? content = null) =>
            new(eResponseStatus.Ok, message, content);

        public static ResponseModel CreateUnauthorized(string message = "") =>
            new(eResponseStatus.Unauthorized, message);

        public static ResponseModel CreateNotFound(string message = "", object? content = null) =>
            new(eResponseStatus.NotFound, message, content);

        public static ResponseModel CreateConflict(string message = "") =>
            new(eResponseStatus.Conflict, message);

        public static ResponseModel CreateError(string message = "", object? content = null) =>
            new(eResponseStatus.Error, message, content);

        public static ResponseModel CreateBadRequest(string message = "") =>
            new(eResponseStatus.BadRequest, message);
    }

}
