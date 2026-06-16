using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Utils.Response
{
    public enum eResponseStatus
    {
        Ok = 200,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404,
        Conflict = 409,
        UnprocessableEntity = 422,
        Error = 500,
        BadRequest = 400
    }
}
