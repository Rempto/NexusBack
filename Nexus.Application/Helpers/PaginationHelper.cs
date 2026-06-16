using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NexusApi.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Helpers
{
    public static class PaginationHelper
    {
        public async static Task<PaginatedObject> ReturnPaginatedAsync<T>(this IQueryable<T> items, PaginatedObjectFilter model)
        {
            model.Page = model.Page <= 0 ? 1 : model.Page;
            model.PageSize = model.PageSize <= 0 ? 1 : model.PageSize;
            Pager pager = new Pager(items.Count(), model.Page, model.PageSize);

            return new PaginatedObject(data: await items.Skip((pager.CurrentPage - 1) * pager.PageSize).Take(pager.PageSize).ToListAsync(), pager: pager);
        }
    }
}
