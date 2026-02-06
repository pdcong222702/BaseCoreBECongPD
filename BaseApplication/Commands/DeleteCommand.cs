using AutoMapper;
using BaseApplication.Exceptions;
using BaseApplication.Interface;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseApplication.Commands
{
    public record DeleteCommand
    {
        public Guid id { get; set; }
    }

    public class DeleteCommandHandler<TDbContext, TEntity> : BaseCommandHandler<TDbContext, TEntity> where TDbContext : IBaseDbContext where TEntity : class
    {
        public DeleteCommandHandler(TDbContext context, IMapper mapper, IMediator mediator) : base(context, mapper, mediator)
        {
        }
        public async Task<int> Handle(DeleteCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _context.Set<TEntity>().FindAsync(new object[] { request.id }, cancellationToken);
                if (entity == null)
                {
                    throw new NotFoundException();
                }
                _context.Set<TEntity>().Remove(entity);
                var result = await _context.SaveChangesAsync(cancellationToken);
                if(result >= 1)
                {
                    return result;
                }
                throw new RejectException(ErrorCode.UpdateFailed, "Có lỗi xảy ra trong quá trình xóa");
            }
            catch (Exception ex)
            {
                throw new RejectException(ErrorCode.Unhandled, ex.Message);
            }
        }
    }
}
