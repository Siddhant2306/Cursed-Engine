using UnityEngine;

public class UnityLogger : MimirMCP.Core.ILogger
{
    public void LogInfo(string message)
    {
       Debug.Log("<color=white>[MCP Info]</color> " + message);
    }

    public void LogWarning(string message)
    {
        Debug.LogWarning("<color=orange>[MCP Warning]</color> " + message);
    }

    public void LogError(string message)
    {
        Debug.LogError("<color=red>[MCP Error]</color> " + message);
    }
}