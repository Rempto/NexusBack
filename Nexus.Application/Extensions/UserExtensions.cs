using NexusApi.Application.Helpers;
using NexusApi.Application.Models;
using NexusApi.Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Extensions
{
    public static class UserExtensions
    {
        public static IQueryable<UserDTO> ReturnDTO(this IQueryable<Domain.Entities.User> items)
        {
            return items.Select(x => new UserDTO(x));
        }

        public static IQueryable<UserReducedDTO> ReturnReducedDTO(this IQueryable<Domain.Entities.User> items)
        {
            return items.Select(x => new UserReducedDTO(x));
        }

        public static IQueryable<Domain.Entities.User> ApplyFilter(this IQueryable<Domain.Entities.User> items, UserFilterAndPaginatedModel model)
        {
            if (!string.IsNullOrEmpty(model.Search))
            {
                var fixedSearch = model.Search.ToLower().Replace(" ", "");

                items = items.Where(x => x.FirstName.ToLower().Replace(" ", "").Contains(fixedSearch));
            }
            return items;
        }

        public static async Task<PaginatedObject> ReturnPaginatedAsync(this IQueryable<Domain.Entities.User> items, UserFilterAndPaginatedModel model)
        {
            var query = items.ReturnDTO();
            return await query.ReturnPaginatedAsync(model);
        }
    }
}
