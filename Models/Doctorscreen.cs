using System;
using System.Collections.Generic;

namespace QueueUrologyApi.Models;

public partial class Doctorscreen
{
    public string? Vn { get; set; }

    public TimeOnly? Begintime { get; set; }

    public TimeOnly? Endtime { get; set; }

    public string? Hn { get; set; }

    public string? Doctor { get; set; }

    public string? HosGuid { get; set; }

    public string? HosGuidExt { get; set; }
}
