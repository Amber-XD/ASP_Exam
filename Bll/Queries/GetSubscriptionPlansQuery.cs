using Domain.Models;
using MediatR;

namespace Bll.Queries
{
    public class GetSubscriptionPlansQuery : IRequest<IReadOnlyList<SubscriptionPlan>>
    {

    }
}