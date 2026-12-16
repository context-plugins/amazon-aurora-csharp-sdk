<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbClusterEndpoints — operations

Accessor: `client.DbClusterEndpoints` · Source: `src/AmazonAurora/Api/DbClusterEndpoints.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbClusterEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbClusterEndpoint(CreateDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateDbClusterEndpointOutput`
- **Result**: `Task<ApiResult<CreateDbClusterEndpointOutput, RawError>> CreateDbClusterEndpointAsResult(CreateDbClusterEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateDbClusterEndpointRequest` | `src/AmazonAurora/Requests/DbClusterEndpoints/CreateDbClusterEndpointRequest.cs` |
| `CreateDbClusterEndpointInput` | `src/AmazonAurora/Models/CreateDbClusterEndpointInput.cs` |
| `CreateDbClusterEndpointOutput` | `src/AmazonAurora/Models/CreateDbClusterEndpointOutput.cs` |

### DescribeDbClusterEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterEndpoints(DescribeDbClusterEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DescribeDbClusterEndpointsOutput`
- **Result**: `Task<ApiResult<DescribeDbClusterEndpointsOutput, RawError>> DescribeDbClusterEndpointsAsResult(DescribeDbClusterEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeDbClusterEndpointsRequest` | `src/AmazonAurora/Requests/DbClusterEndpoints/DescribeDbClusterEndpointsRequest.cs` |
| `DescribeDbClusterEndpointsInput` | `src/AmazonAurora/Models/DescribeDbClusterEndpointsInput.cs` |
| `DescribeDbClusterEndpointsOutput` | `src/AmazonAurora/Models/DescribeDbClusterEndpointsOutput.cs` |

