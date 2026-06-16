using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.ServiceCategories.Commands.DeleteServiceCategory;

public record DeleteServiceCategoryCommand(Guid Id) : ICommand;
