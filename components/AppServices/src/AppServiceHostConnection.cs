// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel.AppService;
using Windows.Foundation.Collections;

namespace CommunityToolkit.AppServices;

/// <summary>
/// A connection from an <see cref="AppServiceHost"/> to a component, which tracks its own pending requests.
/// </summary>
/// <remarks>
/// <see cref="AppServiceConnection.SendMessageAsync"/> never completes if the connection goes away before the component
/// replies, or if the component is stuck. This type lets requests fail in the first case, or when they're canceled.
/// </remarks>
internal sealed class AppServiceHostConnection
{
    private readonly Func<ValueSet, Task<AppServiceResponse?>> _sendMessageAsync;
    private readonly Action _release;
    private readonly TimeSpan _cancellationTimeout;
    private readonly TaskCompletionSource<object?> _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly object _lock = new();
    private Task _cancellationCheck = Task.CompletedTask;
    private int _pendingRequests;
    private bool _isRetired;

    /// <summary>
    /// Creates a new <see cref="AppServiceHostConnection"/> instance with the specified parameters.
    /// </summary>
    /// <param name="sendMessageAsync">The callback to send a message to the component.</param>
    /// <param name="release">The callback to release the underlying connection (invoked at most once).</param>
    /// <param name="cancellationTimeout">The time the component has to acknowledge a cancellation (5 seconds by default).</param>
    public AppServiceHostConnection(Func<ValueSet, Task<AppServiceResponse?>> sendMessageAsync, Action release, TimeSpan? cancellationTimeout = null)
    {
        _sendMessageAsync = sendMessageAsync;
        _release = release;
        _cancellationTimeout = cancellationTimeout ?? TimeSpan.FromSeconds(5);
    }

    /// <summary>
    /// Checks whether the connection can be used for new requests.
    /// </summary>
    /// <returns>Whether the connection can be used.</returns>
    /// <remarks>If a request was just canceled, this first waits to see whether the component is stuck.</remarks>
    public async Task<bool> IsAvailableAsync()
    {
        await _cancellationCheck.ConfigureAwait(false);

        return !_isRetired && !_closed.Task.IsCompleted;
    }

    /// <summary>
    /// Sends a request and waits for its response.
    /// </summary>
    /// <param name="request">The request to send.</param>
    /// <param name="cancellationKey">The id to notify cancellation, if available.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> instance to use.</param>
    /// <returns>The response for the request.</returns>
    /// <exception cref="AppServiceException">Thrown if the request is canceled, or if the connection is closed before the component replies.</exception>
    public async Task<AppServiceResponse?> SendRequestAsync(ValueSet request, Guid cancellationKey, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            throw new AppServiceException(AppServiceStatus.Canceled);
        }

        if (_closed.Task.IsCompleted)
        {
            throw new AppServiceException(AppServiceStatus.NoResponse);
        }

        lock (_lock)
        {
            _pendingRequests++;
        }

        try
        {
            Task<AppServiceResponse?> response = _sendMessageAsync(request);
            TaskCompletionSource<object?> canceled = new(TaskCreationOptions.RunContinuationsAsynchronously);
            Task completedTask;

            void OnCanceled()
            {
                _cancellationCheck = NotifyCancellationAsync(cancellationKey);

                _ = canceled.TrySetResult(null);
            }

            using (cancellationToken.Register(OnCanceled))
            {
                completedTask = await Task.WhenAny(response, canceled.Task, _closed.Task).ConfigureAwait(false);
            }

            if (completedTask == response)
            {
                return await response.ConfigureAwait(false);
            }

            // The response is ignored from now on, but a possible exception still has to be observed
            _ = response.ContinueWith(static task => task.Exception, TaskContinuationOptions.OnlyOnFaulted);

            throw new AppServiceException(completedTask == canceled.Task ? AppServiceStatus.Canceled : AppServiceStatus.NoResponse);
        }
        finally
        {
            CompleteRequest();
        }
    }

    /// <summary>
    /// Stops using the connection for new requests, and closes it as soon as it has no pending requests.
    /// </summary>
    public void Retire()
    {
        lock (_lock)
        {
            _isRetired = true;

            if (_pendingRequests > 0)
            {
                return;
            }
        }

        Close();
    }

    /// <summary>
    /// Closes the connection. All pending requests fail with <see cref="AppServiceStatus.NoResponse"/>.
    /// </summary>
    public void Close()
    {
        if (_closed.TrySetResult(null))
        {
            _release();
        }
    }

    /// <summary>
    /// Completes a pending request, and closes the connection if it was only kept open for it.
    /// </summary>
    private void CompleteRequest()
    {
        lock (_lock)
        {
            _pendingRequests--;

            if (!_isRetired || _pendingRequests > 0)
            {
                return;
            }
        }

        Close();
    }

    /// <summary>
    /// Notifies the component that a request was canceled, and retires the connection if there's no reaction.
    /// </summary>
    /// <param name="cancellationKey">The id of the canceled request.</param>
    private async Task NotifyCancellationAsync(Guid cancellationKey)
    {
        async Task SendCancellationAsync()
        {
            try
            {
                _ = await _sendMessageAsync(new ValueSet { [AppServiceHost.CancellationKey] = cancellationKey }).ConfigureAwait(false);
            }
            catch
            {
                // If a cancellation request is lost, just ignore it. The caller isn't waiting for it.
            }
        }

        // The component acknowledges this message even while other requests are running, unless it's stuck. In that case,
        // new requests need another connection. This one stays open for its other requests, as they might still complete.
        Task acknowledgment = SendCancellationAsync();

        if (await Task.WhenAny(acknowledgment, Task.Delay(_cancellationTimeout)).ConfigureAwait(false) != acknowledgment)
        {
            Retire();
        }
    }
}
