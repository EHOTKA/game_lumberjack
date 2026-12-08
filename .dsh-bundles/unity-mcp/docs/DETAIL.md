# Unity MCP connection

Connects the agent to the **MCP For Unity** server that the Unity editor runs for the project at `/Users/nikita/My project`.

## What it provides

Once connected, the agent can call tools such as `mcp__unity__manage_gameobject`, `mcp__unity__manage_scene`, `mcp__unity__read_console`, `mcp__unity__execute_menu_item`, and `mcp__unity__execute_code` to read and edit the open project: scenes, GameObjects, assets, scripts, and editor state. It can also read resources such as `mcpforunity://editor/state` and `mcpforunity://project/info`.

## Requirements

- The Unity editor is open with that project, and the **MCP For Unity** package is installed.
- The local HTTP server is running. The connection address is read from the pid file the bridge writes in `Library/MCPForUnity/RunState`, else it falls back to `http://127.0.0.1:8080/mcp`.

## Limitations

- The server runs inside a single Unity editor, so tools are unavailable while the editor is closed or not yet loaded.
- The plugin starts the client at DSH startup. If Unity is not running then, the connection reports disconnected until the editor and its server come up and the session reconnects.

## Configuration

The `cordis.patch.yml` entry `mcp-unity` names the server `unity`, uses the `streamable-http` transport, and fails loudly on a startup error.
