using SpaceTodo.Contracts.Constants;
using SpaceTodo.Contracts.Models.TodoItems;

using System.Net.Http.Json;

namespace SpaceTodo.Client.Clients;

public class TodoItemClient : ITodoItemClient
{
    private readonly HttpClient _httpClient;

    public TodoItemClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<TodoItemDto>> List(CancellationToken cancellationToken = default)
    {
        var endpoint = ApiEndpointConstants.EndpointBuilder(ApiEndpointConstants.TodoItems.ControllerPath, ApiEndpointConstants.TodoItems.List);
        var result = await _httpClient.GetFromJsonAsync<IEnumerable<TodoItemDto>>(endpoint, cancellationToken: cancellationToken);
        return result ?? [];
    }
    public async Task<IEnumerable<TodoItemDto>> Get(Guid todoItemId, CancellationToken cancellationToken = default)
    {
        var endpoint = ApiEndpointConstants.EndpointBuilder(ApiEndpointConstants.TodoItems.ControllerPath, ApiEndpointConstants.TodoItems.GetUrl(todoItemId));
        var result = await _httpClient.GetFromJsonAsync<IEnumerable<TodoItemDto>>(endpoint, cancellationToken: cancellationToken);
        return result ?? [];
    }

    public async Task<bool> Complete(Guid todoItemId, CancellationToken cancellationToken = default)
    {
        var endpoint = ApiEndpointConstants.EndpointBuilder(ApiEndpointConstants.TodoItems.ControllerPath, ApiEndpointConstants.TodoItems.CompleteUrl(todoItemId));
        var response = await _httpClient.PatchAsync(endpoint, content: null, cancellationToken: cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> Create(TodoItemCreateOrUpdateDto todoItem, CancellationToken cancellationToken = default)
    {
        var endpoint = ApiEndpointConstants.EndpointBuilder(ApiEndpointConstants.TodoItems.ControllerPath, ApiEndpointConstants.TodoItems.Create);
        var response = await _httpClient.PostAsJsonAsync(endpoint, todoItem, cancellationToken: cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> Update(Guid todoItemId, TodoItemCreateOrUpdateDto todoItem, CancellationToken cancellationToken = default)
    {
        var endpoint = ApiEndpointConstants.EndpointBuilder(ApiEndpointConstants.TodoItems.ControllerPath, ApiEndpointConstants.TodoItems.UpdateUrl(todoItemId));
        var response = await _httpClient.PutAsJsonAsync(endpoint, todoItem, cancellationToken: cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> Delete(Guid todoItemId, CancellationToken cancellationToken = default)
    {
        var endpoint = ApiEndpointConstants.EndpointBuilder(ApiEndpointConstants.TodoItems.ControllerPath, ApiEndpointConstants.TodoItems.DeleteUrl(todoItemId));
        var response = await _httpClient.DeleteAsync(endpoint, cancellationToken: cancellationToken);
        return response.IsSuccessStatusCode;
    }
}
