using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Interfaces;
public interface IBaseRepository<T> where T : class
{
   Task<T> GetAsync(int id ,CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity , CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int Id,T entity , CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int Id , CancellationToken cancellationToken = default);
}
