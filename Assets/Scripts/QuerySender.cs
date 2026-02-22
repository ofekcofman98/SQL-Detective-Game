using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using UnityEngine.Networking;
using NativeWebSocket;
using System.Text;
using System;
using Newtonsoft.Json;
using Assets.Scripts.ServerIntegration;
using System.Threading.Tasks;
using System.Threading;


public class QuerySender : MonoBehaviour
{  
    private IQueryRelayApi m_Api;
    private string sessionKey => UniqueKeyManager.Instance.gameKey;
    public bool IsQuerySent { get; private set; } = false;

    private void Awake()
    {
        m_Api = BackendFactory.CreateQueryRelayApi();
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

        try
        {
            ApiMessageResponse response = await m_Api.SendQuery(sessionKey, query, ct);
            Debug.Log($"📤 Query sent successfully, server said: {response.Message}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"❌ Failed to send query to server: {ex.Message}");
            return;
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
