using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class PersonApi : IPersonApi
{
    private readonly BackendClient r_Client;
    private const string k_Route = "api/persons";

    public PersonApi(BackendClient client)
    {
        r_Client = client;
    }

    public Task<List<PersonData>> GetAllAsync(CancellationToken ct = default)
    {
        return r_Client.GetJsonAsync<List<PersonData>>(k_Route, ct);
    }
}
