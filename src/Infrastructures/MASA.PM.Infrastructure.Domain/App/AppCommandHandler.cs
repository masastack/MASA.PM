// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace MASA.PM.Infrastructure.Domain.App;

internal class AppCommandHandler
{
    private readonly IAppRepository _appRepository;
    private readonly IProjectRepository _projectRepository;

    public AppCommandHandler(IAppRepository appRepository, IProjectRepository projectRepository)
    {
        _appRepository = appRepository;
        _projectRepository = projectRepository;
    }

    [EventHandler]
    public async Task AddAppAsync(AddAppCommand command)
    {
        var appModel = command.AppModel;
        var envClusterProjects = await _projectRepository
            .GetEnvironmentClusterProjectsById(
                appModel.EnvironmentClusterInfos.Select(c => c.EnvironmentClusterId), appModel.ProjectId);

        await _appRepository.IsExistedApp(
            appModel.Name, appModel.Identity, envClusterProjects.Select(e => e.Id).ToList());

        var app = new Shared.Entities.App
        {
            Name = appModel.Name,
            Type = appModel.Type,
            ServiceType = appModel.ServiceType,
            Identity = appModel.Identity,
            Description = appModel.Description,
            RepositoryUrl = appModel.RepositoryUrl?.Trim() ?? "",
            Branch = appModel.Branch?.Trim() ?? "",
            SourceProjectName = appModel.SourceProjectName?.Trim() ?? "",
            SourceEnvironment = appModel.SourceEnvironment?.Trim() ?? ""
        };
        app.ResponsibilityUsers = appModel.ResponsibilityUsers.Select(u => new AppResponsibilityUser
        {
            AppId = app.Id,
            UserId = u
        }).ToList();
        app = await _appRepository.AddAsync(app);

        List<EnvironmentClusterProjectApp> environmentClusterProjectApps = new();
        foreach (var envClusterProject in envClusterProjects)
        {
            var envClusterInfo = appModel.EnvironmentClusterInfos.FirstOrDefault(e => e.EnvironmentClusterId == envClusterProject.EnvironmentClusterId) ?? new();
            environmentClusterProjectApps.Add(new EnvironmentClusterProjectApp
            {
                EnvironmentClusterProjectId = envClusterProject.Id,
                AppId = app.Id,
                AppURL = envClusterInfo.Url,
                AppSwaggerURL = envClusterInfo.SwaggerUrl
            });
        }

        await _appRepository.AddEnvironmentClusterProjectAppsAsync(environmentClusterProjectApps);
    }

    [EventHandler]
    public async Task UpdateAppAsync(UpdateAppCommand command)
    {
        var appModel = command.UpdateAppModel;
        var appEntity = await _appRepository.GetAsync(appModel.Id);

        var envClusterProjects = await _projectRepository
            .GetEnvironmentClusterProjectsById(
                appModel.EnvironmentClusterInfos.Select(c => c.EnvironmentClusterId), appModel.ProjectId);
        if (appEntity.Name != appModel.Name)
        {
            await _appRepository.IsExistedApp(
                appModel.Name, appModel.Identity, envClusterProjects.Select(e => e.Id).ToList(), appModel.Id);
        }

        appEntity.Name = appModel.Name;
        appEntity.Description = appModel.Description;
        appEntity.RepositoryUrl = appModel.RepositoryUrl?.Trim() ?? "";
        appEntity.Branch = appModel.Branch?.Trim() ?? "";
        appEntity.SourceProjectName = appModel.SourceProjectName?.Trim() ?? "";
        appEntity.SourceEnvironment = appModel.SourceEnvironment?.Trim() ?? "";
        await _appRepository.UpdateAsync(appEntity,appModel.ResponsibilityUsers);

        var envClusterProjectApps = await _appRepository.GetEnvironmentClusterProjectAppsByAppId(appModel.Id);
        await _appRepository.RemoveEnvironmentClusterProjectApps(envClusterProjectApps);

        List<EnvironmentClusterProjectApp> environmentClusterProjectApps = new();
        foreach (var envClusterProject in envClusterProjects)
        {
            var envClusterInfo = appModel.EnvironmentClusterInfos.FirstOrDefault(e => e.EnvironmentClusterId == envClusterProject.EnvironmentClusterId) ?? new();
            environmentClusterProjectApps.Add(new EnvironmentClusterProjectApp
            {
                EnvironmentClusterProjectId = envClusterProject.Id,
                AppId = appModel.Id,
                AppURL = envClusterInfo.Url,
                AppSwaggerURL = envClusterInfo.SwaggerUrl
            });
        }

        await _appRepository.AddEnvironmentClusterProjectAppsAsync(environmentClusterProjectApps);
    }

    [EventHandler]
    public async Task RemoveAppAsync(RemoveAppCommand command)
    {
        await _appRepository.RemoveAsync(command.AppId);
    }

}
