using System;
using System.Collections.Generic;

namespace ConferenceApi.Models;

public partial class Application
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RoomId { get; set; }

    public DateOnly StartDate { get; set; }

    public int PaymentMethodId { get; set; }

    public int StatusId { get; set; }

    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Room Room { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
