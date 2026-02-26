using System;
using System.Collections.Generic;

namespace QueueUrologyApi.Models;

public partial class SkIptChart
{
    public int SkIptChartId { get; set; }

    public string? An { get; set; }

    public string? ChartState { get; set; }

    public DateTime? ReceiveChartDateTime { get; set; }

    public string? ReceiveChartStaff { get; set; }

    public string? ReceiveChartNote { get; set; }

    public string? IsSummary { get; set; }

    public string? IsSendSummary { get; set; }

    public string? DchDoctor { get; set; }

    public string? DchSummary { get; set; }

    public string? Holdward { get; set; }

    public DateOnly? SummaryDate { get; set; }

    public DateOnly? SendSummaryDate { get; set; }

    public DateTime? LastUpdate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public DateOnly? HoldwardDate { get; set; }

    public string? IsScandoc { get; set; }

    public DateOnly? ScandocDate { get; set; }
}
