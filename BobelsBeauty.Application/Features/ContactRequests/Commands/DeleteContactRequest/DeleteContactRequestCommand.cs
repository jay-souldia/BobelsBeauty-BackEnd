using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.ContactRequests.Commands.DeleteContactRequest;

public record DeleteContactRequestCommand(Guid Id) : ICommand;
