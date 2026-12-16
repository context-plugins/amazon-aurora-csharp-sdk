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
using AmazonAurora.Requests.DbClusterParameterGroups;

namespace AmazonAurora.Api;

/// <summary>
/// Operations for managing Aurora cluster parameter groups
/// </summary>
public sealed class DbClusterParameterGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DbClusterParameterGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Amazon Aurora Create DB Cluster Parameter Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDbClusterParameterGroupOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new DB cluster parameter group. Parameters in a DB cluster parameter group apply to all of the instances in a DB cluster.
    /// </remarks>
    public Task<CreateDbClusterParameterGroupOutput> CreateDbClusterParameterGroup(CreateDbClusterParameterGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=CreateDBClusterParameterGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDbClusterParameterGroupOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon Aurora Create DB Cluster Parameter Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDbClusterParameterGroupOutput"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Creates a new DB cluster parameter group. Parameters in a DB cluster parameter group apply to all of the instances in a DB cluster.
    /// </remarks>
    public Task<ApiResult<CreateDbClusterParameterGroupOutput, RawError>> CreateDbClusterParameterGroupAsResult(CreateDbClusterParameterGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/?Action=CreateDBClusterParameterGroup"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDbClusterParameterGroupOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon Aurora Describe DB Cluster Parameter Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDbClusterParameterGroupsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of DBClusterParameterGroup descriptions.
    /// </remarks>
    public Task<DescribeDbClusterParameterGroupsOutput> DescribeDbClusterParameterGroups(DescribeDbClusterParameterGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=DescribeDBClusterParameterGroups"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeDbClusterParameterGroupsOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Amazon Aurora Describe DB Cluster Parameter Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDbClusterParameterGroupsOutput"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of DBClusterParameterGroup descriptions.
    /// </remarks>
    public Task<ApiResult<DescribeDbClusterParameterGroupsOutput, RawError>> DescribeDbClusterParameterGroupsAsResult(DescribeDbClusterParameterGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/?Action=DescribeDBClusterParameterGroups"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeDbClusterParameterGroupsOutput>(),
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
