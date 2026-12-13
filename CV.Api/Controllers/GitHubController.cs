using CV.Service;
using Microsoft.AspNetCore.Mvc;

namespace CV.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            return Ok(await _gitHubService.GetPortfolio());
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string? name, string? language, string? userName)
        {
            return Ok(await _gitHubService.SearchRepositories(name, language, userName));
        }
    }
}

