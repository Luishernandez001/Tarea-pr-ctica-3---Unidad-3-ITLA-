using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RandomUserConsoleAsync.Models;

namespace RandomUserConsoleAsync.Services;

public interface IRandomUserClient
{
    Task<UserInfo> GetRandomUserAsync(CancellationToken ct);
}