namespace Market.Application.Modules.Catalog.Dostavljaci.Commands.Delete;

public class DeleteDostavljacCommandHandler(IAppDbContext _context, IAppCurrentUser _appCurrentUser) : IRequestHandler<DeleteDostavljacCommand, Unit>
{
    public async Task<Unit> Handle(DeleteDostavljacCommand request, CancellationToken cancellationToken)
    {
        if (_appCurrentUser.UserId is null)
            throw new MarketBusinessRuleException("123", "Korisnik nije autentifikovan.");

        var entity = await _context.Dostavljaci
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (entity is null)
            throw new MarketNotFoundException("Dostavljac nije pronađen.");

        _context.Dostavljaci.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
