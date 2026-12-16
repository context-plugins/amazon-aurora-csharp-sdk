<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbClusterParameterGroups — operations

Accessor: `client.DbClusterParameterGroups` · Source: `src/AmazonAurora/Api/DbClusterParameterGroups.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbClusterParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbClusterParameterGroup(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateDbClusterParameterGroupOutput`
- **Result**: `Task<ApiResult<CreateDbClusterParameterGroupOutput, RawError>> CreateDbClusterParameterGroupAsResult(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateDbClusterParameterGroupRequest` | `src/AmazonAurora/Requests/DbClusterParameterGroups/CreateDbClusterParameterGroupRequest.cs` |
| `CreateDbClusterParameterGroupInput` | `src/AmazonAurora/Models/CreateDbClusterParameterGroupInput.cs` |
| `CreateDbClusterParameterGroupOutput` | `src/AmazonAurora/Models/CreateDbClusterParameterGroupOutput.cs` |

### DescribeDbClusterParameterGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterParameterGroups(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DescribeDbClusterParameterGroupsOutput`
- **Result**: `Task<ApiResult<DescribeDbClusterParameterGroupsOutput, RawError>> DescribeDbClusterParameterGroupsAsResult(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeDbClusterParameterGroupsRequest` | `src/AmazonAurora/Requests/DbClusterParameterGroups/DescribeDbClusterParameterGroupsRequest.cs` |
| `DescribeDbClusterParameterGroupsInput` | `src/AmazonAurora/Models/DescribeDbClusterParameterGroupsInput.cs` |
| `DescribeDbClusterParameterGroupsOutput` | `src/AmazonAurora/Models/DescribeDbClusterParameterGroupsOutput.cs` |

