namespace StudentTestingSystem.Services
{
    public interface ITestProgressService
    {
        Task<bool> IsTestPassedAsync(int testId, string userId);
    }
}
