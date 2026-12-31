using backend.Auth;
using backend.Services.Reports;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/orgs/{orgId:guid}/reports"), Resource(Resource.Payments)]
public class ReportsController(IReportService reports) : ControllerBase
{
    [HttpGet("dashboard"), OrgAccess(NeedsPermission = false)]
    public async Task<IActionResult> Dashboard(Guid orgId) =>
        Ok(await reports.DashboardAsync(orgId, HttpContext.Access()));

    [HttpGet("analytics"), OrgAccess(Feature = PlanFeature.Reports)]
    public async Task<IActionResult> Analytics(Guid orgId, int months = 6) =>
        Ok(await reports.AnalyticsAsync(orgId, months));

    [HttpGet("export"), OrgAccess(Feature = PlanFeature.Reports)]
    public async Task<IActionResult> Export(Guid orgId, string type, int months = 6) =>
        await reports.ExportAsync(orgId, type, months) is { } file
            ? File(file, "text/csv; charset=utf-8", $"{type}-report.csv")
            : Problem("Unknown report type.", statusCode: 400);
}
