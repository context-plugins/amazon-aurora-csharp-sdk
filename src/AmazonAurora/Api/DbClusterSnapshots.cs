using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonAurora.Core;
using AmazonAurora.Core.ErrorResponse;
using AmazonAurora.Core.Exceptions;
using AmazonAurora.Core.Models;
using AmazonAurora.Core.Request;
using AmazonAurora.Core.Response;
using AmazonAurora.Models;
using AmazonAurora.Requests.DbClusterSnapshots;

namespace AmazonAurora.Api;

/// <summary>
/// Operations for managing Aurora cluster snapshots
/// </summary>
public sealed class DbClusterSnapshots
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DbClusterSnapshots(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon Aurora Create DB Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDbClusterSnapshotOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a snapshot of a DB cluster.
    /// </remarks>
    public Task<CreateDbClusterSnapshotOutput> CreateDbClusterSnapshot(CreateDbClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=CreateDBClusterSnapshot"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDbClusterSnapshotOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon Aurora Create DB Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDbClusterSnapshotOutput"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Creates a snapshot of a DB cluster.
    /// </remarks>
    public Task<ApiResult<CreateDbClusterSnapshotOutput, RawError>> CreateDbClusterSnapshotAsResult(CreateDbClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/?Action=CreateDBClusterSnapshot"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDbClusterSnapshotOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon Aurora Delete DB Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDbClusterSnapshotOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a DB cluster snapshot. If the snapshot is being copied, the copy operation is terminated.
    /// </remarks>
    public Task<DeleteDbClusterSnapshotOutput> DeleteDbClusterSnapshot(DeleteDbClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=DeleteDBClusterSnapshot"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteDbClusterSnapshotOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon Aurora Delete DB Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDbClusterSnapshotOutput"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Deletes a DB cluster snapshot. If the snapshot is being copied, the copy operation is terminated.
    /// </remarks>
    public Task<ApiResult<DeleteDbClusterSnapshotOutput, RawError>> DeleteDbClusterSnapshotAsResult(DeleteDbClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/?Action=DeleteDBClusterSnapshot"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteDbClusterSnapshotOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon Aurora Describe DB Cluster Snapshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDbClusterSnapshotsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about DB cluster snapshots.
    /// </remarks>
    public Task<DescribeDbClusterSnapshotsOutput> DescribeDbClusterSnapshots(DescribeDbClusterSnapshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=DescribeDBClusterSnapshots"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeDbClusterSnapshotsOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon Aurora Describe DB Cluster Snapshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDbClusterSnapshotsOutput"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Returns information about DB cluster snapshots.
    /// </remarks>
    public Task<ApiResult<DescribeDbClusterSnapshotsOutput, RawError>> DescribeDbClusterSnapshotsAsResult(DescribeDbClusterSnapshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/?Action=DescribeDBClusterSnapshots"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeDbClusterSnapshotsOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
