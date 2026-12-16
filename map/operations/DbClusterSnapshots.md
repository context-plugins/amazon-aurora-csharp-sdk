<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbClusterSnapshots — operations

Accessor: `client.DbClusterSnapshots` · Source: `src/AmazonAurora/Api/DbClusterSnapshots.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbClusterSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbClusterSnapshot(CreateDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateDbClusterSnapshotOutput`
- **Result**: `Task<ApiResult<CreateDbClusterSnapshotOutput, RawError>> CreateDbClusterSnapshotAsResult(CreateDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateDbClusterSnapshotRequest` | `src/AmazonAurora/Requests/DbClusterSnapshots/CreateDbClusterSnapshotRequest.cs` |
| `CreateDbClusterSnapshotInput` | `src/AmazonAurora/Models/CreateDbClusterSnapshotInput.cs` |
| `CreateDbClusterSnapshotOutput` | `src/AmazonAurora/Models/CreateDbClusterSnapshotOutput.cs` |

### DeleteDbClusterSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbClusterSnapshot(DeleteDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DeleteDbClusterSnapshotOutput`
- **Result**: `Task<ApiResult<DeleteDbClusterSnapshotOutput, RawError>> DeleteDbClusterSnapshotAsResult(DeleteDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDbClusterSnapshotRequest` | `src/AmazonAurora/Requests/DbClusterSnapshots/DeleteDbClusterSnapshotRequest.cs` |
| `DeleteDbClusterSnapshotInput` | `src/AmazonAurora/Models/DeleteDbClusterSnapshotInput.cs` |
| `DeleteDbClusterSnapshotOutput` | `src/AmazonAurora/Models/DeleteDbClusterSnapshotOutput.cs` |

### DescribeDbClusterSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterSnapshots(DescribeDbClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DescribeDbClusterSnapshotsOutput`
- **Result**: `Task<ApiResult<DescribeDbClusterSnapshotsOutput, RawError>> DescribeDbClusterSnapshotsAsResult(DescribeDbClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeDbClusterSnapshotsRequest` | `src/AmazonAurora/Requests/DbClusterSnapshots/DescribeDbClusterSnapshotsRequest.cs` |
| `DescribeDbClusterSnapshotsInput` | `src/AmazonAurora/Models/DescribeDbClusterSnapshotsInput.cs` |
| `DescribeDbClusterSnapshotsOutput` | `src/AmazonAurora/Models/DescribeDbClusterSnapshotsOutput.cs` |

