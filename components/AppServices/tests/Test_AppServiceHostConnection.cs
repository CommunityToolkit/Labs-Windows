// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

#if WINDOWS_UWP

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.AppServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Windows.ApplicationModel.AppService;
using Windows.Foundation.Collections;

namespace AppServicesTests;

[TestClass]
public class Test_AppServiceHostConnection
{
    // The longest time to wait for something that must happen
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(30);

    private readonly List<ValueSet> _messages = new();
    private readonly List<TaskCompletionSource<AppServiceResponse?>> _replies = new();
    private int _releaseCount;

    [TestMethod]
    public async Task Cancel_WithAcknowledgment_KeepsTheConnection()
    {
        AppServiceHostConnection connection = CreateConnection(TestTimeout);
        using CancellationTokenSource source = new();
        Guid key = Guid.NewGuid();

        Task request = connection.SendRequestAsync(new ValueSet(), key, source.Token);

        source.Cancel();

        await AssertFailsAsync(request, AppServiceStatus.Canceled);

        Assert.AreEqual(2, _messages.Count);
        Assert.AreEqual(key, _messages[1]["__cancellationKey"]);

        _replies[1].SetResult(null);

        Assert.IsTrue(await connection.IsAvailableAsync().WaitAsync(TestTimeout));
        Assert.AreEqual(0, _releaseCount);
    }

    [TestMethod]
    public async Task Cancel_WithStuckComponent_RetiresTheConnection()
    {
        AppServiceHostConnection connection = CreateConnection(TimeSpan.FromMilliseconds(50));
        using CancellationTokenSource source = new();

        Task<AppServiceResponse?> longRequest = connection.SendRequestAsync(new ValueSet(), Guid.Empty, CancellationToken.None);
        Task request = connection.SendRequestAsync(new ValueSet(), Guid.NewGuid(), source.Token);

        source.Cancel();

        // New requests need another connection, even right after canceling, but this one stays open for the other request
        Assert.IsFalse(await connection.IsAvailableAsync().WaitAsync(TestTimeout));

        await AssertFailsAsync(request, AppServiceStatus.Canceled);

        Assert.IsFalse(longRequest.IsCompleted);
        Assert.AreEqual(0, _releaseCount);

        _replies[0].SetResult(null);

        _ = await longRequest.WaitAsync(TestTimeout);

        Assert.AreEqual(1, _releaseCount);
    }

    [TestMethod]
    public async Task Cancel_BeforeSending_DoesNotSendTheRequest()
    {
        AppServiceHostConnection connection = CreateConnection(TestTimeout);

        await AssertFailsAsync(connection.SendRequestAsync(new ValueSet(), Guid.NewGuid(), new CancellationToken(canceled: true)), AppServiceStatus.Canceled);

        Assert.AreEqual(0, _messages.Count);
    }

    [TestMethod]
    public async Task Close_FailsPendingRequests()
    {
        AppServiceHostConnection connection = CreateConnection(TestTimeout);

        Task request = connection.SendRequestAsync(new ValueSet(), Guid.Empty, CancellationToken.None);

        connection.Close();

        await AssertFailsAsync(request, AppServiceStatus.NoResponse);

        Assert.IsFalse(await connection.IsAvailableAsync());
        Assert.AreEqual(1, _releaseCount);
    }

    private AppServiceHostConnection CreateConnection(TimeSpan cancellationTimeout)
    {
        return new(
            message =>
            {
                TaskCompletionSource<AppServiceResponse?> reply = new(TaskCreationOptions.RunContinuationsAsynchronously);

                _messages.Add(message);
                _replies.Add(reply);

                return reply.Task;
            },
            () => _releaseCount++,
            cancellationTimeout);
    }

    private static async Task AssertFailsAsync(Task task, AppServiceStatus status)
    {
        AppServiceException exception = await Assert.ThrowsExceptionAsync<AppServiceException>(() => task.WaitAsync(TestTimeout));

        Assert.AreEqual(status, exception.Status);
    }
}

#endif
