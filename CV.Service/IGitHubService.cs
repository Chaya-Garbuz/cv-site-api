using System;
using System.Collections.Generic;
using System.Text;
using Octokit;

namespace CV.Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryInfo>> GetPortfolio();
        Task<List<Repository>> SearchRepositories(string? name, string? language, string? userName);
    }
}

