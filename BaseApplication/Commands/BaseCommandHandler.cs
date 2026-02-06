using AutoMapper;
using BaseApplication.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BaseApplication.Commands
{
    public class BaseCommandHandler<TDbContext, TEntity> where TDbContext : IBaseDbContext where TEntity : class
    {
        protected readonly TDbContext _context;
        protected readonly IMapper _mapper;
        protected readonly IMediator _mediator;
        protected readonly DbSet<TEntity> _repository;
        public BaseCommandHandler(TDbContext context, IMapper mapper, IMediator mediator)
        {
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
            _repository = _context.Set<TEntity>();
        }
    }
}
