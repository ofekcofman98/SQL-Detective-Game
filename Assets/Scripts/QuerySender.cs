using UnityEngine;
using System;
using Assets.Scripts.ServerIntegration;
using System.Threading;


public class QuerySender : MonoBehaviour
{  
    // private IQueryRelayApi m_Api;
    private string sessionKey => UniqueKeyManager.Instance.gameKey;
    public bool IsQuerySent { get; private set; } = false;
    private BackendClient _relayClient;

    private void Awake()
    {
        _relayClient = new BackendClient("http://localhost:5002");
    }
   
    public async void SendQueryToServer(Query query, CancellationToken ct = default)
    {   
        if (query == null)
        {
            Debug.LogError("QuerySender.SendQueryToServer called with null query");
            return;
        }


        if(string.IsNullOrWhiteSpace(sessionKey))
        {
            Debug.LogError("QuerySender.SendQueryToServer called but SessionKey is empty");
            return;
        }

        QueryDecorator.Enrich(query);
        query.PrepareForRelay();

        string sql = query.ToBackendSql();
        string path = $"api/relay/query?key={sessionKey}";
        
        var payload = new { QueryString = sql };

        try
        {
            Debug.Log($"[QuerySender] Sending Query to Relay (5002) via BackendClient: {sql}");
            
            await _relayClient.PostJsonAsync<object, object>(path, payload, ct);
            
            Debug.Log($"[QuerySender] Server acknowledged receipt. Waiting for SignalR to bring the results...");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[QuerySender] Failed to send query: {ex.Message}");
        }
        MarkQueryAsSent();
    }

    public void ResetQuerySendFlag()
    {
        IsQuerySent = false;
    }

    public void MarkQueryAsSent()
    {
        IsQuerySent = true;
    }


}
