using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Models
{
    internal class ProjectModels
    {
    }
    public class ProjectFilterAndPaginatedModel : PaginatedObjectFilter
    {
        public string? Search { get; set; }
    }

}
