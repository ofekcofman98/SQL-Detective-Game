using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class CaseApi : ICaseApi
{
    private readonly BackendClient r_Client;
    private const string k_Route = "api/cases";

    public CaseApi(BackendClient i_Client)
    {
        r_Client = i_Client;
    }

    public Task<CaseDto> GetCaseAsync(string caseId, CancellationToken ct = default)
    {
        string path = $"{k_Route}/{caseId}";
        return r_Client.GetJsonAsync<CaseDto>(path, ct);
    }
}
