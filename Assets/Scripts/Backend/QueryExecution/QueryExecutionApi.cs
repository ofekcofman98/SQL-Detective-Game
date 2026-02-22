using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class QueryExecutionApi : IQueryExecutionApi
{
    private readonly BackendClient r_Client;
    private const string k_Route = "api/query/execute";

    public QueryExecutionApi(BackendClient client)
    {
        r_Client = client;
    }

    public Task<JArray> ExecuteAsync(string sessionKey, string sql, CancellationToken ct = default)
    {
        QueryExecutionRequestDto payload = new QueryExecutionRequestDto
        {
            Key = sessionKey,
            Sql = sql
        };

        return r_Client.PostJsonAsync<JArray, QueryExecutionRequestDto>(k_Route, payload, ct);
    }
}