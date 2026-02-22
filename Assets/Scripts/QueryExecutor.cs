using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Scripts.ServerIntegration;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class QueryExecutor : MonoBehaviour
{
    public delegate void QueryResultHandler(JArray jsonResponse);
    public event QueryResultHandler OnQueryExecuted;

    private IQueryExecutionApi m_QueryApi;

    private void Awake()
    {
        m_QueryApi = BackendFactory.CreateQueryExecutionApi();
    }

    public void Execute(Query query)
    {
        if (query == null)
        {
            Debug.LogError("Query is NULL, cannot execute.");
            return;
        }

        if (query.fromClause.table == null || string.IsNullOrEmpty(query.fromClause.table.Name))
        {
            Debug.LogError("No table name found in the query, fromClause.table is null or has no name");
            return;
        }

        StartCoroutine(RunQuery(query));
    }

    private IEnumerator RunQuery(Query query)
    {
        QueryDecorator.Enrich(query);

        string sessionKey = UniqueKeyManager.Instance.gameKey;
        if (string.IsNullOrWhiteSpace(sessionKey))
        {
            Debug.LogError("QueryExecutor, no session key, cannot execute query");
            yield break;
        }

    //FIX : maybe query.QueryString is all we need
        string sql;
        try
        {
            sql = query.ToBackendSql(); 
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to build backend SQL: {ex}");
            yield break;
        }

        Task<JArray> task = m_QueryApi.ExecuteAsync(sessionKey, sql);

        while (!task.IsCompleted)
        {
            yield return null;
        }

        if (task.IsFaulted)
        {
            Debug.LogError($"QueryExecutor, backend execution failed, {task.Exception}");
            yield break;
        }

        if (task.IsCanceled)
        {
            Debug.LogWarning("QueryExecutor, backend execution was canceled");
            yield break;
        }

        JArray jsonResponse = task.Result ?? new JArray();

Debug.Log($"[RAW_BACKEND_DATA] Content: {jsonResponse.ToString()}");


        if (jsonResponse.Count == 0)
        {
            Debug.LogWarning("QueryExecutor, backend returned no data");
        }
        else
        {
            Debug.Log($"QueryExecutor, backend returned {jsonResponse.Count} rows");
        }

        OnQueryExecuted?.Invoke(jsonResponse);
    }
}
