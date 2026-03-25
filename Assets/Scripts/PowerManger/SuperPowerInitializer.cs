using UnityEngine;
using MimirMCP.Core.MCP;
using MimirMCP.Core;
using SuperpowerManager;

public class SuperpowerInitializer : MonoBehaviour
{
    public int port = 8080;
    private MCPHost _host;

    void Start()
    {
        // FORCE LOGGING
        Debug.unityLogger.logEnabled = true;
        Debug.Log("[SuperpowerBuild] Initializer: Starting HTTP Server...");

        _host = new MCPHost(port);
        _host.SetLogger(new UnityLogger());

        var mcpHandler = new MCPHandler();
        
        mcpHandler.RegisterTool(new ShootSuperpowerTool());
        mcpHandler.RegisterTool(new InstantAuraTool());

        _host.UseMCPHandler(mcpHandler);
        _host.RegisterDefaultHandlers();
        _host.StartHTTPServer();
        
        Debug.LogFormat("<color=green>[SuperpowerBuild] Success!</color> MCP Server listening on port <b>{0}</b>", port);
    }

    void OnDestroy()
    {
        _host?.StopHTTPServer();
    }
}
