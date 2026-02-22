using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public interface IPersonApi
{
    Task<List<PersonData>> GetAllAsync(CancellationToken ct = default);
}
