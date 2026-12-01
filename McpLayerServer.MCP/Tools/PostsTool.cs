using McpLayerServer.Application;
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class PostsTool(GetPostUseCase getPostUseCase)
{
    [McpServerTool(ReadOnly = true)]
    [Description("Regresa los post con su title y body")]
    public List<PostDto> GetPosts() => getPostUseCase.Execute();
}
