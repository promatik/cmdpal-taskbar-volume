// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.CommandPalette.Extensions;

namespace TaskbarVolumeExtension;

[Guid("500bba94-82aa-47e7-bf01-9f4943614b3e")]
public sealed partial class TaskbarVolumeExtension : IExtension, IDisposable
{
    private readonly ManualResetEvent _extensionDisposedEvent;

    private readonly TaskbarVolumeExtensionCommandsProvider _provider = new();

    public TaskbarVolumeExtension(ManualResetEvent extensionDisposedEvent)
    {
        this._extensionDisposedEvent = extensionDisposedEvent;
    }

    public object? GetProvider(ProviderType providerType)
    {
        return providerType switch
        {
            ProviderType.Commands => _provider,
            _ => null,
        };
    }

    public void Dispose()
    {
        this._provider.Dispose();
        this._extensionDisposedEvent.Set();
    }
}
