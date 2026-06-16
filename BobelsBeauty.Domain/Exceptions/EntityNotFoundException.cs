namespace BobelsBeauty.Domain.Exceptions;

public class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityName, object id)
        : base($"{entityName} avec l'identifiant '{id}' n'a pas été trouvé.") { }
}
