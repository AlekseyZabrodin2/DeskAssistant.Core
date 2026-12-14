using DeskAssistant.Core.Models;

namespace DeskAssistant.Core.Services
{
    public interface ITaskService
    {
        Task<CalendarTaskEntity> AddTaskAsync(CalendarTaskEntity taskEntity);
        Task<List<CalendarTaskEntity>> GetTasksForDateAsync(DateTime date);
        Task<CalendarTaskEntity> GetTaskByIdAsync(string id);
        Task<bool> DeleteTaskAsync(string id);

        Task<List<CalendarTaskEntity>> GetAllTasksAsync();
        Task AddTaskForSelectedDate(CalendarTaskEntity taskEntity);
        Task UpdateTaskAsync(CalendarTaskModel taskEntity, TaskStatusEnum status);
        Task DataBaseEchoAsync();

        Task<bool> DeleteTaskByIdAsync(string id);
        Task<bool> DeleteExpiredTasksAsync(int daysToKeep);
        Task<bool> DeleteCompletedTasksAsync();
    }
}
