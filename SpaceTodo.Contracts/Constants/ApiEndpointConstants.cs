namespace SpaceTodo.Contracts.Constants;

public static class ApiEndpointConstants
{
    public const string BasePath = $"/api/{_version}";
    private const string _version = "v{version:apiVersion}";

    public static string EndpointBuilder(string controllerPath, string action, int endpointVersion = 1) => $"{controllerPath}/{action}"
        .Replace(_version, $"v{endpointVersion}")
        .TrimEnd('/');

    public static class TodoItems
    {
        public const string ControllerPath = $"{BasePath}/TodoItems";

        public const string List = "";
        
        public const string Create = "";
        
        public const string Get = $"{Parameters._todoItemId}";
        public static string GetUrl(Guid todoItemId) => Get
            .Replace(Parameters._todoItemId, todoItemId.ToString());

        public const string Update = $"{Parameters._todoItemId}";
        public static string UpdateUrl(Guid todoItemId) => Update
            .Replace(Parameters._todoItemId, todoItemId.ToString());

        public const string Delete = $"{Parameters._todoItemId}";
        public static string DeleteUrl(Guid todoItemId) => Delete
            .Replace(Parameters._todoItemId, todoItemId.ToString());

        public const string Complete = $"{Parameters._todoItemId}/Complete";
        public static string CompleteUrl(Guid todoItemId) => Complete
            .Replace(Parameters._todoItemId, todoItemId.ToString());
    }

    private static class Parameters
    {
        internal const string _todoItemId = "{todoItemId}";
    }
}
