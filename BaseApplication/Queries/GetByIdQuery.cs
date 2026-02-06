using AutoMapper;
using BaseApplication.Exceptions;
using BaseApplication.Interface;
using MediatR;

namespace BaseApplication.Queries
{
    public class GetByIdQuery
    {
        public Guid id { get; set; }
    }

    public class GetByIdQueryHandler<TDbContext, TEntity> : BaseQueryHandler<TDbContext, TEntity> where TDbContext : IBaseDbContext where TEntity : class
    {
        public GetByIdQueryHandler(TDbContext context, IMapper mapper, IMediator mediator) : base(context, mapper, mediator)
        {
        }

        public async Task<TDto> Handle<TDto>(GetByIdQuery request, CancellationToken cancellationToken) where TDto : class
        {
            try
            {
                var entity = await _context.Set<TEntity>().FindAsync(request.id);
                if (entity == null)
                    throw new NotFoundException();
                var data = _mapper.Map<TEntity, TDto>(entity);
                return data;
            }
            catch (Exception ex)
            {
                throw new RejectException(ErrorCode.Unhandled, ex.Message);
            }
        }
    }
}
