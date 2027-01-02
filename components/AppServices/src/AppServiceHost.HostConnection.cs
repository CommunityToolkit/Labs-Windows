// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel.AppService;
using Windows.ApplicationModel.Background;
using Windows.Foundation.Collections;

namespace CommunityToolkit.AppServices;

/// <inheritdoc/>
partial class AppServiceHost
{
    /// <summary>
    /// A connection to a component, which tracks its own pending requests.
    /// </summary>
    /// <remarks>
    /// <see cref="AppServiceConnection.SendMessageAsync"/> never completes if the connection goes away before the component
    /// replies, or if the component is stuck. This type lets requests fail in the first case, or when they're canceled.
    /// </remarks>
    private sealed class HostConnection
    {
        /// <summary>
        /// The time the component has to acknowledge a cancellation.
        /// </summary>
        private static readonly TimeSpan CancellationTimeout = TimeSpan.FromSeconds(5);

        private readonly AppServiceHost _host;
        private readonly AppServiceConnection _connection;
        private readonly BackgroundTaskDeferral _deferral;
        private readonly TaskCompletionSource<object?> _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly object _lock = new();
        private Task _cancellationCheck = Task.CompletedTask;
        private int _pendingRequests;
        private bool _isRetired;

        /// <summary>
        /// Creates a new <see cref="HostConnection"/> instance with the specified parameters.
        /// </summary>
        /// <param name="host">The host that owns the connection.</param>
        /// <param name="taskInstance">The background task that keeps the connection alive.</param>
        /// <param name="connection">The connection to the component.</param>
        public HostConnection(AppServiceHost host, IBackgroundTaskInstance taskInstance, AppServiceConnection connection)
        {
            _host = host;
            _connection = connection;
            _deferral = taskInstance.GetDeferral();

            connection.ServiceClosed += Connection_ServiceClosed;
            connection.RequestReceived += host.AppServiceConnection_RequestReceived;

            // The task is canceled when the app is about to be suspended, or when the component is gone. In both cases the
            // connection can't be used anymore, and the OS terminates the app if the deferral isn't completed in a few seconds.
            taskInstance.Canceled += (_, _) => Close();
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
                Task<AppServiceResponse> response = _connection.SendMessageAsync(request).AsTask();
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
            if (!_closed.TrySetResult(null))
            {
                return;
            }

            _connection.ServiceClosed -= Connection_ServiceClosed;
            _connection.RequestReceived -= _host.AppServiceConnection_RequestReceived;

            try
            {
                _deferral.Complete();
            }
            catch
            {
            }
        }

        /// <summary>
        /// Closes the connection when the service is closed.
        /// </summary>
        /// <param name="sender">The <see cref="AppServiceConnection"/> that was closed.</param>
        /// <param name="args">The arguments for the operation.</param>
        private void Connection_ServiceClosed(AppServiceConnection sender, AppServiceClosedEventArgs args)
        {
            Close();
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
                    _ = await _connection.SendMessageAsync(new ValueSet { [CancellationKey] = cancellationKey });
                }
                catch
                {
                    // If a cancellation request is lost, just ignore it. The caller isn't waiting for it.
                }
            }

            // The component acknowledges this message even while other requests are running, unless it's stuck. In that case,
            // new requests need another connection. This one stays open for its other requests, as they might still complete.
            Task acknowledgment = SendCancellationAsync();

            if (await Task.WhenAny(acknowledgment, Task.Delay(CancellationTimeout)).ConfigureAwait(false) != acknowledgment)
            {
                Retire();
            }
        }
    }
}
