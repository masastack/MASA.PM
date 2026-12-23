// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace MASA.PM.Contracts.Admin.Dto
{
    public class AppDto : BaseDto
    {
        public int ProjectId { get; set; }

        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Identity { get; set; } = "";

        public string Description { get; set; } = "";

        public AppTypes Type { get; set; }

        public ServiceTypes ServiceType { get; set; }

        public string Url { get; set; } = "";

        public string SwaggerUrl { get; set; } = "";

        /// <summary>
        /// Effective repository url: the app's own value, or the project's when the app has none
        /// </summary>
        public string RepositoryUrl { get; set; } = "";

        /// <summary>
        /// Effective branch: the app's own value, or the project's when the app has none
        /// </summary>
        public string Branch { get; set; } = "";

        /// <summary>
        /// True when the app has no repository url configured and <see cref="RepositoryUrl"/> comes from the project
        /// </summary>
        public bool RepositoryUrlInherited { get; set; }

        /// <summary>
        /// True when the app has no branch configured and <see cref="Branch"/> comes from the project
        /// </summary>
        public bool BranchInherited { get; set; }

        public string SourceProjectName { get; set; } = "";

        public string SourceEnvironment { get; set; } = "";

        public List<Guid>? ResponsibilityUserIds { get; set; } = new();

        public List<EnvironmentClusterDto> EnvironmentClusters { get; set; } = new();
    }
}
