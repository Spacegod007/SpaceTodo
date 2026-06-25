using SpaceTodo.AppHost.Shared;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServerPassword = builder.AddParameter("SqlServerPassword", secret: true);

var sqlServer = builder.AddSqlServer(AspireInfrastructureConstants.SqlServerResource, sqlServerPassword)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();

var sqlDatabase = sqlServer.AddDatabase(AspireInfrastructureConstants.SqlDatabaseResource);

var migrationRunner = builder.AddProject<Projects.SpaceTodo_MigrationRunner>(AspireInfrastructureConstants.MigrationRunnerResource)
    .WithReference(sqlDatabase)
    .WaitFor(sqlDatabase)
    .WithParentRelationship(sqlServer);

var api = builder.AddProject<Projects.SpaceTodo_Presentation>(AspireInfrastructureConstants.ApiResource)
    .WithReference(sqlDatabase)
    .WaitFor(sqlDatabase)
    .WaitForCompletion(migrationRunner)
    .WithExternalHttpEndpoints();

builder.AddProject<Projects.SpaceTodo_Frontend>(AspireInfrastructureConstants.FrontendResource)
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
