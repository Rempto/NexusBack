using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Utils.Response
{
    public static class ResponseExtensions
    {
        public static async Task<IActionResult> GetAsyncResult(this Task<ResponseModel> response)
        {
            try
            {
                return GetResult(await response);
            }
            catch (Exception ex)
            {
                return GetResult(ResponseFactory.CreateError(ex.Message));
            }
        }

        public static IActionResult GetResult(this ResponseModel response) => new ObjectResult(response.GetResponse()) { StatusCode = response.Status };
    }
}
