using System;
using System.Collections.Generic;

namespace PixellterMedia.Models;

public partial class Contact
{
    public Guid? Ref { get; set; }

    public string? Name { get; set; }

    public string? SurName { get; set; }

    public string? Email { get; set; }

    public int? PhoneNumber { get; set; }

    public string? Message { get; set; }
}
