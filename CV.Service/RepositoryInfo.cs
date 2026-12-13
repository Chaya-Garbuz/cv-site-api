using System;
using System.Collections.Generic;
using System.Text;

namespace CV.Service
{
    public class RepositoryInfo
    {
        public string? Name { get; set; }
        public List<string>? Languages { get; set; }
        public DateTimeOffset? LastCommit { get; set; }
        public int Stars { get; set; }
        public int PullRequests { get; set; }
        public string? HomePage { get; set; }
    }
}

