using Microsoft.EntityFrameworkCore;
using NexusApi.Application.Helpers;
using NexusApi.Application.Models;
using NexusApi.Domain.DTOs;
using NexusApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace NexusApi.Application.Extensions
{
    public static class ProjectExtensions
    {
        public static IQueryable<ProjectDTO> ReturnDTO(this IQueryable<Project> items)
        {
            return items.Select(x => new ProjectDTO(x));
        }

        public static IQueryable<ProjectReducedDTO> ReturnReducedDTO(this IQueryable<Project> items)
        {
            return items.Select(x => new ProjectReducedDTO(x));
        }

        public static IQueryable<Project> ApplyFilter(this IQueryable<Project> items, ProjectFilterAndPaginatedModel model)
        {
            if (!string.IsNullOrEmpty(model.Search))
            {
                var fixedSearch = model.Search.ToLower().Replace(" ", "");

                items = items.Where(x => x.Name.ToLower().Replace(" ", "").Contains(fixedSearch) || x.Description.ToLower().Replace(" ","").Contains(fixedSearch));
            }
            return items;
        }

        public static async Task<PaginatedObject> ReturnPaginatedAsync(this IQueryable<Project> items, ProjectFilterAndPaginatedModel model)
        {
            return await items.ReturnDTO().ReturnPaginatedAsync(model);
        }
    }
}
