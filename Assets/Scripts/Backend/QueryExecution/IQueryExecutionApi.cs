using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

public interface IQueryExecutionApi
{
     Task<JArray> ExecuteAsync(string sessionKey, string sql, CancellationToken ct = default);
}
