using Microsoft.AspNetCore.Mvc;

namespace MarketingApp.Server.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController : ControllerBase
{
    public record GenerateRequest(string Prompt);
    public record GenerateResponse(string Text);

    [HttpPost("generate")]
    public async Task<ActionResult<GenerateResponse>> Generate([FromBody] GenerateRequest req)
    {
        // MVP stub: replace with OpenAI/Azure OpenAI call later
        await Task.Delay(100);
        return Ok(new GenerateResponse($"Stub response for: {req.Prompt}"));
    }
}
