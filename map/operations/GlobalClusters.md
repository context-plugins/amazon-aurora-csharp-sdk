<!-- Generated file — do not edit; regenerated with the SDK. -->

# GlobalClusters — operations

Accessor: `client.GlobalClusters` · Source: `src/AmazonAurora/Api/GlobalClusters.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGlobalCluster(CreateGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateGlobalClusterOutput`
- **Result**: `Task<ApiResult<CreateGlobalClusterOutput, RawError>> CreateGlobalClusterAsResult(CreateGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateGlobalClusterRequest` | `src/AmazonAurora/Requests/GlobalClusters/CreateGlobalClusterRequest.cs` |
| `CreateGlobalClusterInput` | `src/AmazonAurora/Models/CreateGlobalClusterInput.cs` |
| `CreateGlobalClusterOutput` | `src/AmazonAurora/Models/CreateGlobalClusterOutput.cs` |

### DeleteGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGlobalCluster(DeleteGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DeleteGlobalClusterOutput`
- **Result**: `Task<ApiResult<DeleteGlobalClusterOutput, RawError>> DeleteGlobalClusterAsResult(DeleteGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteGlobalClusterRequest` | `src/AmazonAurora/Requests/GlobalClusters/DeleteGlobalClusterRequest.cs` |
| `DeleteGlobalClusterInput` | `src/AmazonAurora/Models/DeleteGlobalClusterInput.cs` |
| `DeleteGlobalClusterOutput` | `src/AmazonAurora/Models/DeleteGlobalClusterOutput.cs` |

### DescribeGlobalClusters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGlobalClusters(DescribeGlobalClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DescribeGlobalClustersOutput`
- **Result**: `Task<ApiResult<DescribeGlobalClustersOutput, RawError>> DescribeGlobalClustersAsResult(DescribeGlobalClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeGlobalClustersRequest` | `src/AmazonAurora/Requests/GlobalClusters/DescribeGlobalClustersRequest.cs` |
| `DescribeGlobalClustersInput` | `src/AmazonAurora/Models/DescribeGlobalClustersInput.cs` |
| `DescribeGlobalClustersOutput` | `src/AmazonAurora/Models/DescribeGlobalClustersOutput.cs` |

