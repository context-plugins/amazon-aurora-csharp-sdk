# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonAuroraClient](src/AmazonAurora/AmazonAuroraClient.cs)

## DbClusterEndpoints

> Source: [DbClusterEndpoints](src/AmazonAurora/Api/DbClusterEndpoints.cs)

<details>
<summary><code>Task&lt;CreateDbClusterEndpointOutput&gt; CreateDbClusterEndpoint(CreateDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new custom endpoint and associates it with an Amazon Aurora DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusterEndpoints.CreateDbClusterEndpoint(new CreateDbClusterEndpointRequest
    {
        Body = new CreateDbClusterEndpointInput
        {
            DbClusterIdentifier = "my-aurora-cluster",
            DbClusterEndpointIdentifier = "my-custom-endpoint",
            EndpointType = EndpointType.Reader,
            StaticMembers = ["my-aurora-instance-1"],
        },
    });
    // TODO: Handle 'response' of type CreateDbClusterEndpointOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterEndpoints.CreateDbClusterEndpointAsResult(new CreateDbClusterEndpointRequest
{
    Body = new CreateDbClusterEndpointInput
    {
        DbClusterIdentifier = "my-aurora-cluster",
        DbClusterEndpointIdentifier = "my-custom-endpoint",
        EndpointType = EndpointType.Reader,
        StaticMembers = ["my-aurora-instance-1"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDbClusterEndpointOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterEndpointRequest](src/AmazonAurora/Requests/DbClusterEndpoints/CreateDbClusterEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDbClusterEndpointOutput](src/AmazonAurora/Models/CreateDbClusterEndpointOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDbClusterEndpointOutput, RawError&gt;&gt; CreateDbClusterEndpointAsResult(CreateDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDbClusterEndpointsOutput&gt; DescribeDbClusterEndpoints(DescribeDbClusterEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about endpoints for an Amazon Aurora DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusterEndpoints.DescribeDbClusterEndpoints(new DescribeDbClusterEndpointsRequest
    {
        Body = new DescribeDbClusterEndpointsInput { DbClusterIdentifier = "my-aurora-cluster", MaxRecords = 20 },
    });
    // TODO: Handle 'response' of type DescribeDbClusterEndpointsOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterEndpoints.DescribeDbClusterEndpointsAsResult(new DescribeDbClusterEndpointsRequest
{
    Body = new DescribeDbClusterEndpointsInput { DbClusterIdentifier = "my-aurora-cluster", MaxRecords = 20 },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeDbClusterEndpointsOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterEndpointsRequest](src/AmazonAurora/Requests/DbClusterEndpoints/DescribeDbClusterEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDbClusterEndpointsOutput](src/AmazonAurora/Models/DescribeDbClusterEndpointsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeDbClusterEndpointsOutput, RawError&gt;&gt; DescribeDbClusterEndpointsAsResult(DescribeDbClusterEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbClusterParameterGroups

> Source: [DbClusterParameterGroups](src/AmazonAurora/Api/DbClusterParameterGroups.cs)

<details>
<summary><code>Task&lt;CreateDbClusterParameterGroupOutput&gt; CreateDbClusterParameterGroup(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new DB cluster parameter group. Parameters in a DB cluster parameter group apply to all of the instances in a DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusterParameterGroups.CreateDbClusterParameterGroup(
        new CreateDbClusterParameterGroupRequest
        {
            Body = new CreateDbClusterParameterGroupInput
            {
                DbClusterParameterGroupName = "my-aurora-pg-params",
                DbParameterGroupFamily = "aurora-postgresql15",
                Description = "Custom parameter group for Aurora PostgreSQL",
            },
        });
    // TODO: Handle 'response' of type CreateDbClusterParameterGroupOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroups.CreateDbClusterParameterGroupAsResult(
    new CreateDbClusterParameterGroupRequest
    {
        Body = new CreateDbClusterParameterGroupInput
        {
            DbClusterParameterGroupName = "my-aurora-pg-params",
            DbParameterGroupFamily = "aurora-postgresql15",
            Description = "Custom parameter group for Aurora PostgreSQL",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDbClusterParameterGroupOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterParameterGroupRequest](src/AmazonAurora/Requests/DbClusterParameterGroups/CreateDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDbClusterParameterGroupOutput](src/AmazonAurora/Models/CreateDbClusterParameterGroupOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDbClusterParameterGroupOutput, RawError&gt;&gt; CreateDbClusterParameterGroupAsResult(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDbClusterParameterGroupsOutput&gt; DescribeDbClusterParameterGroups(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of DBClusterParameterGroup descriptions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusterParameterGroups.DescribeDbClusterParameterGroups(
        new DescribeDbClusterParameterGroupsRequest
        {
            Body = new DescribeDbClusterParameterGroupsInput { MaxRecords = 20 },
        });
    // TODO: Handle 'response' of type DescribeDbClusterParameterGroupsOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroups.DescribeDbClusterParameterGroupsAsResult(
    new DescribeDbClusterParameterGroupsRequest
    {
        Body = new DescribeDbClusterParameterGroupsInput { MaxRecords = 20 },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeDbClusterParameterGroupsOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterParameterGroupsRequest](src/AmazonAurora/Requests/DbClusterParameterGroups/DescribeDbClusterParameterGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDbClusterParameterGroupsOutput](src/AmazonAurora/Models/DescribeDbClusterParameterGroupsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeDbClusterParameterGroupsOutput, RawError&gt;&gt; DescribeDbClusterParameterGroupsAsResult(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbClusterSnapshots

> Source: [DbClusterSnapshots](src/AmazonAurora/Api/DbClusterSnapshots.cs)

<details>
<summary><code>Task&lt;CreateDbClusterSnapshotOutput&gt; CreateDbClusterSnapshot(CreateDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a snapshot of a DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusterSnapshots.CreateDbClusterSnapshot(new CreateDbClusterSnapshotRequest
    {
        Body = new CreateDbClusterSnapshotInput
        {
            DbClusterSnapshotIdentifier = "my-cluster-snapshot",
            DbClusterIdentifier = "my-aurora-cluster",
            Tags = [new Tag { Key = "Purpose", Value = "Backup" }],
        },
    });
    // TODO: Handle 'response' of type CreateDbClusterSnapshotOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterSnapshots.CreateDbClusterSnapshotAsResult(new CreateDbClusterSnapshotRequest
{
    Body = new CreateDbClusterSnapshotInput
    {
        DbClusterSnapshotIdentifier = "my-cluster-snapshot",
        DbClusterIdentifier = "my-aurora-cluster",
        Tags = [new Tag { Key = "Purpose", Value = "Backup" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDbClusterSnapshotOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterSnapshotRequest](src/AmazonAurora/Requests/DbClusterSnapshots/CreateDbClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDbClusterSnapshotOutput](src/AmazonAurora/Models/CreateDbClusterSnapshotOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDbClusterSnapshotOutput, RawError&gt;&gt; CreateDbClusterSnapshotAsResult(CreateDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDbClusterSnapshotOutput&gt; DeleteDbClusterSnapshot(DeleteDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a DB cluster snapshot. If the snapshot is being copied, the copy operation is terminated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusterSnapshots.DeleteDbClusterSnapshot(new DeleteDbClusterSnapshotRequest
    {
        Body = new DeleteDbClusterSnapshotInput { DbClusterSnapshotIdentifier = "my-cluster-snapshot" },
    });
    // TODO: Handle 'response' of type DeleteDbClusterSnapshotOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterSnapshots.DeleteDbClusterSnapshotAsResult(new DeleteDbClusterSnapshotRequest
{
    Body = new DeleteDbClusterSnapshotInput { DbClusterSnapshotIdentifier = "my-cluster-snapshot" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteDbClusterSnapshotOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbClusterSnapshotRequest](src/AmazonAurora/Requests/DbClusterSnapshots/DeleteDbClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDbClusterSnapshotOutput](src/AmazonAurora/Models/DeleteDbClusterSnapshotOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteDbClusterSnapshotOutput, RawError&gt;&gt; DeleteDbClusterSnapshotAsResult(DeleteDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDbClusterSnapshotsOutput&gt; DescribeDbClusterSnapshots(DescribeDbClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about DB cluster snapshots.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusterSnapshots.DescribeDbClusterSnapshots(new DescribeDbClusterSnapshotsRequest
    {
        Body = new DescribeDbClusterSnapshotsInput { DbClusterIdentifier = "my-aurora-cluster", MaxRecords = 20 },
    });
    // TODO: Handle 'response' of type DescribeDbClusterSnapshotsOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterSnapshots.DescribeDbClusterSnapshotsAsResult(new DescribeDbClusterSnapshotsRequest
{
    Body = new DescribeDbClusterSnapshotsInput { DbClusterIdentifier = "my-aurora-cluster", MaxRecords = 20 },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeDbClusterSnapshotsOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterSnapshotsRequest](src/AmazonAurora/Requests/DbClusterSnapshots/DescribeDbClusterSnapshotsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDbClusterSnapshotsOutput](src/AmazonAurora/Models/DescribeDbClusterSnapshotsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeDbClusterSnapshotsOutput, RawError&gt;&gt; DescribeDbClusterSnapshotsAsResult(DescribeDbClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbClusters

> Source: [DbClusters](src/AmazonAurora/Api/DbClusters.cs)

<details>
<summary><code>Task&lt;CreateDbClusterOutput&gt; CreateDbCluster(CreateDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon Aurora DB cluster. You can use the ReplicationSourceIdentifier parameter to create an Amazon Aurora DB cluster as a read replica of another DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusters.CreateDbCluster(new CreateDbClusterRequest
    {
        Body = new CreateDbClusterInput
        {
            DbClusterIdentifier = "my-aurora-cluster",
            Engine = Engine.AuroraPostgresql,
            EngineVersion = "15.3",
            MasterUsername = "admin",
            MasterUserPassword = "MyPassword123!",
            DatabaseName = "mydb",
            DbSubnetGroupName = "my-subnet-group",
            VpcSecurityGroupIds = ["sg-12345678"],
            BackupRetentionPeriod = 7,
            Tags = [new Tag { Key = "Environment", Value = "Production" }],
        },
    });
    // TODO: Handle 'response' of type CreateDbClusterOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusters.CreateDbClusterAsResult(new CreateDbClusterRequest
{
    Body = new CreateDbClusterInput
    {
        DbClusterIdentifier = "my-aurora-cluster",
        Engine = Engine.AuroraPostgresql,
        EngineVersion = "15.3",
        MasterUsername = "admin",
        MasterUserPassword = "MyPassword123!",
        DatabaseName = "mydb",
        DbSubnetGroupName = "my-subnet-group",
        VpcSecurityGroupIds = ["sg-12345678"],
        BackupRetentionPeriod = 7,
        Tags = [new Tag { Key = "Environment", Value = "Production" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDbClusterOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterRequest](src/AmazonAurora/Requests/DbClusters/CreateDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDbClusterOutput](src/AmazonAurora/Models/CreateDbClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDbClusterOutput, RawError&gt;&gt; CreateDbClusterAsResult(CreateDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDbClusterOutput&gt; DeleteDbCluster(DeleteDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously provisioned DB cluster. When you delete a DB cluster, all automated backups for that DB cluster are deleted and can't be recovered.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusters.DeleteDbCluster(new DeleteDbClusterRequest
    {
        Body = new DeleteDbClusterInput { DbClusterIdentifier = "my-aurora-cluster", SkipFinalSnapshot = true },
    });
    // TODO: Handle 'response' of type DeleteDbClusterOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusters.DeleteDbClusterAsResult(new DeleteDbClusterRequest
{
    Body = new DeleteDbClusterInput { DbClusterIdentifier = "my-aurora-cluster", SkipFinalSnapshot = true },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteDbClusterOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbClusterRequest](src/AmazonAurora/Requests/DbClusters/DeleteDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDbClusterOutput](src/AmazonAurora/Models/DeleteDbClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteDbClusterOutput, RawError&gt;&gt; DeleteDbClusterAsResult(DeleteDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDbClustersOutput&gt; DescribeDbClusters(DescribeDbClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about provisioned Amazon Aurora DB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusters.DescribeDbClusters(new DescribeDbClustersRequest
    {
        Body = new DescribeDbClustersInput { MaxRecords = 20 },
    });
    // TODO: Handle 'response' of type DescribeDbClustersOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusters.DescribeDbClustersAsResult(new DescribeDbClustersRequest
{
    Body = new DescribeDbClustersInput { MaxRecords = 20 },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeDbClustersOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClustersRequest](src/AmazonAurora/Requests/DbClusters/DescribeDbClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDbClustersOutput](src/AmazonAurora/Models/DescribeDbClustersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeDbClustersOutput, RawError&gt;&gt; DescribeDbClustersAsResult(DescribeDbClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ModifyDbClusterOutput&gt; ModifyDbCluster(ModifyDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies settings for a DB cluster. You can change one or more database configuration parameters by specifying these parameters and the new values in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusters.ModifyDbCluster(new ModifyDbClusterRequest
    {
        Body = new ModifyDbClusterInput
        {
            DbClusterIdentifier = "my-aurora-cluster",
            BackupRetentionPeriod = 14,
            ApplyImmediately = true,
        },
    });
    // TODO: Handle 'response' of type ModifyDbClusterOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusters.ModifyDbClusterAsResult(new ModifyDbClusterRequest
{
    Body = new ModifyDbClusterInput
    {
        DbClusterIdentifier = "my-aurora-cluster",
        BackupRetentionPeriod = 14,
        ApplyImmediately = true,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ModifyDbClusterOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbClusterRequest](src/AmazonAurora/Requests/DbClusters/ModifyDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ModifyDbClusterOutput](src/AmazonAurora/Models/ModifyDbClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ModifyDbClusterOutput, RawError&gt;&gt; ModifyDbClusterAsResult(ModifyDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RebootDbClusterOutput&gt; RebootDbCluster(RebootDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reboots an Amazon Aurora DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusters.RebootDbCluster(new RebootDbClusterRequest
    {
        Body = new RebootDbClusterInput { DbClusterIdentifier = "my-aurora-cluster" },
    });
    // TODO: Handle 'response' of type RebootDbClusterOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusters.RebootDbClusterAsResult(new RebootDbClusterRequest
{
    Body = new RebootDbClusterInput { DbClusterIdentifier = "my-aurora-cluster" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RebootDbClusterOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootDbClusterRequest](src/AmazonAurora/Requests/DbClusters/RebootDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RebootDbClusterOutput](src/AmazonAurora/Models/RebootDbClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RebootDbClusterOutput, RawError&gt;&gt; RebootDbClusterAsResult(RebootDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RestoreDbClusterFromSnapshotOutput&gt; RestoreDbClusterFromSnapshot(RestoreDbClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new DB cluster from a DB snapshot or DB cluster snapshot.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusters.RestoreDbClusterFromSnapshot(new RestoreDbClusterFromSnapshotRequest
    {
        Body = new RestoreDbClusterFromSnapshotInput
        {
            DbClusterIdentifier = "my-restored-cluster",
            SnapshotIdentifier = "my-cluster-snapshot",
            Engine = "aurora-postgresql",
        },
    });
    // TODO: Handle 'response' of type RestoreDbClusterFromSnapshotOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusters.RestoreDbClusterFromSnapshotAsResult(new RestoreDbClusterFromSnapshotRequest
{
    Body = new RestoreDbClusterFromSnapshotInput
    {
        DbClusterIdentifier = "my-restored-cluster",
        SnapshotIdentifier = "my-cluster-snapshot",
        Engine = "aurora-postgresql",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RestoreDbClusterFromSnapshotOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreDbClusterFromSnapshotRequest](src/AmazonAurora/Requests/DbClusters/RestoreDbClusterFromSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RestoreDbClusterFromSnapshotOutput](src/AmazonAurora/Models/RestoreDbClusterFromSnapshotOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RestoreDbClusterFromSnapshotOutput, RawError&gt;&gt; RestoreDbClusterFromSnapshotAsResult(RestoreDbClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDbClusterOutput&gt; StartDbCluster(StartDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an Amazon Aurora DB cluster that was stopped using the StopDBCluster action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusters.StartDbCluster(new StartDbClusterRequest
    {
        Body = new StartDbClusterInput { DbClusterIdentifier = "my-aurora-cluster" },
    });
    // TODO: Handle 'response' of type StartDbClusterOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusters.StartDbClusterAsResult(new StartDbClusterRequest
{
    Body = new StartDbClusterInput { DbClusterIdentifier = "my-aurora-cluster" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartDbClusterOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDbClusterRequest](src/AmazonAurora/Requests/DbClusters/StartDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDbClusterOutput](src/AmazonAurora/Models/StartDbClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartDbClusterOutput, RawError&gt;&gt; StartDbClusterAsResult(StartDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopDbClusterOutput&gt; StopDbCluster(StopDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an Amazon Aurora DB cluster. When you stop a DB cluster, Amazon RDS retains the DB cluster's metadata, including its endpoints and DB parameter groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbClusters.StopDbCluster(new StopDbClusterRequest
    {
        Body = new StopDbClusterInput { DbClusterIdentifier = "my-aurora-cluster" },
    });
    // TODO: Handle 'response' of type StopDbClusterOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusters.StopDbClusterAsResult(new StopDbClusterRequest
{
    Body = new StopDbClusterInput { DbClusterIdentifier = "my-aurora-cluster" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopDbClusterOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDbClusterRequest](src/AmazonAurora/Requests/DbClusters/StopDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopDbClusterOutput](src/AmazonAurora/Models/StopDbClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopDbClusterOutput, RawError&gt;&gt; StopDbClusterAsResult(StopDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbInstances

> Source: [DbInstances](src/AmazonAurora/Api/DbInstances.cs)

<details>
<summary><code>Task&lt;CreateDbInstanceOutput&gt; CreateDbInstance(CreateDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new DB instance. DB instances are the compute and memory capacity of an Aurora DB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbInstances.CreateDbInstance(new CreateDbInstanceRequest
    {
        Body = new CreateDbInstanceInput
        {
            DbInstanceIdentifier = "my-aurora-instance",
            DbInstanceClass = "db.r6g.large",
            Engine = Engine.AuroraPostgresql,
            DbClusterIdentifier = "my-aurora-cluster",
        },
    });
    // TODO: Handle 'response' of type CreateDbInstanceOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbInstances.CreateDbInstanceAsResult(new CreateDbInstanceRequest
{
    Body = new CreateDbInstanceInput
    {
        DbInstanceIdentifier = "my-aurora-instance",
        DbInstanceClass = "db.r6g.large",
        Engine = Engine.AuroraPostgresql,
        DbClusterIdentifier = "my-aurora-cluster",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDbInstanceOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbInstanceRequest](src/AmazonAurora/Requests/DbInstances/CreateDbInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDbInstanceOutput](src/AmazonAurora/Models/CreateDbInstanceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDbInstanceOutput, RawError&gt;&gt; CreateDbInstanceAsResult(CreateDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDbInstanceOutput&gt; DeleteDbInstance(DeleteDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously provisioned DB instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbInstances.DeleteDbInstance(new DeleteDbInstanceRequest
    {
        Body = new DeleteDbInstanceInput { DbInstanceIdentifier = "my-aurora-instance" },
    });
    // TODO: Handle 'response' of type DeleteDbInstanceOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbInstances.DeleteDbInstanceAsResult(new DeleteDbInstanceRequest
{
    Body = new DeleteDbInstanceInput { DbInstanceIdentifier = "my-aurora-instance" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteDbInstanceOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbInstanceRequest](src/AmazonAurora/Requests/DbInstances/DeleteDbInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDbInstanceOutput](src/AmazonAurora/Models/DeleteDbInstanceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteDbInstanceOutput, RawError&gt;&gt; DeleteDbInstanceAsResult(DeleteDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDbInstancesOutput&gt; DescribeDbInstances(DescribeDbInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about provisioned RDS instances associated with Aurora clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DbInstances.DescribeDbInstances(new DescribeDbInstancesRequest
    {
        Body = new DescribeDbInstancesInput { MaxRecords = 20 },
    });
    // TODO: Handle 'response' of type DescribeDbInstancesOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbInstances.DescribeDbInstancesAsResult(new DescribeDbInstancesRequest
{
    Body = new DescribeDbInstancesInput { MaxRecords = 20 },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeDbInstancesOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbInstancesRequest](src/AmazonAurora/Requests/DbInstances/DescribeDbInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDbInstancesOutput](src/AmazonAurora/Models/DescribeDbInstancesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeDbInstancesOutput, RawError&gt;&gt; DescribeDbInstancesAsResult(DescribeDbInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GlobalClusters

> Source: [GlobalClusters](src/AmazonAurora/Api/GlobalClusters.cs)

<details>
<summary><code>Task&lt;CreateGlobalClusterOutput&gt; CreateGlobalCluster(CreateGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Aurora global database spread across multiple Amazon Web Services Regions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalClusters.CreateGlobalCluster(new CreateGlobalClusterRequest
    {
        Body = new CreateGlobalClusterInput
        {
            GlobalClusterIdentifier = "my-global-cluster",
            SourceDbClusterIdentifier = "arn:aws:rds:us-east-1:123456789012:cluster:my-aurora-cluster",
        },
    });
    // TODO: Handle 'response' of type CreateGlobalClusterOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalClusters.CreateGlobalClusterAsResult(new CreateGlobalClusterRequest
{
    Body = new CreateGlobalClusterInput
    {
        GlobalClusterIdentifier = "my-global-cluster",
        SourceDbClusterIdentifier = "arn:aws:rds:us-east-1:123456789012:cluster:my-aurora-cluster",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateGlobalClusterOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGlobalClusterRequest](src/AmazonAurora/Requests/GlobalClusters/CreateGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGlobalClusterOutput](src/AmazonAurora/Models/CreateGlobalClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateGlobalClusterOutput, RawError&gt;&gt; CreateGlobalClusterAsResult(CreateGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteGlobalClusterOutput&gt; DeleteGlobalCluster(DeleteGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a global database cluster. The primary and secondary clusters must already be detached or deleted before attempting to delete a global cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalClusters.DeleteGlobalCluster(new DeleteGlobalClusterRequest
    {
        Body = new DeleteGlobalClusterInput { GlobalClusterIdentifier = "my-global-cluster" },
    });
    // TODO: Handle 'response' of type DeleteGlobalClusterOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalClusters.DeleteGlobalClusterAsResult(new DeleteGlobalClusterRequest
{
    Body = new DeleteGlobalClusterInput { GlobalClusterIdentifier = "my-global-cluster" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteGlobalClusterOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGlobalClusterRequest](src/AmazonAurora/Requests/GlobalClusters/DeleteGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteGlobalClusterOutput](src/AmazonAurora/Models/DeleteGlobalClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteGlobalClusterOutput, RawError&gt;&gt; DeleteGlobalClusterAsResult(DeleteGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeGlobalClustersOutput&gt; DescribeGlobalClusters(DescribeGlobalClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about Aurora global database clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GlobalClusters.DescribeGlobalClusters(new DescribeGlobalClustersRequest
    {
        Body = new DescribeGlobalClustersInput { MaxRecords = 20 },
    });
    // TODO: Handle 'response' of type DescribeGlobalClustersOutput
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalClusters.DescribeGlobalClustersAsResult(new DescribeGlobalClustersRequest
{
    Body = new DescribeGlobalClustersInput { MaxRecords = 20 },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeGlobalClustersOutput
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGlobalClustersRequest](src/AmazonAurora/Requests/GlobalClusters/DescribeGlobalClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeGlobalClustersOutput](src/AmazonAurora/Models/DescribeGlobalClustersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAurora/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonAurora/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeGlobalClustersOutput, RawError&gt;&gt; DescribeGlobalClustersAsResult(DescribeGlobalClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

