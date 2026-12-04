using Moq;
using Xunit;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.ViewModels;

namespace TaskManager.Tests.ViewModels
{
    /// <summary>
    /// Тесты для <see cref="ProjectTasksViewModel"/>, проверяющие управление Kanban-доской.
    /// </summary>
    public class ProjectTasksViewModelTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly ProjectTasksViewModel _viewModel;
        private readonly Project _project = new() { Id = 1, Name = "Test project" };

        public ProjectTasksViewModelTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _viewModel = new ProjectTasksViewModel(_project, _taskRepositoryMock.Object);
        }

        /// <summary>
        /// Проверяет, что при загрузке задачи корректно распределяются по колонкам.
        /// </summary>
        [Fact]
        public async Task LoadTasksDistributesTasksByStatus()
        {
            var tasks = new List<TaskItem>
            {
                CreateTask(1, TaskItemStatus.Todo),
                CreateTask(2, TaskItemStatus.Todo),
                CreateTask(3, TaskItemStatus.InProgress),
                CreateTask(4, TaskItemStatus.Review),
                CreateTask(5, TaskItemStatus.Completed),
                CreateTask(6, TaskItemStatus.Cancelled)
            };

            _taskRepositoryMock.Setup(repository => repository.GetByProjectIdAsync(_project.Id)).ReturnsAsync(tasks);

            await _viewModel.LoadTasksAsync();

            Assert.Equal(2, _viewModel.TodoCount);
            Assert.Equal(1, _viewModel.InProgressCount);
            Assert.Equal(1, _viewModel.ReviewCount);
            Assert.Equal(1, _viewModel.CompletedCount);
            Assert.Equal(1, _viewModel.CancelledCount);
        }

        /// <summary>
        /// Проверяет успешное изменение статуса задачи и сохранение изменений.
        /// </summary>
        [Fact]
        public async Task ChangeTaskStatusUpdatesStatusAndSaves()
        {
            var task = CreateTask(1, TaskItemStatus.Todo);
            _taskRepositoryMock.Setup(repository => repository.GetByProjectIdAsync(_project.Id)).ReturnsAsync(new List<TaskItem> { task });

            await _viewModel.ChangeTaskStatusAsync(task, TaskItemStatus.InProgress);

            Assert.Equal(TaskItemStatus.InProgress, task.Status);
            _taskRepositoryMock.Verify(repository => repository.Update(task), Times.Once);
            _taskRepositoryMock.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        /// <summary>
        /// Проверяет, что при ошибке сохранения статус задачи откатывается обратно.
        /// </summary>
        [Fact]
        public async Task ChangeTaskStatusWhenSaveFailsRestoresOldStatus()
        {
            var task = CreateTask(1, TaskItemStatus.Todo);
            _taskRepositoryMock.Setup(repository => repository.SaveChangesAsync()).ThrowsAsync(new Exception("DB error"));
            _taskRepositoryMock.Setup(repository => repository.GetByProjectIdAsync(_project.Id)).ReturnsAsync(new List<TaskItem> { task });

            await Assert.ThrowsAsync<Exception>(() => _viewModel.ChangeTaskStatusAsync(task, TaskItemStatus.Completed));

            Assert.Equal(TaskItemStatus.Todo, task.Status);
        }

        /// <summary>
        /// Проверяет, что попытка изменить или удалить задачу из чужого проекта игнорируется.
        /// </summary>
        [Fact]
        public async Task ModifyTaskFromAnotherProjectDoesNothing()
        {
            var foreignTask = CreateTask(1, TaskItemStatus.Todo);
            foreignTask.ProjectId = 999;

            await _viewModel.ChangeTaskStatusAsync(foreignTask, TaskItemStatus.Completed);
            await _viewModel.DeleteTaskAsync(foreignTask);

            _taskRepositoryMock.Verify(repository => repository.Update(It.IsAny<TaskItem>()), Times.Never);
            _taskRepositoryMock.Verify(repository => repository.Delete(It.IsAny<TaskItem>()), Times.Never);
            _taskRepositoryMock.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        /// <summary>
        /// Проверяет успешное удаление задачи и перезагрузку списка.
        /// </summary>
        [Fact]
        public async Task DeleteTaskRemovesTaskAndSaves()
        {
            var task = CreateTask(1, TaskItemStatus.Todo);
            _taskRepositoryMock.Setup(repository => repository.GetByProjectIdAsync(_project.Id)).ReturnsAsync(new List<TaskItem>());

            await _viewModel.DeleteTaskAsync(task);

            _taskRepositoryMock.Verify(repository => repository.Delete(task), Times.Once);
            _taskRepositoryMock.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        private TaskItem CreateTask(int id, TaskItemStatus status) => new() { Id = id, Title = $"Task {id}", Status = status, ProjectId = _project.Id };
    }
}