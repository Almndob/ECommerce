using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Common.Security
{
    public interface IcurrentUserService
    {
        string? UserId { get; }
        bool IsAuthenticated { get; }
    }
}
