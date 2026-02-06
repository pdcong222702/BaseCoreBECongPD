using AutoMapper;
using BaseApplication.Exceptions;
using BaseApplication.Interface;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BaseApplication.Commands
{
    public class CreateCommand<T> where T : class
    {
        [FromBody]
        public T data { get; set; }
    }

    public class CreateCommandHandler<TDbContext, TEntity> : BaseCommandHandler<TDbContext, TEntity> where TDbContext : IBaseDbContext where TEntity : class
    {
        public CreateCommandHandler(TDbContext context, IMapper mapper, IMediator mediator) : base(context, mapper, mediator)
        {
        }

        public async Task<TDto> Handle<TDto>(CreateCommand<TDto> request, CancellationToken cancellationToken) where TDto : class
        {
            try
            {
                var entity = MapToEntity<TDto>(request.data);
                await _context.Set<TEntity>().AddAsync(entity, cancellationToken);
                if (await _context.SaveChangesAsync(cancellationToken) >= 1)
                {
                    return _mapper.Map<TEntity, TDto>(entity);
                }
                throw new RejectException(ErrorCode.CreateFailed, "Có lỗi xảy ra trong quá trình thêm mới");
            }
            catch (Exception)
            {

                throw;
            }
        }
        protected virtual TEntity MapToEntity<TDto>(TDto data) where TDto : class
        {
            return _mapper.Map<TDto, TEntity>(data);
        }
    }
}
