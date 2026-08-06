using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexusApi.Application.Extensions;
using NexusApi.Application.Models;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;
using NexusApi.Domain.Entities;
using NexusApi.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;
using static NexusApi.Domain.Entities.User;

namespace NexusApi.Application.Services.User
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<Domain.Entities.User> _userManager;
        public UserService(UserManager<Domain.Entities.User> userManager, RoleManager<IdentityRole> roleManager, AppDbContext db)
        {
            _db = db;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<ResponseModel> CreateAsync(UserManageDTO dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.Password)) return ResponseFactory.CreateBadRequest("Você precisa digitar uma senha");
                var entity = dto.BuildToEntity();

                var creationResult = await _userManager.CreateAsync(entity, dto.Password);

                if (!creationResult.Succeeded)
                {
                    var errors = string.Join(", ", creationResult.Errors.Select(e => e.Description));
                    return ResponseFactory.CreateBadRequest(errors);
                }


                return ResponseFactory.CreateOk("Usuário Criado com sucesso!");
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> CreateAdminAsync()
        {
            var user = new Domain.Entities.User
            {
                FirstName = "Admin",
                LastName = "Rempto",
                UserName = "admin@rempto.io",
                Email = "admin@rempto.io",
                Type = eUserType.Admin
            };


            var result = await _userManager.CreateAsync(
                user,
                "@Teste123"
            );


            if (!result.Succeeded)
                return ResponseFactory.CreateError("Ocorreu um erro ao tentar criar",result.Errors);


            return ResponseFactory.CreateOk("Admin criado");
        }

        public async Task<ResponseModel> EditAsync(UserManageDTO dto)
        {
            try
            {

                var findEntity = await _db.Users.Where(x => x.Id == dto.Id).FirstOrDefaultAsync();
                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar o tarefa");

                findEntity.FirstName = dto.FirstName;
                findEntity.LastName = dto.LastName;
                findEntity.UpdatedAt = DateTime.Now;

                _db.Update(findEntity);
                await _db.SaveChangesAsync();

                return ResponseFactory.CreateOk("Tarefa editada com sucesso!");
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetAllReducedAsync()
        {
            try
            {
                var findAll = await _db.Users.ReturnReducedDTO().ToListAsync();

                return ResponseFactory.CreateOk("Tarefas encontradas:", findAll);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> DeleteAsync(string id)
        {
            try
            {
                var findEntity = await _db.Users.Where(x => x.Id == id).FirstOrDefaultAsync();

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar a tarefa");

                _db.Remove(findEntity);
                await _db.SaveChangesAsync();

                return ResponseFactory.CreateOk("Tarefa deletado com sucesso!");
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetOneAsync(string id)
        {
            try
            {
                var findEntity = await _db.Users.Where(x => x.Id == id).ReturnDTO().FirstOrDefaultAsync();

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar a tarefa");


                return ResponseFactory.CreateOk("Tarefa deletada com sucesso!", findEntity);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetFilteredAndPaginatedAsync(UserFilterAndPaginatedModel model)
        {
            try
            {
                var findEntity = await _db.Users.OrderBy(x => x.CreatedAt).ApplyFilter(model).ReturnPaginatedAsync(model);

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar a tarefa");

                return ResponseFactory.CreateOk("Tarefas encontradas:", findEntity);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

    }
}
