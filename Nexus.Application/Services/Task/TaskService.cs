using Discord;
using Microsoft.EntityFrameworkCore;
using NexusApi.Application.Extensions;
using NexusApi.Application.Helpers;
using NexusApi.Application.Models;
using NexusApi.Application.RabbitMQ.Events;
using NexusApi.Application.RabbitMQ.Messaging;
using NexusApi.Application.Utils.Response;
using NexusApi.Domain.DTOs;
using NexusApi.Domain.Entities;
using NexusApi.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusApi.Application.Services.Task
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;
        private readonly EventPublisher _publisher;
        public TaskService(AppDbContext db, EventPublisher publisher)
        {
            _db = db;
            _publisher = publisher;
        }

        public async Task<ResponseModel> CreateAsync(TaskManageDTO dto, string userId)
        {
            try
            {
                var entity = dto.BuildToEntity();

                await _db.AddAsync(entity);
                await _db.SaveChangesAsync();

                var evento = new TaskCreatedEvent
                {
                    TaskId = entity.Id,
                    Title = entity.Title,
                    UserId= userId,
                    CreatedAt = DateTime.UtcNow
                };
                
                
                await _publisher.Publish(evento);

                return ResponseFactory.CreateOk("Tarefa Criada com sucesso!");
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> EditAsync(TaskManageDTO dto)
        {
            try
            {

                var findEntity = await _db.Tasks.Where(x => x.Id == dto.Id).FirstOrDefaultAsync();
                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar o tarefa");

                findEntity.Title = dto.Title;
                findEntity.Description = dto.Description;
                findEntity.Status = dto.Status;
                findEntity.Priority = dto.Priority;
                findEntity.DueDate = dto.DueDate;
                findEntity.UserId = dto.UserId;
                findEntity.ProjectId = dto.ProjectId;
                findEntity.Tags = dto.Tags != null ? dto.Tags.Select(x => x.BuildToEntity()).ToList() : null;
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

        public async Task<ResponseModel> GetAllAsync()
        {
            try
            {
                var findAll = await _db.Tasks.ToListAsync();

                return ResponseFactory.CreateOk("Tarefas encontradas:", findAll);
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
                var findEntity = await _db.Tasks.Where(x => x.Id == id).FirstOrDefaultAsync();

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

        public async Task<ResponseModel> GetOneAsync(Guid id)
        {
            try
            {
                var findEntity = await _db.Tasks.Where(x => x.Id == id).Include(x =>x.User).ReturnDTO().FirstOrDefaultAsync();

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar a tarefa");


                return ResponseFactory.CreateOk("Tarefa deletada com sucesso!", findEntity);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> GetFilteredAndPaginatedAsync(TaskFilterAndPaginatedModel model)
        {
            try
            {
                var findEntity = await _db.Tasks.OrderBy(x => x.CreatedAt).ApplyFilter(model).ReturnPaginatedAsync(model);

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar a tarefa");

                return ResponseFactory.CreateOk("Tarefas encontradas:", findEntity);
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }

        public async Task<ResponseModel> UpdateStatusAsync(UpdateStatusModel model,string userId)
        {
            try
            {
                var findEntity = await _db.Tasks.Where(x =>x.Id == model.Id).FirstOrDefaultAsync();

                if (findEntity == null) return ResponseFactory.CreateNotFound("Não foi possível encontrar a tarefa");

                findEntity.Status = model.Status;

                _db.Update(findEntity);
                await _db.SaveChangesAsync();

                var evento = new TaskCreatedEvent
                {
                    TaskId = findEntity.Id,
                    Title = findEntity.Title,
                    UserId= userId,
                    CreatedAt = DateTime.UtcNow
                };

                await _publisher.Publish(evento);


                return ResponseFactory.CreateOk("Status atualizado com sucesso");
            }
            catch (Exception ex)
            {
                return ResponseFactory.CreateError(ex.Message, ex);
            }
        }
        
    }
}
