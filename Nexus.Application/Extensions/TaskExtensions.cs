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
    public static class TaskExtensions
    {
        public static IQueryable<TaskDTO> ReturnDTO(this IQueryable<Domain.Entities.Task> items)
        {
            return items.Select(x => new TaskDTO(x));
        }

        public static IQueryable<Domain.Entities.Task> ApplyFilter(this IQueryable<Domain.Entities.Task> items, TaskFilterAndPaginatedModel model)
        {
            if (!string.IsNullOrEmpty(model.Search))
            {
                var fixedSearch = model.Search.ToLower().Replace(" ", "");

                items = items.Where(x => x.Title.ToLower().Replace(" ", "").Contains(fixedSearch) || x.Description.ToLower().Replace(" ", "").Contains(fixedSearch));
            }

            items = model.ProjectId != null ? items.Where(x => x.ProjectId == model.ProjectId) : items;

            items = model.Status != null ? items.Where(x => x.Status == model.Status) : items;

            return items;
        }

        public static async Task<PaginatedObject> ReturnPaginatedAsync(this IQueryable<Domain.Entities.Task> items, TaskFilterAndPaginatedModel model)
        {
            var query = items.ReturnDTO();
            return await query.ReturnPaginatedAsync(model);
        }
    }
}
