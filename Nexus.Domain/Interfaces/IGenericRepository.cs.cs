using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nexus.Domain.Interfaces;

using global::Nexus.Domain.Common;
using Nexus.Domain.Common;
using Nexus.Domain.Specifications;

public interface IGenericRepository<T> where T : BaseEntity
{
    // الحصول على عنصر واحد بالـ Id
    Task<T?> GetByIdAsync(int id);

    // الحصول على كل العناصر
    Task<IReadOnlyList<T>> ListAllAsync();


    Task<T?> GetEntityWithSpec(ISpecification<T> spec);
    Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec);

    Task<int> CountAsync(ISpecification<T> spec);

    // إضافة، تعديل، مسح (هنا بنجهزهم بس مش هنفذهم دلوقتي)
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
