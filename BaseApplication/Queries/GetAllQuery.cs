using AutoMapper;
using AutoMapper.QueryableExtensions;
using BaseApplication.DTO;
using BaseApplication.Interface;
using BaseApplication.Ultils;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace BaseApplication.Queries
{
    public class GetAllQuery
    {
        public int page { get; set; } = 1;
        public int page_size { get; set; } = 20;
        public string? sort { get; set; } = null;
        public string? filter { get; set; } = null;
        public string? search { get; set; } = null;
    }

    public class GetAllQueryHandler<TDbContext, TEntity> : BaseQueryHandler<TDbContext, TEntity> where TDbContext : IBaseDbContext where TEntity : class
    {
        public GetAllQueryHandler(TDbContext context, IMapper mapper, IMediator mediator) : base(context, mapper, mediator)
        {
        }

        public async Task<ResponeListDto<TDto>> Handle<TDto>(GetAllQuery request, CancellationToken cancellationToken) where TDto : class
        {
            Dictionary<string, dynamic> sort = request.sort.ConvertSortObj();
            dynamic filterObj = request.filter.ConvertFilterObj();
            var query = _context.Set<TEntity>().AsQueryable();
            query = QueryBuilder(query, filterObj, request.search, request);
            query = SortBuilder(query, sort);
            var total = query.Count();
            query = PagingBuilder(query, request.page, request.page_size);
            var data = await query.ProjectTo<TDto>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);
            return new ResponeListDto<TDto>
            {
                meta = new Meta
                {
                    page = request.page,
                    page_size = request.page_size,
                    total = total
                },
                data = data
            };
        }
        protected virtual IQueryable<TEntity> QueryBuilder(IQueryable<TEntity> query, dynamic filter, string search, GetAllQuery request)
        {
            return query;
        }
        protected virtual IQueryable<TEntity> SortBuilder(IQueryable<TEntity> query, Dictionary<string, dynamic> sortObject)
        {
            String OrderBy = "";
            foreach (var key in sortObject.Keys)
            {
                // check if the value is not null or empty.
                if (sortObject.ContainsKey(key))
                {
                    var orderProp = sortObject[key] == 1 ? "ascending" : "descending";
                    OrderBy += key + " " + orderProp + ",";
                }
            }
            OrderBy = OrderBy[0..(OrderBy.Length - 1)];
            query = query.OrderBy(OrderBy);
            return query;
        }
        protected virtual IQueryable<TEntity> PagingBuilder(IQueryable<TEntity> query, int page, int page_size)
        {
            if (page > 0 && page_size > 0)
            {
                var Index = (page - 1) * page_size;
                query = query.Skip(Index).Take(page_size);
            }
            return query;
        }
    }
}
