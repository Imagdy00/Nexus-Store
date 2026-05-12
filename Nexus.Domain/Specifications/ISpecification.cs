using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Linq.Expressions;

namespace Nexus.Domain.Specifications;

public interface ISpecification<T>
{
    // دي الـ (Where) - مثلاً هات المنتج اللي رقمه 5
    Expression<Func<T, bool>> Criteria { get; }

    // دي الـ (Includes) - هات البراند والكاتيجوري مع المنتج
    List<Expression<Func<T, object>>> Includes { get; }


    Expression<Func<T, object>> OrderBy { get; }
    Expression<Func<T, object>> OrderByDescending { get; }
    int Take { get; }
    int Skip { get; }
    bool IsPagingEnabled { get; }
}
