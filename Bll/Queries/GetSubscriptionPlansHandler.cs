using System;
using System.Collections.Generic;
using System.Text;
using DLL.Context;
using Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bll.Queries
{
    public class GetSubscriptionPlansHandler : IRequestHandler<GetSubscriptionPlansQuery, IReadOnlyList<SubscriptionPlan>>
    {
        private readonly AppDbContext _context;

        public GetSubscriptionPlansHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<SubscriptionPlan>> Handle(
            GetSubscriptionPlansQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.SubscriptionPlans
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Tier)
                .ToListAsync(cancellationToken);
        }
    }

}
