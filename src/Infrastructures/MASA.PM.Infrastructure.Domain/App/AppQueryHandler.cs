// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace MASA.PM.Infrastructure.Domain.App;

internal class AppQueryHandler
{
    private readonly IAppRepository _appRepository;
    private readonly IProjectRepository _projectRepository;

    public AppQueryHandler(IAppRepository appRepository, IProjectRepository projectRepository)
    {
        _appRepository = appRepository;
        _projectRepository = projectRepository;
    }

    [EventHandler]
    public async Task GetAppAsync(AppQuery query)
    {
        var app = await _appRepository.GetAsync(query.AppId);
        query.Result = new AppDto
        {
            Name = app.Name,
            Description = app.Description,
            RepositoryUrl = app.RepositoryUrl,
            Branch = app.Branch,
            SourceProjectName = app.SourceProjectName,
            SourceEnvironment = app.SourceEnvironment,
            Id = app.Id,
            Identity = app.Identity,
            Type = app.Type,
            ServiceType = app.ServiceType,
            Creator = app.Creator,
            CreationTime = app.CreationTime,
            ModificationTime = app.ModificationTime,
            Modifier = app.Modifier,
            ResponsibilityUserIds = app.ResponsibilityUsers?.Select(m => m.UserId).ToList()
        };

        List<(EnvironmentClusterProjectApp EnvironmentClusterProjectApp,
            int ProjectId,
            string ClusterName,
            string EnvName,
            string EnvColor,
            EnvironmentCluster EnvCluster)>
        appProjectEnvClusters = await _appRepository.GetEnvironmentAndClusterNamesByAppIds(new List<int>() { app.Id });

        await ApplyProjectRepositoryAsync(new[] { (query.Result, PickProjectId(appProjectEnvClusters.Select(c => c.ProjectId))) });

        if (query.IsHaveEnvironmentClusterInfo)
        {
            query.Result.EnvironmentClusters = appProjectEnvClusters.Select(appProjectEnvCluster => new EnvironmentClusterDto
            {
                Id = appProjectEnvCluster.EnvCluster.Id,
                EnvironmentName = appProjectEnvCluster.EnvName,
                EnvironmentColor = appProjectEnvCluster.EnvColor,
                ClusterName = appProjectEnvCluster.ClusterName
            }).ToList();
        }
    }

    [EventHandler]
    public async Task GetAppAsync(AppByIdentityQuery query)
    {
        var app = await _appRepository.GetByIdenityAsync(query.identity);
        query.Result = new AppDto
        {
            Name = app.Name,
            Description = app.Description,
            RepositoryUrl = app.RepositoryUrl,
            Branch = app.Branch,
            SourceProjectName = app.SourceProjectName,
            SourceEnvironment = app.SourceEnvironment,
            Id = app.Id,
            Identity = app.Identity,
            Type = app.Type,
            ServiceType = app.ServiceType,
            Creator = app.Creator,
            CreationTime = app.CreationTime,
            ModificationTime = app.ModificationTime,
            Modifier = app.Modifier,
            ResponsibilityUserIds = app.ResponsibilityUsers?.Select(m => m.UserId).ToList()
        };

        var appProjectEnvClusters = await _appRepository.GetEnvironmentAndClusterNamesByAppIds(new List<int>() { app.Id });
        await ApplyProjectRepositoryAsync(new[] { (query.Result, PickProjectId(appProjectEnvClusters.Select(c => c.ProjectId))) });
    }

    [EventHandler]
    public async Task GetAppListAsync(AppsQuery query)
    {
        if (query.ProjectIds.Any())
        {
            List<Shared.Entities.App> apps = await _appRepository.GetListByProjectIdAsync(query.ProjectIds);
            List<(EnvironmentClusterProjectApp EnvironmentClusterProjectApp,
                 int ProjectId,
                 string ClusterName,
                 string EnvName,
                 string EnvColor,
                 EnvironmentCluster EnvCluster)> appProjectEnvClusters = await _appRepository.GetEnvironmentAndClusterNamesByAppIds(apps.Select(app => app.Id));
            var appEnvironmentClusters = appProjectEnvClusters
                  .Where(appProjectEnvCluster => query.ProjectIds.Contains(appProjectEnvCluster.ProjectId))
                  .Select(appProjectEnvCluster => new AppEnvironmentClusterDto
                  {
                      AppId = appProjectEnvCluster.EnvironmentClusterProjectApp.AppId,
                      ProjectId = appProjectEnvCluster.ProjectId,
                      EnvironmentCluster = new EnvironmentClusterDto
                      {
                          Id = appProjectEnvCluster.EnvCluster.Id,
                          EnvironmentName = appProjectEnvCluster.EnvName,
                          EnvironmentColor = appProjectEnvCluster.EnvColor,
                          ClusterName = appProjectEnvCluster.ClusterName,
                          AppURL = appProjectEnvCluster.EnvironmentClusterProjectApp.AppURL,
                          AppSwaggerURL = appProjectEnvCluster.EnvironmentClusterProjectApp.AppSwaggerURL
                      }
                  }).ToList();

            var environmentClusterGroup = appEnvironmentClusters.GroupBy(c => new { c.ProjectId, c.AppId }).ToList();

            var result = apps.Join(
                    environmentClusterGroup,
                    app => app.Id,
                    environmentCluster => environmentCluster.Key.AppId,
                    (app, environmentClusters) => new { app, environmentClusters });

            query.Result = result.Select(appEnvironmentCluster => new AppDto
            {
                ProjectId = appEnvironmentCluster.environmentClusters.Key.ProjectId,
                Name = appEnvironmentCluster.app.Name,
                Description = appEnvironmentCluster.app.Description,
                RepositoryUrl = appEnvironmentCluster.app.RepositoryUrl,
                Branch = appEnvironmentCluster.app.Branch,
                SourceProjectName = appEnvironmentCluster.app.SourceProjectName,
                SourceEnvironment = appEnvironmentCluster.app.SourceEnvironment,
                Id = appEnvironmentCluster.app.Id,
                Identity = appEnvironmentCluster.app.Identity,
                Type = appEnvironmentCluster.app.Type,
                ServiceType = appEnvironmentCluster.app.ServiceType,
                Creator = appEnvironmentCluster.app.Creator,
                CreationTime = appEnvironmentCluster.app.CreationTime,
                ModificationTime = appEnvironmentCluster.app.ModificationTime,
                Modifier = appEnvironmentCluster.app.Modifier,
                ResponsibilityUserIds = appEnvironmentCluster.app.ResponsibilityUsers?.Select(r => r.UserId).ToList(),
                EnvironmentClusters = appEnvironmentCluster.environmentClusters.Select(envCluster => new EnvironmentClusterDto
                {
                    Id = envCluster.EnvironmentCluster.Id,
                    EnvironmentName = envCluster.EnvironmentCluster.EnvironmentName,
                    EnvironmentColor = envCluster.EnvironmentCluster.EnvironmentColor,
                    ClusterName = envCluster.EnvironmentCluster.ClusterName,
                    AppURL = envCluster.EnvironmentCluster.AppURL,
                    AppSwaggerURL = envCluster.EnvironmentCluster.AppSwaggerURL
                }).ToList()
            }).OrderByDescending(app => app.ModificationTime)
            .ToList();

            await ApplyProjectRepositoryAsync(query.Result.Select(app => (app, app.ProjectId)).ToList());
        }
        else
        {
            List<Shared.Entities.App> apps = await _appRepository.GetListAsync();
            //query.Result = apps.Select(app => new AppDto
            //{
            //    Name = app.Name,
            //    Description = app.Description,
            //    Id = app.Id,
            //    Identity = app.Identity,
            //    Type = app.Type,
            //    ServiceType = app.ServiceType,
            //    Creator = app.Creator,
            //    CreationTime = app.CreationTime,
            //    ModificationTime = app.ModificationTime,
            //    Modifier = app.Modifier,
            //    ResponsibilityUserIds = app.ResponsibilityUsers?.Select(x => x.UserId).ToList()
            //}).OrderByDescending(app => app.ModificationTime)
            //.ToList();

            List<(EnvironmentClusterProjectApp EnvironmentClusterProjectApp,
                  int ProjectId,
                  string ClusterName,
                  string EnvName,
                  string EnvColor,
                  EnvironmentCluster EnvCluster)> appProjectEnvClusters = await _appRepository.GetEnvironmentAndClusterNamesByAppIds(apps.Select(app => app.Id));

            var appEnvironmentClusters = appProjectEnvClusters
                .Select(appProjectEnvCluster => new AppEnvironmentClusterDto
                {
                    AppId = appProjectEnvCluster.EnvironmentClusterProjectApp.AppId,
                    ProjectId = appProjectEnvCluster.ProjectId,
                    EnvironmentCluster = new EnvironmentClusterDto
                    {
                        Id = appProjectEnvCluster.EnvCluster.Id,
                        EnvironmentName = appProjectEnvCluster.EnvName,
                        EnvironmentColor = appProjectEnvCluster.EnvColor,
                        ClusterName = appProjectEnvCluster.ClusterName,
                        AppURL = appProjectEnvCluster.EnvironmentClusterProjectApp.AppURL,
                        AppSwaggerURL = appProjectEnvCluster.EnvironmentClusterProjectApp.AppSwaggerURL
                    }
                }).ToList();

            var environmentClusterGroup = appEnvironmentClusters.GroupBy(c => new { c.ProjectId, c.AppId }).ToList();

            var result = apps.Join(
                    environmentClusterGroup,
                    app => app.Id,
                    environmentCluster => environmentCluster.Key.AppId,
                    (app, environmentClusters) => new { app, environmentClusters });

            query.Result = result.Select(appEnvironmentCluster => new AppDto
            {
                ProjectId = appEnvironmentCluster.environmentClusters.Key.ProjectId,
                Name = appEnvironmentCluster.app.Name,
                Description = appEnvironmentCluster.app.Description,
                RepositoryUrl = appEnvironmentCluster.app.RepositoryUrl,
                Branch = appEnvironmentCluster.app.Branch,
                SourceProjectName = appEnvironmentCluster.app.SourceProjectName,
                SourceEnvironment = appEnvironmentCluster.app.SourceEnvironment,
                Id = appEnvironmentCluster.app.Id,
                Identity = appEnvironmentCluster.app.Identity,
                Type = appEnvironmentCluster.app.Type,
                ServiceType = appEnvironmentCluster.app.ServiceType,
                Creator = appEnvironmentCluster.app.Creator,
                CreationTime = appEnvironmentCluster.app.CreationTime,
                ModificationTime = appEnvironmentCluster.app.ModificationTime,
                Modifier = appEnvironmentCluster.app.Modifier,
                ResponsibilityUserIds = appEnvironmentCluster.app.ResponsibilityUsers?.Select(x => x.UserId).ToList(),
                EnvironmentClusters = appEnvironmentCluster.environmentClusters.Select(envCluster => new EnvironmentClusterDto
                {
                    Id = envCluster.EnvironmentCluster.Id,
                    EnvironmentName = envCluster.EnvironmentCluster.EnvironmentName,
                    EnvironmentColor = envCluster.EnvironmentCluster.EnvironmentColor,
                    ClusterName = envCluster.EnvironmentCluster.ClusterName,
                    AppURL = envCluster.EnvironmentCluster.AppURL,
                    AppSwaggerURL = envCluster.EnvironmentCluster.AppSwaggerURL
                }).ToList()
            }).OrderByDescending(app => app.ModificationTime)
            .ToList();

            await ApplyProjectRepositoryAsync(query.Result.Select(app => (app, app.ProjectId)).ToList());
        }
    }

    [EventHandler]
    public async Task GetAppAsync(AppByTypesQuery query)
    {
        var app = await _appRepository.GetByAppTypesAsync(query.AppTypes.ToList());
        query.Result = app.Select(app => new AppDto
        {
            Name = app.Name,
            Description = app.Description,
            RepositoryUrl = app.RepositoryUrl,
            Branch = app.Branch,
            SourceProjectName = app.SourceProjectName,
            SourceEnvironment = app.SourceEnvironment,
            Id = app.Id,
            Identity = app.Identity,
            Type = app.Type,
            ServiceType = app.ServiceType,
            Creator = app.Creator,
            CreationTime = app.CreationTime,
            ModificationTime = app.ModificationTime,
            Modifier = app.Modifier,
            ResponsibilityUserIds = app.ResponsibilityUsers?.Select(m => m.UserId).ToList()
        }).ToList();

        var appProjectEnvClusters = await _appRepository.GetEnvironmentAndClusterNamesByAppIds(query.Result.Select(a => a.Id));
        var projectIdsByApp = appProjectEnvClusters
            .GroupBy(c => c.EnvironmentClusterProjectApp.AppId)
            .ToDictionary(g => g.Key, g => PickProjectId(g.Select(c => c.ProjectId)));
        await ApplyProjectRepositoryAsync(query.Result.Select(a => (a, projectIdsByApp.GetValueOrDefault(a.Id))).ToList());
    }

    /// <summary>
    /// 一个应用可能关联多个项目（单个应用查询时无法确定是哪个），取 Id 最小的项目；没有关联则返回 0
    /// </summary>
    private static int PickProjectId(IEnumerable<int> projectIds) => projectIds.DefaultIfEmpty(0).Min();

    /// <summary>
    /// 应用未配置源码仓库/分支时，使用所属项目的值。
    /// <see cref="AppDto.RepositoryUrlInherited"/> / <see cref="AppDto.BranchInherited"/> 标记该值是否来自项目（供编辑表单回显用）
    /// </summary>
    private async Task ApplyProjectRepositoryAsync(IReadOnlyCollection<(AppDto App, int ProjectId)> items)
    {
        var projectIds = items.Select(i => i.ProjectId).Where(id => id > 0).Distinct().ToList();
        var projects = new Dictionary<int, Shared.Entities.Project>();
        if (projectIds.Any())
        {
            projects = (await _projectRepository.GetListAsync())
                .Where(p => projectIds.Contains(p.Id))
                .ToDictionary(p => p.Id);
        }

        foreach (var (app, projectId) in items)
        {
            projects.TryGetValue(projectId, out var project);

            app.RepositoryUrlInherited = string.IsNullOrWhiteSpace(app.RepositoryUrl);
            if (app.RepositoryUrlInherited)
            {
                app.RepositoryUrl = project?.RepositoryUrl ?? "";
            }

            app.BranchInherited = string.IsNullOrWhiteSpace(app.Branch);
            if (app.BranchInherited)
            {
                app.Branch = string.IsNullOrWhiteSpace(project?.Branch) ? Shared.Entities.Project.DefaultBranch : project.Branch;
            }
        }
    }
}
