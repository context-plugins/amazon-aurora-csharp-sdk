using System.Threading;
using System.Threading.Tasks;
using AmazonAurora.Core.Models;

namespace AmazonAurora.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
