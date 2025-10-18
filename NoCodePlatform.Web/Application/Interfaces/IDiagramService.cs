using NoCodePlatform.Web.Application.DTOs;

namespace NoCodePlatform.Web.Application.Interfaces
{
    /// <summary>
    /// Diagram (Veritabanı Şema) işlemleri için servis arayüzü
    /// </summary>
    public interface IDiagramService
    {
        /// <summary>
        /// Diagram'ı veritabanına kaydeder
        /// </summary>
        Task<DiagramDto> SaveDiagramAsync(SaveDiagramDto dto);
        
        /// <summary>
        /// Projeye ait diagram'ı yükler
        /// </summary>
        Task<DiagramDto?> GetDiagramByProjectIdAsync(int projectId);
        
        /// <summary>
        /// Diagram'ı siler
        /// </summary>
        Task<bool> DeleteDiagramAsync(int diagramId);
    }
}

