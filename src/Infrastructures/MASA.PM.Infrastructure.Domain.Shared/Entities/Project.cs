// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace MASA.PM.Infrastructure.Domain.Shared.Entities;

[Table("Projects")]
public class Project : FullAggregateRoot<int, Guid>
{
    [Comment("Identity")]
    [Required(ErrorMessage = "Project identity is required")]   
    [StringLength(100, MinimumLength = 2, ErrorMessage = "App identity length range is [2-100]")]
    public string Identity { get; set; } = "";

    [Comment("LabelCode")]
    public string LabelCode { get; set; } = "";

    [Comment("Name")]
    [Required(ErrorMessage = "Project name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "System name length range is [2-100]")]
    public string Name { get; set; } = "";

    [Comment("Description")]    
    [StringLength(255, MinimumLength = 0, ErrorMessage = "Description length range is [0-255]")]
    public string Description { get; set; } = "";

    /// <summary>
    /// Source code repository url, apps under this project use it when they have no repository configured
    /// </summary>
    [Comment("RepositoryUrl")]
    [StringLength(500, MinimumLength = 0, ErrorMessage = "Repository url length range is [0-500]")]
    public string RepositoryUrl { get; set; } = "";

    /// <summary>
    /// Source code branch, default main
    /// </summary>
    [Comment("Branch")]
    [StringLength(100, MinimumLength = 0, ErrorMessage = "Branch length range is [0-100]")]
    public string Branch { get; set; } = DefaultBranch;

    public const string DefaultBranch = "main";

    public void SetCreatorAndModifier(Guid userId)
    {
        Creator = userId;
        Modifier = userId;
    }
}
