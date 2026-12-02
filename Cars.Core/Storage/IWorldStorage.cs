using System;
using System.Collections.Generic;
using System.Text;

namespace Cars.Core;

public interface IWorldStorage
{
    // Indicates whether this storage requires a file path.
    bool RequiresFilePath { get; }

    Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default);

    Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default);
}