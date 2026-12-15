using System;
using System.Collections.Generic;

namespace ConferenceApi.Models;

public partial class Review
{
    public int Id { get; set; }

    public int ApplicationId { get; set; }

    public string Feedback { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Application Application { get; set; } = null!;
}
