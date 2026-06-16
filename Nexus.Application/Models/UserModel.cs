using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Models
{
    public class UserModel
    {
    }

    public class UserFilterAndPaginatedModel : PaginatedObjectFilter
    {
        public string? Search { get; set; }
    }
}
