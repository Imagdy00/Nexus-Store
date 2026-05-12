using Microsoft.EntityFrameworkCore;
using Nexus.Domain.Common;
using Nexus.Domain.Specifications;

namespace Nexus.Infrastructure.Data;

public class SpecificationEvaluator<TEntity> where TEntity : BaseEntity
{
    public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecification<TEntity> spec)
    {
        var query = inputQuery;

        // 1. الفلترة (Where)
        if (spec.Criteria != null)
        {
            query = query.Where(spec.Criteria);
        }

        // 2. الترتيب (Sorting) - لازم قبل التقسيم
        if (spec.OrderBy != null)
        {
            query = query.OrderBy(spec.OrderBy);
        }
        else if (spec.OrderByDescending != null)
        {
            query = query.OrderByDescending(spec.OrderByDescending);
        }

        // 3. التقسيم (Paging) - لازم بعد الفلترة والترتيب
        if (spec.IsPagingEnabled)
        {
            query = query.Skip(spec.Skip).Take(spec.Take);
        }

        // 4. دمج الجداول المرتبطة (Includes)
        query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

        return query;
    }
}