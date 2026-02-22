using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class CaseManager : Singleton<CaseManager>
{
    public string CaseId { get; private set; }
    public string VictimId { get; private set; }

    private ICaseApi m_CaseApi;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        m_CaseApi = BackendFactory.CreateCaseApi();
    }

    public async Task LoadCaseData(string i_CaseId)
    {
        CaseId = i_CaseId;

        try
        {
            CaseDto caseDto = await m_CaseApi.GetCaseAsync(i_CaseId);
            if (caseDto == null)
            {
                Debug.LogError($"Failed to load case {i_CaseId}, backend returned null");
                return;
            }

            VictimId = caseDto.VictimId;
            Debug.Log($"Victim ID loaded from backend: {VictimId}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Failed to load case data from backend, {ex}");
        }

        // string url = $"{ServerData.k_SupabaseUrl}/rest/v1/CrimeEvidence?case_id=eq.{caseId}&select=victim_id&apikey={ServerData.k_ApiKey}";
        // UnityWebRequest request = SupabaseUtility.CreateGetRequest(url);
        // var op = request.SendWebRequest();
        // while (!op.isDone) await Task.Yield();

        // if (request.result != UnityWebRequest.Result.Success)
        // {
        //     Debug.LogError($"❌ Failed to fetch case data: {request.error}");
        //     return;
        // }

        // JArray array = JArray.Parse(request.downloadHandler.text);
        // if (array.Count > 0)
        // {
        //     VictimId = array[0]["victim_id"]?.ToString();
        //     Debug.Log($"🧍‍♂️ Victim ID loaded: {VictimId}");
        // }
    }
}