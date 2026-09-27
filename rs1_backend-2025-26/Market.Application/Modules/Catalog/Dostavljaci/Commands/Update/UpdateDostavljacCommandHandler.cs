namespace Market.Application.Modules.Catalog.Dostavljaci.Commands.Update;

public sealed class UpdateDostavljacCommandHandler(IAppDbContext _ctx) : IRequestHandler<UpdateDostavljacCommand, Unit>
{

    public async Task<Unit> Handle(UpdateDostavljacCommand request, CancellationToken ct)
    {
        var entity = await _ctx.Dostavljaci
            .Where(x => x.Id == request.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new MarketNotFoundException($"Dostavljac (ID={request.Id}) nije pronađen.");

        var kod = request.Kod?.Trim();
        // Check for duplicate name (case-insensitive, except for the same ID)
        var exists = await _ctx.Dostavljaci
            .AnyAsync(x => x.Id != request.Id && x.Kod.ToLower() == kod.ToLower(), ct);

        if (exists)
        {
            throw new MarketConflictException("Kod vec postoji.");
        }

        entity.Naziv = request.Naziv.Trim();
        entity.Kod = kod;
        entity.Tip=request.Tip;
        entity.Aktivan=request.Aktivan;

        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
