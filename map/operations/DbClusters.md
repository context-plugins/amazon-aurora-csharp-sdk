<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbClusters — operations

Accessor: `client.DbClusters` · Source: `src/AmazonAurora/Api/DbClusters.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbCluster(CreateDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateDbClusterOutput`
- **Result**: `Task<ApiResult<CreateDbClusterOutput, RawError>> CreateDbClusterAsResult(CreateDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateDbClusterRequest` | `src/AmazonAurora/Requests/DbClusters/CreateDbClusterRequest.cs` |
| `CreateDbClusterInput` | `src/AmazonAurora/Models/CreateDbClusterInput.cs` |
| `CreateDbClusterOutput` | `src/AmazonAurora/Models/CreateDbClusterOutput.cs` |

### DeleteDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbCluster(DeleteDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DeleteDbClusterOutput`
- **Result**: `Task<ApiResult<DeleteDbClusterOutput, RawError>> DeleteDbClusterAsResult(DeleteDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDbClusterRequest` | `src/AmazonAurora/Requests/DbClusters/DeleteDbClusterRequest.cs` |
| `DeleteDbClusterInput` | `src/AmazonAurora/Models/DeleteDbClusterInput.cs` |
| `DeleteDbClusterOutput` | `src/AmazonAurora/Models/DeleteDbClusterOutput.cs` |

### DescribeDbClusters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusters(DescribeDbClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DescribeDbClustersOutput`
- **Result**: `Task<ApiResult<DescribeDbClustersOutput, RawError>> DescribeDbClustersAsResult(DescribeDbClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeDbClustersRequest` | `src/AmazonAurora/Requests/DbClusters/DescribeDbClustersRequest.cs` |
| `DescribeDbClustersInput` | `src/AmazonAurora/Models/DescribeDbClustersInput.cs` |
| `DescribeDbClustersOutput` | `src/AmazonAurora/Models/DescribeDbClustersOutput.cs` |

### ModifyDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbCluster(ModifyDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ModifyDbClusterOutput`
- **Result**: `Task<ApiResult<ModifyDbClusterOutput, RawError>> ModifyDbClusterAsResult(ModifyDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyDbClusterRequest` | `src/AmazonAurora/Requests/DbClusters/ModifyDbClusterRequest.cs` |
| `ModifyDbClusterInput` | `src/AmazonAurora/Models/ModifyDbClusterInput.cs` |
| `ModifyDbClusterOutput` | `src/AmazonAurora/Models/ModifyDbClusterOutput.cs` |

### RebootDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `RebootDbCluster(RebootDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `RebootDbClusterOutput`
- **Result**: `Task<ApiResult<RebootDbClusterOutput, RawError>> RebootDbClusterAsResult(RebootDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RebootDbClusterRequest` | `src/AmazonAurora/Requests/DbClusters/RebootDbClusterRequest.cs` |
| `RebootDbClusterInput` | `src/AmazonAurora/Models/RebootDbClusterInput.cs` |
| `RebootDbClusterOutput` | `src/AmazonAurora/Models/RebootDbClusterOutput.cs` |

### RestoreDbClusterFromSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreDbClusterFromSnapshot(RestoreDbClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `RestoreDbClusterFromSnapshotOutput`
- **Result**: `Task<ApiResult<RestoreDbClusterFromSnapshotOutput, RawError>> RestoreDbClusterFromSnapshotAsResult(RestoreDbClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RestoreDbClusterFromSnapshotRequest` | `src/AmazonAurora/Requests/DbClusters/RestoreDbClusterFromSnapshotRequest.cs` |
| `RestoreDbClusterFromSnapshotInput` | `src/AmazonAurora/Models/RestoreDbClusterFromSnapshotInput.cs` |
| `RestoreDbClusterFromSnapshotOutput` | `src/AmazonAurora/Models/RestoreDbClusterFromSnapshotOutput.cs` |

### StartDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `StartDbCluster(StartDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `StartDbClusterOutput`
- **Result**: `Task<ApiResult<StartDbClusterOutput, RawError>> StartDbClusterAsResult(StartDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `StartDbClusterRequest` | `src/AmazonAurora/Requests/DbClusters/StartDbClusterRequest.cs` |
| `StartDbClusterInput` | `src/AmazonAurora/Models/StartDbClusterInput.cs` |
| `StartDbClusterOutput` | `src/AmazonAurora/Models/StartDbClusterOutput.cs` |

### StopDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `StopDbCluster(StopDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `StopDbClusterOutput`
- **Result**: `Task<ApiResult<StopDbClusterOutput, RawError>> StopDbClusterAsResult(StopDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `StopDbClusterRequest` | `src/AmazonAurora/Requests/DbClusters/StopDbClusterRequest.cs` |
| `StopDbClusterInput` | `src/AmazonAurora/Models/StopDbClusterInput.cs` |
| `StopDbClusterOutput` | `src/AmazonAurora/Models/StopDbClusterOutput.cs` |

