<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbInstances — operations

Accessor: `client.DbInstances` · Source: `src/AmazonAurora/Api/DbInstances.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbInstance

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbInstance(CreateDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateDbInstanceOutput`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateDbInstanceRequest` | `src/AmazonAurora/Requests/DbInstances/CreateDbInstanceRequest.cs` |
| `CreateDbInstanceInput` | `src/AmazonAurora/Models/CreateDbInstanceInput.cs` |
| `CreateDbInstanceOutput` | `src/AmazonAurora/Models/CreateDbInstanceOutput.cs` |

### DeleteDbInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbInstance(DeleteDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DeleteDbInstanceOutput`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDbInstanceRequest` | `src/AmazonAurora/Requests/DbInstances/DeleteDbInstanceRequest.cs` |
| `DeleteDbInstanceInput` | `src/AmazonAurora/Models/DeleteDbInstanceInput.cs` |
| `DeleteDbInstanceOutput` | `src/AmazonAurora/Models/DeleteDbInstanceOutput.cs` |

### DescribeDbInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbInstances(DescribeDbInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DescribeDbInstancesOutput`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeDbInstancesRequest` | `src/AmazonAurora/Requests/DbInstances/DescribeDbInstancesRequest.cs` |
| `DescribeDbInstancesInput` | `src/AmazonAurora/Models/DescribeDbInstancesInput.cs` |
| `DescribeDbInstancesOutput` | `src/AmazonAurora/Models/DescribeDbInstancesOutput.cs` |

