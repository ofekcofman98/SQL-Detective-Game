using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public static class QueryResultDecorator
{
//FIX : remove it all 
    public static void Enrich(JArray rows, string tableName, List<Column> columnList)
    {
        Debug.Log($"[QueryResultDecorator] Start, table={tableName}, rows={rows.Count}");

        string currentCaseId = MissionsManager.Instance.MissionSequence.case_id;

        int caseIdIndex = -1;
        int personIdIndex = -1;

        if (columnList != null)
        {
            caseIdIndex = columnList.FindIndex(c => c.Name == "case_id");
            personIdIndex = columnList.FindIndex(c => c.Name == "person_id");
        }

        // ---------- סינון לפי case_id ----------
        if ((tableName == "Witnesses" || tableName == "CrimeEvidence") &&
            !string.IsNullOrEmpty(currentCaseId) &&
            caseIdIndex != -1)
        {
            var toRemove = new List<JToken>();

            foreach (JToken rowToken in rows)
            {
                string rowCaseId = GetValueAsString(rowToken, "case_id", caseIdIndex);
                Debug.Log($"[QueryResultDecorator] row case_id={rowCaseId}, currentCaseId={currentCaseId}");

                if (rowCaseId != currentCaseId)
                {
                    toRemove.Add(rowToken);
                }
            }

            if (toRemove.Count == rows.Count)
            {
                Debug.LogWarning("[QueryResultDecorator] case_id filter would remove ALL rows, skipping filter to avoid empty result");
            }
            else
            {
                foreach (JToken token in toRemove)
                {
                    rows.Remove(token);
                }
            }

            Debug.Log($"[QueryResultDecorator] After case_id filter, rows={rows.Count}");
        }

        // ---------- העשרה של Persons ----------
        if (tableName != "Persons")
            return;

        if (personIdIndex == -1)
            return;

        foreach (JToken rowToken in rows)
        {
            string id = GetValueAsString(rowToken, "person_id", personIdIndex);
            if (string.IsNullOrEmpty(id))
                continue;

            var person = PersonDataManager.Instance.GetById(id);
            if (person == null)
                continue;

            if (rowToken is JObject obj)
            {
                obj["__personId"] = person.id;

                if (!obj.ContainsKey("__portrait"))
                    obj["__portrait"] = "[portrait]";

                if (!obj.ContainsKey("__name"))
                    obj["__name"] = person.name;
            }
        }
    }

    private static string GetValueAsString(JToken rowToken, string propertyName, int columnIndex)
    {
        string val = null;

            if (rowToken is JObject obj)
            {
                JToken token = obj.GetValue(propertyName, System.StringComparison.OrdinalIgnoreCase);
                val = token?.ToString();
            }
            else if (rowToken is JArray arr)
            {
                if (columnIndex >= 0 && columnIndex < arr.Count)
                {
                    val = arr[columnIndex]?.ToString();
                }
            }

            if (string.IsNullOrEmpty(val)) return null;

            return val.Trim('[', ']', ' ', '\n', '\r', '\"');    
        }
}
