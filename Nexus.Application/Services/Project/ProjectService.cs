using Microsoft.EntityFrameworkCore;
using NexusApi.Application.Extensions;
using NexusApi.Application.Helpers;
using NexusApi.Application.Models;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;
using NexusApi.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Services.Project
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _db;
        public ProjectService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ResponseModel> CreateAsync(ProjectManageDTO dto)
        {
            try
            {
                var countAllProjects = await _db.Projects.Where(x => x.UserId == dto.UserId).CountAsync();
                if (countAllProjects > 20) return ResponseFactory.CreateError("Você atingiu o limite de projetos criados.");

                var entity = dto.BuildToEntity();

                await _db.AddAsync(entity);
                await _db.SaveChangesAsync();

                return ResponseFactory.CreateOk("Projeto criado com sucesso!");
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> EditAsync(ProjectManageDTO dto)
        {
            try
            {

                var findEntity = await _db.Projects.Where(x => x.Id == dto.Id).FirstOrDefaultAsync();
                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar o projeto");


                findEntity.DueDate = dto.DueDate;
                findEntity.Status = dto.Status;
                findEntity.Description = dto.Description;
                findEntity.Color = dto.Color;
                findEntity.Name = dto.Name;
                findEntity.UserId = dto.UserId;
                findEntity.UpdatedAt = DateTime.Now;

                _db.Update(findEntity);
                await _db.SaveChangesAsync();

                return ResponseFactory.CreateOk("Projeto editado com sucesso!");
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetAllAsync()
        {
            try
            {
                var findAll = await _db.Projects.ReturnDTO().ToListAsync();

                return ResponseFactory.CreateOk("Projetos encontrados:", findAll);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetAllReducedAsync(string userId)
        {
            try
            {
                var findUser = await _db.Users.Where(x => x.Id == userId).FirstOrDefaultAsync();

                var entities = new List<ProjectReducedDTO>();


                if (findUser.Type == Domain.Entities.User.eUserType.Admin)
                {
                    entities = await _db.Projects.ReturnReducedDTO().ToListAsync();
                }
                else
                {
                    entities = await _db.Projects.Where(x =>x.UserId == userId).ReturnReducedDTO().ToListAsync();

                }

                return ResponseFactory.CreateOk("Projetos encontrados:", entities);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> DeleteAsync(Guid id)
        {
            try
            {
                var findEntity = await _db.Projects.Where(x => x.Id == id).FirstOrDefaultAsync();

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar o projeto");

                _db.Remove(findEntity);
                await _db.SaveChangesAsync();

                return ResponseFactory.CreateOk("Projeto deletado com sucesso!");
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetOneAsync(Guid id)
        {
            try
            {
                var findEntity = await _db.Projects.Where(x => x.Id == id).ReturnDTO().FirstOrDefaultAsync();

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar o projeto");


                return ResponseFactory.CreateOk("Projeto encontrado com sucesso!", findEntity);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetByNameAsync(string name)
        {
            try
            {
                var fixedString = name.ToLower().Replace(" ", "");
                var findEntity = await _db.Projects.Where(x => x.Name.ToLower().Replace(" ","").Contains(fixedString)).ReturnDTO().FirstOrDefaultAsync();

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar o projeto");


                return ResponseFactory.CreateOk("Buscado com sucesso!",findEntity.Id);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetFilteredAndPaginatedAsync(ProjectFilterAndPaginatedModel model)
        {
            try
            {
                var findEntity = await _db.Projects.Include(x =>x.User).OrderBy(x => x.Name).ApplyFilter(model).ReturnReducedDTO().ReturnPaginatedAsync(model);

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar o projeto");

                return ResponseFactory.CreateOk("Projetos encontrados:", findEntity);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }
    }
}
