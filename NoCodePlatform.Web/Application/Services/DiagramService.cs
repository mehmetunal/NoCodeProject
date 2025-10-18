using System.Text.Json;
using NoCodePlatform.Web.Application.DTOs;
using NoCodePlatform.Web.Application.Interfaces;
using NoCodePlatform.Web.Domain.Entities;
using NoCodePlatform.Web.Domain.Interfaces;

namespace NoCodePlatform.Web.Application.Services
{
    /// <summary>
    /// Diagram (Veritabanı Şema) işlemleri için servis
    /// </summary>
    public class DiagramService : IDiagramService
    {
        private readonly IRepository<DatabaseSchema> _schemaRepository;

        public DiagramService(IRepository<DatabaseSchema> schemaRepository)
        {
            _schemaRepository = schemaRepository;
        }

        /// <summary>
        /// Diagram'ı veritabanına kaydeder veya günceller
        /// </summary>
        public async Task<DiagramDto> SaveDiagramAsync(SaveDiagramDto dto)
        {
            // Önce bu projeye ait mevcut bir diagram var mı kontrol et
            var existingSchema = (await _schemaRepository.GetAllAsync())
                .FirstOrDefault(s => s.ProjectId == dto.ProjectId && s.IsActive);

            if (existingSchema != null)
            {
                // Mevcut diagram'ı güncelle
                existingSchema.TablesJson = JsonSerializer.Serialize(dto.Tables);
                existingSchema.ConnectionsJson = JsonSerializer.Serialize(dto.Connections);
                existingSchema.UpdatedDate = DateTime.Now;

                await _schemaRepository.UpdateAsync(existingSchema);

                return new DiagramDto
                {
                    Id = existingSchema.Id,
                    ProjectId = existingSchema.ProjectId,
                    Tables = dto.Tables,
                    Connections = dto.Connections,
                    CreatedDate = existingSchema.CreatedDate,
                    UpdatedDate = existingSchema.UpdatedDate ?? existingSchema.CreatedDate
                };
            }
            else
            {
                // Yeni diagram oluştur
                var newSchema = new DatabaseSchema
                {
                    ProjectId = dto.ProjectId,
                    Name = $"Schema_{dto.ProjectId}",
                    TablesJson = JsonSerializer.Serialize(dto.Tables),
                    ConnectionsJson = JsonSerializer.Serialize(dto.Connections),
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now,
                    IsActive = true
                };

                await _schemaRepository.AddAsync(newSchema);

                return new DiagramDto
                {
                    Id = newSchema.Id,
                    ProjectId = newSchema.ProjectId,
                    Tables = dto.Tables,
                    Connections = dto.Connections,
                    CreatedDate = newSchema.CreatedDate,
                    UpdatedDate = newSchema.UpdatedDate ?? newSchema.CreatedDate
                };
            }
        }

        /// <summary>
        /// Projeye ait diagram'ı yükler
        /// </summary>
        public async Task<DiagramDto?> GetDiagramByProjectIdAsync(int projectId)
        {
            var schema = (await _schemaRepository.GetAllAsync())
                .FirstOrDefault(s => s.ProjectId == projectId && s.IsActive);

            if (schema == null)
                return null;

            // JSON'ları deserialize et
            var tables = string.IsNullOrEmpty(schema.TablesJson)
                ? new List<TableDto>()
                : JsonSerializer.Deserialize<List<TableDto>>(schema.TablesJson) ?? new List<TableDto>();

            var connections = string.IsNullOrEmpty(schema.ConnectionsJson)
                ? new List<ConnectionDto>()
                : JsonSerializer.Deserialize<List<ConnectionDto>>(schema.ConnectionsJson) ?? new List<ConnectionDto>();

            return new DiagramDto
            {
                Id = schema.Id,
                ProjectId = schema.ProjectId,
                Tables = tables,
                Connections = connections,
                CreatedDate = schema.CreatedDate,
                UpdatedDate = schema.UpdatedDate ?? schema.CreatedDate
            };
        }

        /// <summary>
        /// Diagram'ı siler (soft delete)
        /// </summary>
        public async Task<bool> DeleteDiagramAsync(int diagramId)
        {
            var schema = await _schemaRepository.GetByIdAsync(diagramId);
            if (schema == null)
                return false;

            await _schemaRepository.DeleteAsync(diagramId);
            return true;
        }
    }
}

