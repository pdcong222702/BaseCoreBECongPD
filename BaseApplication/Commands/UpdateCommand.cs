using AutoMapper;
using BaseApplication.Exceptions;
using BaseApplication.Interface;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaseApplication.Commands
{
    public class UpdateCommand<T> where T : class
    {
        [FromRoute]
        public Guid id { get; set; }
        [FromBody]
        public T data { get; set; }
    }

    public class UpdateCommandHandler<TDbContext, TEntity> : BaseCommandHandler<TDbContext, TEntity> where TDbContext : IBaseDbContext where TEntity : class
    {
        public UpdateCommandHandler(TDbContext context, IMapper mapper, IMediator mediator) : base(context, mapper, mediator)
        {
        }

        public async Task<TDto> Handle<TDto>(UpdateCommand<TDto> request, CancellationToken cancellationToken) where TDto : class
        {
            try
            {
                var entity = await _context.Set<TEntity>().FindAsync(new object?[] { request.id }, cancellationToken);
                if (entity == null)
                {
                    throw new NotFoundException();
                }
                this.MapToEntity<TDto>(request.data, entity);
                _context.Set<TEntity>().Update(entity);
                if (await _context.SaveChangesAsync(cancellationToken) >= 1)
                {
                    return _mapper.Map<TEntity, TDto>(entity);
                }
                throw new RejectException(ErrorCode.UpdateFailed, "Có lỗi xảy ra trong quá trình cập nhật");

            }
            catch (Exception ex)
            {
                throw new RejectException(ErrorCode.Unhandled, ex.Message);
            }
        }
        protected virtual void MapToEntity<TDto>(TDto data, TEntity entity) where TDto : class
        {
            _mapper.Map<TDto, TEntity>(data, entity);
        }
    }
}
