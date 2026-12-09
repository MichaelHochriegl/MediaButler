using Projects;
using ServiceDiscovery;

var builder = DistributedApplication.CreateBuilder(args);

var mediaRootPath = builder.AddParameter(Descriptors.MediaRootPath);

var databaseServer = builder.AddPostgres(Descriptors.DatabaseServer)
    .WithImageTag(Tags.PostgresTag)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume(Descriptors.DatabaseVolume);

var database = databaseServer.AddDatabase(Descriptors.Database);

var backend = builder.AddDotnetProject(Descriptors.Backend, new Backend().ProjectPath)
    .WithReference(database)
    .WaitFor(database)
    .WithEnvironment("Storage__Locations__media__DisplayName", "Media")
    .WithEnvironment("Storage__Locations__media__RootPath", mediaRootPath);

builder.AddDotnetProject(Descriptors.Frontend, new Frontend().ProjectPath)
    .WithReference(backend)
    .WaitFor(backend);

builder.Build().Run();
