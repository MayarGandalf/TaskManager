using System.Windows;
using Moq;
using Xunit;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.UI.ViewModels;

namespace TaskManager.Tests.ViewModels
{
    /// <summary>
    /// Тесты для <see cref="MainViewModel"/>, проверяющие управление списком проектов.
    /// </summary>
    public class MainViewModelTests
    {
        private const int TestUserId = 1;
        private readonly Mock<IProjectRepository> _projectRepositoryMock;
        private readonly MainViewModel _viewModel;

        public MainViewModelTests()
        {
            _projectRepositoryMock = new Mock<IProjectRepository>();
            _viewModel = new MainViewModel(TestUserId, _projectRepositoryMock.Object);
        }

        /// <summary>
        /// Проверяет, что при загрузке проектов переключается видимость пустого состояния.
        /// </summary>
        [Theory]
        [InlineData(2, Visibility.Collapsed, Visibility.Visible)]
        [InlineData(0, Visibility.Visible, Visibility.Collapsed)]
        public async Task LoadProjectsUpdatesVisibilityBasedOnCount(int projectCount, Visibility expectedEmptyState, Visibility expectedProjectsState)
        {
            var projects = Enumerable.Range(1, projectCount).Select(index => new Project { Id = index, Name = $"Project {index}" }).ToList();
            _projectRepositoryMock.Setup(repository => repository.GetByUserIdAsync(TestUserId)).ReturnsAsync(projects);

            await _viewModel.LoadProjectsAsync();

            Assert.Equal(projectCount, _viewModel.Projects.Count);
            Assert.Equal(expectedEmptyState, _viewModel.EmptyStateVisibility);
            Assert.Equal(expectedProjectsState, _viewModel.ProjectsVisibility);
            Assert.False(_viewModel.IsBusy);
        }

        /// <summary>
        /// Проверяет успешное удаление проекта и обновление состояния UI.
        /// </summary>
        [Fact]
        public async Task DeleteProjectRemovesProjectAndUpdatesVisibility()
        {
            var project = new Project { Id = 1, Name = "Project 1" };
            _viewModel.Projects.Add(project);

            await _viewModel.DeleteProjectAsync(project);

            Assert.Empty(_viewModel.Projects);
            Assert.Equal(Visibility.Visible, _viewModel.EmptyStateVisibility);
            _projectRepositoryMock.Verify(repository => repository.Delete(project), Times.Once);
        }

        /// <summary>
        /// Проверяет, что попытка удалить проект во время другой активной операции выбрасывает исключение.
        /// </summary>
        [Fact]
        public async Task DeleteProjectWhileBusyThrowsInvalidOperationException()
        {
            var loadCompletionSource = new TaskCompletionSource<List<Project>>();
            _projectRepositoryMock.Setup(repository => repository.GetByUserIdAsync(TestUserId)).Returns(loadCompletionSource.Task);

            var loadTask = _viewModel.LoadProjectsAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(() => _viewModel.DeleteProjectAsync(new Project()));

            loadCompletionSource.SetResult(new List<Project>());
            await loadTask;
        }
    }
}