using Microsoft.Extensions.Caching.Memory;
using Octokit;

namespace CV.Service
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _gitHubService;
        private readonly IMemoryCache _cache;

        public CachedGitHubService(IGitHubService gitHubService, IMemoryCache cache)
        {
            _gitHubService = gitHubService;
            _cache = cache;
        }

        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            if (_cache.TryGetValue("portfolio", out List<RepositoryInfo>? portfolio))
                return portfolio!;

            portfolio = await _gitHubService.GetPortfolio();
            _cache.Set("portfolio", portfolio, TimeSpan.FromMinutes(5));
            return portfolio;
        }

        public Task<List<Repository>> SearchRepositories(string? name, string? language, string? userName)
        {
            return _gitHubService.SearchRepositories(name, language, userName);
        }
    }
}
