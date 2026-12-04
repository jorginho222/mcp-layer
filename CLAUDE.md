# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

A .NET (`net11.0`) MCP (Model Context Protocol) server built on the `ModelContextProtocol` C# SDK, using a stdio transport and a layered (clean-architecture style) project split. Scaffolded from the C# MCP server template; the MCP project's `README.md` and `.mcp/server.json` still contain template placeholders.

## Commands

```bash
dotnet build McpLayerServer.slnx                 # build all projects
dotnet run --project McpLayerServer.MCP          # run the server (speaks MCP over stdio)
dotnet pack McpLayerServer.MCP -c Release        # produce the NuGet MCP server package
```

There is no test project yet. `.vscode/mcp.json` registers the server for VS Code via `dotnet run --project`, which is the usual way to exercise tools locally.

**stdout is reserved for MCP protocol messages.** All logging is routed to stderr in `Program.cs`; never write to `Console.Out` from tool code or you will corrupt the protocol stream.

`get_quotations` and `get_policies` call the car-insurance API (`localhost:8080`) and need its API key in the `CAR_INSURANCE_API_KEY` environment variable; VS Code prompts for it. car-insurance only gets the key's SHA-256 hash, in `REPORTS_MCP_API_KEY_HASHES`. Without the key the server still starts, but those two tools fail with a 401. Never commit the key.

## Architecture

Three projects, dependencies pointing inward:

- **McpLayerServer.Application** — no dependencies. Holds DTOs, repository interfaces (`interfaces/`), and use cases (`UseCases/<Feature>/`). Use cases depend only on the interfaces.
- **McpLayerServer.Infrastructure** — references Application; implements the repository interfaces (currently in-memory data in `GetBeerRepository`).
- **McpLayerServer.MCP** — composition root and MCP surface. References both. `Program.cs` wires DI (interface → implementation, use cases) and registers tool classes; `Tools/` contains MCP tool classes that receive use cases via primary-constructor injection and expose methods with `[McpServerTool]` + `[Description]`.

Adding a feature follows the existing Beer flow: DTO + repository interface + use case in Application → repository implementation in Infrastructure → register both in `Program.cs` → tool class in `Tools/` → `.WithTools<T>()` in `Program.cs`. Tools must be registered explicitly with `.WithTools<T>()`; there is no assembly scanning.

Conventions:
- Application and Infrastructure files use a flat namespace per project (`McpLayerServer.Application`, `McpLayerServer.Infrastructure`) regardless of subfolder.
- Tool classes in `McpLayerServer.MCP/Tools` are `internal` and declared in the global namespace.
- Tool `[Description]` text is user-facing to the LLM client; existing beer tool descriptions are in Spanish.

## Packaging

The MCP project is packed as a self-contained, single-file .NET tool (`PackageType` `McpServer`) for multiple runtime identifiers. Before publishing, update `PackageId` (currently `SampleMcpServer`) in the `.csproj` and fill in the placeholders in `.mcp/server.json`; keep their versions in sync with `PackageVersion`.
