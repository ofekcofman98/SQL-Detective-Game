using System;
using System.Threading.Tasks;
using Assets.Scripts.ServerIntegration;
using Microsoft.AspNetCore.SignalR.Client;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Newtonsoft.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

public class GameRelayClient : Singleton<GameRelayClient>
{
    private HubConnection _connection;
    private const string RelayHubUrl = "http://localhost:5002/hubs/relay";

    public event Action<ExecutionResultDto> OnResultReceived;

public async Task InitializeRelay(string sessionKey)
    {
        if (_connection != null && _connection.State != HubConnectionState.Disconnected) return; 

        _connection = new HubConnectionBuilder()
            .WithUrl(RelayHubUrl)
            .WithAutomaticReconnect()
            .Build();

        _connection.On<ExecutionResultDto>("QueryResult", (result) =>
        {
            Debug.Log($"[SignalR] Result received! Success: {result.Success}");
            OnResultReceived?.Invoke(result);
        });

        try
        {
            await _connection.StartAsync();
            Debug.Log("[SignalR] Connected to Relay Service!");

            await _connection.InvokeAsync("RegisterSession", sessionKey);
            Debug.Log($"[SignalR] Registered session {sessionKey}. Waiting for results...");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SignalR] Connection failed: {ex.Message}");
        }
    }

    protected override async void OnDestroy()
    {
        if (_connection != null)
        {
            await _connection.StopAsync();
            await _connection.DisposeAsync();
        }

        base.OnDestroy();
    }
}

public class ExecutionResultDto
{
    [JsonPropertyName("correlationId")]
    public string CorrelationId { get; set; }
    
    [JsonPropertyName("sessionKey")]
    public string SessionKey { get; set; }
    
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    
    [JsonPropertyName("data")]
    public JsonElement RawData { get; set; } 
    
    [System.Text.Json.Serialization.JsonIgnore]
    public JArray Data 
    { 
        get 
        {
            if (RawData.ValueKind == JsonValueKind.Array)
            {
                return JArray.Parse(RawData.GetRawText());
            }
            return new JArray();
        }
    }
    
    [JsonPropertyName("errorMessage")]
    public string ErrorMessage { get; set; }
}