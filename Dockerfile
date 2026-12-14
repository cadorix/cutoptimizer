# Runs the CutOptimizer MCP server on Linux (Mono) so registries and CI can start it and list its tools.
# Real use needs Windows with SOLIDWORKS and the CutOptimizer add-in: there every tool call is forwarded to the add-in.
# In this container the tools answer "CutOptimizer is not running".
FROM debian:bookworm-slim
RUN apt-get update \
 && apt-get install -y --no-install-recommends mono-devel \
 && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY mcp/ ./mcp/
RUN mcs -optimize+ -out:/app/CutOptimizerMcp.exe -r:System.dll -r:System.Core.dll \
    -resource:mcp/tools.json,CutOptimizerMcp.tools.json mcp/CutOptimizerMcp.cs mcp/MiniJson.cs
CMD ["mono", "/app/CutOptimizerMcp.exe"]
