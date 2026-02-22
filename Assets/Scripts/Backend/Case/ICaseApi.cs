using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public interface ICaseApi 
{
    Task<CaseDto> GetCaseAsync(string caseId, CancellationToken ct = default);
}