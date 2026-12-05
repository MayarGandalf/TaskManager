using Moq;
using Xunit;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.Services;
using TaskManager.UI.ViewModels;

namespace TaskManager.Tests.ViewModels
{
    /// <summary>
    /// Тесты для <see cref="TaskEditorViewModel"/>, проверяющие сохранение и валидацию задач.
    /// </summary>
    public class TaskEditorViewModelTests
    {
        private readonly Mock<ITaskRepository> _taskRepositoryMock;
        private readonly ErrorLogger _errorLogger;
        private readonly Project _project = new() { Id = 1, Name = "Test project" };

        public TaskEditorViewModelTests()
        {
            _taskRepositoryMock = new Mock<ITaskRepository>();
            _errorLogger = new ErrorLogger();
        }

        /// <summary>
        /// Проверяет, что некорректные данные (пустое имя или неверный Enum) возвращают ошибку валидации.
        /// </summary>
        [Theory]
        [InlineData("", "Medium", "Todo", "EnterTaskTitle")]
        [InlineData("New task", "Unknown", "Todo", "SelectPriorityAndStatus")]
        [InlineData("New task", "Medium", "Unknown", "SelectPriorityAndStatus")]
        public async Task SaveWithInvalidDataReturnsValidationError(string title, string priority, string status, string expectedKey)
        {
            var viewModel = CreateViewModel();
            viewModel.TaskTitle = title;
            viewModel.SelectedPriority = priority;
            viewModel.SelectedStatus = status;

            var result = await viewModel.SaveAsync();

            Assert.False(result.Success);
            Assert.Equal(expectedKey, result.MessageKey);
            _taskRepositoryMock.Verify(repository => repository.AddAsync(It.IsAny<TaskItem>()), Times.Never);
        }

        /// <summary>
        /// Проверяет успешное создание задачи и конвертацию даты в UTC.
        /// </summary>
        [Fact]
        public async Task SaveWithValidDataCreatesTaskWithUtcDate()
        {
            TaskItem? createdTask = null;
            _taskRepositoryMock.Setup(repository => repository.AddAsync(It.IsAny<TaskItem>())).Callback<TaskItem>(task => createdTask = task);

            var viewModel = CreateViewModel();
            viewModel.TaskTitle = "  New task  ";
            viewModel.TaskDescription = "  Desc  ";
            viewModel.SelectedPriority = "High";
            viewModel.SelectedStatus = "InProgress";
            viewModel.DueDate = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Unspecified);

            var result = await viewModel.SaveAsync();

            Assert.True(result.Success);
            Assert.Equal("TaskCreated", result.MessageKey);
            Assert.NotNull(createdTask);
            Assert.Equal("New task", createdTask.Title);
            Assert.Equal("Desc", createdTask.Description);
            Assert.Equal(TaskPriority.High, createdTask.Priority);
            Assert.Equal(DateTimeKind.Utc, createdTask.DueDate?.Kind);
        }

        /// <summary>
        /// Проверяет, что при редактировании обновляется существующая задача, а не создается новая.
        /// </summary>
        [Fact]
        public async Task SaveWhenEditingUpdatesExistingTask()
        {
            var existingTask = new TaskItem { Id = 10, ProjectId = _project.Id };
            var viewModel = CreateViewModel(existingTask);
            viewModel.TaskTitle = "Updated";

            var result = await viewModel.SaveAsync();

            Assert.True(result.Success);
            Assert.Equal("TaskSaved", result.MessageKey);
            Assert.Equal("Updated", existingTask.Title);
            _taskRepositoryMock.Verify(repository => repository.Update(existingTask), Times.Once);
            _taskRepositoryMock.Verify(repository => repository.AddAsync(It.IsAny<TaskItem>()), Times.Never);
        }

        /// <summary>
        /// Проверяет, что при возникновении исключения возвращается сообщение самого глубокого InnerException.
        /// </summary>
        [Fact]
        public async Task SaveWhenRepositoryThrowsReturnsDeepestErrorMessage()
        {
            var exception = new Exception("Outer error", new InvalidOperationException("Inner error"));
            _taskRepositoryMock.Setup(repository => repository.AddAsync(It.IsAny<TaskItem>())).ThrowsAsync(exception);

            var viewModel = CreateViewModel();
            viewModel.TaskTitle = "New task";

            var result = await viewModel.SaveAsync();

            Assert.False(result.Success);
            Assert.Equal("Inner error", result.ErrorMessage);
        }

        private TaskEditorViewModel CreateViewModel(TaskItem? existingTask = null) => new(_project, _taskRepositoryMock.Object, _errorLogger, existingTask);
    }
}