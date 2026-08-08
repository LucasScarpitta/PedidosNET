using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace OrdersApi.Controllers;

[ApiController]
[Route("api/simulate")]
public class SimulateController : ControllerBase
{
    [HttpGet("io")]
    public async Task<IActionResult> SimulateIo()
    {
        var sw = Stopwatch.StartNew();
        await Task.Delay(2000);
        sw.Stop();
        return Ok(new { type = "io", delayMs = 2000, elapsedMs = sw.ElapsedMilliseconds });
    }

    [HttpGet("cpu")]
    public IActionResult SimulateCpu()
    {
        var sw = Stopwatch.StartNew();
        long sum = 0;
        for (long i = 0; i <= 5_000_000_000L; i++)
            sum += i;
        sw.Stop();
        return Ok(new { type = "cpu", iterations = 5_000_000_000L, sum, elapsedMs = sw.ElapsedMilliseconds });
    }
}
