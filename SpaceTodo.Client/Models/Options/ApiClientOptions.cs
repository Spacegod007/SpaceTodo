namespace SpaceTodo.Client.Models.Options;

public class ApiClientOptions
{
    public string BaseAddress { get; set; } = string.Empty;
    public Uri BaseAddressUri => new(BaseAddress);
    //public Uri BaseAddressUri(string basePath) => new($"{BaseAddress.TrimEnd('/')}/{basePath.Trim('/')}/");
}
