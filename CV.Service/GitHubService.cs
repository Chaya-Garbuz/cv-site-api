using Microsoft.Extensions.Options;
using Octokit;

namespace CV.Service
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _userName;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _client = new GitHubClient(new ProductHeaderValue("cv-site"));
            _client.Credentials = new Credentials(options.Value.Token);
            _userName = options.Value.UserName;
        }

        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            var repos = await _client.Repository.GetAllForUser(_userName);
            var result = new List<RepositoryInfo>();

            foreach (var repo in repos)
            {
                var languages = await _client.Repository.GetAllLanguages(repo.Id);

                var pullRequests = await _client.PullRequest.GetAllForRepository(
                    repo.Id, new PullRequestRequest { State = ItemStateFilter.All });

                result.Add(new RepositoryInfo
                {
                    Name = repo.Name,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommit = repo.PushedAt,
                    Stars = repo.StargazersCount,
                    PullRequests = pullRequests.Count,
                    HomePage = repo.Homepage
                });
            }

            return result;
        }

        public async Task<List<Repository>> SearchRepositories(string? name, string? language, string? userName)
        {
            var request = string.IsNullOrEmpty(name)
                ? new SearchRepositoriesRequest()
                : new SearchRepositoriesRequest(name);

            if (!string.IsNullOrEmpty(language))
                request.Language = Enum.Parse<Language>(language, true);

            if (!string.IsNullOrEmpty(userName))
                request.User = userName;

            var result = await _client.Search.SearchRepo(request);
            return result.Items.ToList();
        }
    }
}